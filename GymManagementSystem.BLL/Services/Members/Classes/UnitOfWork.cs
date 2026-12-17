using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext db;
        private readonly Dictionary<string, object> Repos = [];

        public IMemberRepo Mrepo {get;}

        public IPlanRepo Prepo {get;}

        public ISessionRepo Srepo {get;}
        public IMembershipRepo MSrepo {get;}
        public IBookingRepo Brepo { get; }

        public UnitOfWork(GymDbContext Db, IMemberRepo mrepo, 
            IPlanRepo prepo, ISessionRepo srepo, 
            IMembershipRepo msRepo, IBookingRepo brepo)
        {
            db = Db;
            Mrepo = mrepo;
            Prepo = prepo;
            Srepo = srepo;
            MSrepo = msRepo;
            Brepo = brepo;

        }
        public IMasterRepo<TE> GetRepo<TE>() where TE : BaseEntity, new()
        {
            var type = typeof(TE).Name; // For The String In Dictionaire
            if(!string.IsNullOrEmpty(type) && Repos.TryGetValue(type, out object value))
            {
                return (MasterRepo<TE>)Repos[type];
            }

            var repo = new MasterRepo<TE>(db);

            Repos[type] = repo;

            return repo;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await db.SaveChangesAsync();
        }
    }
}
