using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Services
{
    public interface IBlockService
    {
        Task BlockAsync(Guid blockerId, Guid blockedUserId);

        Task UnblockAsync(Guid blockerId, Guid blockedUserId);

        Task<bool> IsBlockedAsync(Guid userId, Guid otherUserId);

        Task<List<UserDto>> GetBlockedUsersAsync(Guid userId);
    }
}
