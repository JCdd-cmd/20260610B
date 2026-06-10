using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LTN.CS.Data.DatabaseAccessor.BaseEntity;
using LTN.CS.DatabaseAccessor;
using LTN.CS.Model.Enum;
using SqlSugar;

namespace LTN.CS.Model.Entities.Base
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Model.Entities.Identify/SystemLog 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 13:20:46
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 13:20:46
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [CodeFirst]
    [SysDataTable]
    [SplitTable(SplitType.Month)]//按年分表 （自带分表支持 年、季、月、周、日）
    [SugarTable("SystemLog_Q_{year}{month}{day}", TableDescription = "系统日志表")]//3个变量必须要有，这么设计为了兼容开始按年，后面改成按
    [SugarIndex("InsertTime_idx", nameof(InsertTime), OrderByType.Desc)]
    public class SystemLog : DEntityBaseNoDataFlag
    {
        [SugarColumn( Length = 4000, ColumnDescription = "日志内容")]
        public string LogContent { get; set; }


        [SplitField] //分表字段
        [SugarColumn(Length = 6)]
        public DateTime InsertTime { get; set; } = DateTime.Now;
    }
}
