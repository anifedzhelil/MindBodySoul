using System.ComponentModel.DataAnnotations;

namespace MindBodySoul.Models.DTO.Auth
{
    public class ForgotPasswordDTO
    {
        [Required]
        public required string Email { get; set; }
    }
}
