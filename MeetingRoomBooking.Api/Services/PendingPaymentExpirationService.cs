namespace MeetingRoomBooking.Api.Services;

public class PendingPaymentExpirationService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PendingPaymentExpirationService> _logger;

    public PendingPaymentExpirationService(IServiceScopeFactory scopeFactory, ILogger<PendingPaymentExpirationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        do
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IBookingRepository>();

                var expired = await repository.ExpirePendingPaymentsAsync(DateTime.UtcNow, stoppingToken);
                if (expired > 0)
                    _logger.LogInformation("{Count} unpaid booking(s) marked as Expired.", expired);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Failed to expire unpaid bookings.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
