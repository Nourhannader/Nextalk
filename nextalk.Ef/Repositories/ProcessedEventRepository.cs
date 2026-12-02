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
    public sealed class ProcessedEventRepository(ApplicationDbContext context) : IProcessedEventRepository
    {
        

        public Task<bool> ExistsAsync(Guid eventId,string handlerName,CancellationToken cancellationToken = default)
        {
            return context.ProcessedEvents
                .AsNoTracking()
                .AnyAsync(
                    x =>
                        x.EventId == eventId &&
                        x.HandlerName == handlerName,
                    cancellationToken);
        }

        public async Task AddAsync(ProcessedEvent processedEvent,CancellationToken cancellationToken = default)
        {
            await context.ProcessedEvents.AddAsync( processedEvent,cancellationToken);
        }
    }
}
