using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceManager.Data;
using StudentAttendanceManager.Models;
using StudentAttendanceManager.ViewModels;

namespace StudentAttendanceManager.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        var dashboard = new DashboardViewModel
        {
            TotalStudents = await _context.Students.AsNoTracking().CountAsync(),
            PresentToday = await _context.Attendances.AsNoTracking().CountAsync(a =>
                a.Date >= today &&
                a.Date < tomorrow &&
                a.Status == "Present"),
            AbsentToday = await _context.Attendances.AsNoTracking().CountAsync(a =>
                a.Date >= today &&
                a.Date < tomorrow &&
                a.Status == "Absent")
        };

        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
