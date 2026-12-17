using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IMemberRepo : IMasterRepo<Member>
    {
        public Task<Member> GetMembersWithRelatedData(int id);

        public Task<Member> GetMemberWithHealthRecord(int id);
    }
}
