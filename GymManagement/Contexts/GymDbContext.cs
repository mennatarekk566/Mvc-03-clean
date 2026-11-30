using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagement.Contexts
{
    public class GymDbContext : DbContext
    {
        // PART 01-03 (before DI): context built without options.
        // NOT SEEN IN VIDEO: the original OnConfiguring / connection code of this early version.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymDb02;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        // NOT SEEN IN VIDEO: DbSet list (used as dbContext.Plans / _dbContext.Memberships).
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Member> Members { get; set; }
    }
}
