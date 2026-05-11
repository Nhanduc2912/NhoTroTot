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
