using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Auth;
using NhaTroTot.Core.Entities;
using NhaTroTot.Core.Enums;
using NhaTroTot.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _config;

    public AuthService(UserManager<User> userManager, IConfiguration config)
    {
        _userManager = userManager;
        _config = config;
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        if (!Enum.TryParse<UserRole>(dto.Role, out var roleEnum))
        {
            return Result<AuthResponseDto>.Failure("Role không hợp lệ. Chọn 'Landlord' hoặc 'Tenant'.");
        }

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            Role = roleEnum
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return Result<AuthResponseDto>.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        await _userManager.AddToRoleAsync(user, dto.Role);

        var token = GenerateJwtToken(user);
        var response = new AuthResponseDto(token, "dummy-refresh-token", new UserDto(user.Id, user.Email, user.FullName, user.Role.ToString(), user.AvatarUrl));
        return Result<AuthResponseDto>.Success(response);
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            return Result<AuthResponseDto>.Failure("Email hoặc mật khẩu không đúng.");
        }

        var token = GenerateJwtToken(user);
        var response = new AuthResponseDto(token, "dummy-refresh-token", new UserDto(user.Id, user.Email!, user.FullName, user.Role.ToString(), user.AvatarUrl));
        return Result<AuthResponseDto>.Success(response);
    }

    public Task<Result<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
    {
        // Simple dummy implementation for Phase 1
        return Task.FromResult(Result<AuthResponseDto>.Failure("Not implemented yet"));
    }

    public async Task<Result<UserDto>> GetMeAsync(int userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return Result<UserDto>.Failure("Không tìm thấy người dùng.");

        return Result<UserDto>.Success(new UserDto(user.Id, user.Email!, user.FullName, user.Role.ToString(), user.AvatarUrl));
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _config.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        if (string.IsNullOrEmpty(secretKey)) throw new InvalidOperationException("JwtSettings:SecretKey is missing.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryMinutes"] ?? "60")),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
