using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Base.IDGenerator
{
    public interface IIDGeneratorService
    {
        long GetLongId();
        string GetUniqueId();
        string GetUniqueShortId(int maxLength = 8);
    }
}
