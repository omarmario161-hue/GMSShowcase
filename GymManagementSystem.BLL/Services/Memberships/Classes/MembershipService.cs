using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Members.Classes;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.BLL.Services.Memberships.Interfaces;
using GymManagementSystem.BLL.Services.Memberships.Viewmodels;
using GymManagementSystem.DAL.Models;
using Microsoft.Extensions.Logging;
using System.Numerics;

namespace GymManagementSystem.BLL.Services.Memberships.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<Membership> logger;

        public MembershipService(IUnitOfWork unitOfWork, ILogger<Membership> _logger)
        {
            _unitOfWork = unitOfWork;
            logger = _logger;
        }

        public async Task<Result> CreateMembership(CreateMembershipVM vm, CancellationToken ct = default)
        {
            var Member = await _unitOfWork.GetRepo<Member>().GetByIdAsync(vm.MemberId);
            if (Member == null) 
            {
                logger.LogError($"Member With Id {vm.MemberId} Was Not Found Hence Cannot Be Added To Membership");
                return Result.NotFound($"Member With Id {vm.MemberId} Not Found");
            }
            var Plan = await _unitOfWork.Prepo.GetByIdAsync(vm.PlanId);
            if (Plan == null)
            {
                logger.LogError($"Plan With Id {vm.PlanId} Was Not Found Hence Cannot Be Added To Membership");
                return Result.NotFound($"Plan With Id {vm.PlanId} Not Found");
            }
            if (!Plan.IsActive) return Result.Failed($"Plan With Id {vm.PlanId} Not Active");
            var HasActiveMembership = await _unitOfWork.MSrepo.CheckAnyAsync(x => x.MemberId == vm.MemberId && x.EndDate > DateTime.Now); // If Id Is Already In Table Means He Has Active, but to rule out possib that this membership might be ended we check with an existing one
            if(HasActiveMembership)
            {
                logger.LogError($"Member With Id {vm.MemberId} Already Has An Active Membership, Cannot Have Multiple");
                return Result.Forbidden($"Member With Id {vm.MemberId} Already Has An Active Membership, Cannot Have Multiple");
            }

            var memberShip = new Membership
            {
                MemberId = vm.MemberId,
                PlanId = vm.PlanId,
            };

            var PlanDuration = Plan.DurationInDays;
            var endDate = DateTime.Now.AddDays(PlanDuration);
            memberShip.EndDate = endDate;

            await _unitOfWork.MSrepo.AddAsync(memberShip);

            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? Result.OK() : Result.Failed("Failed To Create Membership");
        }

        public async Task<Result> DeleteMembership(int MemberId, CancellationToken ct = default)
        {
            
            if(MemberId == 0)
            {
                logger.LogError("Invalid Id Input");
                return Result.Failed("Id Cannot Be Null Or 0!");
            }

            var exists = await _unitOfWork.MSrepo.GetMemberByIdAsync(MemberId);
            if(exists == null)
            {
                logger.LogError("Membership Does Not Exist, Cannot Delete");
                return Result.Failed("Membership Does Not Exist");
            }

            await _unitOfWork.MSrepo.DeleteAsync(exists);
            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
                return Result.OK();
            else
                return Result.Failed("Member Was Not Deleted");
        }

        public async Task<Result<IEnumerable<GetAllMembershipsVM>>> GetMembershipsAsync(CancellationToken ct = default)
        {
            var AllMembership = await _unitOfWork.MSrepo.GetAllMembershipsWithAllRelatedDataAsync(x=>x.EndDate > DateTime.Now);
            var mapped = AllMembership.Select(x => new GetAllMembershipsVM
            {
                PlanId = x.PlanId,
                MemberId = x.MemberId,
                StartDate = x.CreatedAt,
                EndDate = x.EndDate,
                MemberName = x.Member.Name,
                PlanName = x.Plan.Name
            });
            return Result<IEnumerable<GetAllMembershipsVM>>.OK(mapped);
        }

        public async Task<Result<IEnumerable<MemberSelectListVM>>> SelectMemeberListViewAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepo<Member>().GetAllAsync();

            var mapped = members.Select(m => new MemberSelectListVM
            {
                Id = m.Id,
                Name = m.Name
            });

            return Result<IEnumerable<MemberSelectListVM>>.OK(mapped);
        }

        public async Task<Result<IEnumerable<PlanSelectListVM>>> SelectPlanListViewAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.Prepo.GetAllAsync();

            var mapped = plans.Select(m => new PlanSelectListVM
            {
                Id = m.Id,
                Name = m.Name
            });

            return Result<IEnumerable<PlanSelectListVM>>.OK(mapped);
        }
    }
}
