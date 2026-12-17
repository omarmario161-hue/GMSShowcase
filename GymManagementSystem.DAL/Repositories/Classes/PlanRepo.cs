using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class PlanRepo : MasterRepo<Plan> , IPlanRepo // Inherit From MasterRepo To Inherit The Implementation Of IPlanRepo That has all 5 and +
    {
        //private readonly GymDbContext db; // Dependancy Injection

        public PlanRepo(GymDbContext Db) : base(Db)
        {
            //db = Db; // Dependancy Injection / Until this point the CLR still won't do it for you -> Add the service in program
        }


        public async Task<IEnumerable<Plan>> GetAllWithMembershipAsync(bool tracking = false)
        {
            if (tracking)
            {
                return await db.Plans.Include(x => x.Memberships).ToListAsync();
            }

            else
            {
                return await db.Plans.AsNoTracking().Include(x => x.Memberships).ToListAsync();
            }
        }
    }
    }
