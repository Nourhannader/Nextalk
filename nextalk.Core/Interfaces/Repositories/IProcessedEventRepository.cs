using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IProcessedEventRepository
    {
        Task<bool> ExistsAsync(Guid eventId,string handlerName, CancellationToken cancellationToken = default);

        Task AddAsync(ProcessedEvent processedEvent,CancellationToken cancellationToken = default);
    }
}
