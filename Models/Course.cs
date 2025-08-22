using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DUTCore.Models
{
    public class Course
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Tên khóa học không được để trống")]
        [Display(Name = "Tên khóa học")]
        public string CourseName { get; set; }

        [Required(ErrorMessage = "Tên giảng viên không được để trống")]
        [Display(Name = "Tên giảng viên")]
        public string InstructorName { get; set; }

        [Required(ErrorMessage = "Ngày khai giảng không được để trống")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày khai giảng")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Học phí không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Học phí phải là số dương")]
        [Display(Name = "Học phí")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ")]
        public decimal Tuition { get; set; }

        [Required(ErrorMessage = "Số lượng học viên tối đa không được để trống")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng học viên tối đa phải lớn hơn 0")]
        [Display(Name = "Số lượng học viên tối đa")]
        public int MaxStudents { get; set; }

        // Navigation property
        public virtual ICollection<Enrollment> Enrollments { get; set; }

        [NotMapped]
        public int CurrentEnrollments => Enrollments?.Count ?? 0;

        [NotMapped]
        public bool CanRegister
        {
            get
            {
                // Có thể đăng ký nếu: 
                // 1. Khóa học chưa bắt đầu
                // 2. Số lượng học viên chưa đạt tối đa
                return DateTime.Now < StartDate && CurrentEnrollments < MaxStudents;
            }
        }
    }
}
