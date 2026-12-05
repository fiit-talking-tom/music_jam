using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Configurations;

namespace OperationWorker.Tracks.Services;

public class TempFilesCleanupService(
    IOptions<UploadTrackSettings> settings,
    ILogger<TempFilesCleanupService> logger)
    : BackgroundService
{
    private readonly string _tempDirectory = settings.Value.TempDirectory;
    private readonly TimeSpan _fileTtl = TimeSpan.FromHours(2);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            CleanupExpiredFiles();
        }
    }

    private void CleanupExpiredFiles()
    {
        if (!Directory.Exists(_tempDirectory))
        {
            return;
        }

        var cutoff = DateTime.UtcNow - _fileTtl;

        foreach (var filePath in Directory.EnumerateFiles(_tempDirectory))
        {
            try
            {
                var fileInfo = new FileInfo(filePath);
                if (fileInfo.CreationTimeUtc < cutoff)
                {
                    fileInfo.Delete();
                    logger.LogInformation("Удалён зависший временный файл: {FilePath}", filePath);
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Не удалось удалить временный файл: {FilePath}", filePath);
            }
        }
    }
}
