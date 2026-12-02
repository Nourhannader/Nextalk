using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Search;
using nextalk.Core.Interfaces.Search;
using nextalk.Core.Interfaces.UnitOFWork;
using nextalk.Ef.Data;
using Microsoft.EntityFrameworkCore;

namespace nextalk.Ef.Search.Providers
{
    public class SqlMessageSearchIndex(IUnitOfWork unitOfWork) : IMessageSearchIndex
    {
        public Task DeleteAsync(Guid messageId)
        {
            // No separate index exists.
            // SearchAsync excludes deleted messages.
            return Task.CompletedTask;
        }

        public Task IndexAsync(MessageSearchDocument document)
        {
            // Message is already saved in SQL Server.
            // No separate search index needs updating.
            return Task.CompletedTask;
        }

        public async Task<PagedResultDto<MessageSearchResultDto>> SearchAsync( Guid userId,MessageSearchQuery request)
        {
            return await unitOfWork.Searches.SearchMessagesAsync(userId, request);
        }

        public Task UpdateContentAsync(Guid messageId, string content)
        {
            // Message content is already updated in SQL Server.
            return Task.CompletedTask;
        }
    }
}
