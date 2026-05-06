namespace StudentAttendanceManager.ViewModels;

public class AttendanceReportViewModel
{
    public string StudentName { get; set; } = string.Empty;

    public int TotalPresentDays { get; set; }

    /// <summary>
    /// Total days attendance was recorded for this student (Present + Absent).
    /// </summary>
    public int TotalClasses { get; set; }

    public decimal AttendancePercentage =>
        TotalClasses == 0
            ? 0
            : Math.Round((decimal)TotalPresentDays / TotalClasses * 100m, 2);
}
