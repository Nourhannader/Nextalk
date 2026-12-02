using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public  interface ISessionRepository : IBaseRepository<DeviceSession, Guid>
    {
        Task<DeviceSession?> GetActiveSessionAsync(Guid sessionId, Guid userId);

        Task<List<DeviceSession>> GetAllActiveSession();

        Task<List<DeviceSession>> GetAllActiveSession(Guid userId);

        Task<List<DeviceSession>> GetAllRevokedSessionOlder(DateTime? cutoff);

        void RemoveRange(List<DeviceSession> sessions);

        Task<int> DeleteExpiredSessionsAsync(DateTime cutoffDate);

        Task<DeviceSession?> GetDeviceSessionAsync(Guid sessionId);

        Task<DeviceSession?> GetByIdWithRefreshTokensAsync(Guid sessionId);

        Task<DeviceSession?> GetDeviceSessionWithTokensAsync( Guid sessionId);

        Task<DeviceSession?> GetActiveDeviceSessionAsync( Guid userId, string deviceId);

        Task<List<DeviceSession>> GetActiveDeviceSessionsAsync( Guid userId);

        Task<DeviceSession?> GetDeviceSessionWithUserAsync( Guid sessionId);
    }
}
