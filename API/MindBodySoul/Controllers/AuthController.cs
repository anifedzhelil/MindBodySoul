using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MindBodySoul.Models.DTO.Auth;
using MindBodySoul.Services.Interface;

namespace MindBodySoul.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        //Post: {apibaseurl/api/auth/login}
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await authService.LoginAsync(request);

            if (response == null)
            {
                ModelState.AddModelError("", "Неправилен имейл или парола");
                return ValidationProblem(ModelState);
            }

            return Ok(response);
        }

        [HttpPost]
        [Route("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO request)
        {
            await authService.ForgotPasswordAsync(request);

            return Ok();
        }

        //Post: {apibaseurl/api/auth/reset-password}
        [HttpPost]
        [Route("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
        {
            var result = await authService.ResetPasswordAsync(request);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Field, error.Message);
                }

                return ValidationProblem(ModelState);
            }

            return Ok();
        }

        //Post: {apibaseurl/api/auth/register}
        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var result = await authService.RegisterAsync(request);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Field, error.Message);
                }

                return ValidationProblem(ModelState);
            }

            return Ok();
        }

        [HttpPost]
        [Route("setup-admin")]
        public async Task<IActionResult> SetupAdmin([FromBody] SetupAdminRequestDto request)
        {
            var setupKey = Request.Headers["X-Setup-Key"].FirstOrDefault();

            if (!authService.IsSetupKeyValid(setupKey))
            {
                return Unauthorized();
            }

            var result = await authService.SetupAdminAsync(request);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Field, error.Message);
                }

                return ValidationProblem(ModelState);
            }

            return Ok();
        }      
    }

}
