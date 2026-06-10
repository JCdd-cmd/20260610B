using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LTN.CS.Data.DatabaseAccessor.BaseEntity;
using LTN.CS.DatabaseAccessor;
using LTN.CS.Model.Enum;
using SqlSugar;

namespace LTN.CS.Model.Entities.Identify
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Model.Entities.Identify/HeatNoStatusInfo 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 13:13:35
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 13:13:35
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [CodeFirst]
    [SysDataTable]
    [SplitTable(SplitType.Year)]//按年分表 （自带分表支持 年、季、月、周、日）
    [SugarTable("heat_no_status_info_y_{year}{month}{day}", TableDescription = "炉号状态表")]
    [SugarIndex("index_heatNoState", nameof(HeatNoStatusInfo.heatNoState), OrderByType.Asc)]
    [SugarIndex("index_dataSendState", nameof(HeatNoStatusInfo.dataSendState), OrderByType.Asc)]
    [SugarIndex("index_kind", nameof(HeatNoStatusInfo.kind), OrderByType.Asc)]
    [SugarIndex("index_heatNoState", nameof(HeatNoStatusInfo.heatNoState), OrderByType.Asc)]
    [SugarIndex("index_insert_time", nameof(HeatNoStatusInfo.insert_time), OrderByType.Asc)]
    [SugarIndex("index_identify_flow_seq_no", nameof(HeatNoStatusInfo.identify_flow_seq_no), OrderByType.Asc)]
    [SugarIndex("index_identify_heat_no", nameof(HeatNoStatusInfo.identify_heat_no), OrderByType.Asc)]
    [SugarIndex("index_heat_no", nameof(HeatNoStatusInfo.heat_no), OrderByType.Asc)]
    [SugarIndex("index_RecordId", nameof(HeatNoStatusInfo.RecordId), OrderByType.Asc)]
    public class HeatNoStatusInfo  : DEntityBaseNoDataFlag
    {
        /// <summary>
        /// 炉号  PDI
        /// </summary>
        [SugarColumn(ColumnDescription = "炉号PDI", IsNullable = true)]
        public string heat_no { get; set; }

        [SugarColumn(ColumnDescription = "来源类型", IsNullable = true)]
        public SourceType source_type { get; set; }

        [SugarColumn(ColumnDescription = "炉号类型", IsNullable = true)]
        public string heat_no_type { get; set; }

        /// <summary>
        /// 钢坯总数 PDI
        /// </summary>
        [SugarColumn(ColumnDescription = "钢坯总数PDI", IsNullable = true)]
        public int total_billet { get; set; }


        /// <summary>
        /// 坯料长度
        /// </summary>
        [SugarColumn(ColumnDescription = "钢坯长度", IsNullable = true)]
        public int billet_length { get; set; }

        /// <summary>
        /// 修磨类型
        /// </summary>
        [SugarColumn(ColumnDescription = "修模类型", IsNullable = true)]
        public int type { get; set; } = 1;

        /// <summary>
        /// 参考炉号
        /// </summary>
        [SugarColumn(ColumnDescription = "参考炉号", IsNullable = true)]
        public string reference_heat_no { get; set; }
        /// <summary>
        /// 参考炉号
        /// </summary>
        [SugarColumn(ColumnDescription = "参考炉号2", IsNullable = true)]
        public string reference_heat_no2 { get; set; }
        /// <summary>
        /// 流支号     识别才会有        钢印才有
        /// </summary>
        [SugarColumn(ColumnDescription = "流支号", IsNullable = true)]
        public string identify_flow_seq_no { get; set; } = "000";

        [SugarColumn(ColumnDescription = "顺序号", IsNullable = true)]
        public int identify_index { get; set; } = -1;
        /// <summary>
        /// 识别炉号    圆标  IDENTIFY_HEATNO     RESULT
        /// </summary>
        [SugarColumn(ColumnDescription = "识别炉号", IsNullable = true)]
        public string identify_heat_no { get; set; }
        /// <summary>
        /// 识别结果
        /// </summary>
        [SugarColumn(ColumnDescription = "识别结果", IsNullable = true)]
        public string identify_result { get; set; }
        /// <summary>
        /// 识别图片地址
        /// </summary>
        [SugarColumn(ColumnDescription = "识别图片地址", IsNullable = true)]
        public string identify_photo_address { get; set; }

        /// <summary>
        /// 识别消息
        /// </summary>
        [SugarColumn(ColumnDescription = "识别消息", IsNullable = true)]
        public string identify_info { get; set; }

        [SugarColumn(ColumnDescription = "图片总数", DefaultValue = "0")]
        public int image_count { get; set; }
        [SugarColumn(ColumnDescription = "识别成功图片总数", DefaultValue = "0")]
        public int identify_success_image_count { get; set; }

        /// <summary>
        ///
        /// </summary>
        [SugarColumn(ColumnDescription = "备注1", IsNullable = true)]
        public string info { get; set; }
        /// <summary>
        ///
        /// </summary>
        [SugarColumn(ColumnDescription = "备注2", IsNullable = true)]
        public string info2 { get; set; }

        /// <summary>
        ///
        /// </summary>
        [SugarColumn(ColumnDescription = "文件名称", IsNullable = true)]
        public string file_name { get; set; }

        [SugarColumn(ColumnDescription = "其它主键", IsNullable = true)]
        public double other_id { get; set; }

        /// <summary>
        /// obs图片地址
        /// </summary>
        [SugarColumn(ColumnDescription = "obs图片地址", IsNullable = true, Length = 500)]
        public string photo_obs_address { get; set; }
        
        /// <summary>
        /// 图片地址
        /// </summary>
        [SugarColumn(ColumnDescription = "图片地址", IsNullable = true, Length = 500)]
        public string photo_address { get; set; }
        [SugarColumn(ColumnDescription = "类型")]
        public KindType kind { get; set; }
        [SugarColumn(ColumnDescription = "炉号状态")]
        public HeatNoState heatNoState { get; set; } = HeatNoState.None;
        /// <summary>
        /// 发送状态
        /// </summary>
        [SugarColumn(ColumnDescription = "发送状态")]
        public DataSendState dataSendState { get; set; } = DataSendState.None;
        [SugarColumn(ColumnDescription = "识别状态")]
        public IdentifyState identifyState { get; set; } = IdentifyState.None;

        [SugarColumn(ColumnDescription = "比对状态")]
        public CheckState checkState { get; set; } = CheckState.None;

        [SugarColumn(ColumnDescription = "人工录入状态", DefaultValue = "0")]
        public ManualEntryType manual_entry_state { get; set; } = ManualEntryType.No;

        [SugarColumn(ColumnDescription = "人工确认状态", DefaultValue = "-1")]
        public ManualCheckState manual_check_state { get; set; } = ManualCheckState.None;

        [SplitField] //分表字段
        [SugarColumn(Length = 6)]
        public DateTime insert_time { get; set; } = DateTime.Now;

        [SugarColumn(ColumnDescription = "表名称", IsNullable = true)]
        public string table_name { get; set; }

        [SugarColumn(ColumnDescription = "相机编号", IsNullable = true)]
        public string camera_number { get; set; }
        [SugarColumn(ColumnDescription = "相机名称", IsNullable = true)]
        public string camera_name { get; set; }
        [SugarColumn(ColumnDescription = "相机IP", IsNullable = true)]
        public string camera_ipAddress { get; set; }

        [SugarColumn(ColumnDescription = "钢种", IsNullable = true)]
        public string STEEL_KIND { get; set; }//钢种

        [SugarColumn(ColumnDescription = "规格", IsNullable = true)]
        public string ORDERNO { get; set; }//规格


        /// <summary>
        /// 序号     圆标才有
        /// </summary>
        [SugarColumn(ColumnDescription = "拆分号", IsNullable = true)]
        public string identify_piece_id { get; set; } = "-1";
        
        /// <summary>
        /// 喷码机器人读取标志
        /// </summary>
        [SugarColumn(ColumnDescription = "喷码机器人读取标志", IsNullable = true)]
        public string PM_ReadFlag { get; set; } = "N";
    }
}
