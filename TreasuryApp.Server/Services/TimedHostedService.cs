using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TreasuryApp.Server.Services
{
    /// <summary>
    /// Hosted service that runs daily close checks and summary at midnight.
    /// </summary>
    public class TimedHostedService : BackgroundService
    {
        private readonly ILogger<TimedHostedService> _logger;
        private readonly IServiceProvider _services;

        public TimedHostedService(ILogger<TimedHostedService> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRun = now.Date.AddDays(1); // Next midnight
                var delay = nextRun - now;

                _logger.LogInformation("TimedHostedService sleeping for {Delay} until {NextRun}", delay, nextRun);

                await Task.Delay(delay, stoppingToken);

                if (stoppingToken.IsCancellationRequested)
                    break;

                try
                {
                    using (var scope = _services.CreateScope())
                    {
                        // Example: Run daily close checks
                        var db = scope.ServiceProvider.GetRequiredService<TreasuryApp.Data.TreasuryDbContext>();
                        // ... perform close checks, e.g., validate balances, mark day closed

                        // Example: Create daily summary record
                        // db.DailySummaries.Add(new DailySummary { Date = DateTime.Today, ... });
                        // await db.SaveChangesAsync();

                        // Optionally trigger backup
                        var backupService = scope.ServiceProvider.GetService<IBackupService>();
                        if (backupService != null)
                        {
                            await backupService.RunBackupAsync();
                        }
                    }

                    _logger.LogInformation("Daily close and summary completed at {Time}", DateTime.Now);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error running daily close and summary");
                }
            }
        }
    }

    /// <summary>
    /// Optional backup service interface.
    /// </summary>
    public interface IBackupService
    {
        Task RunBackupAsync();
    }
}