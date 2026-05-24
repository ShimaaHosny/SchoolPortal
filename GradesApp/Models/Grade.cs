using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GradesApp.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Student selection is required.")]
        public int StudentId { get; set; } 

        [Required(ErrorMessage = "Course Name is required.")]
        [StringLength(100)]
        public string CourseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Score is required.")]
        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Score { get; set; }

        [Required(ErrorMessage = "Grade date is required.")]
        [DataType(DataType.Date)]
        public DateTime GradeDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
