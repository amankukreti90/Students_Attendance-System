using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceManager.ViewModels;

public class MarkAttendanceViewModel
{
    [Display(Name = "Attendance date")]
    [DataType(DataType.Date)]
    public DateTime AttendanceDate { get; set; }

    public List<StudentAttendanceRowViewModel> Rows { get; set; } = new();
}

public class StudentAttendanceRowViewModel
{
    public int StudentId { get; set; }

    [Display(Name = "Student")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Roll number")]
    public string RollNumber { get; set; } = string.Empty;

    [Display(Name = "Department")]
    public string Department { get; set; } = string.Empty;

    [Display(Name = "Present")]
    public bool IsPresent { get; set; }
}
