using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Enum
{
    public enum ManualCheckState
    {
        [Description("未确认")]
        None = -1,
        [Description("其它")]
        ImageOtherAnomaly = 1,
        [Description("图像模糊")]
        ImagePenumbra = 2,
        [Description("码残缺")]
        ImageMissing = 3,
        [Description("光线暗")]
        ImageDarkLight = 4,
        [Description("识别失败")]
        Failure = 5,
        [Description("识别成功")]
        Success = 6,
        [Description("手写覆盖")]
        ShouxieCover = 7,
        [Description("光线亮")]
        BrightLight = 8,
        [Description("图片位置不对")]
        PositionalFault = 9,
        [Description("无钢坯")]
        NoBillet = 10,     
        [Description("端面差")]
        EndFaceAbnormal = 11,
        [Description("喷码错误")]
        PrintError = 13,
        [Description("人工确认成功")]
        ManuChooseSuccess = 14,
        [Description("已确认")]
        Confirmed = 100,
        [Description("全部")]
        Other = 999,
    }
}
