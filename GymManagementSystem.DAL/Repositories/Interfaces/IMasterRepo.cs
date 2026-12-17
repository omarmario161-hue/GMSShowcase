using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IMasterRepo<T> where T : BaseEntity , new()
    {
        public Task<IEnumerable<T>> GetAllAsync(bool tracking = false);
        public Task<IEnumerable<T>> GetAllAsync(Expression<Func<T,bool>> condition);

        public Task<T?> GetByIdAsync(int Id);
        public Task<T?> GetByConditionAsync(Expression<Func<T, bool>>? condition = null);

        public Task AddAsync(T item);

        public Task UpdateAsync(T item);

        public Task DeleteAsync(T item);
        public Task<int> CountAsync(Expression<Func<T, bool>> condition = null);
        public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> condition);
    }
}
