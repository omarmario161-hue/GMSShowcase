using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Configurations
{
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.CategoryName).HasColumnType("nvarchar").HasMaxLength(30);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.HasData(new Category() { Id = 1, CategoryName = "Strength" },
                            new Category() { Id = 2, CategoryName = "Cardio" },
                            new Category() { Id = 3, CategoryName = "Yoga" },
                            new Category() { Id = 4, CategoryName = "Boxing" },   // DATA SEEDING
                            new Category() { Id = 5, CategoryName = "Crossfit" },
                            new Category() { Id = 6, CategoryName = "GeneralFitness"});
        }
    }
}
