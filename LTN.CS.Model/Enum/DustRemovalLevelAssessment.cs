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
    ///  文件名:       LTN.CS.Model.Enum/AlarmResultFlag 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/10/9 16:06:03
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/10/9 16:06:03
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    /// <summary>
    /// 除尘等级的判定结果。
    /// 根据粉尘浓度或系统状态划分预警等级。
    /// </summary>
    public enum DustRemovalLevelAssessment
    {
        /// <summary>
        /// 正常状态，无需预警。
        /// </summary>
        [Description("正常")]
        Normal = 0,

        /// <summary>
        /// 低级除尘预警，粉尘浓度轻微升高。
        /// </summary>
        [Description("低级除尘预警")]
        LowDustWarning = 1,

        /// <summary>
        /// 中级除尘预警，需关注除尘系统运行状态。
        /// </summary>
        [Description("中级除尘预警")]
        MediumDustWarning = 2,

        /// <summary>
        /// 高级除尘预警，粉尘浓度高，建议采取干预措施。
        /// </summary>
        [Description("高级除尘预警")]
        HighDustWarning = 3
    }

}
