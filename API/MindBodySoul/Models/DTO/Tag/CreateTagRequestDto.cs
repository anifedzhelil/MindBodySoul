using System.ComponentModel.DataAnnotations;

namespace MindBodySoul.Models.DTO.Tag
{
    public class CreateTagRequestDto
    {
        [Required]
        public required string Name { get; set; }
    }
}
