using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Session2.Entities;


namespace Session2.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(u => u.Phone)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Phone).IsUnique();

            builder.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Email", "Email Like '_%@_%._%'");

                table.HasCheckConstraint("CK_Phone", "Len(Phone) = 11 and (Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%') ");
            });

            builder.ComplexProperty(u => u.Address);

        }
    }
}
