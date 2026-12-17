using GymManagementSystem.DAL.Configurations;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace GymManagementSystem.DAL.Contexts
{
    public class GymDbContext : IdentityDbContext<ApplicationUser> // Watch Here For Identity Changes
    {

        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) // Options Here Is Connection String
        { 
            
        }

        /* Connection String In AppSettings.json*/

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Watch Here For Identity Changes
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); // Or From Assembly

            modelBuilder.Entity<ApplicationUser>(eb =>
            {
                eb.Property(x => x.FirstName).HasColumnType("varchar").HasMaxLength(50);
                eb.Property(x => x.LastName).HasColumnType("varchar").HasMaxLength(50);
            });
        }

        public DbSet<Plan> Plans { get; set; }  //Rare cases you might work on projects that doesn't use Dbsets so keep ".Set" in mind.

        public DbSet<Session> Sessions { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Member> Members { get; set; }

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet<HealthRecord> HealthRecords { get; set; }

        public DbSet<MemberSession> MemberSessions { get; set; }

        public DbSet<Membership> Memberships { get; set; }
    }

}