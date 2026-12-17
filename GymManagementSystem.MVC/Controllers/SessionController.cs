using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Sessions.Interfaces;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public async Task<IActionResult> Index()
        {
            var sessions = await _sessionService.GetAllSessionsAsync();

            return View(sessions);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            /* HERE WE USED VIEW BAG DATA*/ /* ASK MOSTAFA OF THIS VIEWBAG PART*/

            var trainers = await _sessionService.GetTrainersForDropDownAsync();

            var cats = await _sessionService.GetCategoriesForDropDownAsync();

            ViewBag.Trainers = new SelectList(trainers.Data, "Id", "Name");

            ViewBag.Categories = new SelectList(cats.Data, "Id", "Name");

            /* ASK MOSTAFA OF THIS VIEWBAG PART*/
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionVM vm)
        {

            var result = await _sessionService.CreateSessionAsync(vm);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index));
            }

            else
            {
                var trainers = await _sessionService.GetTrainersForDropDownAsync();

                var cats = await _sessionService.GetCategoriesForDropDownAsync();

                ViewBag.Trainers = new SelectList(trainers.Data, "Id", "Name");

                ViewBag.Categories = new SelectList(cats.Data, "Id", "Name");

                TempData["ErrorMessage"] = result.Error;
                return View(nameof(Create), vm);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetEditView(int id)
        {
            var Session = await _sessionService.GetSessionToUpdate(id);
            return View(Session.Data);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateSession(EditSessionVM vm)
        {
            var result = await _sessionService.EditSession(vm);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session Edited Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.Error;
            return View(nameof(GetEditView),vm);
        }
        public async Task<IActionResult> DeleteSession(int id)
        {
            var result = await _sessionService.Delete(id);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
    }
}
