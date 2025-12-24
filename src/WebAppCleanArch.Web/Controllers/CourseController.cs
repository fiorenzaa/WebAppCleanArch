using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebAppCleanArch.Application.Courses;
using WebAppCleanArch.Application.Students;
using WebAppCleanArch.Domain.Entities;
using WebAppCleanArch.ViewModels;

namespace WebAppCleanArch.Web.Controllers
{
  public class CourseController : Controller
  {
    private readonly CourseService _courseService;
    private readonly StudentService _studentService;

    public CourseController(CourseService courseService, StudentService studentService)
    {
      _courseService = courseService;
      _studentService = studentService;
    }

    // GET: Course
    public async Task<IActionResult> Index()
    {
      var courses = await _courseService.GetAllAsync();
      return View(courses);
    }

    // GET: Course/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
      var course = await _courseService.GetDetailsAsync(id);
      if (course == null) return NotFound();

      var vm = new CourseDetailsViewModel
      {
        Course = course,
        Students = course.Enrollments.Select(e => e.Student).ToList()
      };

      return View(vm);
    }

    // GET: Course/Create
    [HttpGet]
    public IActionResult Create()
    {
      ViewBag.Days = new SelectList(new[]
      {
        "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
      });
      return View();
    }

    // POST: Course/Create
    [HttpPost]
    public async Task<IActionResult> Create(Course course)
    {
      if (ModelState.IsValid)
      {
        await _courseService.CreateAsync(course);
        return RedirectToAction(nameof(Index));
      }

      ViewBag.Days = new SelectList(new[]
      {
        "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
      });
      return View(course);
    }

    // GET: Course/Edit/{id}
    public async Task<IActionResult> Edit(int id)
    {
      var course = await _courseService.GetByIdAsync(id);
      if (course == null) return NotFound();

      ViewBag.Days = new SelectList(new[]
      {
        "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
      });
      return View(course);
    }

    // POST: Course/Edit/{id}
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Course course)
    {
      if (id != course.Id) return NotFound();

      if (ModelState.IsValid)
      {
        try
        {
          await _courseService.UpdateAsync(course);
        }
        catch (KeyNotFoundException)
        {
          return NotFound();
        }
        return RedirectToAction(nameof(Index));
      }

      ViewBag.Days = new SelectList(new[]
      {
        "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
      });
      return View(course);
    }

    // GET: Course/Delete/{id}
    public async Task<IActionResult> Delete(int id)
    {
      var course = await _courseService.GetByIdAsync(id);
      if (course == null) return NotFound();

      return View(course);
    }

    // POST: Course/Delete/{id}
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      await _courseService.DeleteAsync(id);
      return RedirectToAction(nameof(Index));
    }

    // GET: Enrollment
    public async Task<IActionResult> Enrollment(int id)
    {
      var course = await _courseService.GetByIdAsync(id);
      if (course == null) return NotFound();

      var students = await _studentService.GetAllAsync();

      var vm = new CourseEnrollmentViewModel
      {
        Course = course,
        Students = students,
        SelectedStudentIds = new List<int>()
      };

      return View(vm);
    }

    // POST: Enrollment
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enrollment(CourseEnrollmentViewModel vm)
    {
      if (vm.SelectedStudentIds != null && vm.SelectedStudentIds.Any())
      {
        await _courseService.EnrollStudentsAsync(vm.Course.Id, vm.SelectedStudentIds);
      }

      return RedirectToAction(nameof(Details), new { id = vm.Course.Id });
    }
  }
}