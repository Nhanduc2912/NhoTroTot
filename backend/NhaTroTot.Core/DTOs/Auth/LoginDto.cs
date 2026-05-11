using System.ComponentModel.DataAnnotations;

namespace NhaTroTot.Core.DTOs.Auth;

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password
);
