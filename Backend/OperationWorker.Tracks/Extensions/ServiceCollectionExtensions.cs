using Amazon.S3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OperationWorker.Tracks.Services;
using Shared.Configurations;

namespace OperationWorker.Tracks.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTracksServices(this IServiceCollection services)
    {
        services
            .AddHostedService<TempFilesCleanupService>();

        return services;
        ;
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
            .Configure<UploadTrackSettings>(configuration.GetSection(nameof(UploadTrackSettings)));

        return services;
    }
}
