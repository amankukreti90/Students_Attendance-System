using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceManager.Data;
using StudentAttendanceManager.Models;
using StudentAttendanceManager.ViewModels;

namespace StudentAttendanceManager.Controllers;

public class AttendanceController : Controller
{
    private readonly AppDbContext _context;

    public AttendanceController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Attendance history with optional filter by date (GET form).
    /// </summary>
    public async Task<IActionResult> Index([FromQuery] DateTime? filterDate)
    {
        IQueryable<Attendance> query = _context.Attendances.AsNoTracking().Include(a => a.Student);

        if (filterDate.HasValue)
        {
            var day = filterDate.Value.Date;
            var next = day.AddDays(1);
            query = query.Where(a => a.Date >= day && a.Date < next);
        }

        var list = await query
            .OrderByDescending(a => a.Date)
            .ThenBy(a => a.Student!.Name)
            .ToListAsync();

        ViewBag.FilterDate = filterDate?.Date;
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> MarkAttendance()
    {
        var day = DateTime.Today;
        var next = day.AddDays(1);

        var students = await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        var existing = await _context.Attendances
            .Where(a => a.Date >= day && a.Date < next)
            .AsNoTracking()
            .ToListAsync();

        var model = new MarkAttendanceViewModel { AttendanceDate = day };

        foreach (var student in students)
        {
            var row = existing.FirstOrDefault(a => a.StudentId == student.Id);
            var isPresent = row != null &&
                string.Equals(row.Status, "Present", StringComparison.OrdinalIgnoreCase);

            model.Rows.Add(new StudentAttendanceRowViewModel
            {
                StudentId = student.Id,
                Name = student.Name,
                RollNumber = student.RollNumber,
                Department = student.Department,
                IsPresent = isPresent
            });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAttendance(MarkAttendanceViewModel model)
    {
        var dayStart = DateTime.Today;
        var dayEnd = dayStart.AddDays(1);
        model.AttendanceDate = dayStart;

        model.Rows ??= new List<StudentAttendanceRowViewModel>();

        if (!model.Rows.Any())
        {
            ModelState.AddModelError(string.Empty, "No students are available to mark attendance.");
        }

        if (!ModelState.IsValid)
        {
            return await ReloadMarkAttendanceAsync(model, dayStart, dayEnd);
        }

        foreach (var row in model.Rows)
        {
            var status = row.IsPresent ? "Present" : "Absent";

            var existing = await _context.Attendances
                .FirstOrDefaultAsync(a =>
                    a.StudentId == row.StudentId &&
                    a.Date >= dayStart &&
                    a.Date < dayEnd);

            if (existing == null)
            {
                _context.Attendances.Add(new Attendance
                {
                    StudentId = row.StudentId,
                    Date = dayStart,
                    Status = status
                });
            }
            else
            {
                existing.Date = dayStart;
                existing.Status = status;
                _context.Attendances.Update(existing);
            }
        }

        await _context.SaveChangesAsync();
        TempData["Message"] = $"Attendance saved for {dayStart:MMMM d, yyyy}.";
        return RedirectToAction(nameof(Index), new { filterDate = dayStart });
    }

    public async Task<IActionResult> Report()
    {
        var students = await _context.Students.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
        var attendances = await _context.Attendances.AsNoTracking().ToListAsync();

        var report = students.Select(s =>
        {
            var rows = attendances.Where(a => a.StudentId == s.Id).ToList();
            var present = rows.Count(a =>
                string.Equals(a.Status, "Present", StringComparison.OrdinalIgnoreCase));

            return new AttendanceReportViewModel
            {
                StudentName = s.Name,
                TotalPresentDays = present,
                TotalClasses = rows.Count
            };
        }).ToList();

        return View(report);
    }

    private async Task<IActionResult> ReloadMarkAttendanceAsync(
        MarkAttendanceViewModel model,
        DateTime dayStart,
        DateTime dayEnd)
    {
        var students = await _context.Students.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
        var existing = await _context.Attendances
            .Where(a => a.Date >= dayStart && a.Date < dayEnd)
            .AsNoTracking()
            .ToListAsync();

        var keyedRows = model.Rows
            .GroupBy(r => r.StudentId)
            .ToDictionary(g => g.Key, g => g.First());

        model.Rows = new List<StudentAttendanceRowViewModel>();

        foreach (var student in students)
        {
            var dbRow = existing.FirstOrDefault(a => a.StudentId == student.Id);
            var wasPresentInDb = dbRow != null &&
                                 string.Equals(dbRow.Status, "Present", StringComparison.OrdinalIgnoreCase);

            var isPresent = keyedRows.TryGetValue(student.Id, out var posted)
                ? posted.IsPresent
                : wasPresentInDb;

            model.Rows.Add(new StudentAttendanceRowViewModel
            {
                StudentId = student.Id,
                Name = student.Name,
                RollNumber = student.RollNumber,
                Department = student.Department,
                IsPresent = isPresent
            });
        }

        model.AttendanceDate = dayStart;
        return View(nameof(MarkAttendance), model);
    }
}
