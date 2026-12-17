using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface ITrainerRepo : IMasterRepo<Trainer>
    {
        public Task<IEnumerable<string>> GetAllTrainerNames();
    }
}
