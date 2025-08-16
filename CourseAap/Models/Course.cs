using System.ComponentModel.DataAnnotations;

namespace CourseAap.Models
{
    using global::CourseAap.Models.Validation;
    using Microsoft.AspNetCore.Mvc;
    using System;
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

        public class Course
        {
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
        }
    }

}
