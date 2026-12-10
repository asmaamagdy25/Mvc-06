using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(S => S.Description).HasMaxLength(200).IsRequired();
            builder.HasOne(S => S.Trainer).WithMany().HasForeignKey(S => S.TrainerId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
