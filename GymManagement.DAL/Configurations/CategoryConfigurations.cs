using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.DAL.Configurations;

public class CategoryConfigurations : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.CategoryName).HasMaxLength(20).IsRequired();
        builder.HasData(
            new Category { Id = 1, CategoryName = "Cardio" },
            new Category { Id = 2, CategoryName = "Strength" },
            new Category { Id = 3, CategoryName = "Yoga" },
            new Category { Id = 4, CategoryName = "Boxing" },
            new Category { Id = 5, CategoryName = "CrossFit" });
    }
}
