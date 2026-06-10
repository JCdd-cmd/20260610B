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
    /// 相机预览数据发送客户端
    /// </summary>
    public class ClientsSendCameraPhotoHostedService : BackgroundService
    {
        private IHubContext<NotificationsHub> _hubContext;
        private Timer _timer1;
        private Timer _timer2;
        private Timer _timer3;
        private long _locker1 = 0;
        private long _locker2 = 0;
        private long _locker3 = 0;
        private readonly ILogger<ClientsSendCameraPhotoHostedService> _logger;
        public ClientsSendCameraPhotoHostedService(IHubContext<NotificationsHub> hubContext, ILogger<ClientsSendCameraPhotoHostedService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogError("ClientsSendCameraPhotoHostedService");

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
                                //发送图片
                                if (CommonMemoryCache.industrialCameraPhotoQueue2.TryDequeue(out var bitmap))
                                {
                                    try
                                    {
                                        CommonMemoryCache.industrialCameraPhotoQueue2.Clear();
                                        string base64String1 = "";
                                        using (MemoryStream ms = new MemoryStream())
                                        {
                                            var format = ImageFormat.Png;
                                            // 保存位图到内存流
                                            bitmap.Save(ms, format);

                                            // 将内存流的位置回到开始，以便读取全部数据
                                            ms.Position = 0;

                                            // 将内存流中的数据读取到 byte 数组
                                            byte[] imageBytes = new byte[ms.Length];
                                            ms.Read(imageBytes, 0, imageBytes.Length);

                                            // 将 byte 数组转换为 Base64 字符串
                                            base64String1 = Convert.ToBase64String(imageBytes);
                                        }
                                        await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveIndustrialCamera2Base64, base64String1);//相机预览2
                                        bitmap?.Dispose();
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
                                //发送图片
                                if (CommonMemoryCache.industrialCameraPhotoQueue1.TryDequeue(out var bitmap))
                                {
                                    try
                                    {
                                        CommonMemoryCache.industrialCameraPhotoQueue1.Clear();
                                        string base64String1 = "";
                                        using (MemoryStream ms = new MemoryStream())
                                        {
                                            var format = ImageFormat.Png;
                                            // 保存位图到内存流
                                            bitmap.Save(ms, format);

                                            // 将内存流的位置回到开始，以便读取全部数据
                                            ms.Position = 0;

                                            // 将内存流中的数据读取到 byte 数组
                                            byte[] imageBytes = new byte[ms.Length];
                                            ms.Read(imageBytes, 0, imageBytes.Length);

                                            // 将 byte 数组转换为 Base64 字符串
                                            base64String1 = Convert.ToBase64String(imageBytes);
                                        }
                                        await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveIndustrialCamera1Base64, base64String1);//相机预览1
                                        bitmap?.Dispose();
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
                                //发送图片
                                if (CommonMemoryCache.industrialCameraPhotoQueue3.TryDequeue(out var bitmap))
                                {
                                    try
                                    {
                                        CommonMemoryCache.industrialCameraPhotoQueue3.Clear();
                                        string base64String1 = "";
                                        using (MemoryStream ms = new MemoryStream())
                                        {
                                            var format = ImageFormat.Png;
                                            // 保存位图到内存流
                                            bitmap.Save(ms, format);

                                            // 将内存流的位置回到开始，以便读取全部数据
                                            ms.Position = 0;

                                            // 将内存流中的数据读取到 byte 数组
                                            byte[] imageBytes = new byte[ms.Length];
                                            ms.Read(imageBytes, 0, imageBytes.Length);

                                            // 将 byte 数组转换为 Base64 字符串
                                            base64String1 = Convert.ToBase64String(imageBytes);
                                        }
                                        await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveIndustrialCamera3Base64, base64String1);//相机预览3
                                        bitmap?.Dispose();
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
