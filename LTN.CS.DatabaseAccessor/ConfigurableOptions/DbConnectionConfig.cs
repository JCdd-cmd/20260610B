using System;
using System.Collections.Generic;
using System.Text;
using SqlSugar;

namespace LTN.CS.DatabaseAccessor.ConfigurableOptions
{
    public sealed class DbConnectionConfig : ConnectionConfig
    {
        public int CommandTimeOutTotalSeconds { get; set; }
        public bool EnableTimeConsumingSqlLog { get; set; }
        public double TimeConsumingSqlTotalSeconds { get; set; }

        public bool EnableSqlAOPLog { get; set; }

        /// <summary>
        /// 启用库表初始化
        /// </summary>
        public bool EnableInitDb { get; set; }

        /// <summary>
        /// 启用种子初始化
        /// </summary>
        public bool EnableInitSeed { get; set; }

        /// <summary>
        /// 启用库表差异日志
        /// </summary>
        public bool EnableDiffLog { get; set; }

        /// <summary>
        /// 启用驼峰转下划线
        /// </summary>
        public bool EnableUnderLine { get; set; }

        public new string ConfigId { get; set; }

        /// <summary>
        /// 连接启用开关
        /// </summary>
        public bool Enabled { get; set; }
        /// <summary>
        /// 从库执行级别，越大越先执行
        /// </summary>
        public int HitRate { get; set; }

    }
}
