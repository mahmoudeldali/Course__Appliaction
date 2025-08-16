using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CourseAap.ViewModels.Course
{
    public class CourseVM
    {
        /*
         public int Id { get; set; }
            [Remote(action: "IsCourseNameUnique", controller: "Courses", AdditionalFields = nameof(Id), ErrorMessage = "Course name is already in use.")]
            [Required]
            [NoNumber] //validate
            public string Name { get; set; }

            public Category Category { get; set; }

            [DataType(DataType.Date)]
            public DateTime StartDate { get; set; }

            [DataType(DataType.Date)]
            public DateTime EndDate { get; set; }

            public bool IsActive { get; set; }
         */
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
