using Microsoft.EntityFrameworkCore;
using Session2.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Session2.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(t => t.CreatedAt)
                   .HasDefaultValueSql("Getdate()");

            base.Configure(builder);
        }
    }
}
