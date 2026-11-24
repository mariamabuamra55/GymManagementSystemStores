using Microsoft.EntityFrameworkCore;
using GymManagementSystemStores.Entities;
namespace GymManagementSystemStores.DbContexts
{
    public class GymManagementSystemDbContext : DbContext   
    {
        public GymManagementSystemDbContext(DbContextOptions<GymManagementSystemDbContext> options) : base(options)
        {

        }
        public DbSet<Trainer> Trainers { get; set; } = default!;
        public DbSet<Member> Members { get; set; } = default!;
        public DbSet<Session> Sessions { get; set; } = default!;
        public DbSet<Plan> Plans { get; set; } = default!;
        public DbSet<Membership> Memberships { get; set; } = default!;
    }
}
