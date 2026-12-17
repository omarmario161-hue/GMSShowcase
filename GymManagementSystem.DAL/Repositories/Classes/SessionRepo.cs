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
    public class SessionRepo : MasterRepo<Session> , ISessionRepo
    {
        public SessionRepo(GymDbContext Db) : base(Db) { }

        public async Task<int> GetCountOfBookedSlots(int SessionId)
        {
            return await db.MemberSessions.AsNoTracking().Where(x => x.SessionId == SessionId).CountAsync();
        }

        public async Task<Session?> GetSessionByIdAsync(int SessionId)
        {
            return await db.Sessions.AsNoTracking().Include(x=>x.Category).Include(x=>x.Trainer).Include(x => x.Members).FirstOrDefaultAsync(x=>x.Id == SessionId);
        }

        public async Task<Session?> GetSessionByIdWithoutIncludeAsync(int SessionId)
        {
            return await db.Sessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == SessionId);
        }

        public async Task<IEnumerable<Session>> GetSessionWithTrainerAndCategoryAsync(Expression<Func<Session, bool>>? Condition)
        {
            if (Condition != null)
            {
                return await db.Sessions.AsNoTracking().Include(x => x.Category).Include(x => x.Trainer).Where(Condition).ToListAsync();
            }

            return await db.Sessions.AsNoTracking().Include(x => x.Category).Include(x => x.Trainer).ToListAsync();
        }
    }
}
