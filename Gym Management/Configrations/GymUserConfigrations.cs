using Gym_Management.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management.Configrations
{
    public class GymUserConfigrations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(u => u.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.Property(u => u.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.HasIndex(u => u.Phone)
                .IsUnique();

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_GYMUSER_EMAIL", "Email LIKE '_%@_%._%'");
                TB.HasCheckConstraint("CK_GYMUSER_PHONE", "Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%' AND LEN(Phone) = 11");
            });

            builder.ComplexProperty(u => u.Address);
        }
    }
}
