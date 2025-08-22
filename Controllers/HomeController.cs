using DUTCore.Models;
using DUTCore.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace DUTCore.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(ApplicationDbContext context) : base(context) { }

        public IActionResult Index()
        {
            var viewModel = new HomeViewModel
            {
                // Khóa học sắp khai giảng
                UpcomingCourses = db.Courses
                    .Include(c => c.Enrollments)
                    .Where(c => c.StartDate > DateTime.Now)
                    .OrderBy(c => c.StartDate)
                    .Take(3)
                    .ToList(),

                // Khóa học phổ biến (nhiều người đăng ký nhất)
                PopularCourses = db.Courses
                    .Include(c => c.Enrollments)
                    .OrderByDescending(c => c.Enrollments.Count)
                    .Take(3)
                    .ToList(),

                // Khóa học mới nhất
                RecentCourses = db.Courses
                    .Include(c => c.Enrollments)
                    .OrderByDescending(c => c.CourseId)
                    .Take(3)
                    .ToList()
            };

            return View(viewModel);
        }

                public IActionResult ThongKe(DateTime? tuNgay, DateTime? denNgay)
        {
            var queryEnrollments = db.Enrollments.Include(e => e.Course).AsQueryable(); // sửa _context thành db

            if (tuNgay.HasValue)
                queryEnrollments = queryEnrollments.Where(e => e.EnrollmentDate >= tuNgay.Value);
            if (denNgay.HasValue)
                queryEnrollments = queryEnrollments.Where(e => e.EnrollmentDate <= denNgay.Value);

                        var viewModel = new ThongKeViewModel
            {
                TotalCourses = db.Courses.Count(),
                TotalStudents = db.Users.Count(),
                TotalEnrollments = queryEnrollments.Count(),
                TotalRevenue = queryEnrollments.Sum(e => e.Course.Tuition),
                TuNgay = tuNgay,
                DenNgay = denNgay,
                RevenueByMonths = queryEnrollments
                    .GroupBy(e => new { e.EnrollmentDate.Year, e.EnrollmentDate.Month })  // ✨ Sửa chỗ này
                    .Select(g => new RevenueByMonth
                    {
                        MonthYear = (g.Key.Month < 10 ? "0" : "") + g.Key.Month + "/" + g.Key.Year,   // ✨ Format lại sau
                        Revenue = g.Sum(x => x.Course.Tuition)
                    })
                    .OrderBy(x => x.MonthYear)
                    .ToList(),
                TopCourses = queryEnrollments
                    .GroupBy(e => e.Course.CourseName)
                    .Select(g => new TopCourse
                    {
                        CourseName = g.Key,
                        EnrollmentCount = g.Count()
                    })
                    .OrderByDescending(x => x.EnrollmentCount)
                    .Take(5)
                    .ToList()
            };
            return View(viewModel);
        }



    }
}
