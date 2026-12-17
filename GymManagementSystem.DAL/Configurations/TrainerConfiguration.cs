using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Configurations
{
    internal class TrainerConfiguration : GymUserConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreatedAt).HasColumnName("HiredDate").HasDefaultValueSql("GetDate()");
            base.Configure(builder); // We are Adding to the original configuration, so we need to specify that old one "Configure" will not be thrown against the Addition
        }
    }
}
