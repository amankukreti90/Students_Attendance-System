using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceManager.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Roll number is required.")]
    [StringLength(50, ErrorMessage = "Roll number cannot exceed 50 characters.")]
    [Display(Name = "Roll Number")]
    public string RollNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required.")]
    [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters.")]
    [Display(Name = "Department")]
    public string Department { get; set; } = string.Empty;

    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
