using CourseAap.Models.CourseAap.Models;

namespace CourseAap.Models
{
    public class Instructor
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Bio { get; set; }
        public Specialization Specialization { get; set; }
        public bool IsActive { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();
    }
    public enum Specialization
    {
        SoftwareDevelopment,
        Marketing,
        Business,
        Design
    }
}
