using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nextalk.Core.Interfaces.Outbox
{
    public interface IOutboxProcessor
    {
        Task ProcessAsync( CancellationToken cancellationToken = default);
    }
}
