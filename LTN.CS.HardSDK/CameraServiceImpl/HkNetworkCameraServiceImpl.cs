using LTN.CS.Base.Logging;

namespace LTN.CS.HardSDK.CameraServiceImpl
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.HardSDK/HkNetworkCameraServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/3/30 14:08:42
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/3/30 14:08:42
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class HkNetworkCameraServiceImpl
    {
        private Serilog.ILogger log = LoggerConfig.GetLogger<HkNetworkCameraServiceImpl>();

        private int m_lUserID = -1;
        private uint iLastErr = 0;
        private bool m_bInitSDK = false;
        private bool m_bRecord = false;
        private bool m_bTalk = false;
        private int m_lRealHandle = -1;
        private int lVoiceComHandle = -1;
        private string str;

        CHCNetSDK.REALDATACALLBACK RealData = null;
        CHCNetSDK.LOGINRESULTCALLBACK LoginCallBack = null;
        public CHCNetSDK.NET_DVR_PTZPOS m_struPtzCfg;
        public CHCNetSDK.NET_DVR_USER_LOGIN_INFO struLogInfo;
        public CHCNetSDK.NET_DVR_DEVICEINFO_V40 DeviceInfo;
        private CHCNetSDK.EXCEPYIONCALLBACK m_fExceptionCB = null;

        public HkNetworkCameraServiceImpl()
        {
            try
            {
               
            }
            catch (Exception ex)
            {
                log.Error($"初始化相机异常，{ex.Message}");
            }
        }
        public void SetExceptionCallBack()
        {
            //设置异常消息回调函数
            if (m_fExceptionCB == null)
            {
                m_fExceptionCB = new CHCNetSDK.EXCEPYIONCALLBACK(cbExceptionCB);
            }
            CHCNetSDK.NET_DVR_SetExceptionCallBack_V30(0, IntPtr.Zero, m_fExceptionCB, IntPtr.Zero);
        }
        public void cbExceptionCB(uint dwType, int lUserID, int lHandle, IntPtr pUser)
        {
            //异常消息信息类型
            string stringAlarm = "异常消息回调，信息类型：0x" + Convert.ToString(dwType, 16) + ", lUserID:" + lUserID + ", lHandle:" + lHandle;
            log.Error($"cbExceptionCB，{stringAlarm}");
        }
        public bool GetIsConnect()
        {
            return m_lUserID >= 0;
        }

        public bool GetIsRealPlay()
        {
            return GetIsConnect() && m_lRealHandle > 0;
        }

        public bool Login(string ip, string userName = "admin", string password = "abc1234", int port = 8000)
        {
            try
            {
                if (m_lUserID < 0)
                {
                    struLogInfo = new CHCNetSDK.NET_DVR_USER_LOGIN_INFO();

                    //设备IP地址或者域名
                    byte[] byIP = System.Text.Encoding.Default.GetBytes(ip);
                    struLogInfo.sDeviceAddress = new byte[129];
                    byIP.CopyTo(struLogInfo.sDeviceAddress, 0);

                    //设备用户名
                    byte[] byUserName = System.Text.Encoding.Default.GetBytes(userName);
                    struLogInfo.sUserName = new byte[64];
                    byUserName.CopyTo(struLogInfo.sUserName, 0);

                    //设备密码
                    byte[] byPassword = System.Text.Encoding.Default.GetBytes(password);
                    struLogInfo.sPassword = new byte[64];
                    byPassword.CopyTo(struLogInfo.sPassword, 0);

                    struLogInfo.wPort = (ushort)port;//设备服务端口号

                    if (LoginCallBack == null)
                    {
                        LoginCallBack = new CHCNetSDK.LOGINRESULTCALLBACK(cbLoginCallBack);//注册回调函数                    
                    }
                    struLogInfo.cbLoginResult = LoginCallBack;
                    struLogInfo.bUseAsynLogin = false; //是否异步登录：0- 否，1- 是 

                    DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V40();

                    //登录设备 Login the device
                    m_lUserID = CHCNetSDK.NET_DVR_Login_V40(ref struLogInfo, ref DeviceInfo);
                    if (m_lUserID < 0)
                    {
                        iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                        str = "NET_DVR_Login_V40 failed, error code= " + iLastErr; //登录失败，输出错误号
                        log.Error(str);
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"登录异常，{ex.Message}");
            }
            return false;
        }
        public void cbLoginCallBack(int lUserID, int dwResult, IntPtr lpDeviceInfo, IntPtr pUser)
        {
            string strLoginCallBack = "登录设备，lUserID：" + lUserID + "，dwResult：" + dwResult;
            if (dwResult == 0)
            {
                uint iErrCode = CHCNetSDK.NET_DVR_GetLastError();
                strLoginCallBack = strLoginCallBack + "，错误号:" + iErrCode;
            }
            log.Information($"cbLoginCallBack，{strLoginCallBack}");
        }
        public bool Logout()
        {
            try
            {
                //注销登录 Logout the device
                if (m_lRealHandle >= 0)
                {
                    log.Error("Please stop live view firstly");
                    return false;
                }

                if (!CHCNetSDK.NET_DVR_Logout(m_lUserID))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    log.Error("NET_DVR_Logout failed, error code= " + iLastErr);
                    m_lUserID = -1;
                    //CHCNetSDK.NET_DVR_Cleanup();//释放SDK资源
                    return false;
                }
                m_lUserID = -1;
                //CHCNetSDK.NET_DVR_Cleanup();//释放SDK资源
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"注销登录异常，{ex.Message}");
            }
            return false;
        }

        public bool RealPlay(IntPtr hPlayWnd, int channel = 1, string streamID = "")
        {
            if (m_lUserID < 0)
            {
                log.Error("Please login the device firstly");
                return false;
            }
            try
            {
                if (m_lRealHandle < 0)
                {
                    CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
                    lpPreviewInfo.hPlayWnd = hPlayWnd;//预览窗口
                    lpPreviewInfo.lChannel = channel;//预te览的设备通道
                    lpPreviewInfo.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
                    lpPreviewInfo.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
                    lpPreviewInfo.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
                    lpPreviewInfo.dwDisplayBufNum = 1; //播放库播放缓冲区最大缓冲帧数
                    lpPreviewInfo.byProtoType = 0;
                    lpPreviewInfo.byPreviewMode = 0;

                    if (!string.IsNullOrWhiteSpace(streamID))
                    {
                        lpPreviewInfo.lChannel = -1;
                        byte[] byStreamID = System.Text.Encoding.Default.GetBytes(streamID);
                        lpPreviewInfo.byStreamID = new byte[32];
                        byStreamID.CopyTo(lpPreviewInfo.byStreamID, 0);
                    }

                    //if (RealData == null)
                    //{
                    //    RealData = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);//预览实时流回调函数
                    //}

                    IntPtr pUser = new IntPtr();//用户数据

                    //打开预览 Start live view 
                    m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, null/*RealData*/, pUser);
                    if (m_lRealHandle < 0)
                    {
                        iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                        str = "NET_DVR_RealPlay_V40 failed, error code= " + iLastErr; //预览失败，输出错误号
                        log.Error($"预览失败，{str}");
                        return false;
                    }
                    //预览成功
                    return true;
                }
            }
            catch (Exception ex)
            {
                log.Error($"预览异常，{ex.Message}");
            }
            return false;
        }
        public bool StopRealPlay()
        {
            try
            {
                if (m_lRealHandle >= 0)
                {
                    //停止预览 Stop live view 
                    if (!CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle))
                    {
                        iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                        str = "NET_DVR_StopRealPlay failed, error code= " + iLastErr;
                        log.Error(str);
                        m_lRealHandle = -1;
                        return false;
                    }
                    m_lRealHandle = -1;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                log.Error($"停止预览异常，{ex.Message}");
            }
            return false;
        }

        //public void RealDataCallBack(Int32 lRealHandle, UInt32 dwDataType, IntPtr pBuffer, UInt32 dwBufSize, IntPtr pUser)
        //{
        //    if (dwBufSize > 0)
        //    {
        //        byte[] sData = new byte[dwBufSize];
        //        Marshal.Copy(pBuffer, sData, 0, (Int32)dwBufSize);

        //        string str = "实时流数据.ps";
        //        FileStream fs = new FileStream(str, FileMode.Create);
        //        int iLen = (int)dwBufSize;
        //        fs.Write(sData, 0, iLen);
        //        fs.Close();
        //    }
        //}

        public bool SaveBmpImage(string sBmpPicFileName)
        {
            try
            {
                //BMP抓图 Capture a BMP picture
                if (!CHCNetSDK.NET_DVR_CapturePicture(m_lRealHandle, sBmpPicFileName))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_CapturePicture failed, error code= " + iLastErr;
                    log.Error($"保存Bmp图片失败，{str}");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"SaveBmpImage 异常，{ex.Message}");
            }
            return false;
        }

        public bool SaveJepgImage(string sJpegPicFileName, int lChannel = 1)
        {
            try
            {
                CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
                lpJpegPara.wPicQuality = 1; //图像质量 Image quality
                lpJpegPara.wPicSize = 0xff; //抓图分辨率 Picture size: 2- 4CIF，0xff- Auto(使用当前码流分辨率)，抓图分辨率需要设备支持，更多取值请参考SDK文档

                //JPEG抓图 Capture a JPEG picture
                if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, lChannel, ref lpJpegPara, sJpegPicFileName))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_CaptureJPEGPicture failed, error code= " + iLastErr;
                    log.Error($"保存Jepg图片失败，{str}");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"SaveJepgImage 异常，{ex.Message}");
            }
            return false;
        }

        /// <summary>
        /// 抓图字节
        /// </summary>
        /// <returns></returns>
        public byte[] maunakSnapPicture(int channel = 1, uint iBuffSize = 1024 * 10000)
        {
            try
            {
                CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
                lpJpegPara.wPicQuality = 0; //图像质量 Image quality
                lpJpegPara.wPicSize = 0xff; //抓图分辨率 Picture size: 0xff-Auto(使用当前码流分辨率) 

                //JEPG抓图，数据保存在缓冲区中 Capture a JPEG picture and save in the buffer
                //uint iBuffSize = 1024 * 10000; //缓冲区大小需要不小于一张图片数据的大小 The buffer size should not be less than the picture size
                byte[] byJpegPicBuffer = new byte[iBuffSize];
                uint dwSizeReturned = 0;

                if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture_NEW(m_lUserID, channel, ref lpJpegPara, byJpegPicBuffer, iBuffSize, ref dwSizeReturned))
                {
                    var iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    var str = "NET_DVR_CaptureJPEGPicture_NEW failed, error code= " + iLastErr;
                    log.Error(str);
                    return null;
                }
                else
                {
                    //var bitmap = new System.Drawing.Bitmap(new MemoryStream(byJpegPicBuffer, 0, (int)dwSizeReturned));
                    return byJpegPicBuffer;
                }
            }
            catch (Exception ex)
            {
                log.Error($"maunakSnapPicture 异常，{ex.Message}");
                return null;
            }
        }
    }
}
