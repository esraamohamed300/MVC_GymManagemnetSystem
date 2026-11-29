using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace MVC.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.CreatedAt)
                   .HasDefaultValueSql("Getdate()");

            builder.ToTable(table =>
            {
                table.HasCheckConstraint("CK_DurationDays","DurationDays Between 1 And 365");
            });
        }
    }
}
