using LTN.CS.Base.Redis;
using Microsoft.AspNetCore.SignalR;

namespace LTN.CS.Entrance.Server.Base.Hubs
{
    public class IndustrialCameraImageHub : Hub
    {
        private readonly ILogger<IndustrialCameraImageHub> _logger;
        public IRedisRepository redisRepository = new RedisRepository();
        public IndustrialCameraImageHub(ILogger<IndustrialCameraImageHub> logger) 
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            //发送缓存的数据到这个客户端
            _logger.LogInformation($"连接 {this.Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation($"释放连接 {this.Context.ConnectionId}");
            await base.OnDisconnectedAsync(exception);
        }
    }
}
