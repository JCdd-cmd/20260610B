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
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Model.Enum/IdentifyState 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/8/6 15:54:19
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/8/6 15:54:19
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public enum IdentifyState
    {
        [Description("")]
        None = -1,
        [Description("识别成功")]
        Success = 1,
        [Description("识别失败")]
        Failure = 2,
        [Description("返回错误")]
        ReturnError = 10,
        [Description("错误")]
        Error = 11,
        [Description("连接失败")]
        ConnectionFail = 99,
    }
}
