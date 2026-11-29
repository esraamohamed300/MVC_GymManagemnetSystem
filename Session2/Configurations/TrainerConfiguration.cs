using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace MVC.Configurations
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
