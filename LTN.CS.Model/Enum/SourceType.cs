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
    ///  文件名:       LTN.CS.Model.Enum/SourceType 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/10/14 13:46:47
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/10/14 13:46:47
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public enum SourceType
    {
        [Description("电炉")]
        EAF,
        [Description("转炉1")]
        BAF1,
        [Description("转炉2")]
        BAF2,
        [Description("转炉拆号")]
        Prefix91,
        [Description("电炉拆号")]
        Prefix92,
        [Description("其它")]
        Other,
        [Description("无内容")]
        Empty = 100
    }
}
