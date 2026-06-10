using GymManagementSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.DAL.Data.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name)
                .HasColumnType("nvarchar")
                .HasMaxLength(50);

            builder.Property(p => p.Description)
                .HasMaxLength(200);

            builder.Property(p=>p.Price)
                .HasPrecision(18,2);

            builder.Property(p=>p.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_Plan_DurationDays", "[DurationDays] Between 1 and 365");
            });

            builder.HasData(
                new Plan()
                {
                    Id = 1,
                    Name = "Basic Plan",
                    Description = "Access to gym facilities during staffed hours.",
                    Price = 300m,
                    DurationDays = 30,
                    IsActive = true
                },
                new Plan()
                {
                    Id = 2,
                    Name = "Premium Plan",
                    Description = "Access to all gym facilities and classes.",
                    Price = 900m,
                    DurationDays = 90,
                    IsActive = true
                }
                );
              
        }
    }
}
