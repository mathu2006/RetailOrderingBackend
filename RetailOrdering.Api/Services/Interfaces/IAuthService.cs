using RetailOrdering.Api.DTOs.Auth;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);

        Task<AuthResponseDto?> LoginAsync(LoginRequestDto dto);
    }
}