using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
  public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
  {
    public void Configure(EntityTypeBuilder<MemberShip> builder)
    {
      builder.HasKey(x => x.Id);
      builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
      builder.HasOne(Ms => Ms.Plans)
             .WithMany(P => P.PlansSubscriptions)
             .HasForeignKey(Ms => Ms.PlansId)
             .OnDelete(DeleteBehavior.Restrict);

      builder.HasOne(Ms => Ms.Member)
             .WithMany(P => P.MemberSubscription)
             .HasForeignKey(Ms => Ms.MemberId)
             .OnDelete(DeleteBehavior.Restrict);

      builder.Ignore(X => X.Status);
    }
  }
}
