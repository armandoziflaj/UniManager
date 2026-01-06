using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectModelViewController.Models;

namespace ProjectModelViewController.Controllers;


public class StudentsController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context = context;
    [HttpGet]
    public async Task<IActionResult> CourseGrades(int? studentId)
    {
        if (studentId == null)
        {
            return View(new List<CourseHasStudent>());
        }

        var grades = await _context.CourseHasStudents
            .Include(c => c.Course)
            .Where(s => s.StudentsRegistrationNumber == studentId)
            .ToListAsync();

        if (grades.Count != 0) return View(grades);
        
        TempData["ErrorMessage"] = "Student not found or no grades available.";
        return RedirectToAction(nameof(CourseGrades));

    }

    public async Task<IActionResult> CoursePerSemester(int? studentId)
    {
        if (studentId == null)
        {
            return View(new List<CourseHasStudent>());
        }
        
        var grades = await _context.CourseHasStudents
                                   .Include(c => c.Course)
                                   .Where(s => s.StudentsRegistrationNumber == studentId)
                                   .OrderBy(c => c.Course!.CourseSemester)
                                   .ToListAsync();
        if (grades.Count != 0) return View(grades);
        
        TempData["ErrorMessage"] = "Student not found or no grades available.";
        return RedirectToAction(nameof(CoursePerSemester));
    }
}