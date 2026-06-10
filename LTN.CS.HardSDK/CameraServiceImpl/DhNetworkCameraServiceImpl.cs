using LTN.CS.Base.Logging;
using LTN.CS.HardSDK.DhSDK;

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
    public class DhNetworkCameraServiceImpl
    {
        private Serilog.ILogger log = LoggerConfig.GetLogger<DhNetworkCameraServiceImpl>();
        private IntPtr m_LoginID = IntPtr.Zero;
        private IntPtr m_RealPlayID = IntPtr.Zero;
        private NET_DEVICEINFO_Ex m_DeviceInfo;
        public bool Login(string iPAddress, string userName, string password, int port)
        {
            try
            {
                m_DeviceInfo = new NET_DEVICEINFO_Ex();
                m_LoginID = NETClient.LoginWithHighLevelSecurity(iPAddress.Trim(), (ushort)port, userName.Trim(), password.Trim(), EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref m_DeviceInfo);
                if (IntPtr.Zero == m_LoginID)
                {
                    log.Error($"{iPAddress} : {port} login  {NETClient.GetLastError()}");
                    return false;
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
            return m_LoginID != IntPtr.Zero;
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
                if (!NETClient.Logout(m_LoginID))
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

                if (NETClient.StopRealPlay(m_RealPlayID))
                {
                    log.Error( $"stop real play  {NETClient.GetLastError()}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                log.Error($"停止预览异常，{ex.Message}");
            }
            return false;
        }

        public bool RealPlay(IntPtr hPlayWnd, int channelId, fRealDataCallBackEx2 cbRealData)
        {
            try
            {
                if (!GetIsConnect())
                {
                    log.Error("Please login the device firstly");
                    return false;
                }
                EM_RealPlayType type = EM_RealPlayType.EM_A_RType_Realplay;
                m_RealPlayID = NETClient.RealPlay(m_LoginID, channelId, hPlayWnd, type);
                if (IntPtr.Zero == m_RealPlayID)
                {
                    log.Error($"预览失败，{NETClient.GetLastError()}");
                    return false;
                }
                if (cbRealData != null)
                {
                    NETClient.SetRealDataCallBack(m_RealPlayID, cbRealData, IntPtr.Zero, EM_REALDATA_FLAG.DATA_WITH_FRAME_INFO | EM_REALDATA_FLAG.PCM_AUDIO_DATA | EM_REALDATA_FLAG.RAW_DATA | EM_REALDATA_FLAG.YUV_DATA);
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"预览异常，{ex.Message}");
            }
            return false;
        }

        public bool SaveBmpImage(string filePath)
        {
            try
            {
                if (!GetIsConnect())
                {
                    log.Error("Please login the device firstly");
                    return false;
                }
                if (IntPtr.Zero == m_RealPlayID)
                {
                    log.Error("Please realplay first");
                    return false;
                }
                bool result = NETClient.CapturePicture(m_RealPlayID, filePath, EM_NET_CAPTURE_FORMATS.BMP);
                if (!result)
                {
                    log.Error($"CapturePicture  {NETClient.GetLastError()}");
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
        public bool SaveJepgImage(string filePath, EM_NET_CAPTURE_FORMATS eFormat = EM_NET_CAPTURE_FORMATS.JPEG)
        {
            try
            {
                if (!GetIsConnect())
                {
                    log.Error("Please login the device firstly");
                    return false;
                }
                if (IntPtr.Zero == m_RealPlayID)
                {
                    log.Error("Please realplay first");
                    return false;
                }
                bool result = NETClient.CapturePicture(m_RealPlayID, filePath, eFormat);
                if (!result)
                {
                    log.Error($"CapturePicture  {NETClient.GetLastError()}");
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
    }
}
