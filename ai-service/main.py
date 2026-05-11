from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from routers import ocr, matching

app = FastAPI(
    title="NhaTroTot AI Service",
    version="1.0.0",
    description="OCR đồng hồ điện/nước + Roommate matching"
)

app.add_middleware(CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"])

app.include_router(ocr.router, prefix="/ocr", tags=["OCR"])
app.include_router(matching.router, prefix="/matching", tags=["Matching"])

@app.get("/health", tags=["Health"])
def health():
    return {"status": "ok", "service": "nhatro-ai"}
