using Amazon.S3;
using Amazon.S3.Model;
using MassTransit;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Commands;
using Shared.Configurations;

namespace OperationWorker.Tracks.Consumers;

public class DeleteTrackConsumer(
    IAmazonS3 s3,
    IOptions<ObjectStorageSettings> options,
    ILogger<DeleteTrackConsumer> logger)
    : IConsumer<DeleteTrack>
{
    private readonly ObjectStorageSettings _settings = options.Value;

    public async Task Consume(ConsumeContext<DeleteTrack> context)
    {
        var message = context.Message;

        var request = new DeleteObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = message.TrackId.ToString()
        };

        await s3.DeleteObjectAsync(request, context.CancellationToken);

        logger.LogInformation(
            "Track has been deleted. TrackId: {TrackId}",
            message.TrackId);
    }
}
