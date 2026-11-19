using System.ComponentModel.DataAnnotations;

namespace MindBodySoul.Models.DTO.Auth
{
    public class SetupAdminRequestDto
    {
        [Required]
        [MaxLength(256)]
        public string UserName { get; set; } = string.Empty;
        [Required]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}