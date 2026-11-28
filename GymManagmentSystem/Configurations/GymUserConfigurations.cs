using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
  public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
  {
    public void Configure(EntityTypeBuilder<T> builder)
    {
      builder.Property(x => x.Name)
             .HasColumnType("varchar")
             .HasMaxLength(50);
      builder.Property(x => x.Phone)
             .HasColumnType("varchar")
             .HasMaxLength(11);
      builder.HasIndex(x => x.Email).IsUnique();
      builder.HasIndex(x => x.Phone).IsUnique();
      builder.ComplexProperty(x => x.Address);
      builder.ToTable(x =>
      {
        x.HasCheckConstraint("Email_formatCheck", "Email like '_%@_%._%'");
        x.HasCheckConstraint("Phone_FormatCheck", "Len(Phone) = 11 AND (Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%')");
      });
    }
  }
}
