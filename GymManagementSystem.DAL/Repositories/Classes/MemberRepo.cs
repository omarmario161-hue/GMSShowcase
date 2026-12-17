
using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class MemberRepo : MasterRepo<Member> , IMemberRepo
    {
        public MemberRepo(GymDbContext Db) : base(Db) { }
        public async Task<Member> GetMembersWithRelatedData(int id)
        {
            return await db.Members.Include(x => x.Memberships).ThenInclude(x => x.Plan).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Member> GetMemberWithHealthRecord(int id)
        {
            var query = db.Members.Include(x => x.HealthRecord).FirstOrDefaultAsync(x => x.Id == id);
            return await query;
        }
    }
}
