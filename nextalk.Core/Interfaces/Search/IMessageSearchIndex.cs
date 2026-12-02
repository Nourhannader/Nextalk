using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Search;


namespace nextalk.Core.Interfaces.Search
{
    public interface IMessageSearchIndex
    {
        Task IndexAsync( MessageSearchDocument document);

        Task UpdateContentAsync(Guid messageId, string content);

        Task DeleteAsync( Guid messageId);

        Task<PagedResultDto<MessageSearchResultDto>> SearchAsync(Guid userId, MessageSearchQuery query);
    }
}
