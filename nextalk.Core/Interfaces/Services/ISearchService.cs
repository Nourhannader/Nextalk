using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Search;
using Microsoft.VisualBasic.FileIO;

namespace nextalk.Core.Interfaces.Services
{
    public interface ISearchService
    {
        Task<PagedResultDto<SearchResultDto>> SearchAsync(Guid userId, SearchRequestDto request);
    }
}
