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
    ///  文件名:       LTN.CS.Model.Enum/HeatNoStatus 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 13:24:37
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 13:24:37
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public enum HeatNoState
    {
        [Description("")]
        None = -1,     
        [Description("进入识别区")]
        InIdentifyArea = 1,
        [Description("离开识别区")]
        LeaveIdentifyArea = 2,
        [Description("上料等待区")]
        FeedingWaitingArea = 4,
        [Description("上料结束")]
        FeedingEnd = 5,
        [Description("下线")]
        Downline = 10,
        [Description("异常")]
        Error = 99,
        [Description("未知")]
        Unknown = 999,
    }
}
