using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.OpcUa.Models
{
    public class OPCNodePagerModel<T>
    {
        public int TotalCount { get; set; }

        public int TotalPage { get; set; }

        public T Data { get; set; }

        public OPCNodePagerModel(int totalCount, int totalPage, T data)
        {
            TotalCount = totalCount;
            TotalPage = totalPage;
            Data = data;
        }
    }
}
