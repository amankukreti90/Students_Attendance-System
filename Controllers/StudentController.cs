using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceManager.Data;
using StudentAttendanceManager.Models;
using StudentAttendanceManager.ViewModels;

namespace StudentAttendanceManager.Controllers;

public class StudentController : Controller
{
    private readonly AppDbContext _context;

    public StudentController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index([FromQuery] StudentIndexViewModel vm)
    {
        vm ??= new StudentIndexViewModel();

        var query = _context.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(vm.SearchName))
        {
            query = query.Where(s => s.Name.Contains(vm.SearchName));
        }

        if (!string.IsNullOrWhiteSpace(vm.SearchRollNumber))
        {
            query = query.Where(s => s.RollNumber.Contains(vm.SearchRollNumber));
        }

        if (!string.IsNullOrWhiteSpace(vm.SearchDepartment))
        {
            query = query.Where(s => s.Department.Contains(vm.SearchDepartment));
        }

        vm.Students = await query.OrderBy(s => s.Name).ToListAsync();
        return View(vm);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,RollNumber,Department")] Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        _context.Add(student);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,RollNumber,Department")] Student student)
    {
        if (id != student.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(student);
        }

        try
        {
            _context.Update(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await StudentExistsAsync(student.Id))
            {
                return NotFound();
            }

            throw;
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> StudentExistsAsync(int id)
    {
        return await _context.Students.AnyAsync(e => e.Id == id);
    }
}
