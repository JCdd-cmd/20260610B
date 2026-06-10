using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Dtos
{
    public class SignalrHeatNoStatusInfo
    {
        public long RecordId { get; set; }
        public string lot_no { get; set; }
        public string identify_result { get; set; }
        public string identify_photo_base64 { get; set; }
        public string photo_base64 { get; set; }
        public string imagePath { get; set; }
        public string heat_no { get; set; }
        public string STEEL_KIND { get; set; }
        public string identify_seq { get; set; } = "000";
        public string ORDERNO { get; set; }
        public int camera_Index { get; set; } = -1;
        public bool identify_heatno_discrepancy { get; set; }
    }
}
