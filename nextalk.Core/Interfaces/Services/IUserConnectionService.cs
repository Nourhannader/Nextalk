using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.UserConnection;
using nextalk.Core.Enums;
using nextalk.Core.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace nextalk.Core.Interfaces.Services
{
    public interface IUserConnectionService
    {
        Task<bool> IsOnlineAsync(Guid userId);

        Task AddConnectionAsync(Guid userId, string connectionId, Guid? userDeviceId);

        Task DisconnectAsync(string connectionId);

        Task<UserConnectionDto?> GetByConnectionIdAsync(string connectionId);
        public Task<UserConnectionStatusDto> GetOnlineStatusAsync(Guid userId);
    }
}
