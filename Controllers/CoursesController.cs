using DUTCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DUTCore.Controllers
{
    public class CoursesController : BaseController
    {
        public CoursesController(ApplicationDbContext context) : base(context) { }

        // GET: Courses
        public IActionResult Index()
        {
            var courses = db.Courses.Include(c => c.Enrollments).ToList();
            return View(courses);
        }

        // GET: Courses/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return BadRequest();

            var course = db.Courses.Include(c => c.Enrollments)
                                   .FirstOrDefault(c => c.CourseId == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // GET: Courses/Create
        [Authorize]
        public IActionResult Create()
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền thực hiện chức năng này.");
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Create([Bind("CourseName,InstructorName,StartDate,Tuition,MaxStudents")] Course course)
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền thực hiện chức năng này.");
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                db.Courses.Add(course);
                db.SaveChanges();
                
                SetSuccessMessage("Thêm khóa học thành công.");
                return RedirectToAction("Index");
            }

            return View(course);
        }

        // GET: Courses/Edit/5
        [Authorize]
        public IActionResult Edit(int? id)
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền thực hiện chức năng này.");
                return RedirectToAction("Index", "Home");
            }

            if (id == null)
                return BadRequest();

            var course = db.Courses.Find(id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Edit([Bind("CourseId,CourseName,InstructorName,StartDate,Tuition,MaxStudents")] Course course)
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền thực hiện chức năng này.");
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                db.Entry(course).State = EntityState.Modified;
                db.SaveChanges();
                SetSuccessMessage("Cập nhật khóa học thành công.");
                return RedirectToAction("Index");
            }

            return View(course);
        }

        // GET: Courses/Delete/5
        [Authorize]
        public IActionResult Delete(int? id)
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền thực hiện chức năng này.");
                return RedirectToAction("Index", "Home");
            }

            if (id == null)
                return BadRequest();

            var course = db.Courses.Include(c => c.Enrollments).FirstOrDefault(c => c.CourseId == id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền thực hiện chức năng này.");
                return RedirectToAction("Index", "Home");
            }

            var course = db.Courses.Include(c => c.Enrollments).FirstOrDefault(c => c.CourseId == id);
            if (course == null)
                return NotFound();

            if (course.Enrollments != null && course.Enrollments.Any())
            {
                SetErrorMessage("Không thể xóa khóa học đã có học viên đăng ký.");
                return RedirectToAction("Index");
            }  

            db.Courses.Remove(course);
            db.SaveChanges();
            SetSuccessMessage("Xóa khóa học thành công.");
            return RedirectToAction("Index");
        }

        // // Custom method to handle BadRequest in ASP.NET Core
        // private IActionResult BadRequest()
        // {
        //     return new BadRequestResult();
        // }
    }
}
