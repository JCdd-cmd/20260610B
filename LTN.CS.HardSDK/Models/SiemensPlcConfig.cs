using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HslCommunication.Profinet.Siemens;

namespace LTN.CS.HardSDK.Models
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.HardSDK.Models/SiemensPlcConfig 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 16:14:38
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 16:14:38
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class SiemensPlcConfig
    {
        public string Name { get; set; }
        public bool Enable { get; set; }
        public int ConnectTimeOut { get; set; } = 2000;
        public int ReceiveTimeout { get; set; } = 2000;
        public SiemensPLCS SiemensPlcType { get; set; } = SiemensPLCS.S1200;
        public int Port { get; set; } = 102;
        public byte Rack { get; set; } = 1;
        public byte Slot { get; set; } = 1;
        public string IpAddress { get; set; }
    }
}
