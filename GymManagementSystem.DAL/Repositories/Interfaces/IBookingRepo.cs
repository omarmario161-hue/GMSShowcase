using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Classes;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IBookingRepo : IMasterRepo<MemberSession>
    {
        public Task<IEnumerable<MemberSession>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default);
        public Task<bool> AnyAsync(Expression<Func<MemberSession, bool>> condition);

    }
}
