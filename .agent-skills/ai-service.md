# .agent-skills/ai-service.md — Python FastAPI · OCR + Matching

## Chạy trên Windows

```powershell
cd ai-service
.\venv\Scripts\Activate.ps1   # Activate venv
uvicorn main:app --reload --port 8000
# Docs: http://localhost:8000/docs
```

---

## main.py đầy đủ

```python
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from routers import ocr, matching

app = FastAPI(
    title="NhaTroTot AI Service",
    version="1.0.0",
    description="OCR đồng hồ điện/nước + Roommate matching"
)

app.add_middleware(CORSMiddleware,
    allow_origins=["http://localhost:5173", "http://localhost:5000", "*"],
    allow_methods=["*"],
    allow_headers=["*"])

app.include_router(ocr.router,      prefix="/ocr",      tags=["OCR"])
app.include_router(matching.router, prefix="/matching",  tags=["Matching"])

@app.get("/health", tags=["Health"])
def health():
    return {"status": "ok", "service": "nhatro-ai"}
```

---

## models/schemas.py

```python
from pydantic import BaseModel, Field
from typing import Optional

class OcrResponse(BaseModel):
    reading: Optional[str] = None   # digits only, None nếu không đọc được
    confidence: float = 0.0
    message: str = "ok"             # "ok" | "low_confidence" | "failed"

class RoommateProfileInput(BaseModel):
    profile_id: int
    budget: float
    sleep_time: int = Field(ge=0, le=23)
    cleanliness_score: int = Field(ge=1, le=5)
    noise_tolerance: int = Field(ge=1, le=5)
    has_pet: bool = False
    smoking_allowed: bool = False
    gender_preference: str = "any"  # "male" | "female" | "any"

class MatchResult(BaseModel):
    profile_id: int
    similarity_score: float
    budget: float
    sleep_time: int
    cleanliness_score: int
    noise_tolerance: int
    has_pet: bool
    smoking_allowed: bool
    gender_preference: str

class MatchRequest(BaseModel):
    query_profile: RoommateProfileInput
    candidates: list[RoommateProfileInput]
    top_k: int = 5
```

---

## services/ocr_service.py — Pipeline đầy đủ

```python
import cv2
import numpy as np
import easyocr
import asyncio
from concurrent.futures import ThreadPoolExecutor

# Khởi tạo reader 1 lần (nặng ~30s lần đầu, cache sau)
_reader = None
_executor = ThreadPoolExecutor(max_workers=2)

def get_reader():
    global _reader
    if _reader is None:
        _reader = easyocr.Reader(['en'], gpu=False, verbose=False)
    return _reader

def _preprocess(image_bytes: bytes) -> np.ndarray:
    """Tiền xử lý ảnh để tăng độ chính xác OCR"""
    # Decode
    nparr = np.frombuffer(image_bytes, np.uint8)
    img = cv2.imdecode(nparr, cv2.IMREAD_COLOR)
    if img is None:
        raise ValueError("Không thể đọc file ảnh")

    # Resize nếu quá lớn
    h, w = img.shape[:2]
    if max(h, w) > 1920:
        scale = 1920 / max(h, w)
        img = cv2.resize(img, (int(w * scale), int(h * scale)))

    # Grayscale
    gray = cv2.cvtColor(img, cv2.COLOR_BGR2GRAY)

    # CLAHE — tăng tương phản, giúp đồng hồ mờ
    clahe = cv2.createCLAHE(clipLimit=3.0, tileGridSize=(8, 8))
    enhanced = clahe.apply(gray)

    # Denoise
    denoised = cv2.fastNlMeansDenoising(enhanced, h=10)

    # Adaptive threshold — tốt hơn global threshold cho ảnh chụp điện thoại
    thresh = cv2.adaptiveThreshold(
        denoised, 255,
        cv2.ADAPTIVE_THRESH_GAUSSIAN_C,
        cv2.THRESH_BINARY, 11, 2
    )

    return thresh

def _run_ocr(image_bytes: bytes) -> dict:
    """Chạy OCR đồng bộ (gọi trong executor)"""
    try:
        processed = _preprocess(image_bytes)
        reader = get_reader()

        # Chỉ nhận ký tự số
        results = reader.readtext(
            processed,
            allowlist='0123456789',
            detail=1,
            paragraph=False
        )

        if not results:
            return {"reading": None, "confidence": 0.0, "message": "failed"}

        # Lấy kết quả dài nhất và có confidence cao nhất
        # (đồng hồ thường có 4-6 chữ số)
        valid = [r for r in results if len(r[1]) >= 3]
        if not valid:
            valid = results

        best = max(valid, key=lambda x: x[2] * len(x[1]))
        digits = ''.join(filter(str.isdigit, best[1]))
        confidence = round(float(best[2]), 3)

        message = "ok"
        if confidence < 0.5:
            message = "failed"
        elif confidence < 0.75:
            message = "low_confidence"

        return {
            "reading": digits if digits else None,
            "confidence": confidence,
            "message": message
        }

    except Exception as e:
        return {"reading": None, "confidence": 0.0, "message": f"error: {str(e)}"}

async def process_meter_image(image_bytes: bytes) -> dict:
    """Async wrapper — chạy OCR trong thread pool để không block event loop"""
    loop = asyncio.get_event_loop()
    return await loop.run_in_executor(_executor, _run_ocr, image_bytes)
```

