using Microsoft.AspNetCore.Identity;
using MindBodySoul.Models.DTO.Auth;
using MindBodySoul.Models.Results;
using MindBodySoul.Repositories.Interface;
using MindBodySoul.Services.Interface;
using System.Security.Cryptography;
using System.Text;

namespace MindBodySoul.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly IEmailService emailService;
        private readonly ITokenRepository tokenRepository;
        ILogger<AuthService> logger;
        private readonly IConfiguration configuration;

        public AuthService(UserManager<IdentityUser> userManager, IEmailService emailService, IConfiguration configuration,
            ILogger<AuthService> logger, ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.emailService = emailService;
            this.logger = logger;
            this.tokenRepository = tokenRepository;
            this.configuration = configuration;
        }

        public async Task<AuthResult> RegisterAsync(RegisterRequestDto request)
        {
            // Normalize once, so the uniqueness checks and the saved values match
            var userName = request.UserName.Trim();
            var email = request.Email.Trim();

            if (await userManager.FindByNameAsync(userName) != null)
            {
                return AuthResult.Failure("UserName", "Потребителското име е заето.");
            }

            if (await userManager.FindByEmailAsync(email) != null)
            {
                return AuthResult.Failure("Email", "Съществува потребител с този имейл.");
            }

            var user = new IdentityUser
            {
                UserName = userName,
                Email = email
            };

            var identityResult = await userManager.CreateAsync(user, request.Password);

            if (!identityResult.Succeeded)
            {
                // Password policy errors are not tied to a specific field
                return AuthResult.Failure(identityResult.Errors.Select(e => new AuthError("", e.Description)));
            }

            await userManager.AddToRoleAsync(user, "Reader");

            try
            {
                await emailService.SendEmailAsync(email, userName, "Добре дошли в MindBodySoul!",
                    $"Здравейте {userName},<br><br>Вашият акаунт беше успешно създаден. Можете да влезете с вашите данни за вход.<br><br>Поздрави,<br>Екипът на MindBodySoul");
            }
            catch (Exception ex)
            {
                // The welcome email is not critical; the account is already created
                logger.LogError(ex, "Welcome email failed for user {UserId}", user.Id);
            }
            return AuthResult.Success();
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
        {
            var user = await userManager.FindByEmailAsync(request.Email.Trim());

            // Same result for unknown email and wrong password, so attackers can't tell which emails exist
            if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
            {
                return null;
            }

            var roles = await userManager.GetRolesAsync(user);

            return new LoginResponseDto
            {
                UserId = user.Id,
                UserName = user.UserName ?? "",
                Roles = roles.ToList(),
                Token = tokenRepository.CreateJwtToken(user, roles.ToList())
            };
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDTO request)
        {
            var user = await userManager.FindByEmailAsync(request.Email.Trim());

            // Do nothing for unknown emails, so the response doesn't reveal which accounts exist
            if (user == null)
            {
                return;
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            // Both values must be URL-encoded; emails can contain characters like '+'
            var resetLink = $"https://anifedzhelil.github.io/MindBodySoul/reset-password?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(user.Email!)}";

            await emailService.SendEmailAsync(user.Email!, user.UserName!, "Възстановяване на парола",
                $"Здравейте {user.UserName},<br><br>Получихте това съобщение, защото поискахте възстановяване на парола.<br><br>Кликнете на линка по-долу за да създадете нова парола:<br><br><a href='{resetLink}'>Възстанови паролата</a><br><br>Ако не сте поискали това, игнорирайте имейла.<br><br>Поздрави,<br>Екипът на MindBodySoul");
   
        }

        public async Task<AuthResult> ResetPasswordAsync(ResetPasswordDto request)
        {
            if (request.NewPassword != request.ConfirmPassword)
            {
                return AuthResult.Failure("ConfirmPassword", "Паролите не съвпадат.");
            }

            var user = await userManager.FindByEmailAsync(request.Email.Trim());

            if (user == null)
            {
                return AuthResult.Failure("Email", "Не съществува потребител с този имейл.");
            }

            var identityResult = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);

            if (!identityResult.Succeeded)
            {
                // Identity returns "Invalid token." in English for expired or already used links
                return AuthResult.Failure(identityResult.Errors.Select(e =>
                    e.Code == "InvalidToken"
                        ? new AuthError("", "Линкът е невалиден или изтекъл. Поискайте нов.")
                        : new AuthError("", e.Description)));
            }

            return AuthResult.Success();
        }
        public bool IsSetupKeyValid(string? setupKey)
        {
            var validSetupKey = configuration["SetupAdmin:SecretKey"];

            // A missing key in config disables the endpoint instead of letting null == null pass
            if (string.IsNullOrWhiteSpace(validSetupKey) || string.IsNullOrWhiteSpace(setupKey))
            {
                return false;
            }

            // Constant-time comparison, so the response time doesn't leak how many characters match
            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(setupKey),
                Encoding.UTF8.GetBytes(validSetupKey));
        }

        public async Task<AuthResult> SetupAdminAsync(SetupAdminRequestDto request)
        {
            var userName = request.UserName.Trim();
            var email = request.Email.Trim();

            if (await userManager.FindByEmailAsync(email) != null)
            {
                return AuthResult.Failure("Email", "Съществува потребител с този имейл.");
            }

            var adminUser = new IdentityUser
            {
                UserName = userName,
                Email = email
            };

            var identityResult = await userManager.CreateAsync(adminUser, request.Password);

            if (!identityResult.Succeeded)
            {
                return AuthResult.Failure(identityResult.Errors.Select(e => new AuthError("", e.Description)));
            }

            await userManager.AddToRolesAsync(adminUser, new[] { "Reader", "Writer" });

            return AuthResult.Success();
        }

    }
}
