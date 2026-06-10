using LTN.CS.Base.Redis;
using LTN.CS.Model.Dtos;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Services.Common;
using Microsoft.AspNetCore.SignalR;

namespace LTN.CS.Entrance.Server.Base.Hubs
{
    public class NotificationsHub : Hub
    {
        private readonly ILogger<NotificationsHub> _logger;
        public IRedisRepository redisRepository = new RedisRepository();
        public NotificationsHub(ILogger<NotificationsHub> logger) 
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            //发送缓存的数据到这个客户端
            await SendInitMessage();
            _logger.LogInformation($"连接 {this.Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation($"释放连接 {this.Context.ConnectionId}");
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendInitMessage()
        {
            try
            {
                var heatNoStatusInfo = await redisRepository.HashGetAsync<HeatNoStatusInfo>(KeyConstants.heatNoStatusInfo1Key, Model.Enum.HeatNoState.InIdentifyArea.ToString());
                if (heatNoStatusInfo == null)
                {
                    heatNoStatusInfo = await redisRepository.HashGetAsync<HeatNoStatusInfo>(KeyConstants.heatNoStatusInfo1Key, Model.Enum.HeatNoState.LeaveIdentifyArea.ToString());
                }
                if (heatNoStatusInfo != null)
                {
                    try
                    {
                        string identify_photo_base64 = "";
                        if (!string.IsNullOrWhiteSpace(heatNoStatusInfo.identify_photo_address))
                        {
                            Bitmap bitmap1 = new Bitmap(heatNoStatusInfo.identify_photo_address);
                            using (MemoryStream ms = new MemoryStream())
                            {
                                // 将图片保存到内存流中
                                bitmap1.Save(ms, bitmap1.RawFormat);
                                // 将内存流中的数据转换为字节数组
                                byte[] imageBytes = ms.ToArray();
                                // 将字节数组转换为 Base64 字符串
                                identify_photo_base64 = Convert.ToBase64String(imageBytes);
                            }
                            await this.Clients.Client(this.Context.ConnectionId).SendAsync(SignalrConstants.ReceiveHeatNoStatusInfo1, new SignalrHeatNoStatusInfo()
                            {
                                identify_result = heatNoStatusInfo.identify_result,
                                //lot_no = heatNoStatusInfo.lot_no,
                                identify_photo_base64 = identify_photo_base64,
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            try
            {
                var heatNoStatusInfo = await redisRepository.HashGetAsync<HeatNoStatusInfo>(KeyConstants.heatNoStatusInfo2Key, Model.Enum.HeatNoState.InIdentifyArea.ToString());
                if (heatNoStatusInfo == null)
                {
                    heatNoStatusInfo = await redisRepository.HashGetAsync<HeatNoStatusInfo>(KeyConstants.heatNoStatusInfo2Key, Model.Enum.HeatNoState.LeaveIdentifyArea.ToString());
                }
                if (heatNoStatusInfo != null)
                {
                    try
                    {
                        string identify_photo_base64 = "";
                        if (!string.IsNullOrWhiteSpace(heatNoStatusInfo.identify_photo_address))
                        {
                            Bitmap bitmap1 = new Bitmap(heatNoStatusInfo.identify_photo_address);
                            using (MemoryStream ms = new MemoryStream())
                            {
                                // 将图片保存到内存流中
                                bitmap1.Save(ms, bitmap1.RawFormat);
                                // 将内存流中的数据转换为字节数组
                                byte[] imageBytes = ms.ToArray();
                                // 将字节数组转换为 Base64 字符串
                                identify_photo_base64 = Convert.ToBase64String(imageBytes);
                            }
                            await this.Clients.Client(this.Context.ConnectionId).SendAsync(SignalrConstants.ReceiveHeatNoStatusInfo2, new SignalrHeatNoStatusInfo()
                            {
                                identify_result = heatNoStatusInfo.identify_result,
                                //lot_no = heatNoStatusInfo.lot_no,
                                identify_photo_base64 = identify_photo_base64,
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            try
            {
                var heatNoStatusInfo = await redisRepository.HashGetAsync<HeatNoStatusInfo>(KeyConstants.heatNoStatusInfo3Key, Model.Enum.HeatNoState.InIdentifyArea.ToString());
                if (heatNoStatusInfo == null)
                {
                    heatNoStatusInfo = await redisRepository.HashGetAsync<HeatNoStatusInfo>(KeyConstants.heatNoStatusInfo3Key, Model.Enum.HeatNoState.LeaveIdentifyArea.ToString());
                }
                if (heatNoStatusInfo != null)
                {
                    try
                    {
                        string identify_photo_base64 = "";
                        if (!string.IsNullOrWhiteSpace(heatNoStatusInfo.identify_photo_address))
                        {
                            Bitmap bitmap1 = new Bitmap(heatNoStatusInfo.identify_photo_address);
                            using (MemoryStream ms = new MemoryStream())
                            {
                                // 将图片保存到内存流中
                                bitmap1.Save(ms, bitmap1.RawFormat);
                                // 将内存流中的数据转换为字节数组
                                byte[] imageBytes = ms.ToArray();
                                // 将字节数组转换为 Base64 字符串
                                identify_photo_base64 = Convert.ToBase64String(imageBytes);
                            }
                            await this.Clients.Client(this.Context.ConnectionId).SendAsync(SignalrConstants.ReceiveHeatNoStatusInfo3, new SignalrHeatNoStatusInfo()
                            {
                                identify_result = heatNoStatusInfo.identify_result,
                                //lot_no = heatNoStatusInfo.lot_no,
                                identify_photo_base64 = identify_photo_base64,
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
    }
}