---

## routers/ocr.py

```python
from fastapi import APIRouter, UploadFile, File, HTTPException
from models.schemas import OcrResponse
from services.ocr_service import process_meter_image

router = APIRouter()

ALLOWED_TYPES = {"image/jpeg", "image/png", "image/jpg", "image/webp"}
MAX_SIZE_MB = 10

@router.post("/meter", response_model=OcrResponse)
async def read_meter(image: UploadFile = File(...)):
    """
    Nhận ảnh chụp đồng hồ điện/nước, trả về chỉ số đọc được.

    - **reading**: chuỗi số (ví dụ "1234"), None nếu không đọc được
    - **confidence**: độ chính xác 0.0–1.0
    - **message**: "ok" | "low_confidence" | "failed"
    """
    # Validate file type
    if image.content_type not in ALLOWED_TYPES:
        raise HTTPException(400, f"Chỉ chấp nhận ảnh JPG/PNG. Nhận được: {image.content_type}")

    # Validate file size
    contents = await image.read()
    if len(contents) > MAX_SIZE_MB * 1024 * 1024:
        raise HTTPException(400, f"Ảnh quá lớn (tối đa {MAX_SIZE_MB}MB)")

    result = await process_meter_image(contents)
    return OcrResponse(**result)
```

---

## services/matching_service.py

```python
import numpy as np
from sklearn.metrics.pairwise import cosine_similarity
from models.schemas import RoommateProfileInput, MatchResult

GENDER_MAP = {"male": 0.0, "female": 1.0, "any": 0.5}
MAX_BUDGET = 5_000_000  # 5 triệu VND

def _to_vector(profile: RoommateProfileInput) -> np.ndarray:
    """Chuẩn hóa profile thành vector [0, 1]"""
    return np.array([
        min(profile.budget, MAX_BUDGET) / MAX_BUDGET,
        profile.sleep_time / 23,
        (profile.cleanliness_score - 1) / 4,   # 1-5 → 0-1
        (profile.noise_tolerance - 1) / 4,
        1.0 if profile.has_pet else 0.0,
        1.0 if profile.smoking_allowed else 0.0,
        GENDER_MAP.get(profile.gender_preference, 0.5),
    ], dtype=np.float32)

def find_matches(
    query: RoommateProfileInput,
    candidates: list[RoommateProfileInput],
    top_k: int = 5
) -> list[MatchResult]:
    if not candidates:
        return []

    query_vec = _to_vector(query).reshape(1, -1)
    results = []

    for candidate in candidates:
        if candidate.profile_id == query.profile_id:
            continue
        cand_vec = _to_vector(candidate).reshape(1, -1)
        score = float(cosine_similarity(query_vec, cand_vec)[0][0])
        results.append(MatchResult(
            profile_id=candidate.profile_id,
            similarity_score=round(score, 4),
            budget=candidate.budget,
            sleep_time=candidate.sleep_time,
            cleanliness_score=candidate.cleanliness_score,
            noise_tolerance=candidate.noise_tolerance,
            has_pet=candidate.has_pet,
            smoking_allowed=candidate.smoking_allowed,
            gender_preference=candidate.gender_preference,
        ))

    return sorted(results, key=lambda x: x.similarity_score, reverse=True)[:top_k]
```

---

## routers/matching.py

```python
from fastapi import APIRouter
from models.schemas import MatchRequest, MatchResult
from services.matching_service import find_matches

router = APIRouter()

@router.post("/roommates", response_model=list[MatchResult])
def match_roommates(request: MatchRequest):
    """
    Tìm người ghép phòng phù hợp dựa trên Cosine Similarity.

    Backend gửi query_profile + danh sách candidates,
    AI trả về top_k kết quả sắp xếp theo độ tương thích.
    """
    return find_matches(request.query_profile, request.candidates, request.top_k)
```

---

## AiProxyService (ASP.NET gọi sang Python)

```csharp
// NhaTroTot.Infrastructure\Services\AiProxyService.cs
public class AiProxyService : IAiProxyService
{
    private readonly HttpClient _http;

    public AiProxyService(HttpClient http) => _http = http;

    public async Task<OcrResultDto> ReadMeterAsync(Stream imageStream, string fileName)
    {
        using var content = new MultipartFormDataContent();
        using var streamContent = new StreamContent(imageStream);
        streamContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
        content.Add(streamContent, "image", fileName);

        var resp = await _http.PostAsync("/ocr/meter", content);
        resp.EnsureSuccessStatusCode();

        return await resp.Content.ReadFromJsonAsync<OcrResultDto>()
            ?? new OcrResultDto(null, 0, "failed");
    }

    public async Task<List<MatchResultDto>> GetRoommateMatchesAsync(MatchRequestDto request)
    {
        var resp = await _http.PostAsJsonAsync("/matching/roommates", request);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<List<MatchResultDto>>() ?? [];
    }
}
```
