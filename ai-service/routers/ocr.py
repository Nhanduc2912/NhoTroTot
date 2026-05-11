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
    """
    if image.content_type not in ALLOWED_TYPES:
        raise HTTPException(400, f"Chỉ chấp nhận ảnh JPG/PNG. Nhận được: {image.content_type}")

    contents = await image.read()
    if len(contents) > MAX_SIZE_MB * 1024 * 1024:
        raise HTTPException(400, f"Ảnh quá lớn (tối đa {MAX_SIZE_MB}MB)")

    result = await process_meter_image(contents)
    return OcrResponse(**result)
