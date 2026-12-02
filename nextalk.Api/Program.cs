
using System.Text;
using System.Threading.Tasks;
using nextalk.Api.BackgroundJobs;
using nextalk.Api.Extensions;
using nextalk.Api.Hubs;
using nextalk.Api.Services;
using nextalk.Core.Helper;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;
using nextalk.Core.Mapping;
using nextalk.Core.Models;
using nextalk.Ef.Data;
using nextalk.Ef.Repositories;
using nextalk.Ef.Seed;
using nextalk.Ef.Services;
using nextalk.Ef.UnitOfWork;
using nextalk.Ef.ValidatorService;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using chatbot.Api.Extensions;

namespace nextalk.Api
{
    public class Program
    {
        [Obsolete]
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            builder.Services.AddSignalR();

            builder.Services.AddSingleton<IUserIdProvider, ChatUserIdProvider>();

            builder.Services.AddScoped<IChatRealtimeService, ChatRealtimeService>();

            builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
              options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            builder.Services.AddHangfireConfig(builder.Configuration);



            //add jwtAuthentication
            builder.Services.AddJWTConfiguration(builder.Configuration);

            builder.Services.AddApplicationPolices();

            // Add services to the container.
            builder.Services.AddApplicationServices(builder.Configuration);

            builder.Services.AddEventHandlers();
            //firebase
            builder.Services.AddFirebase(configuration: builder.Configuration);

            builder.Services.AddControllers();
            // Swagger Services

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.CustomSchemaIds(type => type.FullName);
            });

            var app = builder.Build();

            using( var scope= app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                
                var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();

                await IdentitySeeder.SeedAsync(roleManager);
            }

            // Configure the HTTP request pipeline.
            //enable swagger only in development environment
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = [new HangfireDashboardAuthorizationFilter()]
            });

            var recurringJobManager = app.Services.GetRequiredService<IRecurringJobManager>();

            ChatAppRecurringJobs.Register(recurringJobManager);

            app.UseGlobalExceptionHandler();

            app.UseHttpsRedirection();

            app.UseRateLimiter();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseCors("AllowAll");

            app.UseDefaultFiles();

            app.UseStaticFiles();

            app.MapHub<Hubs.ChatHub>("/chathub");

            app.MapControllers();

            app.Run();
        }
    }
}
