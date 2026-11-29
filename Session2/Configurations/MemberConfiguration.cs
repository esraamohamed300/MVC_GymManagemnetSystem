using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC.Configurations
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
