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
    ///  文件名:       LTN.CS.Model.Enum/AbnormalState 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/10/9 16:05:44
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/10/9 16:05:44
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    /// <summary>
    /// 现场异常情况检测状态标志位。
    /// 当值为 Normal (0) 时，才启用烟火检测；其他值表示检测到干扰物。
    /// </summary>
    public enum SiteAbnormalityDetectionStatus
    {
        /// <summary>
        /// 正常状态，无异常物体干扰。
        /// </summary>
        [Description("正常")]
        Normal = 0,

        /// <summary>
        /// 检测到加料斗（或加料车）进入区域，可能影响检测。
        /// </summary>
        [Description("检测到加料斗")]
        ChargingBucketDetected = 1,

        /// <summary>
        /// 检测到钢包（或钢包车）进入区域，可能影响检测。
        /// </summary>
        [Description("检测到钢包")]
        LadleDetected = 2
    }
}
