using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace Bffbackend.Services
{
    /// <summary>
    /// Background service that periodically cleans up generated PDF files older than a retention period.
    /// It only scans the top-level GeneratedPdfs folder 
    /// </summary>
    public class GeneratedPdfsCleanupService : BackgroundService
    {
        // retention in minutes
        private readonly TimeSpan _retention = TimeSpan.FromMinutes(120);
        // scan interval
        private readonly TimeSpan _scanInterval = TimeSpan.FromMinutes(1);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine($"GeneratedPdfsCleanupService starting. Retention: {_retention.TotalMinutes} minutes, scan interval: {_scanInterval.TotalSeconds} seconds.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Run(() => CleanupOldFiles(), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    // shutdown requested
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GeneratedPdfsCleanupService error during cleanup: {ex.Message}");
                }

                try
                {
                    await Task.Delay(_scanInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }

            Console.WriteLine("GeneratedPdfsCleanupService stopping.");
        }

        private void CleanupOldFiles()
        {
            var outDir = Path.Combine(Directory.GetCurrentDirectory(), "GeneratedPdfs");
            if (!Directory.Exists(outDir))
                return;

            var threshold = DateTime.UtcNow - _retention;

            // only top-level files; do not recurse into subfolders like "debug"
            var files = Directory.GetFiles(outDir, "*", SearchOption.TopDirectoryOnly);
            foreach (var filePath in files)
            {
                try
                {
                    var fi = new FileInfo(filePath);
                    // use last write time (UTC) as indicator
                    var lastWriteUtc = fi.LastWriteTimeUtc;
                    if (lastWriteUtc < threshold)
                    {
                        fi.Delete();
                        Console.WriteLine($"GeneratedPdfsCleanupService deleted: {fi.Name}");
                    }
                }
                catch (Exception ex)
                {
                    // don't fail the loop on one file
                    Console.WriteLine($"GeneratedPdfsCleanupService failed to delete {filePath}: {ex.Message}");
                }
            }
        }
    }
}
