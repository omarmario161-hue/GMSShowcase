using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Memberships.Viewmodels;
using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.BLL.Services.Memberships.Interfaces
{
    public interface IMembershipService
    {
        Task<Result<IEnumerable<GetAllMembershipsVM>>> GetMembershipsAsync(CancellationToken ct = default);
        Task<Result<IEnumerable<PlanSelectListVM>>> SelectPlanListViewAsync(CancellationToken ct = default);
        Task<Result<IEnumerable<MemberSelectListVM>>> SelectMemeberListViewAsync(CancellationToken ct = default);
        Task<Result> CreateMembership(CreateMembershipVM vm ,CancellationToken ct = default);
        Task<Result> DeleteMembership(int MemberId, CancellationToken ct = default);
    }
}
