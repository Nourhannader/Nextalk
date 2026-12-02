using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Models;
using nextalk.Ef.Data;
using Microsoft.EntityFrameworkCore;

namespace nextalk.Ef.Repositories
{
    public sealed class RefreshTokenRepository(ApplicationDbContext context) : IRefreshTokenRepository
    {
        public async Task AddAsync(RefreshToken entity)
        {
           await context.RefreshTokens.AddAsync(entity);
        }

        public async Task<List<RefreshToken>> GetActiveByUserIdAsync(Guid userId)
        {
            var now = DateTime.UtcNow;

            return await context.RefreshTokens
                .Where(x =>
                    x.DeviceSession.UserId == userId &&
                    x.RevokedAt == null &&
                    x.ExpiresAt > now &&
                    x.DeviceSession.RevokedAt == null)
                .ToListAsync();
        }

        public async Task<List<RefreshToken>> GetAllActiveAsync()
        {
            var now = DateTime.UtcNow;

            return await context.RefreshTokens
                .Include(x => x.DeviceSession)
                    .ThenInclude(x => x.User)
                .Where(x =>
                    x.RevokedAt == null &&
                    x.ExpiresAt > now &&
                    x.DeviceSession.RevokedAt == null &&
                    (x.DeviceSession.ExpiresAt == null ||
                     x.DeviceSession.ExpiresAt > now))
                .ToListAsync();
        }

        public async Task<List<RefreshToken>> GetActiveBySessionIdAsync(Guid sessionId)
        {
            var now = DateTime.UtcNow;

            return await context.RefreshTokens
                .Where(x =>
                    x.DeviceSessionId == sessionId &&
                    x.RevokedAt == null &&
                    x.ExpiresAt > now)
                .ToListAsync();
        }
        public async Task<RefreshToken?> GetByHashAsync(string tokenHash)
        {
            return await context.RefreshTokens
            .Include(x => x.DeviceSession)
                .ThenInclude(x => x.User)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash);
        }

        public async Task<RefreshToken?> GetByHashWithSessionAsync(string tokenHash)
        {
            return await context.RefreshTokens
            .Include(x => x.DeviceSession)
                .ThenInclude(x => x.User)
            .FirstOrDefaultAsync(x =>
                x.TokenHash == tokenHash);
        }

        public async Task<RefreshToken?> GetByIdAsync(Guid id)
        {
            return await context.RefreshTokens
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<RefreshToken?> GetByIdWithSessionAsync(Guid id)
        {
            return await context.RefreshTokens
           .Include(x => x.DeviceSession)
               .ThenInclude(x => x.User)
           .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<RefreshToken>> GetBySessionIdAsync(Guid sessionId)
        {
            return await context.RefreshTokens
            .Where(x => x.DeviceSessionId == sessionId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
        }

        public async Task RevokeAllBySessionIdAsync(Guid sessionId, DateTime revokedAt, string? ipAddress)
        {
            var tokens = await context.RefreshTokens
            .Where(x =>
                x.DeviceSessionId == sessionId &&
                x.RevokedAt == null)
            .ToListAsync();

            foreach (var token in tokens)
            {
                token.RevokedAt = revokedAt;
                token.RevokedByIp = ipAddress;
            }
        }

        public void Update(RefreshToken entity)
        {
            context.RefreshTokens.Update(entity);
        }
    }
}
