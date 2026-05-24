using Microsoft.EntityFrameworkCore;
using GradesApp.Models;
namespace SchoolPortal.Data
{
    public class GradesDbContext : DbContext
    {
        public GradesDbContext(DbContextOptions<GradesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Grade> Grades { get; set; }
    }
}
