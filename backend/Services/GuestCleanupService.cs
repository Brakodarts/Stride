using Microsoft.EntityFrameworkCore;

namespace Stride.Services;

public class GuestCleanupService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<GuestCleanupService> logger) : BackgroundService
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(30);
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer((CheckInterval));

        // WaitForNextTickAsync returns false when the app is shutting down

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await CleanupExpiredGuestsAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error while cleaning up expired guest users.");
            }
        }
    }

    private async Task CleanupExpiredGuestsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<StrideDbContext>();

        int tokenMinutes = int.TryParse(configuration["Jwt:ExpiresMinutes"], out var mins) ? mins : 60;
        var cutoff = DateTime.UtcNow.AddMinutes(-tokenMinutes);

        var expiredGuests = await db.Users
            .Where(u => u.IsGuest && u.CreatedAt < cutoff)
            .ToListAsync(cancellationToken);

        if (expiredGuests.Count == 0) return;

        db.Users.RemoveRange(expiredGuests);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Removed {Count} expired guest user(s).", expiredGuests.Count);
    }
}