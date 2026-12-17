using GymManagementSystem.BLL.Attachments;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.MVC.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService _MemberService, IAttachmentService attachmentService)
        {
            _memberService = _MemberService;
            _attachmentService = attachmentService;
        }
         
        public async Task<IActionResult> Picture(int id)
        {
            var query = await _memberService.GetDetailsById(id);

            if (!query.Success)
                return NotFound();

            var file = _attachmentService.GetFile(query.Data.Photo, "MemberPhotos");

            if(file.contentType == null || file.stream == null)
                return NotFound();

            return File(file.stream,file.contentType);
        }

        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetMembersAsync();
            if (members.Success)
                return View(members);
            else
                return RedirectToAction(nameof(Index), nameof(HomeController));

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(); //this is a function responsible for displaying the form user will populate
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }        //if (!ModelState.IsValid) return View(nameof(Create), model);
            var result =  await _memberService.AddMemberAsync(model);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index));
            }

            else
            {
                TempData["ErrorMessage"] = result.Error;
                return View(model);
            }

            
        }

        public async Task<IActionResult> MemberDetails(int? Id)
        {
            var query = await _memberService.GetDetailsById(Id);
            if(!query.Success)
            {
                TempData["ErrorMessage"] = query.Error;
                return RedirectToAction(nameof(Index)); //Data Here Is A Bit Crooked //Ask How Create Lead To Other Create all of sudden // where did the validation client side file come from does it apply certain or just all validation in assembly or project //
            }

            return View(query.Data);
        }

        public async Task<IActionResult> GetHealthRecordDetails(int Id)
        {
            var member = await _memberService.GetHealthRecordDetails(Id);

            if (!member.Success)
            {
                TempData["ErrorMessage"] = member.Error;
                return RedirectToAction(nameof(Index));
            }

            
            return View(member.Data);
        }
        [HttpGet]
        public async Task<IActionResult> EditMember(int id)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id);
            if (!member.Success) { TempData["ErrorMessage"] = member.Error; return RedirectToAction(nameof(Index)); }
            TempData["SuccessMessage"] = "Member Retrieved Successfully";
            return View(member.Data);
        }
        [HttpPost]
        public async Task<IActionResult> EditMember(MemberToUpdateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var res = await _memberService.UpdateMemberAsync(model);

            if (res.Success)
            {
                TempData["SuccessMessage"] = "Member Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            else
            {
                TempData["ErrorMessage"] = res.Error;
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            return View(id);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var res = await _memberService.DeleteMemberAsync(id);

            if (res.Success)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }

            else
            {
                TempData["ErrorMessage"] = res.Error;
                return View(id);
            }
        }
        
    }
}
