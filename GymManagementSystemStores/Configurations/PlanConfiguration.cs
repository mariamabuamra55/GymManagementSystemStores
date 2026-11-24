using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementSystemStores.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Plan_DurationDaysCheak", "DurationDays BETWEEN 1 AND 365");
            });
        }
    }
}
