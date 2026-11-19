using System.ComponentModel.DataAnnotations;

namespace MindBodySoul.Models.DTO.Auth
{
    public class ResetPasswordDto
    {
        [Required]
        public required string Email { get; set; }
        [Required]
        public required string Token { get; set; }
        [Required]
        public required string NewPassword { get; set; }
        [Required]
        public required string ConfirmPassword { get; set; }
    }
}
