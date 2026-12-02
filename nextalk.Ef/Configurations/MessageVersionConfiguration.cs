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
    public class MessageVersionConfiguration : IEntityTypeConfiguration<MessageVersion>
    {
        public void Configure( EntityTypeBuilder<MessageVersion> builder)
        {

            builder.Property(x => x.Content)
                .IsRequired();

            builder.Property(x => x.Version)
                .IsRequired();

            builder.HasOne(x => x.Message)
                .WithMany()
                .HasForeignKey(x => x.MessageId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new
            {
                x.MessageId,
                x.Version
            })
            .IsUnique();
        }
    }
}
