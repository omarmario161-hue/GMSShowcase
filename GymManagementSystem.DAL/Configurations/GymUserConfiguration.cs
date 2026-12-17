using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GymManagementSystem.DAL.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser, new()
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x=> x.Name).HasColumnType("nvarchar").HasMaxLength(50);
            builder.Property(x => x.Email).HasColumnType("nvarchar").HasMaxLength(100);
            builder.HasIndex(x => x.Email).IsUnique(); // For Unique Constraint
            builder.HasIndex(x => x.Phone).IsUnique(); //For Unique Constraint
            builder.ToTable(tb => tb.HasCheckConstraint("EmailCheck", "Email Like '_%@_%._%'")); //Putting Check Constraint On Email Format In SQL
            builder.ToTable(tb => tb.HasCheckConstraint("PhoneCheck", "Phone Like '010%' or Phone Like '011%' or phone like '012%' or phone like '015%'")); //Putting Check Constraint On Phone Format In SQL
            //builder.OwnsOne(x => x.Address, address =>
            //{
            //    address.Property(x => x.Street)
            //        .HasColumnName("Street")
            //        .HasColumnType("varchar")
            //        .HasMaxLength(30);

            //    address.Property(x => x.City)
            //        .HasColumnName("City")
            //        .HasColumnType("varchar")
            //        .HasMaxLength(30);

            //    address.Property(x => x.BuildingNumber)
            //        .HasColumnName("BuildingNumber")
            //        .HasColumnType("varchar")
            //        .HasMaxLength(10);
            //});
        }
    }
}
