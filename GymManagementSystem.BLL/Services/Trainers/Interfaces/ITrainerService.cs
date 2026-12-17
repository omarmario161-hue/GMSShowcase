using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Trainers.Viewmodels;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Trainers.Interfaces
{
    public interface ITrainerService
    {
        Task<Result> AddTrainer(CreateTrainerVM vm);
        Task<Result<IEnumerable<GetAllTrainersVM>>> GetAllTrainersAsync();
        Task<Result> DeleteTrainer(int id);
        Task<Result<GetTrainerDetailsVM>> GetTrainerDetails(int id);
        Task<Result> EditTrainerInfo(UpdateTrainerVM vm);
        Task<Result<UpdateTrainerVM>> GetTrainerToUpdateById(int id);
    }
}
