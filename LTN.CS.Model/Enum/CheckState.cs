using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Enum
{
    public enum CheckState
    {
        [Description("未比对")]
        None = -1,
        [Description("比对成功")]
        CheckSuccess = 1,
        [Description("比对失败")]
        CheckFailure = 2,
        [Description("全部")]
        All = 3,
    }
}
