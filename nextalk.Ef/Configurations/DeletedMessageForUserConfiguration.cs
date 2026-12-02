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
    public class DeletedMessageForUserConfiguration : IEntityTypeConfiguration<DeletedMessageForUser>
    {
        public void Configure(EntityTypeBuilder<DeletedMessageForUser> builder)
        {
            

            // Relationships
            builder.HasOne(x => x.User)
                .WithMany(x=> x.DeletedMessages)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //indexes
            builder.HasIndex(x =>
            new
            {
                x.MessageId,
                x.UserId
            }).IsUnique();
        }
    }
}
