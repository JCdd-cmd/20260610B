using System;
using Castle.Components.DictionaryAdapter;
using Newtonsoft.Json;
using SqlSugar;

namespace LTN.CS.Data.DatabaseAccessor.BaseEntity
{
    /// <summary>
    /// 数据标识基类
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    [Serializable]
    public abstract class DbEntityBase : DEntityBaseNoDataFlag
    {
        /// <summary>
        /// 数据标记（停启用）
        /// </summary>
        [SugarColumn(ColumnName = "I_Data_Flag", ColumnDescription = "数据停启用标记")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public virtual bool? DataFlag { get; set; } = true;


        /// <summary>
        /// 删除标识
        /// </summary>
        [SugarColumn(ColumnName = "I_Is_Deleted", ColumnDescription = "逻辑删除标记")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public virtual bool? IsDeleted { get; set; } = false;
        /// <summary>
        /// 转化为json
        /// </summary>
        /// <returns>json字符串</returns>
        public override String ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }

    /// <summary>
    /// 主键
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    [Serializable]
    public abstract class DEntityBaseNoDataFlag : DEntityBaseNoIntId
    {
        [SugarColumn(ColumnName = "C_Record_Id", IsNullable = false, IsPrimaryKey = true, ColumnDescription = "主键")]
        public virtual long RecordId { get; set; }

    }

    /// <summary>
    /// 操作信息
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    [Serializable]
    public abstract class DEntityBaseNoIntId
    {

        [SugarColumn(ColumnName = "I_Create_User_Id", IsOnlyIgnoreUpdate = true, ColumnDescription = "创建人员id")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public virtual long CreateUserId { get; set; }
        /// <summary>
        /// 新增时间
        /// </summary>
        [SugarColumn(ColumnName = "D_Create_Time", IsOnlyIgnoreUpdate = true, Length = 6, ColumnDescription = "创建时间")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public virtual DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 用户信息-新增
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [SugarColumn(ColumnName = "I_Create_UserName", IsOnlyIgnoreUpdate = true, ColumnDescription = "创建人员名称")]
        public virtual string CreateUserName { get; set; }

        /// <summary>
        /// /修改人员id
        /// </summary>
        [SugarColumn(ColumnName = "I_Update_User_Id", ColumnDescription = "修改人员id")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public virtual long UpdateUserId { get; set; }


        /// <summary>
        /// 修改时间
        /// </summary>
        [SugarColumn(ColumnName = "D_Update_Time", InsertServerTime = true, UpdateServerTime = true, Length = 6, ColumnDescription = "修改时间")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public virtual DateTime UpdateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 修改人员
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [SugarColumn(ColumnName = "I_Update_UserName", ColumnDescription = "修改人员名称")]
        public virtual string UpdateUserName { get; set; }

        /// <summary>
        /// 转化为json
        /// </summary>
        /// <returns>json字符串</returns>
        public virtual String ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}
