using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{



    public interface IPlanRepo : IMasterRepo<Plan> // Here IPlanRepo Has The 5 Orig Cruds Without Implementation
    {
        public Task<IEnumerable<Plan>> GetAllWithMembershipAsync(bool tracking = false);
    }
}
