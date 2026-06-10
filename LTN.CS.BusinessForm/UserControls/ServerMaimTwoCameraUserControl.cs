using Autofac;
using LTN.CS.Base;
using LTN.CS.Base.Extensions;
using LTN.CS.Base.Redis;
using LTN.CS.Model.Configs;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Model.Enum;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Implement;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NPOI.HSSF.Record.CF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTN.CS.BusinessForm.UserControls
{
    public partial class ServerMaimTwoCameraUserControl : BaseUserControl
    {
        private SystemLogRepository _systemLogRepository;

        private ITimerService _networkCameraPhoto1Service;
        private ITimerService _networkCameraPhoto2Service;

        private ITimerService _networkCameraPhoto1DeleteService;

        private readonly ILogger<ServerMainUserControl> _logger;
        private IServiceProvider _serviceProvider;
        private List<ITimerService> _timerServices = new List<ITimerService>();

        private System.Threading.Timer _timer1;
        private System.Threading.Timer _timer2;
        private System.Threading.Timer _timer3;
        private System.Threading.Timer _systemLogTimer;
        private long _locker = 0;
        private long _locker2 = 0;
        private long _locker3 = 0;
        private long _systemLogLocker = 0;
        private int imageIndex = 0;

        public IRedisRepository redisRepository = new RedisRepository();
        public ServerMaimTwoCameraUserControl(ILogger<ServerMainUserControl> logger, IServiceProvider serviceProvider, SystemLogRepository systemLogRepository)
        {
            InitializeComponent();
            _systemLogRepository = systemLogRepository;
            _logger = logger;
            _serviceProvider = serviceProvider;

            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint, true);
            UpdateStyles();
        }
        public override void Closed()
        {
            try
            {
                _timer3?.Change(Timeout.Infinite, Timeout.Infinite);
                _timer3?.Dispose();

                _timer2?.Change(Timeout.Infinite, Timeout.Infinite);
                _timer2?.Dispose();

                _timer1?.Change(Timeout.Infinite, Timeout.Infinite);
                _timer1?.Dispose();

                _systemLogTimer?.Change(Timeout.Infinite, Timeout.Infinite);
                _systemLogTimer?.Dispose();

                foreach (var item in CommonMemoryCache.timerServiceDic.Values)
                {
                    item?.Dispose();
                }
                foreach (var item in _timerServices)
                {
                    item?.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            CommonMemoryCache.timerServiceDic.Clear();
            base.Closed();
        }
        private void CheckCallback(object? state)
        {
            try
            {
                if (Interlocked.Read(ref _locker) == 0)
                {
                    Interlocked.Exchange(ref _locker, 1);
                    try
                    {
                        this.Invoke(new Action(() =>
                        {
                            if (_networkCameraPhoto1Service != null)
                            {
                                if (_networkCameraPhoto1Service.GetConnectState())
                                {
                                    panel7.BackColor = Color.Green;
                                }
                                else
                                {
                                    panel7.BackColor = Color.Red;
                                }
                            }
                            else
                            {
                                panel7.BackColor = Color.Brown;
                            }

                            if (_networkCameraPhoto2Service != null)
                            {
                                if (_networkCameraPhoto2Service.GetConnectState())
                                {
                                    panel8.BackColor = Color.Green;
                                }
                                else
                                {
                                    panel8.BackColor = Color.Red;
                                }
                            }
                            else
                            {
                                panel8.BackColor = Color.Brown;
                            }

                            panel12.BackColor = Color.Brown;
                            panel10.BackColor = Color.Brown;
                        }));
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
        }

        private void ServerMaimTwoCameraUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                redisRepository.Remove($"{KeyConstants.ValueKey}");

                var photoPeriod = App.Configuration.GetSection("AppSettings:PhotoTimeIterval").Get<int>();
                if (photoPeriod <= 500)
                {
                    photoPeriod = 500;
                }

                _networkCameraPhoto1Service = App.ResolveKeyed<ITimerService>("HkNetworkCameraService", new Autofac.Core.Parameter[]
                {
                      new TypedParameter(typeof(int), photoPeriod),
                      new TypedParameter(typeof(IntPtr), panel1.Handle),
                      new TypedParameter(typeof(string), "IndustrialCameraConfig1")
                });
                _networkCameraPhoto2Service = App.ResolveKeyed<ITimerService>("HkNetworkCameraService", new Autofac.Core.Parameter[]
               {
                      new TypedParameter(typeof(int), photoPeriod),
                      new TypedParameter(typeof(IntPtr), panel2.Handle),
                      new TypedParameter(typeof(string), "IndustrialCameraConfig2")
               });
                _timerServices.Add(_networkCameraPhoto1Service);
                _timerServices.Add(_networkCameraPhoto2Service);

                _networkCameraPhoto1DeleteService = App.ResolveKeyed<ITimerService>("DeleteImageServiceImpl", new Autofac.Core.Parameter[]
             {
                     new TypedParameter(typeof(int), 30*1000),
             });

                _timerServices.Add(_networkCameraPhoto1DeleteService);

                var _initTablesService = App.ResolveKeyed<ITimerService>("InitTablesService", new Autofac.Core.Parameter[]
                 {
                        new TypedParameter(typeof(int), 1000 * 60 * 10)
                 });
                _timerServices.Add(_initTablesService);


                if (_networkCameraPhoto1Service is HkNetworkCameraService photoServiceImpl1)
                {
                    photoServiceImpl1.ShowPhotoEvent += HkNetworkCameraServiceImpl1_ShowPhotoEvent;
                    photoServiceImpl1.IdentifyEndEvent += HkNetworkCameraServiceImpl1_IdentifyEndEvent;
                }

                if (_networkCameraPhoto2Service is HkNetworkCameraService photoServiceImpl2)
                {
                    photoServiceImpl2.ShowPhotoEvent += HkNetworkCameraServiceImpl2_ShowPhotoEvent;
                    photoServiceImpl2.IdentifyEndEvent += HkNetworkCameraServiceImpl2_IdentifyEndEvent;
                }
                _timer1 = new System.Threading.Timer(CheckCallback, null, 1000, 2000);
                //_timer2 = new System.Threading.Timer(async (state) =>
                //{
                //    try
                //    {
                //        if (Interlocked.Read(ref _locker2) == 0)
                //        {
                //            Interlocked.Exchange(ref _locker2, 1);
                //            try
                //            {
                //                foreach (var item in _timerServices)
                //                {
                //                    try
                //                    {
                //                        await item.ExecuteAsync();
                //                    }
                //                    catch (Exception ex)
                //                    {
                //                        _logger.LogError(ex, ex.Message);
                //                    }
                //                }
                //            }
                //            catch (Exception ex)
                //            {
                //                _logger.LogError(ex, ex.Message);
                //            }
                //            finally
                //            {
                //                Interlocked.Exchange(ref _locker2, 0);
                //            }
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        _logger.LogError(ex, ex.Message);
                //    }
                //}, null, 1000, photoPeriod);

                _systemLogTimer = new System.Threading.Timer(async (state) =>
                {
                    try
                    {
                        if (Interlocked.Read(ref _systemLogLocker) == 0)
                        {
                            Interlocked.Exchange(ref _systemLogLocker, 1);
                            try
                            {
                                var ret = await _systemLogRepository.QueryTopLogAsync();
                                if (ret != null)
                                {
                                    string str = string.Join(Environment.NewLine, ret.Select(x => $"{x.InsertTime.ToString("MM-dd HH:mm:ss.fff")} {x.LogContent}")); ;
                                    this.Invoke(new Action(() =>
                                    {
                                        richTextBox1.Text = str;
                                    }));
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, ex.Message);
                            }
                            finally
                            {
                                Interlocked.Exchange(ref _systemLogLocker, 0);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                }, null, 1000, 2000);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void HkNetworkCameraServiceImpl1_IdentifyEndEvent(object? sender, EventArgs e)
        {
            try
            {
                if (sender is PM_IdentifyResult pM_IdentifyResult)
                {
                    if (tag1.InvokeRequired)
                    {
                        ShowIdentifyResultInfo(pM_IdentifyResult, tag1, tag2, tag8, tag10);
                    }
                    else
                    {
                        this.Invoke(new Action(() =>
                        {
                            ShowIdentifyResultInfo(pM_IdentifyResult, tag1, tag2, tag8, tag10);
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }


        private void HkNetworkCameraServiceImpl2_IdentifyEndEvent(object? sender, EventArgs e)
        {
            try
            {
                if (sender is PM_IdentifyResult pM_IdentifyResult)
                {
                    if (tag3.InvokeRequired)
                    {
                        ShowIdentifyResultInfo(pM_IdentifyResult, tag3, tag4, tag7, tag9);
                    }
                    else
                    {
                        this.Invoke(new Action(() =>
                        {
                            ShowIdentifyResultInfo(pM_IdentifyResult, tag3, tag4, tag7, tag9);
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void ShowIdentifyResultInfo(PM_IdentifyResult pM_IdentifyResult, AntdUI.Tag tag1_1, AntdUI.Tag tag1_2, AntdUI.Tag tag2_1, AntdUI.Tag tag2_2)
        {
            //station_id: 检测工位编号 字符串类型
            //read_picture_flag：图像解析是否成功 字符串类型 //图像解析成功“OK”//图像解析失败 “NG”
            //abnormal_state：现场异常情况检测状态标志位//0代表正常，只有为0时，才启用烟火检测//1代表检测到加料斗//2代表检测到钢包
            //alarm_result_flag：除尘等级的判定结果 整数类型 //0代表正常//1代表低级除尘预警//2代表中级除尘预警//3代表高级除尘预警
            try
            {
                if (!string.IsNullOrWhiteSpace(pM_IdentifyResult.read_picture_flag) && pM_IdentifyResult.read_picture_flag.Equals("OK", StringComparison.OrdinalIgnoreCase))
                {
                    tag1_1.Text = pM_IdentifyResult.abnormal_state.GetDescription();
                    tag1_2.Text = pM_IdentifyResult.alarm_result_flag.GetDescription();
                    switch (pM_IdentifyResult.abnormal_state)
                    {
                        case SiteAbnormalityDetectionStatus.Normal:
                            tag1_1.Type = AntdUI.TTypeMini.Success;
                            break;
                        case SiteAbnormalityDetectionStatus.ChargingBucketDetected:
                            tag1_1.Type = AntdUI.TTypeMini.Warn;
                            break;
                        case SiteAbnormalityDetectionStatus.LadleDetected:
                            tag1_1.Type = AntdUI.TTypeMini.Warn;
                            break;
                        default:
                            tag1_1.Text = "未知";
                            tag1_1.Type = AntdUI.TTypeMini.Default;
                            break;
                    }
                    switch (pM_IdentifyResult.alarm_result_flag)
                    {
                        case DustRemovalLevelAssessment.Normal:
                            tag1_2.Type = AntdUI.TTypeMini.Success;
                            break;
                        case DustRemovalLevelAssessment.LowDustWarning:
                            tag1_2.Type = AntdUI.TTypeMini.Info;
                            break;
                        case DustRemovalLevelAssessment.MediumDustWarning:
                            tag1_2.Type = AntdUI.TTypeMini.Warn;
                            break;
                        case DustRemovalLevelAssessment.HighDustWarning:
                            tag1_2.Type = AntdUI.TTypeMini.Error;
                            break;
                        default:
                            tag1_2.Text = "未知";
                            tag1_2.Type = AntdUI.TTypeMini.Default;
                            break;
                    }

                    tag2_1.Text = pM_IdentifyResult.white_smoke_area.ToString();
                    tag2_2.Text = pM_IdentifyResult.thick_smoke_area.ToString();
                }
                else
                {
                    tag2_1.Text = "暂无结果";
                    tag2_2.Text = "暂无结果";
                    tag1_1.Text = "暂无结果";
                    tag1_2.Text = "暂无结果";
                    tag1_1.Type = AntdUI.TTypeMini.Primary;
                    tag1_2.Type = AntdUI.TTypeMini.Primary;
                    tag2_1.Type = AntdUI.TTypeMini.Primary;
                    tag2_2.Type = AntdUI.TTypeMini.Primary;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void HkNetworkCameraServiceImpl1_ShowPhotoEvent(string identify_photo_base64)
        {
            try
            {
                Image image = null;
                if (!string.IsNullOrWhiteSpace(identify_photo_base64))
                {
                    // 将 Base64 字符串转换为字节数组
                    byte[] imageBytes = Convert.FromBase64String(identify_photo_base64);
                    using (MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                    {
                        // 从内存流中加载图片
                        image = Image.FromStream(ms, true);
                    }
                }
                try
                {
                    this.Invoke(new Action(() =>
                    {
                        var image2 = pictureBox2.Image;
                        image2?.Dispose();
                        pictureBox2.Image = null;
                        pictureBox2.Image = image;
                    }));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void HkNetworkCameraServiceImpl2_ShowPhotoEvent(string identify_photo_base64)
        {
            try
            {
                Image image = null;
                if (!string.IsNullOrWhiteSpace(identify_photo_base64))
                {
                    // 将 Base64 字符串转换为字节数组
                    byte[] imageBytes = Convert.FromBase64String(identify_photo_base64);
                    using (MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
                    {
                        // 从内存流中加载图片
                        image = Image.FromStream(ms, true);
                    }
                }
                try
                {
                    this.Invoke(new Action(() =>
                    {
                        var image2 = pictureBox5.Image;
                        image2?.Dispose();
                        pictureBox5.Image = null;
                        pictureBox5.Image = image;
                    }));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
    }
}
