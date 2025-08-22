using DUTCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace DUTCore.Controllers
{
    public class EnrollmentsController : BaseController
    {
        public EnrollmentsController(ApplicationDbContext context) : base(context) { }

        // GET: Enrollments
        [Authorize]
        public IActionResult Index()
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền truy cập trang này.");
                return RedirectToAction("Index", "Home");
            }

            var enrollments = db.Enrollments.Include(e => e.Course).Include(e => e.User).ToList();
            return View(enrollments);
        }

        // GET: Enrollments/CourseStudents/5
        [Authorize]
        public IActionResult CourseStudents(int? id)
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền truy cập trang này.");
                return RedirectToAction("Index", "Home");
            }

            if (id == null)
                return BadRequest();

            var course = db.Courses.Find(id);
            if (course == null)
                return NotFound();

            ViewBag.Course = course;
            var enrollments = db.Enrollments.Include(e => e.User).Where(e => e.CourseId == id).ToList();
            return View(enrollments);
        }

        // POST: Enrollments/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(int courseId)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            int userId = GetCurrentUserId();

            var existingEnrollment = db.Enrollments.FirstOrDefault(e => e.UserId == userId && e.CourseId == courseId);
            if (existingEnrollment != null)
            {
                SetErrorMessage("Bạn đã đăng ký khóa học này rồi.");
                return RedirectToAction("Details", "Courses", new { id = courseId });
            }

            var course = db.Courses.Find(courseId);
            if (course == null)
                return NotFound();

            if (DateTime.Now >= course.StartDate)
            {
                SetErrorMessage("Khóa học đã bắt đầu, không thể đăng ký.");
                return RedirectToAction("Details", "Courses", new { id = courseId });
            }

            int currentEnrollments = db.Enrollments.Count(e => e.CourseId == courseId);
            if (currentEnrollments >= course.MaxStudents)
            {
                SetErrorMessage("Khóa học đã đủ số lượng học viên.");
                return RedirectToAction("Details", "Courses", new { id = courseId });
            }

            var enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now
            };

            try
            {
                db.Enrollments.Add(enrollment);
                db.SaveChanges();
                SetSuccessMessage("Đăng ký khóa học thành công.");
            }
            catch (Exception ex)
            {
                SetErrorMessage("Đã xảy ra lỗi khi đăng ký khóa học: " + ex.Message);
            }

            return RedirectToAction("Details", "Courses", new { id = courseId });
        }

        // POST: Enrollments/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int courseId)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            int userId = GetCurrentUserId();
            var enrollment = db.Enrollments.FirstOrDefault(e => e.UserId == userId && e.CourseId == courseId);
            if (enrollment == null)
            {
                SetErrorMessage("Bạn chưa đăng ký khóa học này.");
                return RedirectToAction("Details", "Courses", new { id = courseId });
            }

            var course = db.Courses.Find(courseId);
            if (course == null)
                return NotFound();

            if (DateTime.Now >= course.StartDate)
            {
                SetErrorMessage("Khóa học đã bắt đầu, không thể hủy đăng ký.");
                return RedirectToAction("Details", "Courses", new { id = courseId });
            }

            db.Enrollments.Remove(enrollment);
            db.SaveChanges();

            SetSuccessMessage("Hủy đăng ký khóa học thành công.");
            return RedirectToAction("Details", "Courses", new { id = courseId });
        }

        // POST: Enrollments/AdminRemove
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult AdminRemove(int enrollmentId, int courseId)
        {
            if (!IsUserAdmin())
            {
                SetErrorMessage("Bạn không có quyền thực hiện chức năng này.");
                return RedirectToAction("Index", "Home");
            }

            var enrollment = db.Enrollments.Find(enrollmentId);
            if (enrollment == null)
                return NotFound();

            db.Enrollments.Remove(enrollment);
            db.SaveChanges();

            SetSuccessMessage("Đã xóa học viên khỏi khóa học thành công.");
            return RedirectToAction("CourseStudents", new { id = courseId });
        }

        // private IActionResult BadRequest()
        // {
        //     return new BadRequestResult();
        // }
    }
}
