using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAttendanceManager.Models;

public class Attendance
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    /// <summary>
    /// Stored with time set to midnight for the attendance day so one row exists per student per calendar date.
    /// </summary>
    [Required]
    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Status must be between 2 and 20 characters.")]
    [Display(Name = "Status")]
    public string Status { get; set; } = string.Empty;

    [ForeignKey(nameof(StudentId))]
    public Student Student { get; set; } = null!;
}
