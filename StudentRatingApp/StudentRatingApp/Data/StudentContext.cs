using Microsoft.EntityFrameworkCore;
using StudentRatingApp.Models;

namespace StudentRatingApp.Data
{
    public class StudentContext : DbContext
    {
        public StudentContext(DbContextOptions<StudentContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}