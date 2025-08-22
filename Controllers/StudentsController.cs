using DUTCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DUTCore.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var students = _context.Users.Where(u => !u.IsAdmin).ToList();
            return View(students);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User student)
        {
            if (ModelState.IsValid)
            {
                student.IsAdmin = false;
                _context.Users.Add(student);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public IActionResult Edit(int id)
        {
            var student = _context.Users.FirstOrDefault(u => u.UserId == id && !u.IsAdmin);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User student)
        {
            if (ModelState.IsValid)
            {
                _context.Update(student);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public IActionResult Delete(int id)
        {
            var student = _context.Users.FirstOrDefault(u => u.UserId == id && !u.IsAdmin);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: Students/DeleteConfirmed/8x
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Users.FirstOrDefault(u => u.UserId == id && !u.IsAdmin);

            if (student != null)
            {
                // Xoá tất cả các đăng ký khoá học của sinh viên này trước
                var enrollments = _context.Enrollments.Where(e => e.UserId == id).ToList();
                _context.Enrollments.RemoveRange(enrollments);

                // Sau đó xoá sinh viên
                _context.Users.Remove(student);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
