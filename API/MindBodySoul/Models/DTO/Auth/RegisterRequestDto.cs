using System.ComponentModel.DataAnnotations;

namespace MindBodySoul.Models.DTO.Auth
{
    public class RegisterRequestDto
    {
        [Required]
        [MaxLength(256)]
        public required string UserName { get; set; }
      
        [Required]
        [MaxLength(256)]
        public required string Email { get; set; }
       
        [Required]
        public required string Password { get; set; }    
    }
}
