using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Configurations
{
  public class PlansConfigurations : IEntityTypeConfiguration<Plans>
  {
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Plans> builder)
    {
      //builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
      //builder.ToTable(x =>
      //{
       // x.HasCheckConstraint("Plans_DurationDayCheck", "DurationDays BETWEEN 1 AND 365");
      //});
    }
  }
}
