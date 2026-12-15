using Microsoft.Extensions.Caching.Memory;

namespace SemcoMes.Services
{
    public class ActiveCycleBackgroundService : BackgroundService
    {
        public const string PtjCacheKey = "PTJ_ACTIVE_CYCLES";

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ActiveCycleBackgroundService> _logger;

        public ActiveCycleBackgroundService(
            IServiceScopeFactory scopeFactory,
            IMemoryCache cache,
            ILogger<ActiveCycleBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _cache = cache;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var epicor = scope.ServiceProvider.GetRequiredService<EpicorSyncService>();

                    var slots = await epicor.FetchPtjActiveCyclesAsync();
                    _cache.Set(PtjCacheKey, slots, TimeSpan.FromMinutes(10));
                    _cache.Set(PtjCacheKey + "_UPDATED", DateTime.Now);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed polling Epicor Active_Cycle BAQ.");
                }

                await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
            }
        }
    }
}