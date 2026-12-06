using GymManagementSystemStores.DbContexts;
using GymManagementSystemStores.Reposities;
using GymManagementSystemStores.Repositories;
using GymManagementSystemStores.RepositoriesContract;
using GymManagementSystemStores.Servies;
using GymManagementSystemStores.Servies.Contract;
using Microsoft.EntityFrameworkCore;
using GymManagementSystemStores.Profiles;
namespace GymManagementSystemStores
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();//DI Let CLR TO Inject object from any controller  when any route to this controller 

            //service registration for plan repository
            // builder.Services.AddScoped<PlanRepository>();//object of plan repository class will be created by DI and inject to any controller when any route to this controller
            // builder.Services.AddScoped<IPlanRepository>();//object of iplan repository class will be created by DI and inject to any controller when any route to this controller
            //private PlanRepository planRepository=new PlanRepository(); 
            builder.Services.AddScoped<IPlanRepository,PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
            //before remove OnConfiguring in GymManagementSystemDbContext.cs ConnectionStrings IN DbContext class
            // builder.Services.AddDbContext<GymManagementSystemDbContext>();
            //After remove OnConfiguring in GymManagementSystemDbContext.cs ConnectionStrings IN APPSETTINGS.Development.json file

            builder.Services.AddDbContext<GymManagementSystemDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IPlanServies, PlanServies>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddAutoMapper(mapper=>mapper.AddProfile<MappingProfile>());//register automapper in DI container and tell automapper to scan this assembly for mapping profile class
            //builder.Services.AddAutoMapper(mapper => mapper.AddProfiles<MappingProfile>(),,));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
