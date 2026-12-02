using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace nextalk.Ef.Configurations
{
    public class RefreshTokenConfiguration :IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.Property(x => x.TokenHash)
             .IsRequired()
             .HasMaxLength(500);

            builder.HasIndex(x => x.TokenHash)
                .IsUnique();

            builder.Property(x => x.CreatedAt)
            .IsRequired();

            builder.Property(x => x.ExpiresAt)
                .IsRequired();

            // Relationships
            builder.HasOne(x => x.DeviceSession)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.DeviceSessionId)
            .OnDelete(DeleteBehavior.NoAction);

            // Indexes
            builder.HasIndex(x => new
            {
                x.DeviceSessionId,
                x.RevokedAt,
                x.ExpiresAt
            });
        }
    }
}
