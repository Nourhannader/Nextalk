using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IMessageVersionRepository
    {
            Task AddAsync(MessageVersion version);

            Task<List<MessageVersion>> GetByMessageIdAsync( Guid messageId);
        
    }
}
