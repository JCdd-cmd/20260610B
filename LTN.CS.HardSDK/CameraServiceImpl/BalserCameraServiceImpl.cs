using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MvCamCtrl.NET;
using Basler.Pylon;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LTN.CS.Base.Logging;
using System.Drawing.Imaging;

namespace LTN.CS.HardSDK.CameraServiceImpl
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.HardSDK.CameraServiceImpl/BalserCameraServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/9/25 16:43:44
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/9/25 16:43:44
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class BalserCameraServiceImpl
    {
        // private int CameraNumber = CameraFinder.Enumerate().Count;
        public delegate void CameraImage(Bitmap bmp);
        public event CameraImage CameraImageEvent;
        private Basler.Pylon.Camera camera;
        private PixelDataConverter pxConvert = new PixelDataConverter();
        private bool GrabOver = false;
        private bool isConnect = false;
        /// <summary>
        /// 相机ID
        /// </summary>
        public string UserID { get { return userID; } }
        private string userID = string.Empty;
        private static Serilog.ILogger log = LoggerConfig.GetLogger<BalserCameraServiceImpl>();
        /// <summary>
        /// 实例化第一个找到的相机
        /// </summary>
        public bool BaslerCameraInit(ICameraInfo cameraInfo)
        {
            try
            {
                if (cameraInfo == null)
                {
                    camera = new Camera();
                }
                else
                {
                    camera = new Camera(cameraInfo);
                }
                camera.CameraOpened += Configuration.AcquireContinuous;
                camera.ConnectionLost += Camera_ConnectionLost;
                camera.StreamGrabber.GrabStarted += StreamGrabber_GrabStarted;
                camera.StreamGrabber.ImageGrabbed += StreamGrabber_ImageGrabbed;
                camera.StreamGrabber.GrabStopped += StreamGrabber_GrabStopped;
                camera.Open();
                isConnect = true;
                return true;
            }
            catch (Exception ex)
            {
                isConnect = false;
                log.Error($"BaslerCameraInit，{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 单张采集
        /// </summary>
        public bool GrabImage()
        {
            try
            {
                if (camera.StreamGrabber.IsGrabbing)
                {
                    //NotifyG.Error("相机当前正处于采集状态！");
                    return false;
                }
                else
                {
                    camera.StreamGrabber.Start(1, GrabStrategy.LatestImages, GrabLoop.ProvidedByStreamGrabber);
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 开始连续采集
        /// </summary>
        public bool StartGrabbing()
        {
            try
            {
                if (camera != null && camera.StreamGrabber.IsGrabbing)
                {
                    //NotifyG.Error("相机当前正处于采集状态！");
                    return false;
                }
                else
                {
                    camera.Parameters[PLCamera.AcquisitionMode].SetValue(PLCamera.AcquisitionMode.Continuous);
                    camera.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 停止连续采集
        /// </summary>
        public bool StopGrabbing()
        {
            try
            {
                if (camera != null && camera.StreamGrabber.IsGrabbing)
                {
                    camera.StreamGrabber.Stop();
                }
            }
            catch (Exception ex)
            {
                log.Error($"Close，{ex.Message}");
            }
            return true;
        }

        /// <summary>
        /// 关闭相机,释放相关资源
        /// </summary>
        public bool CloseCamera()
        {
            try
            {
                if (camera != null)
                {
                    camera.Close();
                    camera.Dispose();
                    camera = null;
                }
            }
            catch (Exception ex)
            {
                log.Error($"Close，{ex.Message}");
                return false;
            }
            return true;
        }

        /// 根据相机UserID实例化相机
        /// </summary>
        /// <param name="UserID"></param>
        public bool BaslerCameraInitByUserID(string userID)
        {
            try
            {
                // 枚举相机列表
                List<ICameraInfo> allCameraInfos = CameraFinder.Enumerate();
                foreach (ICameraInfo cameraInfo in allCameraInfos)
                {
                    if (userID == cameraInfo[CameraInfoKey.UserDefinedName])
                    {
                        this.userID = userID;
                        BaslerCameraInit(cameraInfo);
                        break;
                    }
                }
                if (camera == null)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"Close，{ex.Message}");
                return false;
            }
        }
        public bool SetExposureTime(long time)
        {
            try
            {
                camera?.Parameters[PLCamera.ExposureTimeAbs].SetValue(time);
                log.Information("设置相机曝光参数(ms)：" + time);
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"SetExposureTime，{ex.Message}");
                return false;
            }
        }


        public double GetExposureTime()
        {
            try
            {
                if (camera != null)
                {
                    var data = camera.Parameters[PLCamera.ExposureTimeAbs].GetValue();
                    return data;
                }
                else
                {
                    return -1;
                }
            }
            catch (Exception ex)
            {
                log.Error($"GetExposureTime，{ex.Message}");
                return -1;
            }

        }


        private void StreamGrabber_GrabStarted(object sender, EventArgs e)
        {
            GrabOver = true;
        }

        private void StreamGrabber_ImageGrabbed(object sender, ImageGrabbedEventArgs e)
        {
            IGrabResult grabResult = e.GrabResult;
            if (grabResult.IsValid)
            {
                if (GrabOver)
                    CameraImageEvent(GrabResult2Bmp(grabResult));
            }
        }

        private void StreamGrabber_GrabStopped(object sender, GrabStopEventArgs e)
        {
            GrabOver = false;
        }
        private void Camera_ConnectionLost(object sender, EventArgs e)
        {
            camera?.StreamGrabber.Stop();
            CloseCamera();
        }

        public Bitmap GrabResult2Bmp(IGrabResult grabResult)
        {
            Bitmap b = new Bitmap(grabResult.Width, grabResult.Height, PixelFormat.Format32bppRgb);
            BitmapData bmpData = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadWrite, b.PixelFormat);
            pxConvert.OutputPixelFormat = PixelType.BGRA8packed;
            IntPtr bmpIntpr = bmpData.Scan0;
            pxConvert.Convert(bmpIntpr, bmpData.Stride * b.Height, grabResult);
            b.UnlockBits(bmpData);
            return b;
        }

        public bool GetIsConnect()
        {
            return isConnect;
        }
    }
}
