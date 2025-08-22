using System.Collections.Generic;

namespace DUTCore.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Course> UpcomingCourses { get; set; }
        public List<Course> PopularCourses { get; set; }
        public List<Course> RecentCourses { get; set; }
    }
}