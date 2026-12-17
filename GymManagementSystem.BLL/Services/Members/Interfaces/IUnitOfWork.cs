using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.Interfaces
{
    public interface IUnitOfWork
    {
        public IMemberRepo Mrepo {get;}

        public IPlanRepo Prepo {get;}

        public ISessionRepo Srepo {get;}
        public IMembershipRepo MSrepo {get;}
        public IBookingRepo Brepo { get; }

        IMasterRepo<TE> GetRepo<TE>() where TE : BaseEntity , new();

        Task<int> SaveChangesAsync();
    }
}
