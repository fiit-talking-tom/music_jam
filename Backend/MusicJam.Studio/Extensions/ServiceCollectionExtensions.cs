using System.Buffers;
using System.Text.Json.Serialization;
using Amazon.S3;
using Elastic.Channels;
using Elastic.Ingest.Elasticsearch;
using Elastic.Ingest.Elasticsearch.DataStreams;
using Elastic.Serilog.Sinks;
using Elastic.Transport;
using Microsoft.AspNetCore.Mvc.Formatters;
using MassTransit;
using Microsoft.Extensions.Options;
using MusicJam.Studio.Services.AgreementsService;
using MusicJam.Studio.Services.AuthService;
using MusicJam.Studio.Services.PacksService;
using MusicJam.Studio.Services.Questions.QuestionsService;
using MusicJam.Studio.Services.Questions.RequestedItemsService;
using MusicJam.Studio.Services.TokensService;
using MusicJam.Studio.Services.TracksService;
using MusicJam.Studio.Storages;
using MusicJam.Studio.Storages.AgreementsStorage;
using MusicJam.Studio.Storages.PackStorage;
using MusicJam.Studio.Storages.Questions.QuestionStorage;
using MusicJam.Studio.Storages.Questions.RequestedItemsStorage;
using MusicJam.Studio.Storages.RoundStorage;
using MusicJam.Studio.Storages.TokensStorage;
using MusicJam.Studio.Storages.TrackStorage;
using MusicJam.Studio.Storages.UsersStorage;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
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

namespace MusicJam.Studio.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services
            .AddScoped<IAuthService, AuthService>()
            .Decorate<IAuthService, AuthServiceLoggingDecorator>()
            .AddScoped<ITokensService, TokensService>()
            .AddScoped<IQuestionsService, QuestionsService>()
            .Decorate<IQuestionsService, QuestionServiceLoggingDecorator>()
            .AddScoped<IPacksService, PacksService>()
            .Decorate<IPacksService, PacksServiceLoggingDecorator>()
            .AddScoped<ITracksService, TracksService>()
            .Decorate<ITracksService, TracksServiceLoggingDecorator>()
            .AddScoped<IAgreementsService, AgreementsService>()
            .Decorate<IAgreementsService, AgreementsServiceLoggingDecorator>()
            .AddScoped<IRequestedItemsService, RequestedItemsService>()
            .Decorate<IRequestedItemsService, CachedRequestedItemsService>();
        return services;
    }

    public static IServiceCollection AddStorages(this IServiceCollection services)
    {
        services
            .AddScoped<IUserStorage, UserStorage>()
            .AddScoped<ITrackStorage, TrackStorage>()
            .AddScoped<IQuestionStorage, QuestionStorage>()
            .AddScoped<IRoundStorage, RoundStorage>()
            .AddScoped<IPackStorage, PackStorage>()
            .AddScoped<ITokensStorage, RefreshTokensStorage>()
            .AddScoped<IAgreementsStorage, AgreementsStorage>()
            .AddScoped<IRequestedItemsStorage, RequestedItemsStorage>();
        return services;
    }

    public static IServiceCollection AddFactories(this IServiceCollection services)
    {
        services
            .AddScoped(typeof(IApiErrorFactory<>), typeof(ApiErrorFactory<>));
        return services;
    }

    public static IServiceCollection AddObjectStorage(this IServiceCollection services)
    {
        services.AddSingleton<IAmazonS3>(provider =>
        {
            var settings = provider
                .GetRequiredService<IOptions<ObjectStorageSettings>>()
                .Value;

            var config = new AmazonS3Config
            {
                ServiceURL = settings.ObjectStorageBaseUrl,
                ForcePathStyle = true
            };

            var client = new AmazonS3Client(settings.AccessKey, settings.SecretKey, config);
            return client;
        });

        return services;
    }

    public static IServiceCollection ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .Configure<ObjectStorageSettings>(configuration.GetSection(nameof(ObjectStorageSettings)))
            .Configure<JwtSettings>(configuration.GetSection(nameof(JwtSettings)))
            .Configure<UploadTrackSettings>(configuration.GetSection(nameof(UploadTrackSettings)))
            .Configure<ElasticSettings>(configuration.GetSection(ElasticSettings.SectionName));

        return services;
    }

    public static IServiceCollection AddMassTransit(this IServiceCollection services)
    {
        services
            .AddOptions<RabbitMqTransportOptions>()
            .BindConfiguration(Constants.RabbitMq.ConfigSectionPath);

        services.AddMassTransit(x => { x.UsingRabbitMq(); });

        return services;
    }

    public static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        var jaegerEndpoint = configuration["Jaeger:Endpoint"];
        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService("MusicJam.Studio"))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddSource(StudioActivitySource.Name)
                    .AddSource("Npgsql")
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
                .AddHttpClientInstrumentation()
                .AddMeter("Npgsql")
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
                .Enrich.WithProperty("Service", StudioActivitySource.Name)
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
        services.AddControllers(options =>
            {
                options.OutputFormatters.Insert(0, new
                    NewtonsoftJsonOutputFormatter(new JsonSerializerSettings
                    {
                        ContractResolver = new DefaultContractResolver
                        {
                            NamingStrategy = new CamelCaseNamingStrategy
                            {
                                ProcessDictionaryKeys = false,
                                OverrideSpecifiedNames = false
                            }
                        },
                        Converters = { new StringEnumConverter() }
                    }, ArrayPool<char>.Shared, options));
                options.RespectBrowserAcceptHeader = true;
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DictionaryKeyPolicy = null;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
        return services;
    }
}
