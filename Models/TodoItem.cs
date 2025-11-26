using System.ComponentModel.DataAnnotations;

namespace api.Models
{
    public class TodoItem
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Description { get; set; } = string.Empty;
    }
}
