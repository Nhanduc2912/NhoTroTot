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
