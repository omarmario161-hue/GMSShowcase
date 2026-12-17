using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.BLL.Services.Trainers.Viewmodels;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Sessions.Interfaces
{
    public interface ISessionService
    {
        public Task<Result<IEnumerable<SessionViewModel?>>> GetAllSessionsAsync();

        public Task<int> CountOfBookedSlots(int SessionId);

        public Task<Result> CreateSessionAsync(CreateSessionVM Vm);

        public Task<Result<IEnumerable<CategorySelectVM>>> GetCategoriesForDropDownAsync();
        public Task<Result<IEnumerable<TrainerSelectVM>>> GetTrainersForDropDownAsync();
        public Task<Result> EditSession(EditSessionVM vm);
        public Task<Result<EditSessionVM>> GetSessionToUpdate(int id);
        public Task<Result> Delete(int id);
    }
}
