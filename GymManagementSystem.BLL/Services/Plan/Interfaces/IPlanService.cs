using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Plan.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Plan.Interfaces
{
    public interface IPlanService
    {
        Task<Result<IEnumerable<GetAllPlansVM>>> GetAllPlans();
        Task<Result<GetAllPlansVM>> GetPlanDetails(int id);
        Task<Result<EditPlanVM>> GetPlanToUpdate(int id);
        Task<Result> UpdatePlan(EditPlanVM vm);
        Task<Result> ActivateDeactivatePlan(int id);
    }
}
