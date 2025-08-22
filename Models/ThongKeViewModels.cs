using System;
using System.Collections.Generic;

namespace DUTCore.Models.ViewModels
{
    public class ThongKeViewModel
    {
        public int TotalCourses { get; set; }
        public int TotalStudents { get; set; }
        public int TotalEnrollments { get; set; }
        public decimal TotalRevenue { get; set; }

        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }

        // Thống kê doanh thu theo tháng
        public List<RevenueByMonth> RevenueByMonths { get; set; } = new List<RevenueByMonth>();

        // Top 5 khóa học có nhiều học viên nhất
        public List<TopCourse> TopCourses { get; set; } = new List<TopCourse>();
    }

    public class RevenueByMonth
    {
        public string MonthYear { get; set; }  // VD: "04/2025"
        public decimal Revenue { get; set; }
    }

    public class TopCourse
    {
        public string CourseName { get; set; }
        public int EnrollmentCount { get; set; }
    }
}
