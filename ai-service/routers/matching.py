from fastapi import APIRouter
from models.schemas import MatchRequest, MatchResult
from services.matching_service import find_matches

router = APIRouter()

@router.post("/roommates", response_model=list[MatchResult])
def match_roommates(request: MatchRequest):
    """
    Tìm người ghép phòng phù hợp dựa trên Cosine Similarity.
    """
    return find_matches(request.query_profile, request.candidates, request.top_k)
