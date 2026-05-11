using System;

namespace NhaTroTot.Core.DTOs.Roommate;

public record RoommateProfileInputDto(
    int ProfileId,
    decimal Budget,
    int SleepTime,
    int CleanlinessScore,
    int NoiseTolerance,
    bool HasPet,
    bool SmokingAllowed,
    string GenderPreference
);

public record MatchResultDto(
    int ProfileId,
    float SimilarityScore,
    decimal Budget,
    int SleepTime,
    int CleanlinessScore,
    int NoiseTolerance,
    bool HasPet,
    bool SmokingAllowed,
    string GenderPreference
);

public record MatchRequestDto(
    RoommateProfileInputDto QueryProfile,
    System.Collections.Generic.List<RoommateProfileInputDto> Candidates,
    int TopK = 5
);

public record SaveProfileDto(
    decimal Budget,
    string? PreferredDistrict,
    DateTime? MoveInDate,
    int SleepTime,
    int CleanlinessScore,
    int NoiseTolerance,
    bool HasPet,
    bool SmokingAllowed,
    string GenderPreference,
    string? Bio,
    bool IsActive
);

public record RoommateProfileResponseDto(
    int Id,
    int TenantId,
    string TenantName,
    string TenantEmail,
    string? TenantAvatar,
    decimal Budget,
    string? PreferredDistrict,
    DateTime? MoveInDate,
    int SleepTime,
    int CleanlinessScore,
    int NoiseTolerance,
    bool HasPet,
    bool SmokingAllowed,
    string GenderPreference,
    string? Bio,
    bool IsActive
);

public record MatchResponseDto(
    int ProfileId,
    float SimilarityScore,
    string TenantName,
    string TenantEmail,
    string? TenantAvatar,
    string? Bio,
    decimal Budget,
    int SleepTime,
    int CleanlinessScore,
    int NoiseTolerance,
    bool HasPet,
    bool SmokingAllowed,
    string GenderPreference
);
