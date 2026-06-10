using LTN.CS.Base;
using LTN.CS.Base.Extensions;
using LTN.CS.HardSDK;
using LTN.CS.HardSDK.CameraServiceImpl;
using LTN.CS.HardSDK.Models;
using LTN.CS.Huaweicloud.Repositories;
using LTN.CS.Model.Configs;
using LTN.CS.Model.Dtos;
using LTN.CS.Model.Enum;
using LTN.CS.Services.Base;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MvCameraControl;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace LTN.CS.Services.Services.Implement
{
    public class BaseIndustrialCameraPhotoServiceImpl : TimerServiceImpl
    {
        protected readonly ILogger<BaseIndustrialCameraPhotoServiceImpl> _baseLogger;
        public IndustrialCameraServiceImpl _industrialCameraServiceImpl;
        public CameraParameterInfoRepository _cameraParameterInfoRepository;
        public delegate void ShowPhotoEventHandler(IImageRender imageRender, IImageSaver imageSaver, IImage image);
        public event ShowPhotoEventHandler ShowPhotoEvent;
        public bool isContinuesTrigger = false;
        private int industrialCameraErrorCount = 0;
        private int _faileldIntervalTime = 0;
        private Channel<List<TakePhotoPathDto>> _takePhotoChannel;
        private long _cameraFaileldCount = 0;//相机累计失败次数，当有一次成功要清零
        private long _cameraIntervalFaileldCount = 0;//相机间隔失败次数，状态发生改变算一次
        public long _recognitionFaileldCount = 0;//识别累计失败次数，当有一次成功要清零
        public long _recognitionIntervalFaileldCount = 0;//识别间隔失败次数，状态发生改变算一次
        private Timer _grabberGetImageTimer;
        private long _grabberGetImageTimerlocker = 0;
        private int industrialCameraError = 0;
        private string _serial = "12345678";


        //public BaseIndustrialCameraPhotoServiceImpl(IServiceProvider serviceProvider, SystemLogRepository systemLogRepository, int period)
        //    : base(serviceProvider, systemLogRepository, period)
        //{
        //    _baseLogger = _serviceProvider.GetService(typeof(ILogger<BaseIndustrialCameraPhotoServiceImpl>)) as ILogger<BaseIndustrialCameraPhotoServiceImpl>;
        //}
        public BaseIndustrialCameraPhotoServiceImpl(IServiceProvider serviceProvider,
            //IHuaweiCloudObsRepository huaweiCloudObsRepository,
            //HeatNoStatusInfoRepository heatNoStatusInfoRepository,
            SystemLogRepository systemLogRepository,
            //IAiResultHandleService aiResultHandleService,
            CameraParameterInfoRepository cameraParameterInfoRepository,
            //IdentifyResultDetailsRepository identifyResultDetailsRepository,
            int period, bool _isContinuesTrigger = false)
            : base(serviceProvider, systemLogRepository, period)
        {
            this.isContinuesTrigger = _isContinuesTrigger;
            //_identifyResultDetailsRepository = identifyResultDetailsRepository;
            //_aiResultHandleService = aiResultHandleService;
            _cameraParameterInfoRepository = cameraParameterInfoRepository;
            //_huaweiCloudObsRepository = huaweiCloudObsRepository;
            _baseLogger = _serviceProvider.GetService(typeof(ILogger<BaseIndustrialCameraPhotoServiceImpl>)) as ILogger<BaseIndustrialCameraPhotoServiceImpl>;
            //_initTablesRepository = _serviceProvider.GetService(typeof(InitTablesRepository)) as InitTablesRepository;
            //_heatNoStatusInfoRepository = heatNoStatusInfoRepository;
            _serial = GetIndustrialCameraSerialNumber();
            SetTriggerMode();
        }



        public bool GetConnectState()
        {
            if (_industrialCameraServiceImpl != null)
            {
                return _industrialCameraServiceImpl.GetIsConnect();
            }
            return false;
        }

        public virtual int GetTakePhotoCount()
        {
            return App.Configuration.GetSection("AppSettings:ContinuousTakePhotoCount").Get<int>();
        }


        public virtual IndustrialCameraConfig GetIndustrialCameraConfig()
        {
            return App.Configuration.GetSection("IndustrialCameraConfig1").Get<IndustrialCameraConfig>();
        }

        /// <summary>
        ///  判断是否取图识别
        /// </summary>
        /// <returns></returns>
        public virtual async Task<bool> GetIsTakePhotoImage()
        {
            if (CommonMemoryCache.collectDataValueDic.TryGetValue(KeyConstants.saveImageKey1, out var collectDataValue1))
            {
                return collectDataValue1.CollectValue.ParseToBool();
            }
            else
            {
                var collectDataValue = await GetCollectDataValue(KeyConstants.saveImageKey1);
                if (collectDataValue != null)
                {
                    return collectDataValue.CollectValue.ParseToBool();
                }
            }
            return false;
        }

        public virtual async Task<bool> GetIsSetTriggerSoftware()
        {
            return await GetIsTakePhotoImage();
        }

        public virtual async Task<bool> GetIsGetImageBuffer()
        {
            await Task.CompletedTask;
            return true;
        }

        public virtual async Task SaveImageValue()
        {
            await SaveCollectDataValue(KeyConstants.saveImageKey1, "拍照状态", true, false, "");
        }


        /// <summary>
        ///  获取模型地址
        /// </summary>
        /// <returns></returns>
        public virtual async Task<string> GetAiHttpAddresses()
        {
            return App.Configuration.GetSection("AppSettings:AiHttpAddresses").Get<string>();
        }

        public virtual async Task CheckSetPhotoTriggerConfig()
        {
            await Task.CompletedTask;
        }

        public virtual async Task TakePhotoAsync(List<TakePhotoPathDto> takePhotoPathDtos)
        {
            await Task.CompletedTask;
        }

        public virtual string GetIndustrialCameraName()
        {
            var industrialCameraConfig = GetIndustrialCameraConfig();
            if (industrialCameraConfig != null)
            {
                return industrialCameraConfig.Name;
            }
            return "";
        }

        public virtual string GetIndustrialCameraSerialNumber()
        {
            var industrialCameraConfig = GetIndustrialCameraConfig();
            if (industrialCameraConfig != null)
            {
                return industrialCameraConfig.SerialNumber;
            }
            return "";
        }

        public override async Task InitServiceAsync()
        {
            _faileldIntervalTime = App.Configuration.GetSection("FaileldIntervalTime").Get<int>();//识别程序运行监控初始化
            if (_faileldIntervalTime > 0)
            {
                //获取所有参数
                //JinhengIOT_PushData CameraFaileld = App.Configuration.GetSection("CameraFaileld").Get<JinhengIOT_PushData>();
                //_IOTParams.Add(KeyConstants.CameraFaileldCount, CameraFaileld);

                //JinhengIOT_PushData CameraIntervalFaileld = App.Configuration.GetSection("CameraIntervalFaileld").Get<JinhengIOT_PushData>();
                //_IOTParams.Add(KeyConstants.CameraIntervalFaileldCount, CameraIntervalFaileld);

                //JinhengIOT_PushData RecognitionFaileld = App.Configuration.GetSection("RecognitionFaileld").Get<JinhengIOT_PushData>();
                //_IOTParams.Add(KeyConstants.RecognitionFaileldCount, RecognitionFaileld);

                //JinhengIOT_PushData RecognitionIntervalFaileld = App.Configuration.GetSection("RecognitionIntervalFaileld").Get<JinhengIOT_PushData>();
                //_IOTParams.Add(KeyConstants.RecognitionIntervalFaileldCount, RecognitionIntervalFaileld);

                //_mqttOptions = App.Configuration.GetSection("MqttOptions").Get<MqttOptions>();

                //_sendIotTimer = new Timer(SendIotTimerCallback, null, 10000, 10 * 1000);
            }
            InitTakePhotoChannel();
            if (MemoryCache.IsHkIndustrialCameraInit)
            {
                AddLogContent($"工业相机 {_industrialCameraServiceImpl.GetSerialNumber()} SDK 初始化成功");
            }
            else
            {
                AddLogContent($"工业相机 {_industrialCameraServiceImpl.GetSerialNumber()} SDK 初始化失败");
            }
            await Task.CompletedTask;
        }


        public void SetTriggerMode()
        {
            try
            {
                _industrialCameraServiceImpl.SetTriggerMode(isContinuesTrigger);
            }
            catch (Exception ex)
            {
                _baseLogger.LogError(ex, ex.Message);
            }
        }

        private void InitIndustrialCamera()
        {
            if (_industrialCameraServiceImpl.CreateDevice())
            {
                industrialCameraErrorCount = 0;
                _industrialCameraServiceImpl.SetAcquisitionMode();
                _industrialCameraServiceImpl.SetTriggerMode(isContinuesTrigger);
                SetParameter();
                AddLogContent($"工业相机 {_industrialCameraServiceImpl.GetSerialNumber()} 连接成功  {isContinuesTrigger}");
                if (_industrialCameraServiceImpl.StartGrabbing())
                {
                    AddLogContent($"工业相机 {_industrialCameraServiceImpl.GetSerialNumber()} 开始采集成功");
                    AddCameraFaileldCount(true);
                }
                else
                {
                    AddLogContent($"工业相机 {_industrialCameraServiceImpl.GetSerialNumber()} 开始采集失败");
                    AddCameraFaileldCount(false);
                }
            }
            else
            {
                if (industrialCameraErrorCount % 1000 == 0)
                {
                    AddLogContent($"工业相机 {_industrialCameraServiceImpl.GetSerialNumber()} 连接失败");
                }
                industrialCameraErrorCount++;
                AddCameraFaileldCount(false);
            }
        }

        public override void InitTimer()
        {
            //开始连接
            _industrialCameraServiceImpl = new IndustrialCameraServiceImpl(GetIndustrialCameraSerialNumber());
            InitIndustrialCamera();
            base.InitTimer();
            //_huaweiCloudObsTimer = new Timer(HuaweiCloudObsTimerCallback, null, 10000, 60000 * 5);
            _grabberGetImageTimer = new Timer(async (state) =>
            {
                try
                {
                    if (Interlocked.Read(ref _grabberGetImageTimerlocker) == 0)
                    {
                        Interlocked.Exchange(ref _grabberGetImageTimerlocker, 1);
                        try
                        {
                            Stopwatch stopwatch = Stopwatch.StartNew();

                            var device = _industrialCameraServiceImpl.GetDevice();
                            if (device == null || !device.IsConnected)
                            {
                                InitIndustrialCamera();
                                _baseLogger.LogError($"重新登陆相机设备 {_industrialCameraServiceImpl.GetSerialNumber()}");
                            }
                            device = _industrialCameraServiceImpl.GetDevice();
                            if (device == null || !device.IsConnected)
                            {
                                _baseLogger.LogError($"获取相机设备失败 {_industrialCameraServiceImpl.GetSerialNumber()}");
                                AddCameraFaileldCount(false);
                                return;
                            }

                            device = _industrialCameraServiceImpl.GetDevice();
                            if (device != null)
                            {
                                _baseLogger.LogError($"进入拍照 {_industrialCameraServiceImpl.GetSerialNumber()}");
                                await StreamGrabberGetImageBuffer(device);//拍照
                            }
                            stopwatch.Stop();
                            if (stopwatch.Elapsed > TimeSpan.FromMilliseconds(5000))
                            {
                                _baseLogger.LogWarning($"相机取图 {_industrialCameraServiceImpl.GetSerialNumber()} 耗时 {stopwatch.ElapsedMilliseconds} {DateTime.Now} ");
                            }
                        }
                        catch (Exception ex)
                        {
                            _baseLogger.LogError(ex, ex.Message);
                        }
                        finally
                        {
                            Interlocked.Exchange(ref _grabberGetImageTimerlocker, 0);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _baseLogger.LogError(ex, ex.Message);
                }
            }, null, 2000, 1000);//20
        }

        private DateTime _previousTakePhotoDateTime = DateTime.MinValue;
        private async Task StreamGrabberGetImageBuffer(IDevice device)
        {
            try
            {
                Stopwatch stopwatch = Stopwatch.StartNew();

                IFrameOut frameOut = null;

                var result1 = device.StreamGrabber.GetImageBuffer(1000, out frameOut);
                if (result1 == MvError.MV_OK)
                {
                    industrialCameraError = 0;
                    if (true) //(await GetIsTakePhotoImage())//判断是否拍照
                    {
                        var consecutivePhotoIntervals = App.Configuration.GetSection("AppSettings:ConsecutivePhotoIntervals").Get<int>();
                        if (consecutivePhotoIntervals <= 0)
                        {
                            consecutivePhotoIntervals = 5;
                        }
                        if (true)//((DateTime.Now - _previousTakePhotoDateTime) >= TimeSpan.FromSeconds(consecutivePhotoIntervals))
                        {
                            _previousTakePhotoDateTime = DateTime.Now;

                            Stopwatch stopwatch2 = Stopwatch.StartNew();
                            int imageCount = 1;
                            DateTime endDateTime = DateTime.Now.AddSeconds(3);
                            List<TakePhotoPathDto> takePhotoPathDto = new List<TakePhotoPathDto>();
                            string fileNamePrefix = $"{DateTime.Now.ToString("yyyyMMddHHmmssfff")}";
                            //var continuousTakePhotoCount = App.Configuration.GetSection("AppSettings:ContinuousTakePhotoCount").Get<int>();
                            var continuousTakePhotoCount = GetTakePhotoCount();
                            var waitImageTime = await GetWaitImageTime();
                            if (continuousTakePhotoCount <= 0)
                            {
                                continuousTakePhotoCount = 2;
                            }
                            do
                            {
                                try
                                {
                                    if (imageCount > 1)
                                    {
                                        result1 = device.StreamGrabber.GetImageBuffer(1000, out frameOut);
                                    }
                                    await AddLogContentAsync($"工业相机开始取图 {_industrialCameraServiceImpl.GetSerialNumber()}   {imageCount}/{continuousTakePhotoCount}。。。");
                                    var frameForSave = frameOut.Clone() as IFrameOut;
                                    if (frameForSave != null)
                                    {
                                        var ret = SaveImageToFile(frameForSave.Image, fileNamePrefix, imageCount);
                                        takePhotoPathDto.Add(new TakePhotoPathDto()
                                        {
                                            photo_address = ret.photo_address,
                                            fileName = ret.fileName,
                                            index = imageCount
                                        });
                                    }
                                    frameForSave?.Dispose();
                                    device.StreamGrabber.FreeImageBuffer(frameOut);
                                }
                                catch (Exception ex)
                                {
                                    await AddLogContentAsync($"工业相机取图失败 {_industrialCameraServiceImpl.GetSerialNumber()}   {imageCount}/{continuousTakePhotoCount}。。。");
                                    _baseLogger.LogError(ex, ex.Message);
                                }
                                imageCount++;

                                if (waitImageTime > 0)//等待多久后取图
                                {
                                    Thread.Sleep(waitImageTime);
                                }
                            } while (imageCount <= continuousTakePhotoCount && DateTime.Now <= endDateTime);
                            await SaveImageValue();
                            _takePhotoChannel.Writer.TryWrite(takePhotoPathDto);
                            stopwatch2.Stop();
                            await AddLogContentAsync($"工业相机取图识别结束 {_industrialCameraServiceImpl.GetSerialNumber()}  耗时{stopwatch2.ElapsedMilliseconds}ms");
                        }
                        else
                        {
                            await AddLogContentAsync($"取图间隔较短，取消取图 {_industrialCameraServiceImpl.GetSerialNumber()}  TotalSeconds:{(DateTime.Now - _previousTakePhotoDateTime).TotalSeconds}");
                        }
                    }
                    ShowPhotoEvent?.Invoke(device.ImageRender, device.ImageSaver, frameOut.Image);
                    device.StreamGrabber.FreeImageBuffer(frameOut);
                    AddCameraFaileldCount(true);
                }
                else
                {
                    if (result1 != MvError.MV_E_NODATA)
                    {
                        industrialCameraError++;
                        _baseLogger.LogError($"获取图片失败 {_industrialCameraServiceImpl.GetSerialNumber()}  {result1}");
                    }
                    if (industrialCameraError > 10)
                    {
                        industrialCameraError = 0;
                        _industrialCameraServiceImpl.DisposeDevice();
                    }
                    AddCameraFaileldCount(false);
                }
                stopwatch.Stop();
                if (stopwatch.ElapsedMilliseconds > 200 && result1 == MvError.MV_OK)
                {
                    _baseLogger.LogError($"取图耗时 {_industrialCameraServiceImpl.GetSerialNumber()} {stopwatch.ElapsedMilliseconds}ms");
                }
            }
            catch (Exception ex)
            {
                _baseLogger.LogError(ex, ex.Message);
            }
        }

        public void AddCameraFaileldCount(bool value)
        {
            if (_faileldIntervalTime > 0)
            {
                if (value)
                {
                    Interlocked.Exchange(ref _cameraFaileldCount, 0);//清零
                }
                else//加一
                {
                    Interlocked.Increment(ref _cameraIntervalFaileldCount);
                    Interlocked.Increment(ref _cameraFaileldCount);
                }
            }
        }

        public virtual async Task<int> GetWaitImageTime()
        {
            return -1;
        }

        private (string photo_address, string fileName) SaveImageToFile(IImage image, string fileNamePrefix, int index)
        {
            string photo_address = "";
            string fileName = $"{fileNamePrefix}_{index}.jpg";
            try
            {
                var saveDirectory = App.Configuration.GetSection("AppSettings:SaveDirectory").Get<string>();
                string directory = Path.Combine(saveDirectory, DateTime.Now.ToString("yyyyMMdd"));
                directory = Path.Combine(directory, _serial);
                if (!Directory.Exists(directory))//如果不存在就创建file文件夹
                {
                    Directory.CreateDirectory(directory);
                }
                photo_address = Path.Combine(directory, $"{fileName}");
                ImageFormatInfo imageFormatInfo = new ImageFormatInfo();
                imageFormatInfo.FormatType = ImageFormatType.Jpeg;
                imageFormatInfo.JpegQuality = 80;
                var device = _industrialCameraServiceImpl.GetDevice();
                device.ImageSaver.SaveImageToFile(photo_address, image, imageFormatInfo, CFAMethod.Equilibrated);
            }
            catch (Exception ex)
            {
                _baseLogger.LogError(ex, ex.Message);
            }
            return (photo_address, fileName);
        }

        public override void SetPhotoTriggerConfig(bool _isContinues)
        {
            isContinuesTrigger = _isContinues;
            try
            {
                var device = _industrialCameraServiceImpl.GetDevice();
                if (device == null)
                {
                    _industrialCameraServiceImpl.CreateDevice();
                    _baseLogger.LogError($"重新登陆相机设备");
                }
                _industrialCameraServiceImpl.SetTriggerMode(isContinuesTrigger);
            }
            catch (Exception ex)
            {
                _baseLogger.LogError(ex, ex.Message);
            }
        }


        public override async Task TimerExecuteTaskAsync()
        {
            try
            {
                if (!isContinuesTrigger)
                {
                    if (await GetIsSetTriggerSoftware())
                    {
                        _industrialCameraServiceImpl.SetTriggerSoftware();
                    }
                }
            }
            catch (Exception ex)
            {
                _baseLogger.LogError(ex, ex.Message);
            }
        }


        /// <summary>
        /// 调用识别程序：将取到的所有拍摄图片，调用算法HTTP接口，最后拿到效果最理想的那次识别结果
        /// </summary>
        /// <param name="heatNoStatusInfo">数据</param>
        /// <param name="photoAddress">所有取图图片的地址</param>
        /// <param name="referenceHeatNoInfoDtos">参考的炉号和顺序号</param>
        /// <returns></returns>
        //public virtual async Task<HeatNoStatusInfo> RequestIdentifyInterface(HeatNoStatusInfo heatNoStatusInfo, List<string> photoAddress)
        //{
        //    Stopwatch stopwatch = Stopwatch.StartNew();
        //    //调用http接口
        //    //var aiHttpAddresses = App.Configuration.GetSection("AppSettings:AiHttpAddresses").Get<string>();
        //    var aiHttpAddresses = await GetAiHttpAddresses();
        //    var aiHttpMethod = App.Configuration.GetSection("AppSettings:AiHttpMethod").Get<string>();
        //    List<IdentifyResultDetails> identifyResultDetails = new List<IdentifyResultDetails>();
        //    try
        //    {
        //        string heat_number = heatNoStatusInfo.reference_heat_no;
        //        if (string.IsNullOrWhiteSpace(heat_number))
        //        {
        //            heat_number = "00000000";
        //        }
        //        var dto = new AiPostBodyDto()
        //        {
        //            heat_number = heat_number,
        //            picture_path = string.Join("#", photoAddress),
        //            station_id = 1
        //        };

        //        await AddLogContentAsync($"发送识别参数 heat_number:{dto.heat_number} picture_path：{dto.picture_path}");

        //        var result = await HttpHelper.PostApiAsync<AiMultiResultDto>(aiHttpAddresses, null, aiHttpMethod, dto);

        //        await AddLogContentAsync($"接收识别参数 :{JsonConvert.SerializeObject(result)}");
        //        if (result != null && result.all_results != null)
        //        {
        //            int index = -1;

        //            if (result.duanmian == "no")
        //            {
        //                heatNoStatusInfo.info2 += "|图片无有效端面(拍摄位置不对)";
        //            }
        //            else if (result.duanmian == "mohu")
        //            {
        //                heatNoStatusInfo.info2 += "|图片无有效端面(拍摄不清晰)";
        //            }

        //            foreach (var item in result.all_results)
        //            {
        //                IdentifyResultDetails identifyResultDetails1 = new IdentifyResultDetails();
        //                try
        //                {
        //                    index++;
        //                    identifyResultDetails1.identify_info = item.state_flag;
        //                    identifyResultDetails1.identify_photo_address = item.picture_path.Trim();
        //                    identifyResultDetails1.identify_result = item.result.Trim();
        //                    identifyResultDetails1.checkState = Model.Enum.CheckState.None;
        //                    identifyResultDetails1.kind = Model.Enum.KindType.None;
        //                    identifyResultDetails1.heatno_status_info_record_id = heatNoStatusInfo.RecordId;
        //                    if (_industrialCameraServiceImpl != null)
        //                    {
        //                        identifyResultDetails1.camera_ipAddress = _industrialCameraServiceImpl.GetIPAddress();//正常连接，SDK读取的相机（IP地址）
        //                        identifyResultDetails1.camera_number = _industrialCameraServiceImpl.GetSerialNumber();//相机（序列号）
        //                    }
        //                    else
        //                    {
        //                        identifyResultDetails1.camera_number = GetIndustrialCameraSerialNumber();//配置文件相机（序列号）
        //                    }
        //                    var industrialCameraConfig = GetIndustrialCameraConfig();
        //                    if (industrialCameraConfig != null)
        //                    {
        //                        identifyResultDetails1.camera_name = industrialCameraConfig.Name;//识别点位名称
        //                    }
        //                    try
        //                    {
        //                        if (photoAddress.Count >= index)//取图数量大于识别结果数。数量以识别结果数为准
        //                        {
        //                            identifyResultDetails1.photo_address = photoAddress[index];
        //                            identifyResultDetails1.file_name = Path.GetFileName(identifyResultDetails1.photo_address);
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        _baseLogger.LogError(ex, ex.Message);
        //                    }
        //                    if (item.state_flag.Equals("OK", StringComparison.OrdinalIgnoreCase))
        //                    {
        //                        HeatNoStatusInfo heatNoStatusInfo3 = null;
        //                        identifyResultDetails1.identifyState = Model.Enum.IdentifyState.Success;
        //                        if (item.zifu_type.Contains("Penma", StringComparison.OrdinalIgnoreCase))
        //                        {
        //                            heatNoStatusInfo3 = _aiResultHandleService.PenmaHandle(item.result.Trim(), heatNoStatusInfo);
        //                        }
        //                        else if (item.zifu_type.Contains("Gangyin", StringComparison.OrdinalIgnoreCase))
        //                        {
        //                            heatNoStatusInfo3 = _aiResultHandleService.GangyinHandle(item.result.Trim(), heatNoStatusInfo);
        //                        }
        //                        else if (item.zifu_type.Contains("Tiebiao", StringComparison.OrdinalIgnoreCase))
        //                        {
        //                            heatNoStatusInfo3 = _aiResultHandleService.TiebiaoHandle(item.result.Trim(), heatNoStatusInfo, heatNoStatusInfo.reference_heat_no);
        //                        }
        //                        else if (item.zifu_type.Contains("QRcode", StringComparison.OrdinalIgnoreCase))
        //                        {
        //                            heatNoStatusInfo3 = _aiResultHandleService.QRcodeHandle(item.result.Trim(), heatNoStatusInfo, heatNoStatusInfo.reference_heat_no, heatNoStatusInfo.reference_heat_no2);
        //                        }
        //                        if (heatNoStatusInfo3 != null)
        //                        {
        //                            identifyResultDetails1.kind = heatNoStatusInfo3.kind;
        //                            identifyResultDetails1.identify_flow_seq_no = heatNoStatusInfo3.identify_flow_seq_no;
        //                            identifyResultDetails1.identify_heat_no = heatNoStatusInfo3.identify_heat_no;
        //                        }
        //                    }
        //                    else if (item.state_flag.Equals("NG", StringComparison.OrdinalIgnoreCase))
        //                    {
        //                        var heatNoStatusInfo3 = _aiResultHandleService.NgHandle(item.result.Trim(), item.zifu_type.Trim(), heatNoStatusInfo);
        //                        identifyResultDetails1.kind = heatNoStatusInfo3.kind;
        //                        identifyResultDetails1.identifyState = Model.Enum.IdentifyState.Failure;
        //                    }
        //                    if (string.IsNullOrWhiteSpace(identifyResultDetails1.identify_result))
        //                    {
        //                        identifyResultDetails1.kind = Model.Enum.KindType.NoContent;
        //                    }

        //                    var checkRet2 = HeatNoCheckHandle.CheckHeatNo(heatNoStatusInfo.identify_heat_no);
        //                    if (!checkRet2.result)
        //                    {
        //                        identifyResultDetails1.identify_heat_no = "";
        //                        identifyResultDetails1.info = checkRet2.info;

        //                        if (!string.IsNullOrEmpty(heatNoStatusInfo.reference_heat_no))
        //                        {
        //                            identifyResultDetails1.checkState = Model.Enum.CheckState.CheckFailure;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        //判断是否成功
        //                        if (!string.IsNullOrWhiteSpace(heatNoStatusInfo.identify_heat_no))
        //                        {
        //                            //var pdiInfo = await GetReferenceHeatNoInfoDtoAsync(identifyResultDetails1.identify_heat_no);
        //                            if (heatNoStatusInfo.reference_heat_no == identifyResultDetails1.identify_heat_no)
        //                            {
        //                                identifyResultDetails1.checkState = Model.Enum.CheckState.CheckSuccess;
        //                            }
        //                            else if (!string.IsNullOrEmpty(heatNoStatusInfo.reference_heat_no))
        //                            {
        //                                identifyResultDetails1.checkState = Model.Enum.CheckState.CheckFailure;
        //                            }
        //                        }
        //                    }

        //                }
        //                catch (Exception ex)
        //                {
        //                    identifyResultDetails1.info += $"|识别异常 {ex.Message}";
        //                    identifyResultDetails1.identifyState = Model.Enum.IdentifyState.Error;
        //                    _baseLogger.LogError(ex, ex.Message);
        //                }
        //                identifyResultDetails.Add(identifyResultDetails1);
        //            }
        //        }
        //        else
        //        {
        //            heatNoStatusInfo.identify_info = "识别结果为空";
        //            heatNoStatusInfo.identifyState = Model.Enum.IdentifyState.ReturnError;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        heatNoStatusInfo.identify_info = $"识别异常 {ex.Message}";
        //        heatNoStatusInfo.identifyState = Model.Enum.IdentifyState.ConnectionFail;
        //        _baseLogger.LogError(ex, ex.Message);
        //    }

        //    stopwatch.Stop();
        //    await AddLogContentAsync($"识别接口调用完成  识别结果：{heatNoStatusInfo.identify_result} 消息：{heatNoStatusInfo.identify_info} 耗时{stopwatch.ElapsedMilliseconds}ms");

        //    if (identifyResultDetails.Any())
        //    {
        //        await _identifyResultDetailsRepository.InsertIdentifyResultDetailsAsync(identifyResultDetails);
        //    }

        //    if (string.IsNullOrWhiteSpace(heatNoStatusInfo.identify_result))
        //    {
        //        heatNoStatusInfo.kind = Model.Enum.KindType.NoContent;
        //    }

        //    //取一个次数最多的
        //    var identifyResultDetail = identifyResultDetails.FirstOrDefault(x => x.checkState == CheckState.CheckSuccess);
        //    if (identifyResultDetail == null)
        //    {
        //        identifyResultDetail = identifyResultDetails.FirstOrDefault(r => !string.IsNullOrEmpty(r.identify_heat_no)); // 取得第一个有炉号的
        //        if (identifyResultDetail == null)
        //        {
        //            identifyResultDetail = identifyResultDetails.FirstOrDefault();
        //        }
        //        AddRecognitionFaileldCount(false);
        //    }
        //    else
        //    {
        //        var mostFrequentRecord = identifyResultDetails.Where(x => x.checkState == CheckState.CheckSuccess)
        //             .Where(r => !string.IsNullOrEmpty(r.identify_flow_seq_no)) // 先过滤掉流支号为空的记录
        //                .GroupBy(r => new { r.identify_heat_no, r.identify_flow_seq_no })
        //                .OrderByDescending(g => g.Count())
        //                .Select(g => new
        //                {
        //                    FurnaceNumber = g.Key.identify_heat_no,
        //                    StreamNumber = g.Key.identify_flow_seq_no,
        //                })
        //                .FirstOrDefault(); // 取得第一个元素，如果没有则返回默认值
        //        if (mostFrequentRecord == null)
        //        {
        //            mostFrequentRecord = identifyResultDetails.Where(x => x.checkState == CheckState.CheckSuccess)
        //              .GroupBy(r => new { r.identify_heat_no, r.identify_flow_seq_no })
        //              .OrderByDescending(g => g.Count())
        //              .Select(g => new
        //              {
        //                  FurnaceNumber = g.Key.identify_heat_no,
        //                  StreamNumber = g.Key.identify_flow_seq_no,
        //              })
        //              .FirstOrDefault(); // 取得第一个元素，如果没有则返回默认值
        //        }
        //        if (mostFrequentRecord != null)
        //        {
        //            identifyResultDetail = identifyResultDetails.FirstOrDefault(x => x.identify_heat_no == mostFrequentRecord.FurnaceNumber && x.identify_flow_seq_no == mostFrequentRecord.StreamNumber);
        //        }
        //        AddRecognitionFaileldCount(true);
        //    }
        //    if (identifyResultDetail != null)
        //    {
        //        heatNoStatusInfo.kind = identifyResultDetail.kind;
        //        heatNoStatusInfo.identify_flow_seq_no = identifyResultDetail.identify_flow_seq_no;
        //        heatNoStatusInfo.identify_heat_no = identifyResultDetail.identify_heat_no;
        //        heatNoStatusInfo.identify_result = identifyResultDetail.identify_result;
        //        heatNoStatusInfo.checkState = identifyResultDetail.checkState;
        //        heatNoStatusInfo.identify_photo_address = identifyResultDetail.identify_photo_address;
        //        heatNoStatusInfo.identify_info = identifyResultDetail.identify_info;
        //        heatNoStatusInfo.identifyState = identifyResultDetail.identifyState;
        //        heatNoStatusInfo.info = identifyResultDetail.info;
        //    }
        //    else
        //    {
        //        heatNoStatusInfo.identifyState = IdentifyState.Failure;
        //    }
        //    heatNoStatusInfo.image_count = photoAddress.Count();
        //    heatNoStatusInfo.identify_success_image_count = identifyResultDetails.Where(x => x.checkState == CheckState.CheckSuccess).Count();

        //    if (!string.IsNullOrWhiteSpace(heatNoStatusInfo.heat_no))
        //    {
        //        heatNoStatusInfo.source_type = HeatNoSourceTypeHandle.GetSourceType(heatNoStatusInfo.heat_no);
        //        heatNoStatusInfo.heat_no_type = heatNoStatusInfo.heat_no.Substring(2, 1);
        //        if (heatNoStatusInfo.heat_no_type == "9")
        //        {
        //            heatNoStatusInfo.heat_no_type = heatNoStatusInfo.heat_no.Substring(2, 2);
        //        }
        //    }

        //    foreach (var item in identifyResultDetails.Where(x => x.checkState != CheckState.CheckSuccess))
        //    {
        //        SaveImageToFailFile(item.photo_address, item.file_name, heatNoStatusInfo.source_type);
        //    }
        //    return heatNoStatusInfo;
        //}

        /// <summary>
        /// 识别调用程序：初始化识别参数
        /// </summary>
        /// <returns></returns>
        //public async Task<HeatNoStatusInfo> IdentifyPhotoStartHandle()
        //{
        //    HeatNoStatusInfo heatNoStatusInfo = new HeatNoStatusInfo()
        //    {
        //        RecordId = App.IDGenerator.GetLongId(),
        //        heatNoState = Model.Enum.HeatNoState.InIdentifyArea,
        //        identifyState = Model.Enum.IdentifyState.None,
        //        dataSendState = Model.Enum.DataSendState.None,
        //        kind = Model.Enum.KindType.None,
        //        checkState = Model.Enum.CheckState.None,
        //        identify_flow_seq_no = "000",
        //        info = "",
        //        info2 = ""
        //    };

        //    if (_industrialCameraServiceImpl != null)
        //    {
        //        heatNoStatusInfo.camera_ipAddress = _industrialCameraServiceImpl.GetIPAddress();
        //        heatNoStatusInfo.camera_number = _industrialCameraServiceImpl.GetSerialNumber();
        //    }
        //    else
        //    {
        //        heatNoStatusInfo.camera_number = GetIndustrialCameraSerialNumber();
        //    }
        //    var industrialCameraConfig = GetIndustrialCameraConfig();
        //    if (industrialCameraConfig != null)
        //    {
        //        heatNoStatusInfo.camera_name = industrialCameraConfig.Name;
        //    }

        //    heatNoStatusInfo.table_name = _heatNoStatusInfoRepository.GetTableName(heatNoStatusInfo.insert_time);
        //    await Task.CompletedTask;
        //    return heatNoStatusInfo;
        //}

        private void InitTakePhotoChannel()
        {
            try
            {
                // 配置通道，设置超出默认容量后进入等待
                var boundedChannelOptions_write = new BoundedChannelOptions(1000)
                {
                    FullMode = BoundedChannelFullMode.DropOldest
                };
                // 创建有限容量通道
                _takePhotoChannel = Channel.CreateBounded<List<TakePhotoPathDto>>(boundedChannelOptions_write);
                _isCancellationRequested = false;
                Task task = Task.Factory.StartNew(async () =>
                {
                    while (!_isCancellationRequested)
                    {
                        try
                        {
                            var messages = await _takePhotoChannel.Reader.ReadAsync();
                            try
                            {
                                Stopwatch stopwatch = Stopwatch.StartNew();
                                await CheckSetPhotoTriggerConfig();
                                await TakePhotoAsync(messages);
                                stopwatch.Stop();
                                if (stopwatch.Elapsed > TimeSpan.FromSeconds(2))
                                {
                                    _baseLogger.LogWarning($"_takePhotoChannel 耗时 {stopwatch.ElapsedMilliseconds} ms {DateTime.Now} ");
                                }
                            }
                            catch (Exception ex)
                            {
                                _baseLogger.LogError(ex, ex.Message);
                            }
                        }
                        catch (Exception ex)
                        {
                            _baseLogger.LogError(ex, ex.Message);
                        }
                    }
                }, TaskCreationOptions.LongRunning);
            }
            catch (Exception ex)
            {
                _baseLogger.LogError(ex, ex.Message);
            }
        }

        public virtual void TrackUpdateSignal(bool value)
        {
            //轨道连锁信号队列
            //TrackDataValue trackDataValue = new TrackDataValue()
            //{
            //    CollectValue = value,
            //    Update = true
            //};
            //redisRepository.HashSetAsync<TrackDataValue>(KeyConstants.TrackKey, KeyConstants.TrackSenderSignalKey1, trackDataValue);
        }

        public override Dictionary<string, string> GetParameter()
        {
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            string exposureTime = _industrialCameraServiceImpl.GetFloatValue("ExposureTime");
            keyValuePairs.Add("ExposureTime", exposureTime);

            string gain = _industrialCameraServiceImpl.GetFloatValue("Gain");
            keyValuePairs.Add("Gain", gain);

            return keyValuePairs;
        }

        public override void SetParameter()
        {
            try
            {
                List<string> strings = new List<string>()
                {
                    "ExposureTime","Gain"
                };
                var ret = _cameraParameterInfoRepository.QueryListByClause(x => strings.Contains(x.Key));
                if (ret != null)
                {
                    foreach (var item in ret)
                    {
                        if (item.Key == "ExposureTime" && !string.IsNullOrWhiteSpace(item.Value))
                        {
                            _industrialCameraServiceImpl.SetExposureTime(float.Parse(item.Value));
                        }
                        else if (item.Key == "Gain" && !string.IsNullOrWhiteSpace(item.Value))
                        {
                            _industrialCameraServiceImpl.SetGain(float.Parse(item.Value));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _baseLogger?.LogError(ex, ex.Message);
            }
        }

        public void AddRecognitionFaileldCount(bool value)
        {
            if (_faileldIntervalTime > 0)
            {
                if (value)
                {
                    Interlocked.Exchange(ref _recognitionFaileldCount, 0);//清零
                }
                else//加一
                {
                    Interlocked.Increment(ref _recognitionIntervalFaileldCount);
                    Interlocked.Increment(ref _recognitionFaileldCount);
                }
            }
        }

    }
}
