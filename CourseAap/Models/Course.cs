namespace CourseAap.Models
{
    using global::CourseAap.Helpers;
    using global::CourseAap.Models.Validation;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace CourseAap.Models
    {
        public class Course
        {
            public int Id { get; set; }
            [Remote(action: "IsCourseNameUnique", controller: "Courses")]
            [Required]
            [NoNumber]
            public string Name { get; set; }

            public Category Category { get; set; }

            [DataType(DataType.Date)]
            public DateTime StartDate { get; set; }

            [DataType(DataType.Date)]
            public DateTime EndDate { get; set; }

            public bool IsActive { get; set; }
            [ForeignKey(nameof(Instructor))]
            public int? InstructorId { get; set; }
            public Instructor? Instructor { get; set; }
        }
    }

}
