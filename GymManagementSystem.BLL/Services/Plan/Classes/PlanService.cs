using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.BLL.Services.Plan.Interfaces;
using GymManagementSystem.BLL.Services.Plan.ViewModels;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Plan.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork uow;
        private readonly ILogger<PlanService> logger;

        public PlanService(IUnitOfWork Uow, ILogger<PlanService> Logger)
        {
            uow = Uow;
            logger = Logger;
        }

        public async Task<Result> ActivateDeactivatePlan(int id)
        {
            if (id == 0 || id < 0)
            {
                logger.LogError("Id Inserted Equal Or Greater Than 0");
                return Result.Failed("Id Cannot Be Equal Or Greater Than 0");
            }
            var plan = await uow.Prepo.GetByIdAsync(id);

            if (plan == null)
            {
                logger.LogError($"Plan With Id {plan.Id} Not Found");
                return Result.NotFound("Plan Was Not Found");
            }

            if (plan.IsActive)
            {
                plan.IsActive = false;
                await uow.Prepo.UpdateAsync(plan);
                var result = await uow.SaveChangesAsync() > 0;

                if (result)
                {
                    logger.LogInformation($"Changed State Of Plan With Id {plan.Id} To InActive");
                    return Result.OK();
                }
                    
                else
                {
                    logger.LogError("Internal Server Error");
                    return Result.Failed("Internal Server Error");
                }
            }
            else
            {
                plan.IsActive = true;
                await uow.Prepo.UpdateAsync(plan);
                var result = await uow.SaveChangesAsync() > 0;

                if (result)
                {
                    logger.LogInformation($"Changed State Of Plan With Id {plan.Id} To Active");
                    return Result.OK();
                }

                else
                {
                    logger.LogError("Internal Server Error");
                    return Result.Failed("Internal Server Error");
                }
            }
        }

        public async Task<Result<IEnumerable<GetAllPlansVM>>> GetAllPlans()
        {
            var Plans = await uow.Prepo.GetAllAsync();
            logger.LogInformation("All Plans Retrieved");
            var mapped = Plans.Select(x => new GetAllPlansVM
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                DurationInDays = x.DurationInDays,
                Price = x.Price,
                Status = x.IsActive ? "Active" : "Deactivated"
            });

            return Result<IEnumerable<GetAllPlansVM>>.OK(mapped);
            
        }

        public async Task<Result<GetAllPlansVM>> GetPlanDetails(int id)
        {
            if (id == 0 || id < 0)
            {
                logger.LogError("Plan Id Given Not Valid!");
                return Result<GetAllPlansVM>.ValidationFailed("Invalid Plan Id Was Given");
            }
            var Plan = await uow.Prepo.GetByIdAsync(id);
            logger.LogInformation("Plan Retrieved Successfully");

            var planVm = new GetAllPlansVM()
            {
                Id = Plan.Id,
                Name = Plan.Name,
                Description = Plan.Description,
                DurationInDays = Plan.DurationInDays,
                Price = Plan.Price,
                Status = Plan.IsActive ? "Active" : "Deactivated"
            };

            return Result<GetAllPlansVM>.OK(planVm);
        }

        public async Task<Result<EditPlanVM>> GetPlanToUpdate(int id)
        {
            if (id == 0 || id < 0)
            {
                logger.LogError("Plan Id Given Not Valid!");
                return Result<EditPlanVM>.ValidationFailed("Invalid Plan Id Was Given");
            }
            var Plan = await uow.Prepo.GetByIdAsync(id);
            logger.LogInformation("Plan Retrieved Successfully");

            var planVm = new EditPlanVM()
            {
                Name = Plan.Name,
                Description = Plan.Description,
                DurationInDays = Plan.DurationInDays,
                Price = Plan.Price,
            };

            return Result<EditPlanVM>.OK(planVm);
        }

        public async Task<Result> UpdatePlan(EditPlanVM vm)
        {
            var plan = await uow.Prepo.GetByIdAsync(vm.Id);

            plan.Name = vm.Name;
            plan.Description = vm.Description;
            plan.DurationInDays = vm.DurationInDays;
            plan.Price = vm.Price;

            await uow.Prepo.UpdateAsync(plan);
            var result = await uow.SaveChangesAsync() > 0;
            if (result)
            {
                logger.LogInformation($"Plan With Id {vm.Id} Updated Successfully");
                return Result.OK();
            }

            else
            {
                logger.LogError($"Plan With Id {vm.Id} Was Not Updated");
                return Result.Failed("Internal Server Error, Plan Was Not Updated");
            }

            
        }
    }
}
