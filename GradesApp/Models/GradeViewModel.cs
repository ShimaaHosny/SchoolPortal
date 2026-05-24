namespace GradesApp.Models
{
    public class GradeViewModel
    {
        public int GradeId { get; set; }
        public int StudentId { get; set; }
        public string StudentFullName { get; set; } = "Unknown Student";
        public string CourseName { get; set; } = string.Empty;
        public decimal Score { get; set; }
        public DateTime GradeDate { get; set; }
        public string? Notes { get; set; }
    }
}
