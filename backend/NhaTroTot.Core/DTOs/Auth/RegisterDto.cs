using System.ComponentModel.DataAnnotations;

namespace NhaTroTot.Core.DTOs.Auth;

public record RegisterDto(
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password,
    [Required] string FullName,
    [Required] string Role // "Landlord" or "Tenant"
);
