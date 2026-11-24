using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using chatbot.Core.Interfaces.Repositories;
using chatbot.Core.Models;
using chatbot.Ef.Data;
using Microsoft.EntityFrameworkCore;

namespace chatbot.Ef.Repositories
{
    public class SessionRepository(ApplicationDbContext context) : ISessionRepository
    {
        public async Task AddAsync(DeviceSession entity)
        {
            await context.Sessions.AddAsync(entity);
        }

        public async Task<int> DeleteExpiredSessionsAsync(DateTime cutoffDate)
        {
            return await context.Sessions
             .Where(x =>
                 (x.ExpiresAt != null && x.ExpiresAt < cutoffDate) ||
                 (x.RevokedAt != null && x.RevokedAt < cutoffDate))
             .ExecuteDeleteAsync();
        }

        public async Task<DeviceSession?> GetActiveDeviceSessionAsync(Guid userId, string deviceId)
        {
            var now = DateTime.UtcNow;

            return await context.Sessions
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId &&
                    x.DeviceId == deviceId &&
                    x.RevokedAt == null &&
                    (x.ExpiresAt == null || x.ExpiresAt > now));
        }

        public async Task<List<DeviceSession>> GetActiveDeviceSessionsAsync(Guid userId)
        {
            var now = DateTime.UtcNow;

            return await context.Sessions
                .Where(x =>
                    x.UserId == userId &&
                    x.RevokedAt == null &&
                    (x.ExpiresAt == null || x.ExpiresAt > now))
                .OrderByDescending(x => x.LastActivityAt)
                .ToListAsync();
        }

        public async Task<DeviceSession?> GetActiveSessionAsync(Guid sessionId, Guid userId)
        {
            var now = DateTime.UtcNow;

            return await context.Sessions
                .FirstOrDefaultAsync(x =>
                    x.Id == sessionId &&
                    x.UserId == userId &&
                    x.RevokedAt == null &&
                    (x.ExpiresAt == null || x.ExpiresAt > now));
        }

        public async Task<List<DeviceSession>> GetAllActiveSession()
        {
            var now = DateTime.UtcNow;

            return await context.Sessions
                .Where(x =>
                    x.RevokedAt == null &&
                    (x.ExpiresAt == null || x.ExpiresAt > now))
                .ToListAsync();
        }

        public async Task<List<DeviceSession>> GetAllActiveSession(Guid userId)
        {
            var now = DateTime.UtcNow;

            return await context.Sessions
                .Where(x =>
                    x.UserId == userId &&
                    x.RevokedAt == null &&
                    (x.ExpiresAt == null || x.ExpiresAt > now))
                .ToListAsync();
        }

        public async Task<List<DeviceSession>> GetAllRevokedSessionOlder(DateTime? cutoff)
        {
            if (cutoff == null)
                return new List<DeviceSession>();

            return await context.Sessions
                .Where(x =>
                    x.RevokedAt != null &&
                    x.RevokedAt < cutoff)
                .ToListAsync();
        }

        public async Task<DeviceSession?> GetById(Guid sessionId)
        {
            return await context.Sessions
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == sessionId);
        }

        public async Task<DeviceSession?> GetByIdAsync(Guid id)
        {
            return await context.Sessions
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<DeviceSession?> GetByIdWithRefreshTokensAsync(Guid sessionId)
        {
            return await context.Sessions
                .Include(x => x.RefreshTokens)
                .FirstOrDefaultAsync(x => x.Id == sessionId);
        }

        public async Task<DeviceSession?> GetDeviceSessionAsync(Guid sessionId)
        {
            return await context.Sessions
            .FirstOrDefaultAsync(x => x.Id == sessionId);
        }

        public async Task<DeviceSession?> GetDeviceSessionWithTokensAsync(Guid sessionId)
        {
            return await context.Sessions
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.Id == sessionId);
        }

        public async Task<DeviceSession?> GetDeviceSessionWithUserAsync(Guid sessionId)
        {
            return await context.Sessions
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == sessionId);
        }

        public  void RemoveRange(List<DeviceSession> sessions)
        {
             context.Sessions.RemoveRange(sessions);
        }

        public void Update(DeviceSession entity)
        {
            context.Sessions.Update(entity);
        }
    }
}
