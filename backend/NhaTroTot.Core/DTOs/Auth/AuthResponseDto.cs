namespace NhaTroTot.Core.DTOs.Auth;

public record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    UserDto User
);

public record UserDto(
    int Id,
    string Email,
    string FullName,
    string Role,
    string? AvatarUrl
);
