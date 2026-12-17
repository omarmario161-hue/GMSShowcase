using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class MembershipRepo : MasterRepo<Membership> , IMembershipRepo
    {
        public MembershipRepo(GymDbContext db) : base(db) { }

        public async Task<bool> CheckAnyAsync(Expression<Func<Membership, bool>>? condition)
        {
            if(condition != null)
            {
                return await db.Memberships.AnyAsync(condition);
            }
            return await db.Memberships.AnyAsync();
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithAllRelatedDataAsync(Expression<Func<Membership, bool>>? Condition = null)
        {
            if(Condition != null)
            {
                return await db.Memberships.AsNoTracking().Include(x => x.Member).Include(x => x.Plan).Where(Condition).ToListAsync();
            }
            return await db.Memberships.AsNoTracking().Include(x=> x.Member).Include(x => x.Plan).ToListAsync();
        }
        public async Task<Membership?> GetMemberByIdAsync(int memberId)
        {
            return await db.Memberships
                .FirstOrDefaultAsync(x => x.MemberId == memberId);
        }
    }
}
