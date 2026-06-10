using Autofac.Core;
using LTN.CS.Base.Logging;
using MvCameraControl;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LTN.CS.HardSDK.CameraServiceImpl
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.HardSDK.Freamework.HkIndustrialCamera/IndustrialCameraServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 15:57:28
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 15:57:28
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class IndustrialCameraServiceImpl
    {
        private static Serilog.ILogger log = LoggerConfig.GetLogger<IndustrialCameraServiceImpl>();

        private readonly DeviceTLayerType enumTLayerType = DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice
             | DeviceTLayerType.MvGenTLGigEDevice | DeviceTLayerType.MvGenTLCXPDevice | DeviceTLayerType.MvGenTLCameraLinkDevice | DeviceTLayerType.MvGenTLXoFDevice;

        private IDevice device;
        public bool IsConnect = false;
        public bool IsStartGrabbing = false;
        private IServiceProvider _serviceProvider;
        private string _serialNumber = "";
        private string _ipAddress = "";
        public IndustrialCameraServiceImpl(string serialNumber)
        {
            if (!string.IsNullOrWhiteSpace(serialNumber))
            {
                _serialNumber = serialNumber.Trim();
            }
            try
            {
                if (!MemoryCache.IsHkIndustrialCameraInit)
                {
                    MemoryCache.IsHkIndustrialCameraInit = true;
                    SDKSystem.Initialize();
                    log.Error($"SDKSystem Initialize");
                }
            }
            catch (Exception ex)
            {
                log.Error($"初始化相机异常，{ex.Message}");
            }
        }
        public string GetSerialNumber()
        {
            return _serialNumber;
        }

        public string GetIPAddress()
        {
            return _ipAddress;
        }

        public bool GetIsConnect()
        {
            if (device != null)
            {
                IsConnect = device.IsConnected;

            }
            else
            {
                IsConnect = false;
            }
            return IsConnect;
        }
        public uint IpStringToUInt(string ip)
        {
            string[] array = ip.Split('.');
            if (array.Length != 4)
            {
                return 0u;
            }
            return uint.Parse(array[0]) << 24 | uint.Parse(array[1]) << 16 | uint.Parse(array[2]) << 8 | uint.Parse(array[3]);
        }

        public List<IDeviceInfo> EnumDevices()
        {

            List<IDeviceInfo> deviceInfos = new List<IDeviceInfo>();
            DeviceEnumerator.EnumDevices(enumTLayerType, out deviceInfos);
            return deviceInfos;
        }

        public IDevice GetDevice()
        {
            return device;
        }
        public bool CreateDevice()
        {
            try
            {
                DisposeDevice();

                IDeviceInfo deviceInfo = null;
                List<IDeviceInfo> deviceInfos = EnumDevices();
                foreach (var item in deviceInfos)
                {
                    if (item is IGigEDeviceInfo gigEDeviceInfo)
                    {
                        if (gigEDeviceInfo.SerialNumber.Trim() == _serialNumber)
                        {
                            deviceInfo = item;
                            break;
                        }
                        log.Error($"aaaa，{gigEDeviceInfo.SerialNumber} {_serialNumber}");
                    }
                }
                if (deviceInfo == null)
                {
                    deviceInfo = deviceInfos.FirstOrDefault();
                }
                if (deviceInfo != null)
                {
                    _serialNumber = deviceInfo.SerialNumber;
                    // ch:打开设备 | en:Open device
                    device = DeviceFactory.CreateDevice(deviceInfo);
                    IsConnect = true;


                }
                else
                {
                    IsConnect = false;
                }
            }
            catch (Exception ex)
            {
                log.Error($"相机创建异常，{_serialNumber} {ex.Message}");
                IsConnect = false;
                return false;
            }
            if (device != null)
            {
                int result = device.Open();
                if (result != MvError.MV_OK)
                {
                    log.Error($"相机打开失败，{_serialNumber} {result}");
                    DisposeDevice();
                    return false;
                }
                else
                {
                    log.Error($"相机打开成功，{_serialNumber} {result}");
                }

                device.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous");
                device.Parameters.SetEnumValueByString("TriggerMode", "Off");
                return true;
            }
            return false;
        }

        public void DisposeDevice()
        {
            device?.Dispose();
            device = null;
            IsConnect = false;
        }

        public void SetIGigEDevice()
        {
            //ch: 判断是否为gige设备 | en: Determine whether it is a GigE device
            if (device is IGigEDevice gigEDevice)
            {
                //ch: 转换为gigE设备 | en: Convert to Gige device
                // ch:探测网络最佳包大小(只对GigE相机有效) | en:Detection network optimal package size(It only works for the GigE camera)
                int optionPacketSize;
                var result = gigEDevice.GetOptimalPacketSize(out optionPacketSize);
                if (result != MvError.MV_OK)
                {
                    log.Error("Warning: Get Packet Size failed!", result);
                }
                else
                {
                    result = device.Parameters.SetIntValue("GevSCPSPacketSize", optionPacketSize);
                    if (result != MvError.MV_OK)
                    {
                        log.Error("Warning: Set Packet Size failed!", result);
                    }
                }
            }
        }
        public bool StopGrabbing()
        {
            bool isGrabbing = false;
            try
            {
                if (device != null)
                {
                    if (IsStartGrabbing)
                    {
                        // ch:开始采集 | en:Start Grabbing
                        int result = device.StreamGrabber.StopGrabbing();
                        if (result == MvError.MV_OK)
                        {
                            isGrabbing = true;
                        }
                        else
                        {
                            log.Error($"相机停止采集失败，{result}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"相机停止采集异常，{ex.Message}");
            }
            IsStartGrabbing = isGrabbing;
            return isGrabbing;
        }
        public bool StartGrabbing()
        {
            bool isGrabbing = false;
            try
            {
                if (device != null)
                {
                    if (!IsStartGrabbing)
                    {
                        // ch:开始采集 | en:Start Grabbing
                        int result = device.StreamGrabber.StartGrabbing();
                        if (result == MvError.MV_OK)
                        {
                            isGrabbing = true;
                        }
                        else
                        {
                            log.Error($"相机开启采集失败，{result}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"相机开启采集异常，{ex.Message}");
            }
            IsStartGrabbing = isGrabbing;
            return isGrabbing;
        }
        public void SetAcquisitionMode()
        {
            try
            {
                if (device != null)
                {
                    device.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous");
                }
            }
            catch (Exception ex)
            {
                log.Error($"SetContinuesMode，{ex.Message}");
            }
        }

        public void SetTriggerMode(bool IsContinues)
        {
            try
            {
                if (device != null)
                {
                    if (IsContinues)
                    {
                        device.Parameters.SetEnumValueByString("TriggerMode", "Off");
                    }
                    else
                    {
                        device.Parameters.SetEnumValueByString("TriggerMode", "On");
                        device.Parameters.SetEnumValueByString("TriggerSource", "Software");
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"SetTriggerMode，{ex.Message}");
            }
        }

        public void SetTriggerSoftware()
        {
            try
            {
                if (device != null)
                {
                    int result = device.Parameters.SetCommandValue("TriggerSoftware");
                    if (result != MvError.MV_OK)
                    {
                        log.Error("Trigger Software Fail!", result);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"SetTriggerSoftware，{ex.Message}");
            }
        }

        public bool SaveImageToFile(IntPtr hWnd, bool saveImage = false, string filePath = "", ImageFormatType imageFormatType = ImageFormatType.Bmp, CFAMethod cfaMethod = CFAMethod.Equilibrated, uint jpegQuality = 80)
        {
            bool result = false;
            try
            {
                IFrameOut frameOut = null;
                int result1 = MvError.MV_OK;

                result1 = device.StreamGrabber.GetImageBuffer(1000, out frameOut);
                if (result1 == MvError.MV_OK)
                {
                    var frameForSave = frameOut.Clone() as IFrameOut;
                    // ch:渲染图像数据 | en:Display frame
                    device.ImageRender.DisplayOneFrame(hWnd, frameOut.Image);

                    if (saveImage)
                    {
                        // ch:保存图像数据用于保存图像文件 | en:Save frame info for save image
                        // ch:渲染图像数据 | en:Display frame
                        device.ImageSaver.SaveImageToFile(filePath, frameOut.Image, new ImageFormatInfo()
                        {
                            FormatType = imageFormatType,
                            JpegQuality = jpegQuality
                        }, cfaMethod);
                    }
                    // ch:释放帧信息 | en:Free frame info
                    device.StreamGrabber.FreeImageBuffer(frameOut);

                    result = true;
                }
                else
                {
                    log.Error($"相机保存图片失败，{result}");
                }
            }
            catch (Exception ex)
            {
                log.Error($"相机保存图片异常，{ex.Message}");
            }
            return result;
        }

        public void SetExposureTime(float tbExposurev)
        {
            try
            {
                if (device != null && tbExposurev > 0)
                {
                    device.Parameters.SetEnumValue("ExposureAuto", 0);
                    int result = device.Parameters.SetFloatValue("ExposureTime", tbExposurev);
                    if (result != MvError.MV_OK)
                    {
                        log.Error("Set Exposure Time Fail!", result);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"SetExposureTime，{ex.Message}");
            }
        }

        public void SetGain(float gain)
        {
            try
            {
                if (device != null && gain >= 0)
                {
                    device.Parameters.SetEnumValue("GainAuto", 0);
                    int result = device.Parameters.SetFloatValue("Gain", gain);
                    if (result != MvError.MV_OK)
                    {
                        log.Error("Set Gain Fail!", result);
                    }
                }

            }
            catch (Exception ex)
            {
                log.Error($"SetGain，{ex.Message}");
            }
        }

        public string GetFloatValue(string key)
        {
            string value = "";
            try
            {
                IFloatValue floatValue;
                int result = device.Parameters.GetFloatValue(key, out floatValue);
                if (result == MvError.MV_OK)
                {
                    value = floatValue.CurValue.ToString("F2");
                }
            }
            catch (Exception ex)
            {
                log.Error($"Get Float Value Fail，{key} {ex.Message}");
            }
            return value;
        }
    }
}
