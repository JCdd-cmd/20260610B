using LTN.CS.Data.DatabaseAccessor.BaseEntity;
using LTN.CS.DatabaseAccessor;
using LTN.CS.Model.Enum;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Entities.Identify
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Model.Entities.Identify/PM_IdentifyResult 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0016
    /// 
    ///  创建者：      028127 Administrator
    ///  创建时间：    2025/8/6 15:25:08
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/8/6 15:25:08
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [CodeFirst]
    [SysDataTable]
    [SplitTable(SplitType.Month)]//按年分表 （自带分表支持 年、季、月、周、日）
    [SugarTable("PM_Identify_Result_s_{year}{month}{day}", TableDescription = "识别结果表")]
    [SugarIndex("identifyState_idx", nameof(identifyState), OrderByType.Desc)]
    [SugarIndex("camera_number_idx", nameof(camera_number), OrderByType.Desc)]
    [SugarIndex("InsertTime_idx", nameof(insert_time), OrderByType.Desc)]
    public class PM_IdentifyResult : DEntityBaseNoDataFlag
    {
        [SugarColumn(ColumnDescription = "文件名称", IsNullable = true)]
        public string file_name { get; set; }

        [SugarColumn(ColumnDescription = "其它主键", IsNullable = true)]
        public double other_id { get; set; }

        [SugarColumn(ColumnDescription = "相机编号", IsNullable = true)]
        public string camera_number { get; set; }

        /// <summary>
        /// 图片地址
        /// </summary>
        [SugarColumn(ColumnDescription = "图片地址", IsNullable = true, Length = 500)]
        public string photo_address { get; set; }

        /// <summary>
        /// 检测工位编号
        /// </summary>
        [SugarColumn(ColumnDescription = "检测工位编号", IsNullable = true)]
        public string station_id { get; set; }

        /// <summary>
        /// 图像解析是否成功
        /// </summary>
        [SugarColumn(ColumnDescription = "图像解析是否成功", IsNullable = true)]
        public string read_picture_flag { get; set; }

        /// <summary>
        /// 检测状态标志位//0代表正常，只有为0时，才启用烟火检测//1代表检测到加料斗//2代表检测到钢包
        /// </summary>
        [SugarColumn(ColumnDescription = "检测状态标志位", IsNullable = true)]
        public SiteAbnormalityDetectionStatus abnormal_state { get; set; }

        /// <summary>
        /// 除尘等级的判定结果 整数类型 //0代表正常//1代表低级除尘预警//2代表中级除尘预警//3代表高级除尘预警
        /// </summary>
        [SugarColumn(ColumnDescription = "判定结果", IsNullable = true)]
        public DustRemovalLevelAssessment alarm_result_flag { get; set; }


        /// <summary>
        /// 识别消息
        /// </summary>
        [SugarColumn(ColumnDescription = "识别消息", IsNullable = true)]
        public string identify_info { get; set; }

        [SugarColumn(ColumnDescription = "识别状态")]
        public IdentifyState identifyState { get; set; } = IdentifyState.None;

        [SplitField] //分表字段
        [SugarColumn(Length = 6)]
        public DateTime insert_time { get; set; } = DateTime.Now;

        [SugarColumn(ColumnDescription = "表名称", IsNullable = true)]
        public string table_name { get; set; }

        [SugarColumn(ColumnDescription = "白烟区域面积", IsNullable = true)]
        public float white_smoke_area { get; set; }

        [SugarColumn(ColumnDescription = "浓烟区域面积", IsNullable = true)]
        public float thick_smoke_area { get; set; }

    }
}
