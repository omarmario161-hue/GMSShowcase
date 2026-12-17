
using GymManagementSystem.BLL.Services.LiveData;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.PL;
using GymManagementSystem.PL.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;

namespace GymManagementSystem.MVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        //private readonly ILogger _logger;
        private readonly ILiveDataService liveDataService;
        private readonly IHubContext<TaskHub> hub;

        public HomeController(/*ILogger logger*/ ILiveDataService LiveDataService, IHubContext<TaskHub> Hub)
        {
            //_logger = logger;
            liveDataService = LiveDataService;
            hub = Hub;
        }
        public async Task<IActionResult> Index()
        {
            var data = await liveDataService.GetLiveDataAsync();

            await hub.Clients.All.SendAsync("Statistic Created", new LiveDataServiceVM
            {
                TotalMembers = data.TotalMembers,
                TotalTrainers = data.TotalTrainers,
                ActiveMembers = data.ActiveMembers,
                UpcomingSessions = data.UpcomingSessions,
                CompletedSessions = data.CompletedSessions,
                OngoingSessions = data.OngoingSessions,
            });
            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
