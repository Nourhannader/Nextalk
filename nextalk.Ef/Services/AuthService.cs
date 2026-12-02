using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Auth;
using nextalk.Core.Enums;
using nextalk.Core.Exceptions;
using nextalk.Core.Helper;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;
using nextalk.Core.Interfaces.Validators;
using nextalk.Core.Models;
using nextalk.Ef.Repositories;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Options;

namespace nextalk.Ef.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly JwtSettings jwt;
        private readonly IJwtService jwtService;
        private readonly ITokenHashService hashService;
        private readonly IStorageService storageService;
        private readonly IFileValidationService fileValidation;
        public AuthService(IUnitOfWork unitOfWork,
            IOptions<JwtSettings> jwt,IJwtService jwtService, ITokenHashService hashService, IStorageService storageService,IFileValidationService fileValidation)
        {
            this.unitOfWork = unitOfWork;
            this.jwt = jwt.Value;
            this.jwtService = jwtService;
            this.hashService = hashService;
            this.storageService = storageService;
            this.fileValidation = fileValidation;
        }

        private DeviceSession CreateDeviceSession(ApplicationUser user, string deviceId, string? deviceName,DeviceType deviceType, string? ipAddress)
        {
            var now = DateTime.UtcNow;

            return new DeviceSession
            {
                Id = Guid.NewGuid(),

                UserId = user.Id,

                DeviceId = deviceId,

                DeviceName = deviceName ?? "Unknown Device",

                DeviceType = deviceType,

                IpAddress = ipAddress,

                CreatedAt = now,

                LastActivityAt = now,

                ExpiresAt = now.AddDays(jwt.RefreshTokenExpirationDays)
            };
        }
       
        private async Task RevokeDeviceSessionAsync(DeviceSession session, string? ipAddress)
        {
            var now = DateTime.UtcNow;

            session.RevokedAt = now;

            await unitOfWork.RefreshTokens
                .RevokeAllBySessionIdAsync( session.Id,now, ipAddress);

        }

        private RefreshTokenCreation CreateRefreshToken(Guid userId, Guid sessionId, string? ipAddress)
        {
            var now = DateTime.UtcNow;

            var rawToken = jwtService.GenerateRefreshToken();

            var entity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                DeviceSessionId = sessionId,
                TokenHash = hashService.Hash(rawToken),
                CreatedAt = now,
                ExpiresAt = now.AddDays(
                    jwt.RefreshTokenExpirationDays),
                CreatedByIp = ipAddress
            };

            return new RefreshTokenCreation(entity, rawToken);
        }

        private async Task<AuthResponseDto>CreateAuthResponseAsync(ApplicationUser user,string deviceId,string? deviceName,DeviceType deviceType,string? ipAddress)
        {
            var now = DateTime.UtcNow;
            //generate accesstoken
            var accessToken = await jwtService.GenerateAccessTokenAsync(user);
            
            //create device session

            var session = CreateDeviceSession(user, deviceId, deviceName,deviceType,ipAddress);

            //create refresh token
            var refreshTokenCreation = CreateRefreshToken(user.Id,session.Id,ipAddress);
           
            await unitOfWork.Sessions.AddAsync(session);

            await unitOfWork.RefreshTokens.AddAsync(refreshTokenCreation.Entity);
            //update user state
            user.IsOnline = true;
            user.LastSeenAt = now;
            await unitOfWork.Auth.updateState(user);

            await unitOfWork.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = accessToken,

                RefreshToken = refreshTokenCreation.RawToken,

                AccessTokenExpiresAt = now.AddMinutes(jwt.AccessTokenExpirationMinutes),

                RefreshTokenExpiresAt =refreshTokenCreation.Entity.ExpiresAt,

                DeviceSessionId = session.Id
            };
        }
       
        //register
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string? ipAddress)
        {
            if (await unitOfWork.Auth.GetByEmailAsync(dto.Email) is not null)
                throw new ConflictException("Email is already registered!");
            if (await unitOfWork.Auth.GetByNameAsync(dto.UserName) is not null)
                throw new ConflictException("Username is already taken.");

            //create user
            var user = new ApplicationUser
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                UserName = dto.UserName,
                Email = dto.Email,
                PhoneNumber = dto.Phone,
                IsOnline = false,
                ReadReceiptsEnabled = true,
                LastSeenVisible = true,
                IsTypingVisible = true
            };
            //identity create
            var result = await unitOfWork.Auth.CreateUserAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(x => x.Description)
                    );
                throw new BadRequestException(errors);
            }
            //upload profile image if provided
            if (dto.ImageFile is { Length: > 0 })
            {
                var validatedFile =await fileValidation.ValidateImageAsync( dto.ImageFile);

                var image = await storageService.UploadAsync(dto.ImageFile,validatedFile, FileCategory.UserProfileImage, user.Id, user.Id);

                if (image == null || image.IsDeleted)
                {
                    throw new BadRequestException("Failed to upload profile image.");
                }

                user.ProfileImageId = image.Id;

                await unitOfWork.Auth.updateState(user);
            }

            //  Assign default role
            var roleResult = await unitOfWork.Auth.AddToRoleAsync(user, SystemRole.User);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    roleResult.Errors.Select(x => x.Description));

                throw new BadRequestException(errors);
            }

            // Create authentication response
            return await CreateAuthResponseAsync(user, dto.DeviceId, dto.DeviceName, dto.DeviceType, ipAddress);

        } 

        //login
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto,string? ipAddress)
        {
           
            var user = await unitOfWork.Auth.GetByEmailAsync(dto.Email);
            if (user is null)
            {
                throw new UnauthorizedException("Invalid email or password");
            }
            //check Password
            var validPassword = await unitOfWork.Auth.CheckPasswordAsync(user, dto.Password);
            if (!validPassword)
                throw new UnauthorizedException("Invalid email or password");
            //create authentication response

            return await CreateAuthResponseAsync(user, dto.DeviceId, dto.DeviceName, dto.DeviceType, ipAddress);
           
        }

        //refresh token
        public async Task<AuthResponseDto> RefreshAsync(string token,string? ipAddress)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new BadRequestException("Refresh token is required.");
            }
            //hash incoming token
            var tokenHash = hashService.Hash(token);

            //find token
            var oldToken = await unitOfWork.RefreshTokens.GetByHashWithSessionAsync(tokenHash);

            if (oldToken == null)
                throw new UnauthorizedAccessException("Invalid refresh token");
            var now = DateTime.UtcNow;

            // Detect token reuse
            if (oldToken.IsRevoked)
            {
                if (!string.IsNullOrWhiteSpace(oldToken.ReplacedByTokenHash))
                {
                    var compromisedSession = oldToken.DeviceSession;

                    await RevokeDeviceSessionAsync(compromisedSession,ipAddress);

                    await unitOfWork.SaveChangesAsync();

                    throw new RefreshTokenReuseException();
                }

                throw new UnauthorizedException("Refresh token has been revoked.");
            }

            // Check expiration
            if (oldToken.IsExpired)
            {
                throw new UnauthorizedException("Refresh token has expired.");
            }

            //  Check DeviceSession
            var session = oldToken.DeviceSession;

            if (!session.IsActive)
            {
                throw new UnauthorizedException("Device session is no longer active.");
            }

            // Get user
            var user = session.User;

            if (user is null)
            {
                throw new UnauthorizedException("User not found.");
            }

            // Generate new Access Token
            var newAccessToken = await jwtService.GenerateAccessTokenAsync(user);

            // Generate new Refresh Token
            var newTokenCreation = CreateRefreshToken(user.Id, session.Id, ipAddress);

            // Revoke old token
            oldToken.RevokedAt = now;

            oldToken.UsedAt = now;

            oldToken.RevokedByIp = ipAddress;

            oldToken.ReplacedByTokenHash = newTokenCreation.Entity.TokenHash;

            // Add new refresh token
            await unitOfWork.RefreshTokens.AddAsync(newTokenCreation.Entity);

            // Update session activity
            session.LastActivityAt = now;

            session.ExpiresAt = newTokenCreation.Entity.ExpiresAt;

            // Save changes
            await unitOfWork.SaveChangesAsync();

            // Return new tokens
            return new AuthResponseDto
            {
                AccessToken = newAccessToken,

                RefreshToken = newTokenCreation.RawToken,

                AccessTokenExpiresAt = now.AddMinutes(jwt.AccessTokenExpirationMinutes),

                RefreshTokenExpiresAt = newTokenCreation.Entity.ExpiresAt,

                DeviceSessionId = session.Id
            };

        }

        // logout current device
        public async Task LogoutAsync(string token, string? ipAddress)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new BadRequestException("Refresh token is required.");
            }

            //hashToken
            var tokenHash = hashService.Hash(token);
            //findToken
            var refreshToken = await unitOfWork.RefreshTokens.GetByHashWithSessionAsync(tokenHash);

            if (refreshToken is null)
            {
                return;
            }
            //get session
            var session = refreshToken.DeviceSession;
            if (session is null || !session.IsActive)
                return;
            // Revoke device and all its refresh tokens
            await RevokeDeviceSessionAsync(session, ipAddress);
            //save
            await unitOfWork.SaveChangesAsync();
        }

        //logout all devices
        public async Task LogoutAllAsync(Guid userId, string? ipAddress)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("User ID is required.", nameof(userId));
            }
            // Get all active sessions
            var sessions = await unitOfWork.Sessions.GetAllActiveSession(userId);

            //  Revoke all sessions
            foreach (var session in sessions)
            {
                await RevokeDeviceSessionAsync(session, ipAddress);
            }
            await unitOfWork.SaveChangesAsync();
        }

        


    }
}
