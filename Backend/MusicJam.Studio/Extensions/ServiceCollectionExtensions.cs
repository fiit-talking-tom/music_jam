using Amazon.S3;
using MassTransit;
using Microsoft.Extensions.Options;
using MusicJam.Studio.Services.AgreementsService;
using MusicJam.Studio.Services.AuthService;
using MusicJam.Studio.Services.PacksService;
using MusicJam.Studio.Services.QuestionsService;
using MusicJam.Studio.Services.TokensService;
using MusicJam.Studio.Services.TracksService;
using MusicJam.Studio.Storages;
using MusicJam.Studio.Storages.AgreementsStorage;
using MusicJam.Studio.Storages.PackStorage;
using MusicJam.Studio.Storages.QuestionStorage;
using MusicJam.Studio.Storages.RoundStorage;
using MusicJam.Studio.Storages.TokensStorage;
using MusicJam.Studio.Storages.TrackStorage;
using MusicJam.Studio.Storages.UsersStorage;
using Shared;
using Shared.Auth;
using Shared.Configurations;
using Shared.Errors;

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
            .AddScoped<IPacksService, PacksService>()
            .AddScoped<ITracksService, TracksService>()
            .AddScoped<IAgreementsService, AgreementsService>();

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
            .AddScoped<IAgreementsStorage, AgreementsStorage>();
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
            .Configure<UploadTrackSettings>(configuration.GetSection(nameof(UploadTrackSettings)));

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
}
