using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Configurations
{
    internal class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            // builder.Ignore(x => x.Id); FOR MOSTAFA MADE ID IN BASEENTITY AND NOW HE WANTED TO MAKE COMPOSITE KEY AND IGNORE THE PK FROM BASEENTITY!!! I DIDN'T DO IT LIKE THAT
            builder.Ignore(x => x.Status); // Derived attributes for developement not in DB equivalent of [not mapped] DA
            builder.Ignore(x => x.IsActive); // Derived attributes for developement not in DB equivalent of [not mapped] DA

            builder.Property(x => x.CreatedAt).HasColumnName("StartDate").HasDefaultValueSql("GetDate()");
            builder.HasKey(x => new { x.MemberId, x.PlanId });
        }
    }
}
