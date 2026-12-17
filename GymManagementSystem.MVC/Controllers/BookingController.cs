using GymManagementSystem.BLL.Services.Bookings.Interfaces;
using GymManagementSystem.BLL.Services.Bookings.Viewmodels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index()
        {
            //Hello Main
            var Sessions = await _bookingService.GetSessionsAsync();
            if(Sessions.Success)
                return View(Sessions.Data);
            TempData["ErrorMessage"] = Sessions.Error;
            return View();

        }
        [HttpGet]
        public async Task<IActionResult> GetMembersForUpcomingSession(int SessionId)
        {
            var members = await _bookingService.GetMembersForUpComingSessionByIdAsync(SessionId);
            ViewBag.SessionId = SessionId;
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> GetMembersForOngoingSession(int SessionId)
        {
            var members = await _bookingService.GetMembersForOngoingSessionByIdAsync(SessionId);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int SessionId)
        {
            var members = await _bookingService.GetMembersForDropDownAsync(SessionId);
            
            ViewBag.Members = new SelectList(members.Data, "Id", "Name");

            var mapped = new CreateBookingVM
            {
                SessionId = SessionId
            };


            ViewBag.SessionId = SessionId;
            return View(mapped);
        }


        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingVM vm)
        {
            var result = await _bookingService.CreateNewBookingAsync(vm);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Booking Created Successfully";
                return RedirectToAction(nameof(GetMembersForUpcomingSession), new {vm.SessionId});
            }
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { vm.SessionId });

        }
        [HttpPost]
        public async Task<IActionResult> CancelBooking(int MemberId, int SessionId)
        {
            var result = await _bookingService.CancelBookingAsync(MemberId, SessionId);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Operation Successfull";
                return RedirectToAction(nameof(GetMembersForUpcomingSession), new {SessionId});
            }
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { SessionId });
        }
        [HttpPost]
        public async Task<IActionResult> MarkAttendance(int MemberId, int SessionId)
        {
            var result = await _bookingService.MarkAttendance(MemberId, SessionId);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Attendance Recorded";
                return RedirectToAction(nameof(GetMembersForOngoingSession),new { SessionId });
            }
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(GetMembersForOngoingSession), new { SessionId });
        }
    }
}
