using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CourseAap.Models
{
    public enum Category
    {
        Programming,
        WebDevelopment,
        Design,
        Marketing
    }
    public class CourseVM
    {
        [Required(ErrorMessage = "Course name is required")]
        [Remote(action: "CheckCourseName", controller: "Courses")]
        public string Name { get; set; }

        [Required]
        public string Category { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

    }
}
