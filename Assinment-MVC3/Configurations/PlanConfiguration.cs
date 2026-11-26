using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assinment_MVC3.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("Plans", table =>
            {
                table.HasCheckConstraint("CK_Plan_DurationDays", "[DurationDays] BETWEEN 1 AND 365");
            });

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).UseIdentityColumn(1, 1);

            builder.Property(p => p.Name).IsRequired();
            builder.Property(p => p.Description).IsRequired();

            builder.Property(p => p.Price)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.IsActive).IsRequired();

            builder.Property(p => p.CreatedAt)
                   .HasDefaultValueSql("GETDATE()")
                   .ValueGeneratedOnAdd();

            builder.Property(p => p.UpdatedAt)
                   .HasDefaultValueSql("GETDATE()")
                   .ValueGeneratedOnAdd();

            var createdAt = new DateTime(2026, 1, 15);
            builder.HasData(
                new Plan
                {
                    Id = 1,
                    Name = "Basic Plan",
                    Description = "Access to gym equipment during staffed hours",
                    DurationDays = 30,
                    Price = 300m,
                    IsActive = true,
                    CreatedAt = createdAt,
                    UpdatedAt = createdAt
                },
                new Plan
                {
                    Id = 2,
                    Name = "Standard Plan",
                    Description = "Includes gym equipment and 2 group classes per week",
                    DurationDays = 60,
                    Price = 500m,
                    IsActive = false,
                    CreatedAt = createdAt,
                    UpdatedAt = createdAt
                },
                new Plan
                {
                    Id = 3,
                    Name = "Premium Plan",
                    Description = "Unlimited access to equipment, classes, and sauna",
                    DurationDays = 90,
                    Price = 900m,
                    IsActive = true,
                    CreatedAt = createdAt,
                    UpdatedAt = createdAt
                },
                new Plan
                {
                    Id = 4,
                    Name = "Annual Plan",
                    Description = "Full year access with personal trainer sessions",
                    DurationDays = 365,
                    Price = 3000m,
                    IsActive = true,
                    CreatedAt = createdAt,
                    UpdatedAt = createdAt
                });
        }
    }
}
