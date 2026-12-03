using System.ComponentModel.DataAnnotations;

namespace AgriSupplierApi.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
