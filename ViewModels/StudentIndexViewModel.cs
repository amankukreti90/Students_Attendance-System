using System.ComponentModel.DataAnnotations;
using StudentAttendanceManager.Models;

namespace StudentAttendanceManager.ViewModels;

public class StudentIndexViewModel
{
    [Display(Name = "Name")]
    public string? SearchName { get; set; }

    [Display(Name = "Roll number")]
    public string? SearchRollNumber { get; set; }

    [Display(Name = "Department")]
    public string? SearchDepartment { get; set; }

    public List<Student> Students { get; set; } = new();
}
