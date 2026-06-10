using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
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
    ///  文件名:       LTN.CS.HardSDK/CustomTcpClient 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 17:38:10
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 17:38:10
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class CustomTcpClient
    {
        private TcpClient _tcpClient;
        private NetworkStream _networkStream;
        private readonly ILogger<CustomTcpClient> _logger;
        private bool IsConnect = false;
        private IServiceProvider _serviceProvider;
        private TcpConfig _tcpConfig;
        private event EventHandler<string> DataReceived;
        public CustomTcpClient(IServiceProvider serviceProvider, TcpConfig tcpConfig)
        {
            _serviceProvider = serviceProvider;
            _logger = _serviceProvider.GetService(typeof(CustomTcpClient)) as ILogger<CustomTcpClient>;
            _tcpConfig = tcpConfig;
        }

        public void CloseConnect()
        {
            _tcpClient?.Close();
            _tcpClient?.Dispose();
        }

        public void SendMsg(string data)
        {
            try
            {
                byte[] msg = System.Text.Encoding.Default.GetBytes(data);//获取data的byte字节     
                _networkStream.Write(msg, 0, msg.Length);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
        public bool Connect()
        {
            try
            {
                if (_tcpClient == null)
                {
                    _tcpClient = new TcpClient(_tcpConfig.IpAddress, _tcpConfig.Port);
                    _tcpClient.ReceiveTimeout = _tcpConfig.ReceiveTimeout;
                    // 创建一个流对象来读写 TCP 网络数据
                    _networkStream = _tcpClient.GetStream();
                }
                else if (!_tcpClient.Connected)
                {
                    _tcpClient.Connect(_tcpConfig.IpAddress, _tcpConfig.Port);
                    // 创建一个流对象来读写 TCP 网络数据
                    _networkStream = _tcpClient.GetStream();
                }
                IsConnect = _tcpClient.Connected;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                IsConnect = false;
            }
            return IsConnect;
        }

        public async Task ReceiveData(EventHandler<string> dataReceived)
        {
            try
            {
                DataReceived = dataReceived;
                new Task(() =>
                {
                    while (_tcpClient != null && _tcpClient.Connected)
                    {
                        try
                        {
                            int bytes = 0;
                            byte[] recvBytes;

                            recvBytes = new byte[1024];
                            bytes = _networkStream.Read(recvBytes, recvBytes.Length, 0);
                            if (bytes > 0)
                            {
                                string message = Encoding.UTF8.GetString(recvBytes, 0, bytes);
                                DataReceived?.Invoke(this, message);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, ex.Message);
                        }
                    }
                }, TaskCreationOptions.LongRunning).Start();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
    }
}
