using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace crud_relation.Models
{
    public class Students
    {
        [Key]
        [Required]
        public int StudentId { get; set; }
        [Required]
        public string? StudentName { get; set; }
        [Required]
        public string? StudentEmail { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public Teachers? Teachers { get; set; }

        [ForeignKey("Teachers")]
        public int TeacherId_FK { get; set; }
    }
}
