using Microsoft.EntityFrameworkCore;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Roommate;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Interfaces;
using NhaTroTot.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class RoommateService : IRoommateService
{
    private readonly AppDbContext _db;
    private readonly IAiProxyService _aiProxy;

    public RoommateService(AppDbContext db, IAiProxyService aiProxy)
    {
        _db = db;
        _aiProxy = aiProxy;
    }

    public async Task<Result<List<RoommateProfileResponseDto>>> GetAllActiveAsync(string? district, decimal? maxBudget)
    {
        var query = _db.RoommateProfiles
            .Include(r => r.Tenant)
            .Where(r => r.IsActive);

        if (!string.IsNullOrEmpty(district))
        {
            query = query.Where(r => r.PreferredDistrict == district);
        }

        if (maxBudget.HasValue)
        {
            query = query.Where(r => r.Budget <= maxBudget.Value);
        }

        var profiles = await query.ToListAsync();
        return Result<List<RoommateProfileResponseDto>>.Success(profiles.Select(MapToDto).ToList());
    }

    public async Task<Result<RoommateProfileResponseDto>> GetMyProfileAsync(int tenantId)
    {
        var profile = await _db.RoommateProfiles
            .Include(r => r.Tenant)
            .FirstOrDefaultAsync(r => r.TenantId == tenantId);

        if (profile == null) return Result<RoommateProfileResponseDto>.Failure("Chưa có hồ sơ.");

        return Result<RoommateProfileResponseDto>.Success(MapToDto(profile));
    }

    public async Task<Result<RoommateProfileResponseDto>> SaveProfileAsync(int tenantId, SaveProfileDto dto)
    {
        var tenant = await _db.Users.FindAsync(tenantId);
        if (tenant == null) return Result<RoommateProfileResponseDto>.Failure("Không tìm thấy người dùng.");

        var profile = await _db.RoommateProfiles.Include(r => r.Tenant).FirstOrDefaultAsync(r => r.TenantId == tenantId);
        
        if (profile == null)
        {
            profile = new RoommateProfile { TenantId = tenantId };
            _db.RoommateProfiles.Add(profile);
        }

        profile.Budget = dto.Budget;
        profile.PreferredDistrict = dto.PreferredDistrict;
        profile.MoveInDate = dto.MoveInDate?.ToUniversalTime();
        profile.SleepTime = dto.SleepTime;
        profile.CleanlinessScore = dto.CleanlinessScore;
        profile.NoiseTolerance = dto.NoiseTolerance;
        profile.HasPet = dto.HasPet;
        profile.SmokingAllowed = dto.SmokingAllowed;
        profile.GenderPreference = dto.GenderPreference;
        profile.Bio = dto.Bio;
        profile.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();

        profile.Tenant = tenant; // Ensure tenant is loaded for mapping
        return Result<RoommateProfileResponseDto>.Success(MapToDto(profile));
    }

    public async Task<Result<List<MatchResponseDto>>> GetMatchesAsync(int tenantId, int topK = 5)
    {
        var queryProfile = await _db.RoommateProfiles
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.IsActive);

        if (queryProfile == null)
        {
            return Result<List<MatchResponseDto>>.Failure("Bạn chưa có hồ sơ đang hoạt động. Vui lòng tạo hồ sơ trước.");
        }

        var allCandidates = await _db.RoommateProfiles
            .Where(r => r.IsActive && r.TenantId != tenantId)
            .ToListAsync();

        if (!allCandidates.Any())
        {
             return Result<List<MatchResponseDto>>.Success(new List<MatchResponseDto>());
        }

        var request = new MatchRequestDto(
            MapToInputDto(queryProfile),
            allCandidates.Select(MapToInputDto).ToList(),
            topK
        );

        var matchResults = await _aiProxy.GetRoommateMatchesAsync(request);
        
        var responseDtos = new List<MatchResponseDto>();

        foreach (var match in matchResults)
        {
            var matchedProfile = await _db.RoommateProfiles
                .Include(r => r.Tenant)
                .FirstOrDefaultAsync(r => r.Id == match.ProfileId);
                
            if (matchedProfile != null)
            {
                responseDtos.Add(new MatchResponseDto(
                    matchedProfile.Id,
                    match.SimilarityScore,
                    matchedProfile.Tenant?.FullName ?? "",
                    matchedProfile.Tenant?.Email ?? "",
                    matchedProfile.Tenant?.AvatarUrl,
                    matchedProfile.Bio,
                    match.Budget,
                    match.SleepTime,
                    match.CleanlinessScore,
                    match.NoiseTolerance,
                    match.HasPet,
                    match.SmokingAllowed,
                    match.GenderPreference
                ));
            }
        }

        return Result<List<MatchResponseDto>>.Success(responseDtos);
    }

    private static RoommateProfileResponseDto MapToDto(RoommateProfile p)
    {
        return new RoommateProfileResponseDto(
            p.Id,
            p.TenantId,
            p.Tenant?.FullName ?? "",
            p.Tenant?.Email ?? "",
            p.Tenant?.AvatarUrl,
            p.Budget,
            p.PreferredDistrict,
            p.MoveInDate,
            p.SleepTime,
            p.CleanlinessScore,
            p.NoiseTolerance,
            p.HasPet,
            p.SmokingAllowed,
            p.GenderPreference,
            p.Bio,
            p.IsActive
        );
    }

    private static RoommateProfileInputDto MapToInputDto(RoommateProfile p)
    {
        return new RoommateProfileInputDto(
            p.Id,
            p.Budget,
            p.SleepTime,
            p.CleanlinessScore,
            p.NoiseTolerance,
            p.HasPet,
            p.SmokingAllowed,
            p.GenderPreference
        );
    }
}
