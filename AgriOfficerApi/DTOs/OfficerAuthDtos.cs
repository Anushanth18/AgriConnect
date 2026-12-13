using System.ComponentModel.DataAnnotations;

namespace AgriOfficerApi.DTOs;

public class OfficerLoginDto
{
    [Required]
    [EmailAddress]
    [MaxLength(450)]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}

public class OfficerTokenDto
{
    public string AccessToken { get; set; } = "";

    public string TokenType { get; set; } = "Bearer";

    public DateTime ExpiresAtUtc { get; set; }
}

public class OfficerRegisterDto
{
    [Required]
    [EmailAddress]
    [MaxLength(450)]
    public string Email { get; set; } = "";

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = "";
}
