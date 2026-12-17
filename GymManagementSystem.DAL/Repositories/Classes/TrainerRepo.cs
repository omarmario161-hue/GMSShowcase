using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class TrainerRepo : MasterRepo<Trainer>, ITrainerRepo
    {
        public TrainerRepo(GymDbContext Db) : base(Db)
        {
        }

        public async Task<IEnumerable<string>> GetAllTrainerNames()
        {
            return await db.Trainers.Select(x => x.Name).ToListAsync();
        }
    }
}
