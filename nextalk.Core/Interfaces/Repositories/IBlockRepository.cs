using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IBlockRepository:IBaseRepository<BlockList,Guid>
    {
        Task<BlockList?> GetAsync(Guid blockerId, Guid blockedUserId);
        Task<bool> IsBlockedAsync(Guid userId, Guid otherUserId);
        Task<bool> CheckFoundOrNot(Guid userId, Guid blockedUserId);    
        Task<List<UserDto>> GetBlockedUsersAsync(Guid blockerId);
        Task RemoveAsync(BlockList block);
    }
}
