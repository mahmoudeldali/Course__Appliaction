using CourseAap.Models;
using CourseAap.Models.CourseAap.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseAap.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
       
    }
}

