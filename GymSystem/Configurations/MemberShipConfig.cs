using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class MemberShipConfig : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.HasOne(m => m.Member).WithMany(ms => ms.MemberShips).HasForeignKey(m => m.MemberId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(m => m.Plan).WithMany(ms => ms.MemberShips).HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
