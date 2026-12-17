using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Configurations
{
    internal class MemberSessionConfigurations : IEntityTypeConfiguration<MemberSession>
    {
        public void Configure(EntityTypeBuilder<MemberSession> builder)
        {
            // builder.Ignore(x => x.Id); FOR MOSTAFA MADE ID IN BASEENTITY AND NOW HE WANTED TO MAKE COMPOSITE KEY AND IGNORE THE PK FROM BASEENTITY!!! I DIDN'T DO IT LIKE THAT
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.HasKey(x => new {x.MemberId, x.SessionId});
        }
    }
}
