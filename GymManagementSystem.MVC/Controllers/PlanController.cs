using FluentValidation;
using GymManagementSystem.BLL.Services.Members.Classes;
using GymManagementSystem.BLL.Services.Plan.Classes;
using GymManagementSystem.BLL.Services.Plan.Interfaces;
using GymManagementSystem.BLL.Services.Plan.Validations;
using GymManagementSystem.BLL.Services.Plan.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.MVC.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService PlanServ;
        private readonly ILogger<PlanService> logger;
        private readonly IValidator<EditPlanVM> validator; // Dependancy Injection

        public PlanController(IPlanService planServ, ILogger<PlanService> Logger, IValidator<EditPlanVM> Validator)
        {
            PlanServ = planServ; // Dependancy Injection
            logger = Logger;
            validator = Validator;
        }
        public async Task<IActionResult> Index() //This supposed to get all the plans from the DB to the web client
        {
            var plans = await PlanServ.GetAllPlans();//If hovering over "Plans" gets you Task of List YOU ARE WORKING WRONG
            return View(plans.Data);
        }

        public async Task<IActionResult> Details(int id) /*What is the diff between it and ActionResult<> */ // one for unknown object and other is known we here bind with @model so no need
        {
            var plan = await PlanServ.GetPlanDetails(id);
            if (!plan.Success)
            {
                TempData["ErrorMessage"] = "Plan Details Retrieval Failed";
                logger.LogError(plan.Error);
                return View(nameof(Index));
            }
            if (plan is null)
                return RedirectToAction(nameof(Index));
            else
                return View(plan);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await PlanServ.GetPlanToUpdate(id);
            return View(plan.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditPlanVM Viewmodel)
        {
            var validationResult = await validator.ValidateAsync(Viewmodel);
            if (!validationResult.IsValid)
            {
                logger.LogError($"Validation Failed, Plan With Name {Viewmodel.Name} Not Edited");
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return RedirectToAction(nameof(Edit), Viewmodel);
            }
            var result = await PlanServ.UpdatePlan(Viewmodel);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            else
            {
                TempData["ErrorMessage"] = result.Error;
                return View(Viewmodel);
            }
        }

        public async Task<IActionResult> ChangeStateOfPlan(int id)
        {
            var result = await PlanServ.ActivateDeactivatePlan(id);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Operation Successful";
                logger.LogInformation("Plan State Changed Successfully!");
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = $"{result.Error}";
                logger.LogError("Plan State Wasn't Changed");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
