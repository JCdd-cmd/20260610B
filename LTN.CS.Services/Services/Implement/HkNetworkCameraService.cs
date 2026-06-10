using System.Diagnostics;
using LTN.CS.Base;
using LTN.CS.Base.Extensions;
using LTN.CS.HardSDK;
using LTN.CS.HardSDK.CameraServiceImpl;
using LTN.CS.HardSDK.DeviceClientImpl;
using LTN.CS.Model.Configs;
using LTN.CS.Model.Dtos;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Model.Enum;
using LTN.CS.Services.Base;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LTN.CS.Services.Services.Implement
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Services.Implement/HkNetworkCameraService 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/7/23 16:13:41
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/7/23 16:13:41
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(ServiceType = typeof(ITimerService), Lifetime = ServiceLifetime.Transient, Identifier = "HkNetworkCameraService")]
    public class HkNetworkCameraService : TimerServiceImpl,  ITimerService
    {
        private bool IsConnect = false;
        private HkNetworkCameraServiceImpl _hkMonitorCamera = new HkNetworkCameraServiceImpl();
        private readonly ILogger<HkNetworkCameraService> _logger;

        private IntPtr hPlayWnd;
        private string cameraConfig = "";
        private HicSetConfig _hicSetConfig;

        public delegate void ShowPhotoEventHandler(string  identify_photo_base64);
        public event ShowPhotoEventHandler ShowPhotoEvent;

        public event EventHandler IdentifyEndEvent;
        private SiemensS7Client l1SiemensS7Client;

        private PM_IdentifyResultRepository _pm_IdentifyResultRepository;
        private SystemLogRepository _systemLogRepository;
        public HkNetworkCameraService(IServiceProvider serviceProvider,
            SystemLogRepository systemLogRepository,
            string CameraConfig,
            int period, IntPtr imageDisplay) :base(serviceProvider, systemLogRepository, period)
        {
            _logger = serviceProvider.GetService(typeof(ILogger<HkNetworkCameraService>)) as ILogger<HkNetworkCameraService>;
            _pm_IdentifyResultRepository = serviceProvider.GetService(typeof(PM_IdentifyResultRepository)) as PM_IdentifyResultRepository;
            _systemLogRepository = serviceProvider.GetService(typeof(SystemLogRepository)) as SystemLogRepository;
            hPlayWnd = imageDisplay;
            cameraConfig = CameraConfig;


            if (!MemoryCache.HkNetworkCameraInit)
            {
                MemoryCache.HkNetworkCameraInit = true;
                var m_bInitSDK = CHCNetSDK.NET_DVR_Init();

                //设置连接时间与重连时间
                CHCNetSDK.NET_DVR_SetConnectTime(2000, 1);
                CHCNetSDK.NET_DVR_SetReconnect(10000, 1);

                if (m_bInitSDK != false)
                {
                    //保存SDK日志 To save the SDK log
                    CHCNetSDK.NET_DVR_SetLogToFile(3, "C:\\SdkLog\\", true);
                }
                _hkMonitorCamera.SetExceptionCallBack();
            }
        }

        public HicSetConfig GetIndustrialCameraConfig()
        {
            return App.Configuration.GetSection(cameraConfig).Get<HicSetConfig>();
        }
        public override async Task<bool> ExecuteAsync()
        {
            try
            {
                if (!GetConnectState())
                {
                    return false;
                }
                await IdentifyResultHandle();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return false;
            }
            return true;
        }

        private async Task IdentifyResultHandle()
        {
            try
            {
                Stopwatch stopwatch1 = Stopwatch.StartNew();
                PM_IdentifyResult pM_IdentifyResult = new PM_IdentifyResult();
                pM_IdentifyResult.RecordId = App.IDGenerator.GetLongId();
                pM_IdentifyResult.table_name = _pm_IdentifyResultRepository.GetTableName(pM_IdentifyResult.insert_time);

                var IndustrialCameraConfig = GetIndustrialCameraConfig();
                if (IndustrialCameraConfig != null)
                {
                    pM_IdentifyResult.camera_number = IndustrialCameraConfig.Name;
                }
                string fileNamePrefix = $"{DateTime.Now.ToString("yyyyMMddHHmmssfff")}";
                var imageTemp = SaveImageToFile(fileNamePrefix);
                pM_IdentifyResult.file_name = imageTemp.fileName;
                pM_IdentifyResult.photo_address = imageTemp.photo_address;

                try
                {
                    var aiHttpAddresses = App.Configuration.GetSection("AppSettings:AiHttpAddresses").Get<string>();
                    if (IndustrialCameraConfig != null && !string.IsNullOrWhiteSpace(IndustrialCameraConfig.AiHttpAddresses))
                    {
                        aiHttpAddresses = IndustrialCameraConfig.AiHttpAddresses;
                    }
                    var aiHttpMethod = App.Configuration.GetSection("AppSettings:AiHttpMethod").Get<string>();
                    var result = await HttpHelper.PostApiAsync<AiResultDto>(aiHttpAddresses, null, aiHttpMethod, new AiPostBodyDto()
                    {
                        station_id = pM_IdentifyResult.camera_number,
                        picture_path = pM_IdentifyResult.photo_address,
                    });
                    if (result != null)
                    {
                        pM_IdentifyResult.station_id = result.station_id;
                        pM_IdentifyResult.alarm_result_flag = (DustRemovalLevelAssessment)result.alarm_result_flag;
                        pM_IdentifyResult.abnormal_state = (SiteAbnormalityDetectionStatus)result.abnormal_state;
                        pM_IdentifyResult.read_picture_flag = result.read_picture_flag;
                        pM_IdentifyResult.thick_smoke_area = result.thick_smoke_area;
                        pM_IdentifyResult.white_smoke_area = result.white_smoke_area;

                        if (!string.IsNullOrWhiteSpace(pM_IdentifyResult.read_picture_flag) && pM_IdentifyResult.read_picture_flag.Equals("OK", StringComparison.OrdinalIgnoreCase))
                        {
                            ShowPhotoEvent?.Invoke(result.result_picture_path);
                        }
                        else
                        {
                            ShowPhotoEvent?.Invoke("");
                        }
                    }
                    else
                    {
                        pM_IdentifyResult.identify_info = "识别结果为空";
                        pM_IdentifyResult.identifyState = Model.Enum.IdentifyState.ReturnError;
                    }
                }
                catch (Exception ex)
                {
                    pM_IdentifyResult.identify_info = $"识别异常 {ex.Message}";
                    pM_IdentifyResult.identifyState = Model.Enum.IdentifyState.ConnectionFail;
                    _logger.LogError(ex, ex.Message);
                }
                if (pM_IdentifyResult.thick_smoke_area > 0 || pM_IdentifyResult.white_smoke_area > 0 || pM_IdentifyResult.abnormal_state != 0 || pM_IdentifyResult.alarm_result_flag != 0)
                {
                    await _pm_IdentifyResultRepository.InsertAsync(pM_IdentifyResult);

                    await AddLogContentAsync($"{pM_IdentifyResult.camera_number} 图片处理结束。浓烟区域面积{pM_IdentifyResult.thick_smoke_area}  白烟区域面积{pM_IdentifyResult.white_smoke_area} 耗时{stopwatch1.ElapsedMilliseconds}ms");
                }
                await redisRepository.HashSetAsync(KeyConstants.IdentifyResultKey, pM_IdentifyResult.camera_number, pM_IdentifyResult);
                IdentifyEndEvent?.Invoke(pM_IdentifyResult, new EventArgs());
                stopwatch1.Stop();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
        public string GetCameraName()
        {
            var temp = GetIndustrialCameraConfig();
            if (temp != null )
            {
                return temp.Name;
            }
            return "工位1";
        }

        private (string photo_address, string fileName) SaveImageToFile(string fileNamePrefix, int index = 0)
        {
            string photo_address = "";
            string fileName = $"{fileNamePrefix}_{index}.jpg";
            try
            {
                var saveDirectory = App.Configuration.GetSection("AppSettings:SaveDirectory").Get<string>();
                string directory = Path.Combine(saveDirectory, DateTime.Now.ToString("yyyyMMdd"));

                directory = Path.Combine(directory, GetCameraName());

                if (!Directory.Exists(directory))//如果不存在就创建file文件夹
                {
                    Directory.CreateDirectory(directory);
                }
                photo_address = Path.Combine(directory, $"{fileName}");

                _hkMonitorCamera.SaveJepgImage(photo_address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return (photo_address, fileName);
        }

        public bool GetConnectState()
        {
            return _hkMonitorCamera.GetIsConnect();
        }

        public override async Task TimerExecuteTaskAsync()
        {
            try
            {  
                if (!GetConnectState())
                {
                    await StartPreviewPicture();
                }
                await IdentifyResultHandle();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private bool isLoginSuccess = false;
        /// <summary>
        /// 开始预览图像
        /// </summary>
        public async Task StartPreviewPicture()
        {
            try
            {
                _hicSetConfig = GetIndustrialCameraConfig();
                await StopLogout();
                var login = _hkMonitorCamera.Login(_hicSetConfig.IPAddress, _hicSetConfig.UserName, _hicSetConfig.Password, _hicSetConfig.Port);
                if (login)
                {
                    if (!isLoginSuccess)
                    {
                        await AddLogContentAsync($"监控相机登录成功 {GetIndustrialCameraSerialNumber()}");
                    }
                    isLoginSuccess = login;
                }
                else
                {
                    login = _hkMonitorCamera.Login(_hicSetConfig.IPAddress, _hicSetConfig.UserName, _hicSetConfig.Password, _hicSetConfig.Port);//重新注册一次
                    if (!login)
                    {
                        if (isLoginSuccess)
                        {
                            await AddLogContentAsync($"监控相机重新登录失败");
                        }
                        return;
                    }
                    else
                    {
                        if (!isLoginSuccess)
                        {
                            await AddLogContentAsync($"监控相机登录成功 {GetIndustrialCameraSerialNumber()}");
                        }
                    }
                    isLoginSuccess = login;
                }
                if (isLoginSuccess)
                {
                    var preview = _hkMonitorCamera.RealPlay(hPlayWnd, _hicSetConfig.ChannelId);
                    if (preview)
                    {
                        await AddLogContentAsync($"监控相机预览成功 {GetIndustrialCameraSerialNumber()}");
                    }
                    else
                    {
                        _logger.LogError($"监控相机预览失败 {GetIndustrialCameraSerialNumber()}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
        /// <summary>
        /// 注销登录
        /// </summary>
        public async Task StopLogout()
        {
            try
            {
                var stoppreview = _hkMonitorCamera.StopRealPlay();
                if (stoppreview)
                {
                    await AddLogContentAsync($"监控相机停止预览成功 {GetIndustrialCameraSerialNumber()}");
                }
                var logout = _hkMonitorCamera.Logout();
                if (logout)
                {
                    await AddLogContentAsync($"监控相机注销登录 {GetIndustrialCameraSerialNumber()}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        /// <summary>
        /// 停止预览图像
        /// </summary>
        public async Task StopPreviewPicture()
        {
            var stoppreview = _hkMonitorCamera.StopRealPlay();
            if (stoppreview)
            {
                await AddLogContentAsync($"监控相机停止预览成功 {GetIndustrialCameraSerialNumber()}");
            }
        }

        public string GetIndustrialCameraSerialNumber()
        {
            if (_hicSetConfig != null)
            {
                return $"{_hicSetConfig.Name} {_hicSetConfig.IPAddress}";
            }
            _hicSetConfig = GetIndustrialCameraConfig();
            if (_hicSetConfig != null)
            {
                return $"{_hicSetConfig.Name} {_hicSetConfig.IPAddress}";
            }
            return "";
        }
        public override void Dispose()
        {
            try
            {
                StopLogout().Wait();
                base.Dispose();

                CHCNetSDK.NET_DVR_Cleanup();//释放SDK资源
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

    
    }
}
