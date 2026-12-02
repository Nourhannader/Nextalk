
using nextalk.Api.Hubs;
using nextalk.Api.Middlewares;
using nextalk.Api.Services;
using nextalk.Core.Authorization;
using nextalk.Core.Authorization.Conversation;
using nextalk.Core.Events.Conversations;
using nextalk.Core.Events.Messages;
using nextalk.Core.Events.Notifications;
using nextalk.Core.Helper;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Outbox;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Interfaces.Search;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.Services.CleanUp;
using nextalk.Core.Interfaces.Services.Helper;
using nextalk.Core.Interfaces.Services.Media;
using nextalk.Core.Interfaces.UnitOFWork;
using nextalk.Core.Interfaces.Validators;
using nextalk.Core.Mapping;
using nextalk.Core.Models;
using nextalk.Core.Validators.Auth;
using nextalk.Ef.Authorization;
using nextalk.Ef.Data;
using nextalk.Ef.Events.Handlers.Conversations;
using nextalk.Ef.Events.Handlers.Messages;
using nextalk.Ef.Events.Handlers.Notifications;
using nextalk.Ef.Events.Publishing;
using nextalk.Ef.Jobs;
using nextalk.Ef.Outbox;
using nextalk.Ef.Repositories;
using nextalk.Ef.Search.Providers;
using nextalk.Ef.Services;
using nextalk.Ef.Services.Helper;
using nextalk.Ef.Services.Media;
using nextalk.Ef.Services.Providers;
using nextalk.Ef.UnitOfWork;
using nextalk.Ef.ValidatorService;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ServiceStack;
using SixLabors.ImageSharp;
using StackExchange.Redis;


namespace nextalk.Api.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection Services,IConfiguration Configuration)
        {
            Services.AddHttpContextAccessor();
            
            Services.Configure<MailSettings>(Configuration.GetSection("MailSettings")); 
            var redisConnection = Configuration.GetConnectionString("Redis") ?? throw new InvalidOperationException( "Redis connection string is missing.");

            var redisOptions = ConfigurationOptions.Parse(redisConnection);

            redisOptions.AbortOnConnectFail = false;

            Services.AddSingleton<IConnectionMultiplexer>( _ => ConnectionMultiplexer.Connect(redisOptions));

            Services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();
            Services.AddProblemDetails();
            Services.AddValidatorsFromAssemblyContaining<SendMessageValidator>();
            Services.AddTransient<IUnitOfWork, UnitOfWork>();
            Services.AddHttpContextAccessor();
            Services.AddScoped<ICurrentUser, CurrentUser>();
            Services.AddScoped<IAuthRepository, AuthRepository>();
            Services.AddScoped<IAuthService, AuthService>();
            Services.AddScoped<IJwtService, JwtService>();
            Services.AddScoped<IUserService, UserService>();
            Services.AddScoped<IMailService, MailService>();
            Services.AddScoped<IMessageService, MessageService>();
            Services.AddScoped<IMessageReactionService,MessageReactionService>();
            Services.AddScoped<IMessageEncryptionService, MessageEncryptionService>();
            Services.AddScoped< IMediaProcessingService, MediaProcessingService>();
            Services.AddScoped<IMediaDtoEnricher, MediaDtoEnricher>();
            Services.AddScoped<IConversationService, ConversationService>();
            Services.AddScoped<IRolePermissionService,RolePermissionService>();
            Services.AddScoped<IConversationAuthorizationService,ConversationAuthorizationService>();
            Services.AddScoped<IAuthorizationHandler, SystemPermissionHandler>();
            Services.AddScoped<IAuthorizationHandler,ConversationPermissionHandler>();
            Services.AddScoped<IGroupService, GroupService>();
            Services.AddScoped<IGroupInviteService, GroupInviteService>();
            Services.AddScoped<ISystemMessageService, SystemMessageService>();
            Services.AddScoped<IConversationSettingsService, ConversationSettingsService>();
            Services.AddScoped<IUserDeviceService, UserDeviceService>();
            Services.AddScoped<INotificationService,NotificationService>();
            Services.AddScoped<INotificationDecisionService, NotificationDecisionService>();
            Services.AddScoped<IPushNotificationFactory, PushNotificationFactory>();
            Services.AddScoped<FirebaseNotificationService>();
            Services.AddHttpClient<OneSignalPushNotificationService>();
            Services.AddScoped<IPresenceService, PresenceService>();
            Services.AddScoped< INotificationPreferenceService,NotificationPreferenceService>();
            Services.AddScoped<IMessageStatusService, MessageStatusService>();
            Services.AddScoped<ITypingService, TypingService>();
            Services.AddScoped<IForwardService, ForwardService>();
            Services.AddScoped<ISearchService, SearchService>();
            Services.AddScoped<ICacheService, RedisCacheService>();
            Services.AddScoped<IStorageService, StorageService>();
            Services.AddScoped<IFileValidationService, FileValidationService>();
            Services.AddScoped<IFileProcessorService, ImageProcessorService>();
            Services.AddScoped<IStorageProvider, LocalStorageProvider>();
            Services.AddScoped<IStorageProvider, AzureBlobStorageProvider>();
            Services.AddScoped<IStorageService, StorageService>();
            Services.AddScoped<IVoiceNoteService, VoiceNoteService>();
            Services.AddScoped<IMediaMessageService, MediaMessageService>();
            Services.AddScoped<IChunkUploadService, ChunkUploadService>();
            Services.AddScoped<IStickerService, StickerService>();
            Services.AddScoped<ITokenHashService,TokenHashService>();
            Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            Services.AddScoped<IRealtimeNotificationService, SignalRNotificationService>();
            Services.AddSingleton<ITypingRepository,TypingRepository>();
            Services.AddScoped<IUserConnectionService, UserConnectionService>();
            Services.AddScoped<IFfmpegService,FfmpegService>();
            Services.AddScoped< ITemporaryFileService, TemporaryFileService>();
            Services.AddScoped<IImageProcessorService,ImageProcessorService>();
            Services.AddScoped<IVideoProcessorService,VideoProcessorService>();
            Services.AddScoped< IAudioProcessorService,AudioProcessorService>();
            Services.AddScoped<IFileProcessorFactory,FileProcessorFactory>();
            Services.AddScoped< IMessageSearchIndex,SqlMessageSearchIndex>();
            Services.AddSingleton<IUserIdProvider, ChatUserIdProvider>();

            //cleanUp
            Services.AddScoped<IOrphanFileCleanupService,OrphanFileCleanupService>();

            Services.AddScoped<IOutboxCleanupService, OutboxCleanupService>();

            Services.AddScoped< ISessionCleanupService, SessionCleanupService>();


            Services.AddScoped< INotificationCleanupService, NotificationCleanupService>();

            Services.AddScoped< IMessageCleanupService, MessageCleanupService>();


            //rate limiting
            Services.AddRateLimiter( options =>
            {
                options.AddFixedWindowLimiter(
                  "chat",
                  limiterOptions =>
                  {
                   limiterOptions.PermitLimit = 30;

                   limiterOptions.Window =  TimeSpan.FromMinutes(1);

                   limiterOptions.QueueLimit = 0;
                  });
                //login rate limit
                options.AddFixedWindowLimiter(
                  "login",
                  limiterOptions =>
                  {
                   limiterOptions.PermitLimit = 5;

                   limiterOptions.Window =TimeSpan.FromMinutes(1);

                   limiterOptions.QueueLimit = 0;
                  });
            });


            return Services;
        }
    }
}
