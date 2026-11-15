using System.ComponentModel.DataAnnotations;

namespace MindBodySoul.Models.DTO.Tag
{
    public class UpdateTagRequestDto
    {
        [Required]
        public required string Name { get; set; }
    }
}
