using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.DatabaseAccessor
{
    /// <summary>
    /// 根据实体检查数据库字段
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = true)]
    public class CodeFirstAttribute : Attribute
    {

    }
}
