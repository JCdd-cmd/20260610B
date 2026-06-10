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
    ///  文件名:       LTN.CS.Model.Enum/ManualEntryType 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/10/31 21:48:36
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/10/31 21:48:36
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public enum ManualEntryType
    {
        [Description("否")]
        No = 1,
        [Description("识别错误")]
        RecognitionError = 2,
        [Description("坯料错误")]
        BilletsError = 3 ,
        [Description("标识污损")]
        TagFouling = 4,
        [Description("手写炉号")]
        Handwritten = 5,
        [Description("端面差")]
        EndFaceAbnormal = 6,
        [Description("压地计划")]
        GroundPlan = 7,
        [Description("喷码错误")]
        PrintError = 8,
        [Description("人工确认成功")]
        ManuChooseSuccess = 9,
        [Description("其它")]
        Other = 100,
        [Description("所有")]
        All = 999,
    }
}
