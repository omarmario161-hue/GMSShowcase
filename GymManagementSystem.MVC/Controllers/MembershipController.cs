using GymManagementSystem.BLL.Services.Memberships.Classes;
using GymManagementSystem.BLL.Services.Memberships.Interfaces;
using GymManagementSystem.BLL.Services.Memberships.Viewmodels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _membershipService.GetMembershipsAsync());
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(vm);
            }

            var result = await _membershipService.CreateMembership(vm);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Membership Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.Error;
            await PopulateDropdownsAsync();
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _membershipService.DeleteMembership(id);
            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Membership Cancelled" : result.Error;

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync()
        {
            var plan = await _membershipService.SelectPlanListViewAsync();
            var member = await _membershipService.SelectMemeberListViewAsync();
            ViewBag.Plans = new SelectList(plan.Data, "Id", "Name");
            ViewBag.Members = new SelectList(member.Data, "Id", "Name");
        }

    }
}
