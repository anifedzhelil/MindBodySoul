using MindBodySoul.Models.DTO.Auth;
using MindBodySoul.Models.Results;

namespace MindBodySoul.Services.Interface
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterRequestDto request);
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
        Task ForgotPasswordAsync(ForgotPasswordDTO request);
        Task<AuthResult> ResetPasswordAsync(ResetPasswordDto request);
        bool IsSetupKeyValid(string? setupKey);
        Task<AuthResult> SetupAdminAsync(SetupAdminRequestDto request);
    }
}
