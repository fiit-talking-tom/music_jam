namespace Shared.Commands;

public record UploadTrack
{
    public required Guid TrackId { get; init; }
    public required string TempFilePath { get; init; }
}
