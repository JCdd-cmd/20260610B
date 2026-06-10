using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HslCommunication.LogNet;
using HslCommunication.MQTT;
using HslCommunication;
using Serilog;

namespace LTN.CS.Tools
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Common/HSL_MqttClient 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/11/20 8:43:42
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/11/20 8:43:42
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class HSL_MqttClient : IDisposable
    {
        private HslCommunication.MQTT.MqttClient mqttClient;
        private bool _IsConnected = false;
        private string _ipAddress;
        private int _port;
        public HSL_MqttClient()
        {

        }

        public HSL_MqttClient(string ipAddress, int port)
        {

            _ipAddress = ipAddress;
            _port = port;
        }

        public void Dispose()
        {
            ConnectClose();
            mqttClient?.Dispose();
        }

        public bool IsConnected()
        {
            return _IsConnected;
        }

        public string GetAddress()
        {
            return $"{_ipAddress}_{_port}";
        }

        public bool InitMqttClient(string ipAddress, int port, string username, string password, EventHandler<HslEventArgs> LogNet_Before = null)
        {
            try
            {
                MqttConnectionOptions options = new MqttConnectionOptions()
                {
                    ConnectTimeout = 2000,
                    IpAddress = ipAddress,
                    Port = port,
                    ClientId = Guid.NewGuid().ToString(),
                    KeepAlivePeriod = TimeSpan.FromSeconds(100),
                };
                if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
                {
                    options.Credentials = new MqttCredential();
                    options.Credentials.UserName = username;
                    options.Credentials.Password = password;
                }
                _ipAddress = ipAddress;
                _port = port;
                mqttClient?.ConnectClose();
                mqttClient = new HslCommunication.MQTT.MqttClient(options);
                if (LogNet_Before != null)
                {
                    mqttClient.LogNet = new HslCommunication.LogNet.LogNetSingle("");
                    mqttClient.LogNet.BeforeSaveToFile += LogNet_Before;
                }

                mqttClient.OnClientConnected += MqttClient_OnClientConnected;
                mqttClient.OnNetworkError += MqttClient_OnNetworkError;
                OperateResult connect = mqttClient.ConnectServer();
                if (connect.IsSuccess)
                {
                    _IsConnected = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, ex.Message);
            }
            return false;
        }

        private void MqttClient_OnNetworkError(object sender, EventArgs e)
        {
            _IsConnected = false;
        }

        private void MqttClient_OnClientConnected(MqttClient client)
        {
            _IsConnected = true;
        }

        public bool Reconnection()
        {
            try
            {
                OperateResult connect = mqttClient.ConnectServer();
                if (connect.IsSuccess)
                {
                    _IsConnected = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, ex.Message);
            }
            return false;
        }

        public OperateResult PublishMessage(string topic, byte[] response, MqttQualityOfServiceLevel qosLevel, bool retain = false)
        {
            MqttApplicationMessage message = new MqttApplicationMessage()
            {
                QualityOfServiceLevel = qosLevel,
                Topic = topic,
                Payload = response,
                Retain = retain // 如果为TRUE，该消息在服务器上进行驻留保存，方便客户端连上立即推送
            };
            OperateResult send = mqttClient.PublishMessage(message);
            //不成功，重新连接后，在发送一遍
            if (!send.IsSuccess)
            {
                Reconnection();
                if (_IsConnected)
                {
                    send = mqttClient.PublishMessage(message);
                }
            }
            return send;
        }
        public void ConnectClose()
        {
            mqttClient?.ConnectClose();
        }
    }
}
