using System.ComponentModel.DataAnnotations;

namespace api.Models
{
    public class TodoItemDto
    {
        [Required]
        [MaxLength(50)]
        public string Description { get; set; } = string.Empty;
    }
}
