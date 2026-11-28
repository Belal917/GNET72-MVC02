using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Configurations
{
  public class SessionConfiguration : IEntityTypeConfiguration<Session>
  {
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Session> builder)
    {
      builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
      builder.ToTable(x =>
      {
        x.HasCheckConstraint("Session_CapacityCheck", "Capacity BETWEEN 1 AND 25");
        x.HasCheckConstraint("Session_StartEndCheck", "EndDate > StartDate");
      });
      builder.HasOne(x => x.Trainer)
             .WithMany(x => x.Session)
             .OnDelete(DeleteBehavior.Restrict);
    }
  }
}
