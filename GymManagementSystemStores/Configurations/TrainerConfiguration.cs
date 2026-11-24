using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementSystemStores.Configurations
{
    public class TrainerConfiguration: GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(t => t.CreatedAt).HasDefaultValueSql("GETDATE()")
                    .HasColumnName("JoinedDate");

            base.Configure(builder);
        }
   
    }
}
