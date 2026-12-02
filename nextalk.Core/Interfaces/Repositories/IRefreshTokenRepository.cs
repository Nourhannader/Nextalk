using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IRefreshTokenRepository : IBaseRepository<RefreshToken,Guid>
    {
        Task<RefreshToken?> GetByHashAsync(string tokenHash);

        Task<RefreshToken?> GetByHashWithSessionAsync( string tokenHash);
        Task<RefreshToken?> GetByIdWithSessionAsync(Guid id);

        Task<List<RefreshToken>> GetAllActiveAsync();

        Task<List<RefreshToken>> GetBySessionIdAsync(Guid sessionId);

        Task<List<RefreshToken>> GetActiveByUserIdAsync(Guid userId);

        Task<List<RefreshToken>> GetActiveBySessionIdAsync(Guid sessionId);

        Task RevokeAllBySessionIdAsync(Guid sessionId, DateTime revokedAt,string? ipAddress);
    }
}
