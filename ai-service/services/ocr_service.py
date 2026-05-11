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
