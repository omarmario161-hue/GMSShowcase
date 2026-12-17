using GymManagementSystem.BLL.Attachments;
using GymManagementSystem.BLL.Services.Bookings.Classes;
using GymManagementSystem.BLL.Services.Bookings.Interfaces;
using GymManagementSystem.BLL.Services.LiveData;
using GymManagementSystem.BLL.Services.Members.Classes;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.BLL.Services.Memberships.Classes;
using GymManagementSystem.BLL.Services.Memberships.Interfaces;
using GymManagementSystem.BLL.Services.Plan.Classes;
using GymManagementSystem.BLL.Services.Plan.Interfaces;
using GymManagementSystem.BLL.Services.Sessions.Classes;
using GymManagementSystem.BLL.Services.Sessions.Interfaces;
using GymManagementSystem.BLL.Services.Trainers.Classes;
using GymManagementSystem.BLL.Services.Trainers.Interfaces;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;

namespace GymManagementSystem.PL.Extensions
{
    public static class AppServicesExtension
    {
        public async static Task ApplyInjections (this WebApplicationBuilder Service)
        {
            Service.Services.AddScoped(typeof(IMasterRepo<>), typeof(MasterRepo<>));
            Service.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            Service.Services.AddScoped<IMemberService, MemberService>();
            Service.Services.AddScoped<IMemberRepo, MemberRepo>();
            Service.Services.AddScoped<IPlanRepo, PlanRepo>();
            Service.Services.AddScoped<IPlanService, PlanService>();
            Service.Services.AddScoped<ISessionRepo, SessionRepo>();
            Service.Services.AddScoped<ITrainerService, TrainerService>();
            Service.Services.AddScoped<ILiveDataService, LiveDataService>();
            Service.Services.AddScoped<ISessionService, SessionService>();
            Service.Services.AddScoped<IAttachmentService, AttachementService>();
            Service.Services.AddScoped<IMembershipRepo, MembershipRepo>();
            Service.Services.AddScoped<IMembershipService, MembershipService>();
            Service.Services.AddScoped<IBookingRepo, BookingRepo>();
            Service.Services.AddScoped<IBookingService, BookingService>();
            Service.Services.AddScoped<ITrainerRepo, TrainerRepo>();
        }
    }
}
