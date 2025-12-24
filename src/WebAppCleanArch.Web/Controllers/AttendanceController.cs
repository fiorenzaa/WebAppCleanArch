using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebAppCleanArch.Application.Attendances;
using WebAppCleanArch.Application.Students;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Web.Controllers
{
  public class AttendanceController : Controller
  {
    private readonly AttendanceService _attendanceService;
    private readonly StudentService _studentService;

    public AttendanceController(
      AttendanceService attendanceService,
      StudentService studentService)
    {
      _attendanceService = attendanceService;
      _studentService = studentService;
    }

    // GET: Attendance
    public async Task<IActionResult> Index()
    {
      var attendances = await _attendanceService.GetAllAsync();
      return View(attendances);
    }

    // GET: Attendance/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
      var attendance = await _attendanceService.GetByIdAsync(id);
      if (attendance == null) return NotFound();

      return View(attendance);
    }

    // GET: Attendance/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
      var students = await _studentService.GetAllAsync();
      ViewBag.Students = new SelectList(students, "Name", "Name");
      return View();
    }

    // POST: Attendance/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Attendance attendance)
    {
      if (ModelState.IsValid)
      {
        await _attendanceService.CreateAsync(attendance);
        return RedirectToAction(nameof(Index));
      }

      var students = await _studentService.GetAllAsync();
      ViewBag.Students = new SelectList(students, "Name", "Name");
      return View(attendance);
    }

    // GET: Attendance/Edit/{id}
    public async Task<IActionResult> Edit(int id)
    {
      var attendance = await _attendanceService.GetByIdAsync(id);
      if (attendance == null) return NotFound();

      var students = await _studentService.GetAllAsync();
      ViewBag.Students = new SelectList(students, "Name", "Name");
      return View(attendance);
    }

    // POST: Attendance/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Attendance attendance)
    {
      if (id != attendance.Id) return NotFound();

      if (ModelState.IsValid)
      {
        try
        {
          await _attendanceService.UpdateAsync(attendance);
        }
        catch (KeyNotFoundException)
        {
          return NotFound();
        }
        return RedirectToAction(nameof(Index));
      }

      var students = await _studentService.GetAllAsync();
      ViewBag.Students = new SelectList(students, "Name", "Name");
      return View(attendance);
    }

    // GET: Attendance/Delete/{id}
    public async Task<IActionResult> Delete(int id)
    {
      var attendance = await _attendanceService.GetByIdAsync(id);
      if (attendance == null) return NotFound();

      return View(attendance);
    }

    // POST: Attendance/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      await _attendanceService.DeleteAsync(id);
      return RedirectToAction(nameof(Index));
    }
  }
}