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
    /// 发送给客户端异常数据，界面弹出修改
    /// </summary>
    public class ClientsSendMessageHostedService : BackgroundService
    {
        private IHubContext<NotificationsHub> _hubContext;
        private Timer _timer2;
        private long _locker1 = 0;
        private long _locker2 = 0;
        private readonly ILogger<ClientsSendMessageHostedService> _logger;
        public ClientsSendMessageHostedService(IHubContext<NotificationsHub> hubContext, ILogger<ClientsSendMessageHostedService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogError("ClientsSendMessageHostedService");

            try
            {
                _timer2 = new System.Threading.Timer(async (state) =>
                {
                    try
                    {
                        if (Interlocked.Read(ref _locker2) == 0)
                        {
                            Interlocked.Exchange(ref _locker2, 1);
                            try
                            {
                                {
                                    if (CommonMemoryCache.identifyFailHeatNoStatusInfoQueue1.TryDequeue(out var heatNoStatusInfo1))
                                    {
                                        try
                                        {
                                            string imagePath = heatNoStatusInfo1.identify_photo_address;
                                            if (string.IsNullOrWhiteSpace(imagePath))
                                            {
                                                imagePath = heatNoStatusInfo1.photo_address;
                                            }
                                            await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveIdentifyFailHeatNoStatusInfo1, new SignalrHeatNoStatusInfo()
                                            {
                                                RecordId = heatNoStatusInfo1.RecordId,
                                                heat_no = heatNoStatusInfo1.heat_no,
                                                identify_heatno_discrepancy = false,
                                                imagePath = imagePath
                                            });
                                        }
                                        catch (Exception ex)
                                        {
                                            _logger.LogError(ex, ex.Message);
                                        }
                                    }
                                }

                                {
                                    if (CommonMemoryCache.identifyFailHeatNoStatusInfoQueue2.TryDequeue(out var heatNoStatusInfo1))
                                    {
                                        try
                                        {
                                            string imagePath = heatNoStatusInfo1.identify_photo_address;
                                            if (string.IsNullOrWhiteSpace(imagePath))
                                            {
                                                imagePath = heatNoStatusInfo1.photo_address;
                                            }
                                            await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveIdentifyFailHeatNoStatusInfo2, new SignalrHeatNoStatusInfo()
                                            {
                                                RecordId = heatNoStatusInfo1.RecordId,
                                                heat_no = heatNoStatusInfo1.heat_no,
                                                identify_heatno_discrepancy = false,
                                                imagePath = imagePath
                                            });
                                        }
                                        catch (Exception ex)
                                        {
                                            _logger.LogError(ex, ex.Message);
                                        }
                                    }
                                }

                                {
                                    if (CommonMemoryCache.identifyFailHeatNoStatusInfoQueue3.TryDequeue(out var heatNoStatusInfo1))
                                    {
                                        try
                                        {
                                            string imagePath = heatNoStatusInfo1.identify_photo_address;
                                            if (string.IsNullOrWhiteSpace(imagePath))
                                            {
                                                imagePath = heatNoStatusInfo1.photo_address;
                                            }
                                            await _hubContext.Clients.All.SendAsync(SignalrConstants.ReceiveIdentifyFailHeatNoStatusInfo3, new SignalrHeatNoStatusInfo()
                                            {
                                                RecordId = heatNoStatusInfo1.RecordId,
                                                heat_no = heatNoStatusInfo1.heat_no,
                                                identify_heatno_discrepancy = false,
                                                imagePath = imagePath
                                            });
                                        }
                                        catch (Exception ex)
                                        {
                                            _logger.LogError(ex, ex.Message);
                                        }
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
                }, null, 1000, 200);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _timer2?.Change(Timeout.Infinite, Timeout.Infinite);
            _timer2?.Dispose();
            await base.StopAsync(cancellationToken);
        }
    }
}
