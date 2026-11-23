using Microsoft.EntityFrameworkCore;
using Session2.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Session2.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(m => m.CreatedAt)
                   .HasDefaultValueSql("Getdate()");

            builder.HasOne(m => m.Plan)
                   .WithMany(p => p.Memberships)
                    .HasForeignKey(m => m.PlanId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
