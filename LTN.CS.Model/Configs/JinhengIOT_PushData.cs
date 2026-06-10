using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Configs
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Model.Dtos/JinhengIOT_PushData 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/11/20 8:24:39
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/11/20 8:24:39
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class JinhengIOT_PushData
    {
        public string point_id { get; set; }
        /// <summary>
        /// 可以不需要
        /// </summary>
        //public string device_id { get; set; }
        /// <summary>
        /// 可以不需要
        /// </summary>
        //public string data_type { get; set; }
        /// <summary>
        /// 可以不需要
        /// </summary>
        public string point_name { get; set; }
        public dynamic value { get; set; }
        public long timestamp { get; set; }
        /// <summary>
        /// 可以不需要
        /// </summary>
        //public string protocol { get; set; }
        /// <summary>
        /// 可以不需要
        /// </summary>
        //public string address { get; set; }
    }
}
