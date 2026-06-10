using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Dtos
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Model.Dtos/AiResultDto 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/8/6 15:42:01
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/8/6 15:42:01
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class AiResultDto
    {
        public string station_id { get; set; }
        public string result_picture_path { get; set; }
        public int alarm_result_flag { get; set; }
        public int abnormal_state { get; set; }
        public string read_picture_flag { get; set; }
        public float white_smoke_area { get; set; }
        public float thick_smoke_area { get; set; }
    }
}
