using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Enum
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Model.Enum/DataSendStatus 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 13:25:33
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 13:25:33
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public enum DataSendState
    {
        [Description("")]
        None = -1,
        [Description("等待发送")]
        WaitingSent = 1,
        [Description("已发送")]
        Sent = 2,
        [Description("待处理")]
        SendAfterProcessing = 3,
        [Description("不发送")]
        NoSent = 10,
        [Description("取消发送")]
        CancelSent = 15,
        [Description("所有")]
        All = 999,
    }
}
