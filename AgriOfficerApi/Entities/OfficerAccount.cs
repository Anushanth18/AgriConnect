using System.ComponentModel.DataAnnotations;

namespace AgriOfficerApi.Entities;

public class OfficerAccount
{
    public int Id { get; set; }

    [MaxLength(450)]
    public string Email { get; set; } = "";

    [MaxLength(512)]
    public string PasswordHash { get; set; } = "";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
