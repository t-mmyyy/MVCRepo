using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class StudentModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Student ID is required.")]
        [Display(Name = "Student ID")]
        public string StudentId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year is required.")]
        [Display(Name = "Year")]
        public string Year { get; set; } = string.Empty;

        [Required(ErrorMessage = "Section is required.")]
        [Display(Name = "Section")]
        public string Section { get; set; } = string.Empty;
    }
}
