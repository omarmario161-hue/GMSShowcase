using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface ISessionRepo
    {
        public Task<IEnumerable<Session>> GetSessionWithTrainerAndCategoryAsync(Expression<Func<Session,bool>>? Condition);

        public Task<int> GetCountOfBookedSlots(int SessionId);

        public Task<Session> GetSessionByIdAsync(int SessionId);
        public Task<Session> GetSessionByIdWithoutIncludeAsync(int SessionId);
    }
}
