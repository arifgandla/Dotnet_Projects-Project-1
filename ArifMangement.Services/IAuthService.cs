using ArifManagement.Dtos;

namespace ArifManagement.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterRequestdto request, CancellationToken cancellationToken);
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken);
}
