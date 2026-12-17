using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IMembershipRepo : IMasterRepo<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithAllRelatedDataAsync(Expression<Func<Membership, bool>>? Condition = null);
        public Task<bool> CheckAnyAsync(Expression<Func<Membership, bool>>? condition);
        public Task<Membership?> GetMemberByIdAsync(int memberId);
    }
}
