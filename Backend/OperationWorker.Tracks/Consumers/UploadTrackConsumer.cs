using Amazon.S3;
using Amazon.S3.Model;
using MassTransit;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Commands;
using Shared.Configurations;

namespace OperationWorker.Tracks.Consumers;

public class UploadTrackConsumer(
    IAmazonS3 s3,
    IOptions<ObjectStorageSettings> options,
    ILogger<UploadTrackConsumer> logger)
    : IConsumer<UploadTrack>
{
    private readonly ObjectStorageSettings _settings = options.Value;

    public async Task Consume(ConsumeContext<UploadTrack> context)
    {
        var message = context.Message;

        logger.LogInformation("Uploading track {TrackId}", message.TrackId);

        if (!File.Exists(message.TempFilePath))
        {
            logger.LogError(
                "Temp file not found. Path: {Path}, TrackId: {TrackId}",
                message.TempFilePath,
                message.TrackId);

            return;
        }

        await using var stream = File.OpenRead(message.TempFilePath);

        var request = new PutObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = message.TrackId.ToString(),
            InputStream = stream,
            AutoCloseStream = false
        };

        await s3.PutObjectAsync(request, context.CancellationToken);

        logger.LogInformation(
            "Track has been uploaded. TrackId: {TrackId}",
            message.TrackId);

        try
        {
            File.Delete(message.TempFilePath);
        }
        catch (Exception _)
        {
            logger.LogWarning(
                "Temp file has not been deleted. Path: {Path}, TrackId: {TrackId}",
                message.TempFilePath,
                message.TrackId);
        }
    }
}
