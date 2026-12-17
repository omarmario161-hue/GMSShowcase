using AutoMapper.Execution;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Trainers.Interfaces;
using GymManagementSystem.BLL.Services.Trainers.Viewmodels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.MVC.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ILogger<Trainer> logger;
        private readonly ITrainerService trainerService;

        public TrainerController(ILogger<Trainer> Logger, ITrainerService TrainerService)
        {
            logger = Logger;
            trainerService = TrainerService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await trainerService.GetAllTrainersAsync();
            if (result.Success)
                return View(result.Data);
            else
                return RedirectToAction(nameof(Index), nameof(HomeController));
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerVM vm)
        {
            var result = await trainerService.AddTrainer(vm);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = result.Error;
                return View(vm);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await trainerService.DeleteTrainer(id);
            if (result.Success)
            {
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.Error;
            return View(nameof(Index));
            
        }

        public async Task<IActionResult> GetTrainerDetails(int id)
        {
            var result = await trainerService.GetTrainerDetails(id);
            if(result.Success)
                return View(result.Data);

            TempData["Error Message"] = result.Error;
            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> EditTrainer(int id)
        {
            var trainer = await trainerService.GetTrainerToUpdateById(id);
            return View(trainer.Data);
        }
        [HttpPost]
        public async Task<IActionResult> EditTrainer(UpdateTrainerVM vm)
        {
            var update = await trainerService.EditTrainerInfo(vm);
            if (update.Success)
            {
                TempData["SuccessMessage"] = "Trainer Updated Successfully";
                return RedirectToAction(nameof(Index));
            }  

            TempData["ErrorMessage"] = update.Error;
            return RedirectToAction(nameof(Index));
        }
    }
}
