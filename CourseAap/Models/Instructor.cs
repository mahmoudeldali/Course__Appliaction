using CourseAap.Models.CourseAap.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CourseAap.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Bio { get; set; }
        public Specialization Specialization { get; set; }
        public bool IsActive { get; set; }
        [ValidateNever]
        public List<Course>? Courses { get; set; } = new List<Course>();
    }
    public enum Specialization
    {
        SoftwareDevelopment,
        Marketing,
        Business,
        Design
    }
}
