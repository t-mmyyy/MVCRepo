using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class GradeModel
    {
        [Required(ErrorMessage = "Please enter the student's name.")]
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the subject.")]
        public string Subject { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100.")]
        public int Score { get; set; }
    }
}