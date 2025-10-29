using AssessmentDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace AssessmentDashboard.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<AssessmentRecord> AssessmentRecords { get; set; }
    }
}
