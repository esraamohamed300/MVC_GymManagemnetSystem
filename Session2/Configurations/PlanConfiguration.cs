using Microsoft.EntityFrameworkCore;
using Session2.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Session2.Configurations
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
