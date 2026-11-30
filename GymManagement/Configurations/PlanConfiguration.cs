using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configurations
{
    // NOT SEEN IN VIDEO (folder exists). Added because the EF warning in Part 04
    // says Plan.Price has no column type. Filled in so the warning goes away.
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
            builder.HasMany(p => p.PlanSubscriptions).WithOne(m => m.Plan).HasForeignKey(m => m.PlanId);
        }
    }
}
