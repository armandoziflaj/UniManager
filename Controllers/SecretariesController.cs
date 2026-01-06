using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectModelViewController.Models;

namespace ProjectModelViewController.Controllers;

public class SecretariesController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context = context;

    [HttpGet]
    public IActionResult CreateStudent()
    {
        var availableUsernames = _context.Users.Select(u => u.Username).ToList();
    
        ViewBag.usernames = new SelectList(availableUsernames);
    
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateStudent(Student student)
    {
        CheckUsername(student.UsersUsername);
    
        var availableUsernames = _context.Users.Select(u => u.Username).ToList();
        ViewBag.usernames = new SelectList(availableUsernames);
        
        var regNumExists = await _context.Students
            .AnyAsync(s => s.RegistrationNumber == student.RegistrationNumber);

        if (regNumExists)
            ModelState.AddModelError("RegistrationNumber", "This registration number already exists.");
        

        if (!ModelState.IsValid) 
        {
            return View(student);
        }

        _context.Add(student);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"The student {student.Name} {student.Surname} has been added successfully!";
        return RedirectToAction(nameof(CreateStudent));
    }
    
    [HttpGet]
    public IActionResult CreateProfessor()
    {
        var availableUsernames = _context.Users.Select(u => u.Username).ToList();
    
        ViewBag.usernames = new SelectList(availableUsernames);
    
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> CreateProfessor(Professor professor)
    {
        var availableUsernames = _context.Users.Select(u => u.Username).ToList();
        ViewBag.usernames = new SelectList(availableUsernames);

        var afmExists = await _context.Professors
            .AnyAsync(s => s.Afm == professor.Afm);

        if (afmExists)
            ModelState.AddModelError("Afm", "This AFM already exists.");
        
        if (!ModelState.IsValid) 
        {
            return View(professor);
        }

        _context.Add(professor);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"The professor {professor.Name} {professor.Surname} has been added successfully!";
        return RedirectToAction(nameof(CreateProfessor));
    }
    
    [HttpGet]
    public IActionResult CreateCourse()
    {
        ViewBag.professors = new SelectList(_context.Professors, "Afm", "Surname");
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> CreateCourse(Course course)
    {
        ViewBag.professors = new SelectList(_context.Professors, "Afm", "Surname");
        if (!ModelState.IsValid) 
        {
            return View(course);
        }

        _context.Add(course);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"The course {course.CourseTitle} has been added successfully!";
        return RedirectToAction(nameof(CreateCourse));
    }

    public async Task<IActionResult> ViewCourses()
    {
        var detailedCourses = await _context.Courses
                                                        .Include(x=>x.Professor)
                                                        .OrderBy(x=>x.CourseSemester)
                                                        .ToListAsync();
        return View(detailedCourses);
    }
    
    [HttpGet]
    public async Task<IActionResult> AssignCourse()
    {
        await PopulateDropdowns(); 
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AssignCourse(int courseId, int professorAfm)
    {
        if (ModelState.IsValid)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Id == courseId);
            course?.ProfessorsAfm = professorAfm;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"The course {course?.CourseTitle} has been assigned successfully!";
            return  RedirectToAction(nameof(AssignCourse));
        }
        await PopulateDropdowns(); 
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> RegisterCourseToStudent()
    {
        await PopulateDropDownsForStudents();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> RegisterCourseToStudent(int registrationNumber, int courseId)
    {
        var checkIfExists = await _context.CourseHasStudents
            .AnyAsync(x => x.CourseId == courseId && x.StudentsRegistrationNumber == registrationNumber);
        if (checkIfExists)
            ModelState.AddModelError("", "The student has already submitted the course.");

        if (!ModelState.IsValid)
        {
            await PopulateDropDownsForStudents();
            TempData["ErrorMessage"] = "The course has been assigned already to the student.";
            return RedirectToAction(nameof(RegisterCourseToStudent));
        }

        var enrollment = new CourseHasStudent
        {
            StudentsRegistrationNumber = registrationNumber,
            CourseId = courseId,
            GradeCourseStudent = null 
        };

        _context.CourseHasStudents.Add(enrollment);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "The course has been assigned successfully.";
        return RedirectToAction(nameof(RegisterCourseToStudent));
    }

    private async Task PopulateDropDownsForStudents()
    {
        var students = await _context.Students
            .Select(s => new { 
                s.RegistrationNumber, 
                FullName = s.Surname + " " + s.Name + " (" + s.RegistrationNumber + ")" 
            }).ToListAsync();
        ViewBag.StudentList = new SelectList(students, "RegistrationNumber", "FullName");

        ViewBag.CourseList = new SelectList(await _context.Courses.ToListAsync(), "Id", "CourseTitle");
    }
    private async Task PopulateDropdowns()
    {
        var courses = await _context.Courses
            .Where(c => c.ProfessorsAfm == null || c.ProfessorsAfm == 0)
            .ToListAsync();
        ViewBag.CourseList = new SelectList(courses, "Id", "CourseTitle");
    
        var professors = await _context.Professors
            .Select(p => new { p.Afm, FullName = p.Surname + " " + p.Name })
            .ToListAsync();
        
        ViewBag.ProfessorList = new SelectList(professors, "Afm", "FullName");
    }    
    private void CheckUsername(string username)
    {
        var usernameStudentExists =  _context.Students
            .Any(s => s.UsersUsername == username);
        
        var usernameProfessorExists =   _context.Professors.Any(s => s.UsersUsername == username);
        
        if (usernameStudentExists || usernameProfessorExists)
        {
            ModelState.AddModelError("UsersUsername", "This username is configured for an other user.");
        }
    }
    
}