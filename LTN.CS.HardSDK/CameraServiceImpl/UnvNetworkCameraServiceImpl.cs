using System.Reflection.Metadata;
using LTN.CS.Base.Logging;
using LTN.CS.HardSDK.UnvSDK;
using static LTN.CS.HardSDK.UnvSDK.NETDEVSDK;

namespace LTN.CS.HardSDK.CameraServiceImpl
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.HardSDK.CameraServiceImpl/UnvNetworkCameraServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/8/13 15:33:07
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/8/13 15:33:07
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class UnvNetworkCameraServiceImpl
    {
        private Serilog.ILogger log = LoggerConfig.GetLogger<UnvNetworkCameraServiceImpl>();
        private IntPtr lpDevHandle;
        private IntPtr m_playhandle;
        public bool Login(string iPAddress, string userName, string password, int port, NETDEVSDK.NETDEV_ExceptionCallBack_PF excepCB = null)
        {
            try
            {
                NETDEV_DEVICE_LOGIN_INFO_S pstDevLoginInfo = new NETDEV_DEVICE_LOGIN_INFO_S();
                NETDEV_SELOG_INFO_S pstSELogInfo = new NETDEV_SELOG_INFO_S();
                pstDevLoginInfo.szIPAddr = iPAddress;
                pstDevLoginInfo.dwPort = port;
                pstDevLoginInfo.szUserName = userName;
                pstDevLoginInfo.szPassword = password;
                pstDevLoginInfo.dwLoginProto = (int)NETDEV_LOGIN_PROTO_E.NETDEV_LOGIN_PROTO_ONVIF;
                lpDevHandle = NETDEVSDK.NETDEV_Login_V30(ref pstDevLoginInfo, ref pstSELogInfo);
                if (lpDevHandle == IntPtr.Zero)
                {
                    log.Error($"{iPAddress} : {port} login  {NETDEVSDK.NETDEV_GetLastError()}");
                    return false;
                }


                if (excepCB != null)
                {
                    var iRet = NETDEVSDK.NETDEV_SetExceptionCallBack(excepCB, IntPtr.Zero);
                    if (NETDEVSDK.FALSE == iRet)
                    {
                        log.Error($"register ExceptionCallBack {NETDEVSDK.NETDEV_GetLastError()}");
                    }
                    else
                    {
                        log.Error("register ExceptionCallBack");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"登录异常，{ex.Message}");
            }
            return false;
        }

        public bool GetIsConnect()
        {
            return lpDevHandle != IntPtr.Zero;
        }

        public bool Logout()
        {
            try
            {
                if (!GetIsConnect())
                {
                    log.Error("Please login the device firstly");
                    return false;
                }
                if (NETDEVSDK.FALSE == NETDEVSDK.NETDEV_Logout(lpDevHandle))
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"注销登录异常，{ex.Message}");
            }
            return false;
        }

        public bool StopRealPlay()
        {
            try
            {
                if (!GetIsConnect())
                {
                    log.Error("Please login the device firstly");
                    return false;
                }

                if (NETDEVSDK.FALSE == NETDEVSDK.NETDEV_StopRealPlay(m_playhandle))
                {
                    log.Error( $"stop real play {NETDEVSDK.NETDEV_GetLastError()}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                log.Error($"停止预览异常，{ex.Message}");
            }
            return false;
        }

        public bool RealPlay(IntPtr hPlayWnd, int channelId)
        {
            try
            {
                if (!GetIsConnect())
                {
                    log.Error("Please login the device firstly");
                    return false;
                }

                NETDEV_PREVIEWINFO_S stPreviewInfo = new NETDEV_PREVIEWINFO_S();
                stPreviewInfo.dwChannelID = channelId;
                //stPreviewInfo.dwFluency = 
                stPreviewInfo.dwLinkMode = (int)NETDEV_PROTOCAL_E.NETDEV_TRANSPROTOCAL_RTPTCP;
                stPreviewInfo.dwStreamType = (int)NETDEV_LIVE_STREAM_INDEX_E.NETDEV_LIVE_STREAM_INDEX_MAIN;
                stPreviewInfo.hPlayWnd = hPlayWnd;
                m_playhandle = NETDEVSDK.NETDEV_RealPlay(lpDevHandle, ref stPreviewInfo, IntPtr.Zero, IntPtr.Zero);
                if (m_playhandle == IntPtr.Zero)
                {
                    log.Error($"预览失败，{NETDEVSDK.NETDEV_GetLastError()}");
                    return false;
                }
                //NETDEVSDK.NETDEV_SetIVAEnable(m_playhandle, 1);
                //NETDEVSDK.NETDEV_SetIVAShowParam(7);
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"预览异常，{ex.Message}");
            }
            return false;
        }

        public bool SaveBmpImage(string m_strPicSavePath, int lChannel = 1)
        {
            try
            {
                if (!GetIsConnect())
                {
                    log.Error("Please login the device firstly");
                    return false;
                }
                if (m_playhandle == IntPtr.Zero)
                {
                    int iiRet = NETDEVSDK.NETDEV_CaptureNoPreview(lpDevHandle, lChannel, (int)NETDEV_LIVE_STREAM_INDEX_E.NETDEV_LIVE_STREAM_INDEX_MAIN, m_strPicSavePath, (int)NETDEV_PICTURE_FORMAT_E.NETDEV_PICTURE_BMP);
                    if (NETDEVSDK.FALSE == iiRet)
                    {
                        log.Error($"NETDEV_CaptureNoPreview  {NETDEVSDK.NETDEV_GetLastError()}");
                        return false;
                    }
                }
                else
                {
                    byte[] picSavePath;
                    GetUTF8Buffer(m_strPicSavePath, NETDEVSDK.NETDEV_LEN_260, out picSavePath);

                    int iRet = NETDEVSDK.NETDEV_CapturePicture(m_playhandle, picSavePath, (int)NETDEV_PICTURE_FORMAT_E.NETDEV_PICTURE_BMP);
                    if (NETDEVSDK.FALSE == iRet)
                    {
                        log.Error($"NETDEV_CapturePicture  {NETDEVSDK.NETDEV_GetLastError()}");
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"SaveBmpImage 异常，{ex.Message}");
            }
            return false;
        }
        public void GetUTF8Buffer(string inputString, int bufferLen, out byte[] utf8Buffer)
        {
            utf8Buffer = new byte[bufferLen];
            byte[] tempBuffer = System.Text.Encoding.UTF8.GetBytes(inputString);
            for (int i = 0; i < tempBuffer.Length; ++i)
            {
                utf8Buffer[i] = tempBuffer[i];
            }
        }
        public bool SaveJepgImage(string m_strPicSavePath, int lChannel = 1)
        {
            try
            {
                if (!GetIsConnect())
                {
                    log.Error("Please login the device firstly");
                    return false;
                }
                if (m_playhandle == IntPtr.Zero)
                {
                    int iiRet = NETDEVSDK.NETDEV_CaptureNoPreview(lpDevHandle, lChannel, (int)NETDEV_LIVE_STREAM_INDEX_E.NETDEV_LIVE_STREAM_INDEX_MAIN, m_strPicSavePath, (int)NETDEV_PICTURE_FORMAT_E.NETDEV_PICTURE_JPG);
                    if (NETDEVSDK.FALSE == iiRet)
                    {
                        log.Error($"NETDEV_CaptureNoPreview  {NETDEVSDK.NETDEV_GetLastError()}");
                        return false;
                    }
                }
                else
                {
                    byte[] picSavePath;
                    GetUTF8Buffer(m_strPicSavePath, NETDEVSDK.NETDEV_LEN_260, out picSavePath);

                    int iRet = NETDEVSDK.NETDEV_CapturePicture(m_playhandle, picSavePath, (int)NETDEV_PICTURE_FORMAT_E.NETDEV_PICTURE_JPG);
                    if (NETDEVSDK.FALSE == iRet)
                    {
                        log.Error($"NETDEV_CapturePicture  {NETDEVSDK.NETDEV_GetLastError()}");
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"SaveBmpImage 异常，{ex.Message}");
            }
            return false;
        }

        public bool CheakPlay()
        {
            return m_playhandle != IntPtr.Zero;
        }
    }
}
