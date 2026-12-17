using FluentValidation;
using FluentValidation.AspNetCore;
using GymManagementSystem.BLL;
using GymManagementSystem.BLL.Services.Account;
using GymManagementSystem.BLL.Services.Members.Validations;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using GymManagementSystem.BLL.Services.Memberships.Validations;
using GymManagementSystem.BLL.Services.Memberships.Viewmodels;
using GymManagementSystem.BLL.Services.Plan.Validations;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.BLL.Services.Trainers.Viewmodels;
using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.User;
using GymManagementSystem.PL.Extensions;
using GymManagementSystem.PL.Hubs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace GymManagementSystem.MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Service For Injecting Dependency, Dependency Injection Done!!!
            //builder.Services.AddScoped<IMasterRepo<Plan>, MasterRepo<Plan>>(); 
            // Allowing Injection For Plan, And So On For The Rest Controllers , or use this better way below 
            await builder.ApplyInjections();
            await builder.ApplyValidators();
            builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfile()));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
            {
                //config.Password.RequiredLength = 14;
                //config.Password.RequireNonAlphanumeric = false;

                config.User.RequireUniqueEmail = true;
                config.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
                config.Lockout.MaxFailedAccessAttempts = 5;
            }).AddEntityFrameworkStores<GymDbContext>();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                //options.Cookie.Expiration = TimeSpan.FromMinutes(5);
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            // ADD THOSE LATER TO APPLYVALIDATORS

            


            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                    "Logs/SignalR-.txt",
                    rollingInterval: RollingInterval.Day,     // SERILOG CONFIGURATION
                    retainedFileCountLimit: 30,
                    outputTemplate:
                    "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{NewLine}{Exception}")
                .CreateLogger();

            builder.Host.UseSerilog();

            builder.Services.AddSignalR();
            var app = builder.Build();

            app.MapHub<TaskHub>("/TaskHub");

            await app.SeedDataAndApplyPendingMigrations();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication(); //disabled for more convinient testing activate before publishing!!!
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}") // disabled for more convinient testing activate before publishing!!!
                .WithStaticAssets();


            app.Run();

            //Plan plans = new Plan()
            //{
            //    Name = "Basic Plan",
            //    Description = "This Basic Plan",
            //    DurationInDays = 30,
            //    Price = 200,
            //    IsActive = true,
            //};
            //using GymDbContext cont = new GymDbContext(); //Seeding Test Data
            //cont.Add(plans);
            //cont.SaveChanges();

            //using GymDbContext cont = new GymDbContext();
            //var plan = cont.Plans.Where(x => x.Name == "Basic Plan").ToList();
            //cont.RemoveRange(plan);
            //cont.SaveChanges();
            //Plan plans = new Plan()
            //{
            //    Name = "Basic Plan",
            //    Description = "This Basic Plan",
            //    DurationInDays = 30,
            //    Price = 200,
            //    IsActive = true,
            //};
            //cont.Add(plans);
            //cont.SaveChanges();

            //Plan plans = new Plan()
            //{
            //    Name = "Standard Plan",
            //    Description = "This Standard Plan",
            //    DurationInDays = 30,
            //    Price = 500,
            //    IsActive = false,
            //};
            //using GymDbContext cont = new GymDbContext();
            //cont.Add(plans);
            //cont.SaveChanges();
        }
    }
}
