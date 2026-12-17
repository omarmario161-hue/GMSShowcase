using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Configurations
{
    internal class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("CapacityCheck",
                    "Capacity Between 1 and 25");
            });

            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("EndDateCheck",
                    "EndDate > StartDate");
            });
        }
    }
}
