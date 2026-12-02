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
    public class MessageReactionConfiguration : IEntityTypeConfiguration<MessageReaction>
    {
        public void Configure(EntityTypeBuilder<MessageReaction> builder)
        {
            builder.Property(x => x.ReactionType)
                .HasConversion<int>();

            // Relationships

            builder.HasOne(x => x.User)
                .WithMany(x=> x.MessageReactions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Message)
                .WithMany(m => m.Reactions)
                .HasForeignKey(x => x.MessageId)
                .OnDelete(DeleteBehavior.NoAction);


            // Indexes
            builder.HasIndex(x =>
                new
                {
                    x.MessageId,
                    x.UserId
                })
                .IsUnique();

            
        }
    }
    
}
