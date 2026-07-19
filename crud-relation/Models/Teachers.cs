using System.ComponentModel.DataAnnotations;

namespace crud_relation.Models
{
    public class Teachers
    {
        [Key]
        [Required]
        public int TeacherId { get; set; }
        [Required]
        public string? TeacherName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public ICollection<Students> Students { get; set; } = new List<Students>();
    }
}
