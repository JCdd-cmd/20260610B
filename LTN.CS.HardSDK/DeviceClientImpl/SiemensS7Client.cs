using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HslCommunication.Profinet.Siemens;
using LTN.CS.HardSDK.Models;
using Microsoft.Extensions.Logging;

namespace LTN.CS.HardSDK.DeviceClientImpl
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.HardSDK.DeviceClientImpl/SiemensS7Client 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 16:11:40
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 16:11:40
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class SiemensS7Client
    {
        private SiemensS7Net _siemensS7NetClient;
        private readonly ILogger<SiemensS7Client> _logger;
        private bool IsConnect = false;
        private SiemensPlcConfig _siemensPlcConfig;
        public IServiceProvider _serviceProvider;
        public SiemensS7Client(IServiceProvider serviceProvider, SiemensPlcConfig siemensPlcConfig)
        {
            _serviceProvider = serviceProvider;
            _siemensPlcConfig = siemensPlcConfig;
            _logger = _serviceProvider.GetService(typeof(ILogger<SiemensS7Client>)) as ILogger<SiemensS7Client>;
        }

        public SiemensS7Net GetSiemensS7Net()
        {
            try
            {
                if (!IsConnect)
                {
                    Connect();
                }
                return _siemensS7NetClient;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return _siemensS7NetClient;
            }

        }
        public void SetIsConnect(bool isConnect)
        {
            IsConnect = isConnect;
        }
        public bool GetIsConnect()
        {
            return IsConnect;
        }
        public void CloseConnect()
        {
            _siemensS7NetClient?.ConnectClose();
            _siemensS7NetClient?.Dispose();
        }

        public bool Connect()
        {
            try
            {
                if (_siemensS7NetClient == null)
                {
                    if (_siemensPlcConfig != null)
                    {
                        switch (_siemensPlcConfig.SiemensPlcType)
                        {
                            case SiemensPLCS.S1200:
                                _siemensS7NetClient = new SiemensS7Net(SiemensPLCS.S1200);
                                _siemensS7NetClient.ConnectionType = 1;
                                _siemensS7NetClient.LocalTSAP = 258;
                                break;
                            case SiemensPLCS.S300:
                                _siemensS7NetClient = new SiemensS7Net(SiemensPLCS.S300);
                                _siemensS7NetClient.ConnectionType = 1;
                                _siemensS7NetClient.LocalTSAP = 258;
                                break;
                            case SiemensPLCS.S400:
                                _siemensS7NetClient = new SiemensS7Net(SiemensPLCS.S400);
                                _siemensS7NetClient.ConnectionType = 1;
                                _siemensS7NetClient.LocalTSAP = 258;
                                break;
                            case SiemensPLCS.S1500:
                                _siemensS7NetClient = new SiemensS7Net(SiemensPLCS.S1500);
                                _siemensS7NetClient.ConnectionType = 1;
                                _siemensS7NetClient.LocalTSAP = 258;
                                break;
                            case SiemensPLCS.S200Smart:
                                _siemensS7NetClient = new SiemensS7Net(SiemensPLCS.S200Smart);
                                break;
                            case SiemensPLCS.S200:
                                _siemensS7NetClient = new SiemensS7Net(SiemensPLCS.S200);
                                _siemensS7NetClient.LocalTSAP = Convert.ToInt32("4D57", 16);
                                _siemensS7NetClient.DestTSAP = Convert.ToInt32("4D57", 16);
                                break;
                            default:
                                _siemensS7NetClient = new SiemensS7Net(SiemensPLCS.S1200);
                                _siemensS7NetClient.ConnectionType = 1;
                                _siemensS7NetClient.LocalTSAP = 258;
                                break;
                        }
                    }
                }
                if (_siemensPlcConfig != null)
                {
                    _siemensS7NetClient.IpAddress = _siemensPlcConfig.IpAddress;
                    _siemensS7NetClient.Port = _siemensPlcConfig.Port;
                    _siemensS7NetClient.Rack = _siemensPlcConfig.Rack;
                    _siemensS7NetClient.Slot = _siemensPlcConfig.Slot;
                    _siemensS7NetClient.ConnectTimeOut = _siemensPlcConfig.ConnectTimeOut;
                    _siemensS7NetClient.ReceiveTimeOut = _siemensPlcConfig.ReceiveTimeout;
                    _siemensS7NetClient.SocketKeepAliveTime = 60_000;
                }
                if (!IsConnect)
                {
                    var connect = _siemensS7NetClient.ConnectServer();
                    IsConnect = connect.IsSuccess;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return IsConnect;
        }
    }
}
