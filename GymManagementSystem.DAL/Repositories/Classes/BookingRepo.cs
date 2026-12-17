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
    public class BookingRepo : MasterRepo<MemberSession>, IBookingRepo
    {
        public BookingRepo(GymDbContext Db) : base(Db)
        {
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberSession, bool>> condition)
        {
            return await db.MemberSessions.AnyAsync(condition);
        }

        public async Task<IEnumerable<MemberSession>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var booking = await db.MemberSessions.AsNoTracking().Include(b => b.Member).Where(b => b.SessionId == sessionId).ToListAsync();

            return booking;
        }
    }
}
