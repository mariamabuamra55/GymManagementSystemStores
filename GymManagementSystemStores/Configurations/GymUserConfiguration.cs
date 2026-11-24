using GymManagementSystemStores.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementSystemStores.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                 .HasColumnType("varchar")
                 .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.PhoneNumber).IsUnique();

            builder.Property(x => x.PhoneNumber)
                .HasColumnType("varchar")
                .HasMaxLength(11);
                
            builder.ComplexProperty(x=>x.Address);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_GymUser_Email", "Email LIKE '_%@_%._%'");
                t.HasCheckConstraint("CK_GymUser_PhoneNumber", "Len(PhoneNumber) = 11 AND PhoneNumber LIKE '010_%'or PhoneNumber LIKE '011_%'or PhoneNumber LIKE '012_%'    ");
            });
        }   
    

    }
}
