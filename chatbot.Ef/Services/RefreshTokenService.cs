using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using chatbot.Core.DTOs;
using chatbot.Core.Interfaces.Services;
using chatbot.Core.Interfaces.UnitOFWork;
using chatbot.Core.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace chatbot.Ef.Services
{
    public class RefreshTokenService(IUnitOfWork unitOfWork,ITokenHashService tokenHash,IJwtService jwt
        ,TimeProvider timeProvider) : IRefreshTokenService
    {
       
        public async Task<RefreshTokenResultDto> RefreshAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new UnauthorizedAccessException("Refresh token is required.");

            var tokens = await unitOfWork.RefreshTokens.GetAllActiveAsync();

            var now = timeProvider.GetUtcNow().UtcDateTime;

            RefreshToken? storedToken = null;

            foreach (var item in tokens)
            {
                if (tokenHash.Verify(refreshToken, item.TokenHash))
                {
                    storedToken = item;
                    break;
                }
            }

            if (storedToken == null)
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            var session = storedToken.DeviceSession;
            if (!session.IsActive)
                throw new UnauthorizedAccessException("Device session is revoked or expired.");

            // 1. Revoke old refresh token
            storedToken.RevokedAt = now;
            storedToken.UsedAt = now;

            //2. generate new refreshtoken
            var newRefreshToken = jwt.GenerateRefreshToken();

            var newToken = new RefreshToken
            {
                DeviceSessionId = session.Id,
                TokenHash = tokenHash.Hash(newRefreshToken),
                CreatedAt = now,
                ExpiresAt = now.AddDays(7)
            };

            // 3. Add new refresh token
            await unitOfWork.RefreshTokens.AddAsync(newToken);

            // 4. Update device activity
            session.LastActivityAt = now;

            // 5. Generate new access token
            var accessToken = await jwt.GenerateAccessTokenAsync(session.User);

            // 6. Save changes
            await unitOfWork.SaveChangesAsync();

            return new RefreshTokenResultDto
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = now.AddMinutes(15)
            };

        }

        public async Task RevokeAllAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID is required.", nameof(userId));

            var sessions = await unitOfWork.Sessions
                .GetAllActiveSession(userId);

            var now = timeProvider.GetUtcNow().UtcDateTime;

            foreach (var session in sessions)
            {
                session.RevokedAt = now;

                foreach (var token in session.RefreshTokens
                             .Where(x => x.RevokedAt == null))
                {
                    token.RevokedAt = now;
                }
            }

            await unitOfWork.SaveChangesAsync();
        }

        public async Task RevokeAsync(Guid sessionId)
        {
            if (sessionId == Guid.Empty)
                throw new ArgumentException("Session ID is required.");

            var session = await unitOfWork.Sessions.GetByIdWithRefreshTokensAsync(sessionId);

            if (session == null)
                return;

            var activeTokens = session.RefreshTokens
                .Where(x => x.RevokedAt == null)
                .ToList();

            if (session.RevokedAt != null && activeTokens.Count == 0) 
                return;

            var now = timeProvider.GetUtcNow().UtcDateTime;

            session.RevokedAt ??= now;

            foreach (var token in activeTokens)
            {
                token.RevokedAt = now;
            }

            await unitOfWork.SaveChangesAsync();
        }
    }
}
