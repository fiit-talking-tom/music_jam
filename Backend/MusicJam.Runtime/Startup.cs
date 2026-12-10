using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;
using MusicJam.Runtime.Clients.StudioClient;
using MusicJam.Runtime.Factories.HubErrorFactory;
using MusicJam.Runtime.Hubs;
using MusicJam.Runtime.Middlewares;
using MusicJam.Runtime.Services.GameService;
using MusicJam.Runtime.Services.InvitesService;
using MusicJam.Runtime.Services.PlayingRoomService;
using MusicJam.Runtime.Services.TeamService;
using MusicJam.Runtime.Services.UsersService;
using MusicJam.Runtime.Services.WaitingRoomService;
using MusicJam.Runtime.Storages.BindingsStorage;
using MusicJam.Runtime.Storages.GameStorage;
using MusicJam.Runtime.Storages.InvitesStorage;
using Shared;
using Shared.Auth;
using Shared.Errors;

namespace MusicJam.Runtime;

public class Startup(IConfiguration configuration)
{
    private IConfiguration Configuration { get; } = configuration;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddOptions<EnvironmentSettings>().BindConfiguration(EnvironmentSettings.SectionName);

        var jwtSettings = new JwtSettings();
        Configuration.GetSection(nameof(JwtSettings)).Bind(jwtSettings);

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = AuthConstants.DefaultAuthorizationScheme;
            })
            .AddJwtBearer(AuthConstants.DefaultAuthorizationScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    ValidateIssuerSigningKey = true
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies[AuthConstants.AccessToken];
                        return Task.CompletedTask;
                    }
                };
            });
        services.AddAuthorization();

        services.AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));


        services.AddSignalR(options => { options.AddFilter<EnrichBindingHubFilter>(); })
            .AddJsonProtocol(o => o.PayloadSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
        services.AddSingleton<IGameStorage, GameStorage>();
        services.AddSingleton<IBindingsStorage, InMemoryBindingsStorage>();
        services.AddSingleton<IWaitingRoomService, WaitingRoomService>();
        services.AddSingleton<IInvitesStorage, InMemoryInvitesStorage>();

        services.AddScoped<ITeamService, TeamService>();
        services.Decorate<ITeamService, TeamServiceLoggerDecorator>();
        services.AddScoped<IGameService, GameService>();
        services.Decorate<IGameService, GameServiceLoggerDecorator>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IInvitesService, InvitesService>();
        services.Decorate<IInvitesService, InvitesServiceLoggerDecorator>();

        services.AddScoped<IPlayingRoomService, PlayingRoomService>();
        services.Decorate<IPlayingRoomService, PlayingRoomServiceLoggerDecorator>();
        services.Decorate<IPlayingRoomService, PlayingRoomLogServiceDecorator>();

        services.AddScoped(typeof(IApiErrorFactory<>), typeof(ApiErrorFactory<>));
        services.AddScoped(typeof(IHubErrorFactory<>), typeof(HubErrorFactory<>));

        services.AddHttpContextAccessor();
        services.AddTransient<ForwardAccessTokenHandler>();
        services.AddHttpClient<IStudioClient, StudioClient>(client =>
            {
                var studioUrl = Configuration["Services:Studio"]
                                ?? throw new InvalidOperationException("Не задан адрес Studio: Services:Studio");
                client.BaseAddress = new Uri(studioUrl);
            })
            .AddHttpMessageHandler<ForwardAccessTokenHandler>();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app
            .UseMiddleware<SessionMiddleware>()
            .UseMiddleware<EnrichBindingContextMiddleware>()
            .UseRouting()
            .UseAuthentication()
            .UseAuthorization()
            .UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<GameHub>(GameHub.Path);
            });
    }
}