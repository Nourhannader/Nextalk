using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Models;
using nextalk.Ef.Data;
using Microsoft.EntityFrameworkCore;

namespace nextalk.Ef.Repositories
{
    public class MessageVersionRepository(ApplicationDbContext context) : IMessageVersionRepository
    {
        public async Task AddAsync(MessageVersion version)
        {
           await context.AddAsync(version);
        }

        public async Task<List<MessageVersion>> GetByMessageIdAsync(Guid messageId)
        {
            return await context.MessageVersions.
                AsNoTracking()
                .Where(x => x.MessageId == messageId)
                .ToListAsync();
        }
    }
}
