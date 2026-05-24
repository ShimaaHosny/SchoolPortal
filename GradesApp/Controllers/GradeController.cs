using GradesApp.Models;
using GradesApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolPortal.Data;

namespace GradesApp.Controllers
{
    public class GradeController : Controller
    {
        private readonly GradesDbContext _db;
        private readonly StudentHttpClientService _studentsClient;

        public GradeController(GradesDbContext db, StudentHttpClientService studentsClient)
        {
            _db = db;
            _studentsClient = studentsClient;
        }
        public async Task<IActionResult> Index()
        {
            var grades = await _db.Grades.ToListAsync();

            var students = await _studentsClient.GetAllStudentsAsync();

            var viewModels = new List<GradeViewModel>();

            ViewBag.IsStudentsServiceOffline = (students == null);

            var studentsMap = students?.ToDictionary(s => s.Id, s => s.FullName) ?? new Dictionary<int, string>();

            foreach (var grade in grades)
            {
                viewModels.Add(new GradeViewModel
                {
                    GradeId = grade.Id,
                    StudentId = grade.StudentId,
                    CourseName = grade.CourseName,
                    Score = grade.Score,
                    GradeDate = grade.GradeDate,
                    Notes = grade.Notes,
                    StudentFullName = studentsMap.ContainsKey(grade.StudentId) ? studentsMap[grade.StudentId] : $"Student ID: {grade.StudentId}"
                });
            }

            return View(viewModels);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var grade = await _db.Grades.FirstOrDefaultAsync(m => m.Id == id);
            if (grade == null) return NotFound();

            var student = await _studentsClient.GetStudentByIdAsync(grade.StudentId);

            var viewModel = new GradeViewModel
            {
                GradeId = grade.Id,
                StudentId = grade.StudentId,
                CourseName = grade.CourseName,
                Score = grade.Score,
                GradeDate = grade.GradeDate,
                Notes = grade.Notes,
                StudentFullName = student?.FullName ?? $"Student ID: {grade.StudentId} (Details Unreachable)"
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var students = await _studentsClient.GetAllStudentsAsync();

            if (students == null)
            {
                TempData["ErrorMessage"] = "Cannot add grades right now. The Students management service is offline.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.StudentsList = new SelectList(students, "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Grade grade)
        {
            if (ModelState.IsValid)
            {
                _db.Add(grade);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var students = await _studentsClient.GetAllStudentsAsync();
            ViewBag.StudentsList = new SelectList(students ?? new(), "Id", "FullName", grade.StudentId);
            return View(grade);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var grade = await _db.Grades.FindAsync(id);
            if (grade == null) return NotFound();

            var students = await _studentsClient.GetAllStudentsAsync();

            ViewBag.StudentsList = students != null
                ? new SelectList(students, "Id", "FullName", grade.StudentId)
                : null;

            return View(grade);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Grade grade)
        {
            if (id != grade.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(grade);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await GradeExists(grade.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var students = await _studentsClient.GetAllStudentsAsync();
            ViewBag.StudentsList = new SelectList(students ?? new(), "Id", "FullName", grade.StudentId);
            return View(grade);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var grade = await _db.Grades.FirstOrDefaultAsync(m => m.Id == id);
            if (grade == null) return NotFound();

            var student = await _studentsClient.GetStudentByIdAsync(grade.StudentId);

            var viewModel = new GradeViewModel
            {
                GradeId = grade.Id,
                StudentId = grade.StudentId,
                CourseName = grade.CourseName,
                Score = grade.Score,
                StudentFullName = student?.FullName ?? $"Student ID: {grade.StudentId}"
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grade = await _db.Grades.FindAsync(id);
            if (grade != null)
            {
                _db.Grades.Remove(grade);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> GradeExists(int id)
        {
            return await _db.Grades.AnyAsync(e => e.Id == id);
        }
    }
}
