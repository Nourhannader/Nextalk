using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace nextalk.Ef.Configurations
{
    public class DeviceSessionConfiguration : IEntityTypeConfiguration<DeviceSession>
    {
        public void Configure(EntityTypeBuilder<DeviceSession> builder)
        {

            builder.Property(x => x.DeviceId)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.DeviceName)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.RefreshTokens)
                .WithOne(x => x.DeviceSession)
                .HasForeignKey(x => x.DeviceSessionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new
            {
                x.UserId,
                x.DeviceId
            });
        }
    }
}
