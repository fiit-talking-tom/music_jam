using System.Diagnostics.CodeAnalysis;
using Amazon.S3;
using Amazon.S3.Model;
using MassTransit;
using Microsoft.Extensions.Options;
using MusicJam.Studio.Models.Tracks;
using Shared;
using Shared.Commands;
using Shared.Configurations;

namespace MusicJam.Studio.Services.TracksService;

internal class TracksService(
    IAmazonS3 s3,
    IOptions<ObjectStorageSettings> objectStorageSettings,
    IOptions<UploadTrackSettings> uploadTrackSettings,
    ISendEndpointProvider sendEndpointProvider)
    : ITracksService
{
    private const string UploadTrackQueueName = "upload-track";
    private const string DeleteTrackQueueName = "delete-track";

    private readonly ObjectStorageSettings _objectStorageSettings = objectStorageSettings.Value;
    private readonly UploadTrackSettings _uploadTrackSettings = uploadTrackSettings.Value;

    public async Task<Result<Track, ITracksService.TrackError>> UploadTrack(
        IFormFile file,
        Guid? trackId = null,
        CancellationToken cancellationToken = default)
    {
        if (TryGetFileValidationError(file, out var validationError))
        {
            return validationError;
        }

        trackId ??= Guid.NewGuid();

        var tempFilePath = await SaveToTempStorageAsync(file, trackId.Value, cancellationToken);

        var uploadTrackCommand = new UploadTrack
        {
            TrackId = trackId.Value,
            TempFilePath = tempFilePath,
        };

        await SendCommandAsync(uploadTrackCommand, UploadTrackQueueName, cancellationToken);

        return new Track { Id = trackId.Value };
    }

    public async Task<Result<ITracksService.TrackError>> DeleteTrack(
        Guid trackId,
        CancellationToken cancellationToken = default)
    {
        var deleteTrackCommand = new DeleteTrack { TrackId = trackId };

        await SendCommandAsync(deleteTrackCommand, DeleteTrackQueueName, cancellationToken);

        return Result<ITracksService.TrackError>.Success();
    }

    public async Task<Result<long, ITracksService.TrackError>> GetTrackSize(
        Guid trackId,
        CancellationToken cancellationToken = default)
    {
        var response = await s3.GetObjectMetadataAsync(
            new GetObjectMetadataRequest
            {
                BucketName = _objectStorageSettings.BucketName,
                Key = trackId.ToString()
            },
            cancellationToken);

        return response.Headers.ContentLength;
    }

    public async Task<Result<GetObjectResponse, ITracksService.TrackError>> GetTrack(
        Guid trackId,
        CancellationToken cancellationToken = default)
    {
        return await s3.GetObjectAsync(_objectStorageSettings.BucketName, trackId.ToString(), cancellationToken);
    }

    public async Task<Result<GetObjectResponse, ITracksService.TrackError>> GetTrackRange(
        Guid trackId,
        long start,
        long end,
        CancellationToken cancellationToken = default)
    {
        var request = new GetObjectRequest
        {
            BucketName = _objectStorageSettings.BucketName,
            Key = trackId.ToString(),
            ByteRange = new ByteRange(start, end)
        };

        return await s3.GetObjectAsync(request, cancellationToken);
    }

    private async Task<string> SaveToTempStorageAsync(IFormFile file, Guid trackId, CancellationToken cancellationToken)
    {
        var tempDirectory = _uploadTrackSettings.TempDirectory;

        Directory.CreateDirectory(tempDirectory);

        var safeFileName = Path.GetFileName(file.FileName);
        var tempFilePath = Path.Combine(tempDirectory, $"{trackId}_{safeFileName}");

        await using var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await file.CopyToAsync(fileStream, cancellationToken);

        return tempFilePath;
    }

    private async Task SendCommandAsync<TCommand>(TCommand command, string queueName, CancellationToken ct)
    {
        if (command is null)
        {
            return;
        }
        
        var endpoint = await sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{queueName}"));
        await endpoint.Send(command, ct);
    }

    private bool TryGetFileValidationError(
        IFormFile file,
        [NotNullWhen(true)] out ITracksService.TrackError? validationError)
    {
        validationError = null;

        if (file.Length == 0)
        {
            validationError = ITracksService.TrackError.EmptyFile;
            return true;
        }

        if (file.Length > _objectStorageSettings.MaxFileSizeInBytes)
        {
            validationError = ITracksService.TrackError.FileTooLarge;
            return true;
        }

        return false;
    }
}
