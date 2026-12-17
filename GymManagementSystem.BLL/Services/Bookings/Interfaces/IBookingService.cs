using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Bookings.Viewmodels;
using GymManagementSystem.BLL.Services.Memberships.Viewmodels;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagementSystem.BLL.Services.Bookings.Interfaces
{
    public interface IBookingService
    {
        Task<Result<IEnumerable<SessionViewModel>>> GetSessionsAsync();
        Task<Result<IEnumerable<MemberForSessionVM>>> GetMembersForSessionByIdAsync(int SessionId);
        Task<Result<IEnumerable<MemberSelectListVM>>> GetMembersForDropDownAsync(int SessionId);
        Task<Result> CreateNewBookingAsync(CreateBookingVM vm);
        Task<Result> CancelBookingAsync(int MemberId, int SessionId);
        Task<Result> MarkAttendance(int MemberId, int SessionId);
        public Task<IEnumerable<MemberForSessionVM>> GetMembersForUpComingSessionByIdAsync(int sessionId);
        public Task<IEnumerable<MemberForSessionVM>> GetMembersForOngoingSessionByIdAsync(int sessionId);

    }
}
