using Microsoft.EntityFrameworkCore;
using LunaiWellnessApp.Models;

namespace LunaiWellnessApp.Data  // use a .Data namespace for context
{
    // # The DbContext for Lunai Wellness Center, managing Patient entities
    public class LunaiContext : DbContext
    {
        public LunaiContext(DbContextOptions<LunaiContext> options)
            : base(options)
        {
            // # DbContext is configured via options (like connection string)
        }

        // # This DbSet property maps to a Patients table in the database
        public DbSet<Patient> Patients { get; set; }
    }
}
