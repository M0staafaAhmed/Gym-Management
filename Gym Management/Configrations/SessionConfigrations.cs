using Gym_Management.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management.Configrations
{
    public class SessionConfigrations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.ToTable(TB =>
            {
               TB.HasCheckConstraint("CK_SESSION_STARTTIME", "StartDate < EndDate");
               TB.HasCheckConstraint("CK_CAPACITY", "Capacity BETWEEN 1 AND 25");
            });
        }
    }
}
