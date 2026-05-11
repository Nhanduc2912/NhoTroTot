using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Auth;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<Result<AuthResponseDto>> RefreshTokenAsync(string refreshToken);
    Task<Result<UserDto>> GetMeAsync(int userId);
}
