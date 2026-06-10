using System.Collections.Generic;

namespace LTN.CS.DatabaseAccessor.ConfigurableOptions
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Base.ConfigurableOptions/DbSettingOption 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/7/11 13:18:32
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/7/11 13:18:32
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class DbConfigOption
    {
        public string MainDB { get; set; }
        public bool MutiDBEnabled { get; set; }
        public int TimeConsumingSqlTotalSeconds { get; set; }
        public List<DbConnectionConfig> DBS { get; set; }
    }
}
