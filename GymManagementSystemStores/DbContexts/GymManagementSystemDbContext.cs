using Microsoft.EntityFrameworkCore;
using GymManagementSystemStores.Entities;
using System.Reflection;
namespace GymManagementSystemStores.DbContexts
{
    public class GymManagementSystemDbContext : DbContext   
    {
       
        public GymManagementSystemDbContext(DbContextOptions options) : base(options)
        {

        }

        #region ConnectionStrings IN appsettings.Development Remove OnConfiguring
        //public GymManagementSystemDbContext(DbContextOptions<GymManagementSystemDbContext> options) : base(options)
        //{

        //}
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{

        //    optionsBuilder.UseSqlServer("Server=localhost;Database=GymManagementSystemDb;Trusted_Connection=True;TrustServerCertificate=true;");
        //} 
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Trainer> Trainers { get; set; } = default!;
        public DbSet<Member> Members { get; set; } = default!;
        public DbSet<Session> Sessions { get; set; } = default!;
        public DbSet<Plan> Plans { get; set; } = default!;
        public DbSet<Membership> Memberships { get; set; } = default!;
    }
}
