using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolPortal.Data;
using SchoolPortal.Models;

namespace SchoolPortal.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _db;

        public StudentController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _db.Students.ToListAsync();
            return View(students);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var student = await _db.Students.FirstOrDefaultAsync(m => m.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                // Check unique email constraint
                if (await _db.Students.AnyAsync(s => s.Email == student.Email))
                {
                    ModelState.AddModelError("Email", "This email address is already registered.");
                    return View(student);
                }

                _db.Add(student);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _db.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Check unique email constraint ignoring current record
                if (await _db.Students.AnyAsync(s => s.Email == student.Email && s.Id != id))
                {
                    ModelState.AddModelError("Email", "This email address is already in use by another student.");
                    return View(student);
                }

                try
                {
                    _db.Update(student);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await StudentExists(student.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _db.Students.FirstOrDefaultAsync(m => m.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student != null)
            {
                _db.Students.Remove(student);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> StudentExists(int id)
        {
            return await _db.Students.AnyAsync(e => e.Id == id);
        }


        [HttpGet]
        [Route("api/students")]
        public async Task<IActionResult> GetAll()
        {
            var students = await _db.Students
                .Select(s => new { s.Id, s.FirstName, s.LastName })
                .ToListAsync();

            return Ok(students); 
        }

        [HttpGet]
        [Route("api/students/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _db.Students
                .Select(s => new { s.Id, s.FirstName, s.LastName })
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound(); 

            return Ok(student);
        }
    }
}
