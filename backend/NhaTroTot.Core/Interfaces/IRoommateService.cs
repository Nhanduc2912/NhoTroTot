using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Roommate;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IRoommateService
{
    Task<Result<List<RoommateProfileResponseDto>>> GetAllActiveAsync(string? district, decimal? maxBudget);
    Task<Result<RoommateProfileResponseDto>> GetMyProfileAsync(int tenantId);
    Task<Result<RoommateProfileResponseDto>> SaveProfileAsync(int tenantId, SaveProfileDto dto);
    Task<Result<List<MatchResponseDto>>> GetMatchesAsync(int tenantId, int topK = 5);
}
