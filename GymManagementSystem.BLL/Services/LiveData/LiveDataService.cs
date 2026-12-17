using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.LiveData
{
    public class LiveDataService : ILiveDataService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LiveDataService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<LiveDataServiceVM> GetLiveDataAsync()
        {
            return new LiveDataServiceVM()
            {
                TotalMembers = await _unitOfWork.GetRepo<Member>().CountAsync(),
                ActiveMembers = await _unitOfWork.GetRepo<Membership>().CountAsync(x => x.EndDate > DateTime.Now),
                TotalTrainers = await _unitOfWork.GetRepo<Trainer>().CountAsync(),
                UpcomingSessions = await _unitOfWork.GetRepo<Session>().CountAsync(x => x.StartDate > DateTime.Now),
                OngoingSessions = await _unitOfWork.GetRepo<Session>().CountAsync(x => x.StartDate <= DateTime.Now && x.EndDate >= DateTime.Now),
                CompletedSessions = await _unitOfWork.GetRepo<Session>().CountAsync(x => x.EndDate < DateTime.Now)
            };


        }
    }
}
