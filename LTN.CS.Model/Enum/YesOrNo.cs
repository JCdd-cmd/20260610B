using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Enum
{
    public enum YesOrNo
    {
        [Description("否")]
        No = 1,
        [Description("是")]
        Yes = 2,
    }
}
