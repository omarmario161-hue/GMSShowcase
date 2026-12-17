using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Numerics;
using System.Reflection;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Classes
{

    public class MasterRepo<T> : IMasterRepo<T> where T : BaseEntity, new()
    {
        #region Dependency Injection
        protected readonly GymDbContext db; // Dependancy Injection

        public MasterRepo(GymDbContext Db)
        {
            db = Db; // Dependancy Injection / Until this point the CLR still won't do it for you -> Add the service in program
        }
       #endregion

        public async Task AddAsync(T item)
        {
            await db.Set<T>().AddAsync(item);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> condition = null)
        {
            if(condition == null)
            {
               return await db.Set<T>().AsNoTracking().CountAsync();
            }
            else
            {
              return  await db.Set<T>().AsNoTracking().CountAsync(condition);
            }
        }

        public async Task DeleteAsync(T item)
        {
            db.Set<T>().Remove(item);
        }

        public async Task<IEnumerable<T>> GetAllAsync(bool tracking = false)
        {
            if (tracking)
            {
                return await db.Set<T>().ToListAsync();
            }

            else
            {
                return await db.Set<T>().AsNoTracking().ToListAsync();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> condition)
        {
            if (condition != null)
                return await db.Set<T>().AsNoTracking().Where(condition).ToListAsync();
            return await db.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int Id)
        {
            return await db.Set<T>().FindAsync(Id);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T,bool>> condition)
        {
            return await db.Set<T>().FirstOrDefaultAsync(condition);
        }

        public async Task UpdateAsync(T item)
        {
            db.Set<T>().Update(item);
        }

        public async Task<T?> GetByConditionAsync(Expression<Func<T, bool>>? condition = null)
        {
            if (condition != null)
                return db.Set<T>().Where(condition).FirstOrDefault();
            return db.Set<T>().FirstOrDefault();
        }
    }
}
