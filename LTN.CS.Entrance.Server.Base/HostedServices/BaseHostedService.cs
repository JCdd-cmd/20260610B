using LTN.CS.Base.Redis;
using Timer = System.Threading.Timer;

namespace LTN.CS.Entrance.Server.Base.HostedServices
{
    public class BaseHostedService : BackgroundService
    {
        internal readonly IConfiguration _configuration;
        private readonly IServiceProvider _serviceProvider;
        private ILogger<BaseHostedService> _logger;
        internal IRedisRepository _redisRepository = new RedisRepository();
        private Timer _timer;
        private int _period;
        private long _locker = 0;
        public BaseHostedService(ILogger<BaseHostedService> logger, IConfiguration configuration, int period = 3000)
        {
            _logger = logger;
            _configuration = configuration;
            _period = period;
        }
        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _timer = new Timer(async (state) =>
            {
                try
                {
                    if (Interlocked.Read(ref _locker) == 0)
                    {
                        Interlocked.Exchange(ref _locker, 1);
                        try
                        {
                            await TimerExecuteTaskAsync();
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, ex.Message);
                        }
                        finally
                        {
                            Interlocked.Exchange(ref _locker, 0);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }, null, 0, _period);

            await Task.CompletedTask;
        }

        public virtual Task TimerExecuteTaskAsync()
        {
            return Task.CompletedTask;
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
            _timer?.Dispose();
            await base.StopAsync(cancellationToken);
        }


        public virtual async Task StopExecuteTaskAsync()
        {
            await Task.CompletedTask;
        }
    }
}
