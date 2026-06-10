using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Base.Models
{
    public class MenuInfo
    {
        public string Name { get; set; }
        public string UserControlKey { get; set; }
        public bool Enabled { get; set; }
        public bool IsDispose { get; set; } = false;
        public string ImageUrl { get; set; }
    }
}
