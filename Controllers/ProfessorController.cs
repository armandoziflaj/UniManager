using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectModelViewController.Models;

namespace ProjectModelViewController.Controllers;

public class ProfessorController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IActionResult> SelectCourse()
    {
        var courses = await _context.Courses.ToListAsync();
        return View(courses);
    }

    public async Task<IActionResult> ViewGrades(int courseId)
    {
        var studentsGrade = await _context.CourseHasStudents
            .Include(x => x.Student)
            .Include(x => x.Course)
            .Where(x => x.CourseId == courseId && x.GradeCourseStudent.HasValue)
            .ToListAsync();

        if (studentsGrade.Count != 0) return View(studentsGrade);
        TempData["ErrorMessage"] = "No grades available for this course.";
        return  RedirectToAction("SelectCourse");
    }
    
    [HttpGet]
    public async Task<IActionResult> InsertGrades(int courseId)
    {
        var studentsWithoutGrade = await _context.CourseHasStudents
            .Include(s => s.Student)
            .Include(c => c.Course)
            .Where(c => c.CourseId == courseId && c.GradeCourseStudent == null)
            .ToListAsync();

        if (studentsWithoutGrade.Count != 0) return View(studentsWithoutGrade);
        TempData["ErrorMessage"] = "No students available for grade submission for this course.";
        return  RedirectToAction("SelectCourse");
        
        ViewBag.CourseId = courseId;
        ViewBag.CourseTitle = studentsWithoutGrade.FirstOrDefault()?.Course?.CourseTitle;

        return View(studentsWithoutGrade);
    }
    
    [HttpPost]
    public async Task<IActionResult> SaveGrades(Dictionary<int, int?> grades, int courseId)
    {
        foreach (var (studentId, gradeValue) in grades)
        {
            var record = await _context.CourseHasStudents
                .Where(x => x.StudentsRegistrationNumber == studentId && x.CourseId == courseId)
                .FirstOrDefaultAsync();

            record?.GradeCourseStudent = gradeValue;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("ViewGrades", new { courseId });
    }
}
