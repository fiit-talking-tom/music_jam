using System.Text.Json;
using System.Text.Json.Serialization;
using Elastic.Channels;
using Elastic.Ingest.Elasticsearch;
using Elastic.Ingest.Elasticsearch.DataStreams;
using Elastic.Serilog.Sinks;
using Elastic.Transport;
using Microsoft.AspNetCore.SignalR;
using MusicJam.Runtime.Factories.HubErrorFactory;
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
using MusicJam.Runtime.Storages.SessionsStorage;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Shared;
using Shared.Auth;
using Shared.Configurations;
using Shared.Errors;
using Shared.Telemetry;

namespace MusicJam.Runtime.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services
            .AddScoped<IWaitingRoomService, WaitingRoomService>()
            .Decorate<IWaitingRoomService, WaitingRoomServiceLoggerDecorator>()
            .AddScoped<IGameService, GameService>()
            .Decorate<IGameService, GameServiceLoggerDecorator>()
            .AddScoped<IUsersService, UsersService>()
            .Decorate<IUsersService, UsersServiceLoggerDecorator>()
            .AddScoped<IInvitesService, InvitesService>()
            .Decorate<IInvitesService, InvitesServiceLoggingDecorator>()
            .AddScoped<IPlayingRoomService, PlayingRoomService>()
            .Decorate<IPlayingRoomService, PlayingRoomServiceLoggerDecorator>()
            .AddScoped<ITeamService, TeamService>()
            .Decorate<ITeamService, TeamServiceLoggerDecorator>();

        return services;
    }

    public static IServiceCollection AddStorages(this IServiceCollection services)
    {
        services
            .AddSingleton<IGameStorage, GameStorage>()
            .AddSingleton<IBindingsStorage, InMemoryBindingsStorage>()
            .AddSingleton<IInvitesStorage, InMemoryInvitesStorage>()
            .AddSingleton<ISessionsStorage, SessionsStorage>();
        return services;
    }

    public static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        var jaegerEndpoint = configuration["Jaeger:Endpoint"];

        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService("MusicJam.Runtime"))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddSource(RuntimeActivitySource.Name)
                    .AddHttpClientInstrumentation();
                if (!string.IsNullOrWhiteSpace(jaegerEndpoint))
                {
                    tracing.AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(jaegerEndpoint);
                        options.Protocol = OtlpExportProtocol.HttpProtobuf;
                    });
                }
            })
            .WithMetrics(metrics => metrics
                .AddPrometheusExporter()
                .AddProcessInstrumentation()
                .AddRuntimeInstrumentation()
                .AddHttpClientInstrumentation()
                .AddAspNetCoreInstrumentation());
        return services;
    }

    public static IServiceCollection AddSerilog(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment env)
    {
        var elasticSettings = new ElasticSettings();
        configuration.GetSection(ElasticSettings.SectionName).Bind(elasticSettings);

        services.AddSerilog((_, lc) =>
        {
            lc.Enrich.FromLogContext()
                .Enrich.WithProperty("Environment", env.EnvironmentName)
                .Enrich.WithProperty("Service", RuntimeActivitySource.Name)
                .ReadFrom.Configuration(configuration);

            if (!string.IsNullOrEmpty(elasticSettings.Url))
                lc.WriteTo.Elasticsearch([new Uri(elasticSettings.Url)], opts =>
                    {
                        opts.DataStream =
                            new DataStreamName("logs", "musicjam", env.EnvironmentName.ToLowerInvariant());
                        opts.BootstrapMethod = BootstrapMethod.Silent;
                        opts.ConfigureChannel = channelOpts =>
                        {
                            channelOpts.BufferOptions = new BufferOptions
                            {
                                ExportMaxConcurrency = 10
                            };
                        };
                    },
                    transport =>
                    {
                        transport.Authentication(new BasicAuthentication(
                            elasticSettings.Username,
                            elasticSettings.Password));
                    });
        });

        return services;
    }

    public static IServiceCollection AddControllerOptions(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
        return services;
    }

    public static IServiceCollection AddHubOptions(this IServiceCollection services)
    {
        services.AddSignalR(options => options.AddFilter<EnrichBindingHubFilter>())
            .AddJsonProtocol(o => o.PayloadSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
        return services;
    }

    public static IServiceCollection ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .Configure<JwtSettings>(configuration.GetSection(nameof(JwtSettings)))
            .Configure<EnvironmentSettings>(configuration.GetSection(EnvironmentSettings.SectionName));
        return services;
    }

    public static IServiceCollection AddFactories(this IServiceCollection services)
    {
        services
            .AddScoped(typeof(IApiErrorFactory<>), typeof(ApiErrorFactory<>))
            .AddScoped(typeof(IHubErrorFactory<>), typeof(HubErrorFactory<>));
        return services;
    }
}
