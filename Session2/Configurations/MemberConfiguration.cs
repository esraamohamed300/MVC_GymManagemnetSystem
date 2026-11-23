using Microsoft.EntityFrameworkCore;
using Session2.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Session2.Configurations
{
    public class MemberConfiguration : GymUserConfiguration<Member>, IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.CreatedAt)
                   .HasColumnName("JoinDate")
                   .HasDefaultValueSql("Getdate()");

            base.Configure(builder);
        }
    }
}
