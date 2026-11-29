using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace MVC.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt)
            .HasDefaultValueSql("Getdate()");

            builder.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Capacity", "Capacity Between 1 And 25");

                table.HasCheckConstraint("CK_Dates","EndDate > StartDate");
            });
        }
    }
}
