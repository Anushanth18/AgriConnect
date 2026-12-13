using AgriOfficerApi.DTOs;

namespace AgriOfficerApi.IServices;

public interface IOfficerAuthService
{
    Task<OfficerTokenDto?> LoginAsync(OfficerLoginDto dto);
}
