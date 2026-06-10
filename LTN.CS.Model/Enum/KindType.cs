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
    ///  文件名:       LTN.CS.Model.Enum/KindType 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 13:50:45
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 13:50:45
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public enum KindType
    {
        [Description("")]
        None = -1,
        [Description("钢印")]
        Gangyin = 1,
        [Description("圆标")]
        Tiebiao = 2,
        [Description("喷码")]
        Penma = 3,
        [Description("手写")]
        Shouxie = 4,
        [Description("无内容")]
        NoContent = 5,
        [Description("二维码")]
        QRcode = 6,
        //[Description("手喷")]
        //ManualPenma = 7,
        [Description("无效图片")]
        InvalidPicture = 8,
    }
}
