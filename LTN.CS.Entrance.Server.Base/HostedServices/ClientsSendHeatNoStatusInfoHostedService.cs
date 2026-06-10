using System.Collections.Concurrent;
using System.Drawing.Imaging;
using LTN.CS.Entrance.Server.Base.Hubs;
using LTN.CS.Model.Dtos;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Services.Common;
using Microsoft.AspNetCore.SignalR;
using Timer = System.Threading.Timer;

namespace LTN.CS.Entrance.Server.Base.HostedServices
{
    /// <summary>
    /// 识别图片数据发送客户端
    /// </summary>
    public class ClientsSendHeatNoStatusInfoHostedService : BackgroundService
    {
        private IHubContext<NotificationsHub> _hubContext;
        private Timer _timer1;
        private Timer _timer2;
        private Timer _timer3;
        private long _locker1 = 0;
        private long _locker2 = 0;
        private long _locker3 = 0;
        private readonly ILogger<ClientsSendHeatNoStatusInfoHostedService> _logger;
        public ClientsSendHeatNoStatusInfoHostedService(IHubContext<NotificationsHub> hubContext, ILogger<ClientsSendHeatNoStatusInfoHostedService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogError("ClientsSendHeatNoStatusInfoHostedService");

            try
            {
                _timer1 = new System.Threading.Timer(async (state) =>
                {
                    try
                    {
                        if (Interlocked.Read(ref _locker1) == 0)
                        {
                            Interlocked.Exchange(ref _locker1, 1);
                            try
                            {
                                if (CommonMemoryCache.heatNoStatusInfoQueue1.TryDequeue(out var heatNoStatusInfo))
                                {
                                    try
                                    {
                                        string imagePath = heatNoStatusInfo.identify_photo_address;
                                        if (string.IsNullOrWhiteSpace(imagePath))
                                        {
                                            imagePath = heatNoStatusInfo.photo_address;
                                        }
                                        string identify_photo_base64 = "";
                                        if (!string.IsNullOrWhiteSpace(imagePath))
                                        {
                                            Bitmap bitmap1 = new Bitmap(imagePath);
                                            using (MemoryStream ms = new MemoryStream())
                                            {
                                                // 将图片保存到内存流中
                                                bitmap1.Save(ms, bitmap1.RawFormat);
                                                // 将内存流中的数据转换为字节数组
                                                byte[] imageBytes = ms.ToArray();
                                                // 将字节数组转换为 Base64 字符串
                                                identify_photo_base64 = Convert.ToBase64String(imageBytes);
                                            }
                                        }
                                        await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveHeatNoStatusInfo1, new SignalrHeatNoStatusInfo()//识别图片1
                                        {
                                            RecordId = heatNoStatusInfo.RecordId,
                                            identify_result = heatNoStatusInfo.identify_result,
                                            imagePath = imagePath,
                                            identify_photo_base64 = identify_photo_base64,
                                            heat_no = heatNoStatusInfo.identify_heat_no,
                                            STEEL_KIND = heatNoStatusInfo.STEEL_KIND,
                                            ORDERNO = heatNoStatusInfo.ORDERNO,
                                            identify_seq = heatNoStatusInfo.identify_flow_seq_no
                                        });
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
                            finally
                            {
                                Interlocked.Exchange(ref _locker1, 0);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                }, null, 1000, 100);

                _timer2 = new System.Threading.Timer(async (state) =>
                {
                    try
                    {
                        if (Interlocked.Read(ref _locker2) == 0)
                        {
                            Interlocked.Exchange(ref _locker2, 1);
                            try
                            {
                                if (CommonMemoryCache.heatNoStatusInfoQueue2.TryDequeue(out var heatNoStatusInfo))
                                {
                                    try
                                    {
                                        string imagePath = heatNoStatusInfo.identify_photo_address;
                                        if (string.IsNullOrWhiteSpace(imagePath))
                                        {
                                            imagePath = heatNoStatusInfo.photo_address;
                                        }
                                        string identify_photo_base64 = "";
                                        if (!string.IsNullOrWhiteSpace(imagePath))
                                        {
                                            Bitmap bitmap1 = new Bitmap(imagePath);
                                            using (MemoryStream ms = new MemoryStream())
                                            {
                                                // 将图片保存到内存流中
                                                bitmap1.Save(ms, bitmap1.RawFormat);
                                                // 将内存流中的数据转换为字节数组
                                                byte[] imageBytes = ms.ToArray();
                                                // 将字节数组转换为 Base64 字符串
                                                identify_photo_base64 = Convert.ToBase64String(imageBytes);
                                            }
                                        }
                                        await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveHeatNoStatusInfo2, new SignalrHeatNoStatusInfo()//识别图片2
                                        {
                                            RecordId = heatNoStatusInfo.RecordId,
                                            identify_result = heatNoStatusInfo.identify_result,
                                            imagePath = imagePath,
                                            identify_photo_base64 = identify_photo_base64,
                                            heat_no = heatNoStatusInfo.identify_heat_no,
                                            STEEL_KIND = heatNoStatusInfo.STEEL_KIND,
                                            ORDERNO = heatNoStatusInfo.ORDERNO,
                                            identify_seq = heatNoStatusInfo.identify_flow_seq_no
                                        });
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
                            finally
                            {
                                Interlocked.Exchange(ref _locker2, 0);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                }, null, 1000, 100);

                _timer3 = new System.Threading.Timer(async (state) =>
                {
                    try
                    {
                        if (Interlocked.Read(ref _locker3) == 0)
                        {
                            Interlocked.Exchange(ref _locker3, 1);
                            try
                            {
                                if (CommonMemoryCache.heatNoStatusInfoQueue3.TryDequeue(out var heatNoStatusInfo))
                                {
                                    try
                                    {
                                        string imagePath = heatNoStatusInfo.identify_photo_address;
                                        if (string.IsNullOrWhiteSpace(imagePath))
                                        {
                                            imagePath = heatNoStatusInfo.photo_address;
                                        }
                                        string identify_photo_base64 = "";
                                        if (!string.IsNullOrWhiteSpace(imagePath))
                                        {
                                            Bitmap bitmap1 = new Bitmap(imagePath);
                                            using (MemoryStream ms = new MemoryStream())
                                            {
                                                // 将图片保存到内存流中
                                                bitmap1.Save(ms, bitmap1.RawFormat);
                                                // 将内存流中的数据转换为字节数组
                                                byte[] imageBytes = ms.ToArray();
                                                // 将字节数组转换为 Base64 字符串
                                                identify_photo_base64 = Convert.ToBase64String(imageBytes);
                                            }
                                        }
                                        _logger.LogError("发送给抛丸记录");
                                        await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveHeatNoStatusInfo3, new SignalrHeatNoStatusInfo()//识别图片3
                                        {
                                            RecordId = heatNoStatusInfo.RecordId,
                                            identify_result = heatNoStatusInfo.identify_result,
                                            imagePath = imagePath,
                                            identify_photo_base64 = identify_photo_base64,
                                            heat_no = heatNoStatusInfo.identify_heat_no,
                                            STEEL_KIND = heatNoStatusInfo.STEEL_KIND,
                                            ORDERNO = heatNoStatusInfo.ORDERNO,
                                            identify_seq = heatNoStatusInfo.identify_flow_seq_no
                                        });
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
                            finally
                            {
                                Interlocked.Exchange(ref _locker3, 0);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                }, null, 1000, 100);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _timer1?.Change(Timeout.Infinite, Timeout.Infinite);
            _timer1?.Dispose();
            _timer2?.Change(Timeout.Infinite, Timeout.Infinite);
            _timer2?.Dispose();
            _timer3?.Change(Timeout.Infinite, Timeout.Infinite);
            _timer3?.Dispose();
            await base.StopAsync(cancellationToken);
        }
    }
}
