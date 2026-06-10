using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Castle.Core.Configuration;
using LTN.CS.Base;
using LTN.CS.DatabaseAccessor.ConfigurableOptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SqlSugar;
using StackExchange.Redis;

namespace LTN.CS.DatabaseAccessor
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.DatabaseAccessor/DbContext 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/8/23 15:24:36
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/8/23 15:24:36
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class DbContext
    {
        private ISqlSugarClient SqlSugarClient { get; set; }
        private List<DbConnectionConfig> connectionConfigs;
        private string _mainDbConnId = "";
        private readonly ILogger<DbContext> log;
        public DbContext(ILogger<DbContext> logger)
        {
            log = logger;
        }

        public ISqlSugarClient GetSqlSugarClient()
        {
            if (SqlSugarClient == null)
            {
                var _connectionConfigs = new List<ConnectionConfig>();

                var directory = AppContext.BaseDirectory;
                directory = directory.Replace("\\", "/");

                //判断路径     ConfigurationScanDirectories
                var variable = string.IsNullOrEmpty(App.EnvironmentVariable) ? "" : $"{App.EnvironmentVariable}";
                var filePath = $"{directory}";

                if (!Directory.Exists(filePath))
                {
                    var length = directory.IndexOf("/bin");
                    filePath = $"{directory.Substring(0, length)}";
                }
                if (!string.IsNullOrWhiteSpace(variable))
                {
                    filePath = $"{filePath}/Settings/dbsettings.{variable}.json";
                }
                else
                {
                    filePath = $"{filePath}/Settings/dbsettings.json";
                }
                if (!File.Exists(filePath))
                {
                    filePath = $"{filePath}/dbsettings.json";
                }
                 var configuration = App.BuilderConfiguration(filePath);
                if (configuration != null)
                {
                    connectionConfigs = configuration.GetSection("DBS").Get<List<DbConnectionConfig>>();
                    _mainDbConnId = configuration.GetSection("MainDB").Get<string>();
                }

                foreach (DbConnectionConfig connectionConfig in connectionConfigs)
                {
                    if (connectionConfig.Enabled)
                    {
                        if (connectionConfig.DbType == DbType.PostgreSQL)
                        {
                            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
                            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
                        }
                        _connectionConfigs.Add(GetConnectionConfig(connectionConfig));
                    }
                }
                SqlSugarClient = new SqlSugarClient(_connectionConfigs, db =>
                {
                    foreach (var _connectionConfig in connectionConfigs)
                    {
                        var configId = _connectionConfig.ConfigId;
                        var dbProvider = db.GetConnectionScope(configId);
                        var dbConfig = connectionConfigs.Where(x => x.ConfigId == configId.ToString()).FirstOrDefault();
                        if (dbConfig.CommandTimeOutTotalSeconds < 0)
                        {
                            //单例参数配置，所有上下文生效
                            db.Ado.CommandTimeOut = dbConfig.CommandTimeOutTotalSeconds;//数据库超时时间，单位秒
                        }
                        SetDbSqlLog(dbProvider, dbConfig);
                    }
                });

                connectionConfigs.ForEach(config =>
                {
                    try
                    {
                        if (config.EnableInitDb)
                        {
                            InitDatabase(SqlSugarClient, config);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.LogError(ex, ex.Message);
                    }
                });
            }
            return SqlSugarClient;
        }

        private void InitDatabase(ISqlSugarClient sqlSugarClient, DbConnectionConfig config)
        {
            SqlSugarProvider dbProvider = (sqlSugarClient as SqlSugarClient)?.GetConnection(config.ConfigId);
            if (dbProvider == null)
            {
                return;
            }
            using (dbProvider.Ado.OpenAlways())
            {
                 //报错代表数据库连接失败
            }
            // 创建数据库
            if (config.DbType != SqlSugar.DbType.Oracle)
                dbProvider.DbMaintenance.CreateDatabase();

            // 获取所有实体表-初始化表结构
            var entityTypes = App.EffectiveTypes.Where(u => !u.IsInterface && !u.IsAbstract && u.IsClass && u.IsDefined(typeof(SugarTable), false)).ToList();
            if (!entityTypes.Any()) return;
            foreach (var entityType in entityTypes)
            {
                log.LogError($"初始化表结构  {entityType.Name}");
                try
                {
                    var codeFirstAtt = entityType.GetCustomAttribute<CodeFirstAttribute>();
                    if (codeFirstAtt == null) continue;

                    var sysDataTabletAtt = entityType.GetCustomAttribute<SysDataTableAttribute>();
                    if (sysDataTabletAtt == null)
                    {
                        var tAtt = entityType.GetCustomAttribute<TenantAttribute>();
                        if (tAtt == null && config.ConfigId != _mainDbConnId) continue;
                        if (tAtt != null && tAtt.configId.ToString() != config.ConfigId) continue;
                    }
                    else
                    {
                        if (config.ConfigId != _mainDbConnId) continue;
                    }
                    var splitTable = entityType.GetCustomAttribute<SplitTableAttribute>();
                    if (splitTable == null)
                        dbProvider.CodeFirst.InitTables(entityType);
                    else
                        dbProvider.CodeFirst.SplitTables().InitTables(entityType);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, ex.Message);
                }
            }
        }

        private ConnectionConfig GetConnectionConfig(DbConnectionConfig connectionConfig)
        {
            ConnectionConfig config = new ConnectionConfig();
            {
                config.ConfigId = connectionConfig.ConfigId;
                config.ConnectionString = connectionConfig.ConnectionString;
                config.DbType = connectionConfig.DbType;
                config.IsAutoCloseConnection = true;
                config.InitKeyType = InitKeyType.Attribute;//从特性读取主键自增信息
                config.MoreSettings = new ConnMoreSettings();
                //全自动清理：
                //所有 增、删 、改 会自动调用.RemoveDataCache()
                config.MoreSettings.IsAutoRemoveDataCache = true;
                if (connectionConfig.MoreSettings != null)
                {
                    config.MoreSettings.SqlServerCodeFirstNvarchar = connectionConfig.MoreSettings.SqlServerCodeFirstNvarchar; // 采用Nvarchar
                    config.MoreSettings.IsNoReadXmlDescription = connectionConfig.MoreSettings.IsNoReadXmlDescription;
                    config.MoreSettings.TableEnumIsString = connectionConfig.MoreSettings.TableEnumIsString;
                    config.MoreSettings.IsAutoToUpper = connectionConfig.MoreSettings.IsAutoToUpper;
                    config.MoreSettings.PgSqlIsAutoToLowerCodeFirst = connectionConfig.MoreSettings.PgSqlIsAutoToLowerCodeFirst;
                    config.MoreSettings.PgSqlIsAutoToLower = connectionConfig.MoreSettings.PgSqlIsAutoToLower;
                    config.MoreSettings.DisableMillisecond = connectionConfig.MoreSettings.DisableMillisecond;
                    config.MoreSettings.DisableNvarchar = connectionConfig.MoreSettings.DisableNvarchar;
                    config.MoreSettings.EnableOracleIdentity = connectionConfig.MoreSettings.EnableOracleIdentity;
                }

                if (connectionConfig.SlaveConnectionConfigs != null && connectionConfig.SlaveConnectionConfigs.Any())
                {
                    //从库
                    config.SlaveConnectionConfigs = connectionConfig.SlaveConnectionConfigs;
                }
                //自定义特性
                config.ConfigureExternalServices = new ConfigureExternalServices();
                {
                    config.ConfigureExternalServices.EntityService = (property, column) =>
                    {
                        // int?  decimal?这种 isnullable=true
                        if (property.PropertyType.IsGenericType && property.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                        {
                            column.IsNullable = true;
                        }
                        else if (property.PropertyType == typeof(string) &&
                                 property.GetCustomAttribute<ColumnRequiredAttribute>() == null)
                        {
                            column.IsNullable = true;
                        }
                        var declaringType = property.DeclaringType;
                        var dbConfig = GetDBConfigByType(declaringType, connectionConfig);
                        if (dbConfig != null)
                        {
                            if (dbConfig.EnableUnderLine && !column.IsIgnore && !column.DbColumnName.Contains('_'))
                                column.DbColumnName = UtilMethods.ToUnderLine(column.DbColumnName); // 驼峰转下划线
                        }
                    };
                    config.ConfigureExternalServices.EntityNameService = (entityType, entity) => // 处理表
                    {
                        var dbConfig = GetDBConfigByType(entityType, connectionConfig);
                        if (dbConfig != null)
                        {
                            if (dbConfig.EnableUnderLine && !entity.DbTableName.Contains('_'))
                                entity.DbTableName = UtilMethods.ToUnderLine(entity.DbTableName); // 驼峰转下划线
                        }
                    };
                }
            }
            return config;
        }
        private DbConnectionConfig GetDBConfigByType(Type entityType, DbConnectionConfig connectionConfig)
        {
            var tAtt = entityType.GetCustomAttribute<TenantAttribute>();
            if (tAtt == null)
            {
                var sAtt = entityType.GetCustomAttribute<SysDataTableAttribute>();
                if (sAtt != null)
                {
                    return connectionConfigs.Where(x => x.ConfigId == _mainDbConnId).FirstOrDefault();
                }
                else
                {
                    return connectionConfigs.Where(x => x.ConfigId == connectionConfig.ConfigId).FirstOrDefault();
                }
            }
            else
            {
                return connectionConfigs.Where(x => x.ConfigId == tAtt.configId.ToString()).FirstOrDefault();
            }
        }

        private void SetDbSqlLog(SqlSugarScopeProvider db, DbConnectionConfig mutiDBOperate)
        {
            try
            {
                // 数据审计 这个事件可以操作 增 、改 和 删
                db.Aop.DataExecuting = (oldValue, entityInfo) =>
                {
                    if (entityInfo.OperationType == DataFilterType.InsertByObject)
                    {
                        // 主键(long类型)且没有值的---赋值雪花Id
                        if (entityInfo.EntityColumnInfo.IsPrimarykey && entityInfo.EntityColumnInfo.PropertyInfo.PropertyType == typeof(long))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null || (long)id == 0)
                                entityInfo.SetValue(App.IDGenerator.GetLongId());
                        }
                        if (entityInfo.EntityColumnInfo.IsPrimarykey && entityInfo.EntityColumnInfo.PropertyInfo.PropertyType == typeof(string))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null || string.IsNullOrWhiteSpace(id.ToString()))
                                entityInfo.SetValue(App.IDGenerator.GetUniqueId());
                        }

                        if (entityInfo.PropertyName.Equals("insert_time", comparisonType: StringComparison.CurrentCultureIgnoreCase))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null)
                            {
                                entityInfo.SetValue(DateTime.Now);
                            }
                            else if (!DateTime.TryParse(id.ToString(), out var result) || result < new DateTime(2000, 1, 1))
                            {
                                entityInfo.SetValue(DateTime.Now);
                            }
                        }

                        if (entityInfo.PropertyName.Equals("insert_user", comparisonType: StringComparison.CurrentCultureIgnoreCase))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (string.IsNullOrWhiteSpace(id?.ToString()))
                                entityInfo.SetValue(App.LogUserName);
                        }

                        if (entityInfo.PropertyName.Equals("CreateTime", comparisonType: StringComparison.CurrentCultureIgnoreCase)
                        || entityInfo.PropertyName.Equals("insert_time", comparisonType: StringComparison.CurrentCultureIgnoreCase)
                        || entityInfo.PropertyName.Equals("UpdateTime", comparisonType: StringComparison.CurrentCultureIgnoreCase))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null)
                            {
                                entityInfo.SetValue(DateTime.Now);
                            }
                            else if (!DateTime.TryParse(id.ToString(), out var result) || result < new DateTime(2000, 1, 1))
                            {
                                entityInfo.SetValue(DateTime.Now);
                            }
                        }
                        if (entityInfo.PropertyName.Equals("CreateUserId", comparisonType: StringComparison.CurrentCultureIgnoreCase)
                        || entityInfo.PropertyName.Equals("UpdateUserId", comparisonType: StringComparison.CurrentCultureIgnoreCase))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null || string.IsNullOrWhiteSpace(id.ToString()))
                                entityInfo.SetValue(App.LogUserId);
                        }

                        if (entityInfo.PropertyName.Equals("CreateUserName", comparisonType: StringComparison.CurrentCultureIgnoreCase)
                        || entityInfo.PropertyName.Equals("UpdateUserName", comparisonType: StringComparison.CurrentCultureIgnoreCase)
                        || entityInfo.PropertyName.Equals("insert_user", comparisonType: StringComparison.CurrentCultureIgnoreCase))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null || string.IsNullOrWhiteSpace(id.ToString()))
                                entityInfo.SetValue(App.LogUserName);
                        }
                    }
                    if (entityInfo.OperationType == DataFilterType.UpdateByObject)
                    {
                        if (entityInfo.PropertyName.Equals("UpdateTime", comparisonType: StringComparison.CurrentCultureIgnoreCase)
                        || entityInfo.PropertyName.Equals("update_time", comparisonType: StringComparison.CurrentCultureIgnoreCase))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null)
                            {
                                entityInfo.SetValue(DateTime.Now);
                            }
                            else if (!DateTime.TryParse(id.ToString(), out var result) || result < new DateTime(2000, 1, 1))
                            {
                                entityInfo.SetValue(DateTime.Now);
                            }
                        }

                        if (entityInfo.PropertyName.Equals("update_user", comparisonType: StringComparison.CurrentCultureIgnoreCase)
                        || entityInfo.PropertyName.Equals("UpdateUserName", comparisonType: StringComparison.CurrentCultureIgnoreCase))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null || string.IsNullOrWhiteSpace(id.ToString()))
                                entityInfo.SetValue(App.LogUserName);
                        }
                        if (entityInfo.PropertyName.Equals("UpdateUserId", comparisonType: StringComparison.CurrentCultureIgnoreCase))
                        {
                            var id = entityInfo.EntityColumnInfo.PropertyInfo.GetValue(entityInfo.EntityValue);
                            if (id == null || string.IsNullOrWhiteSpace(id.ToString()))
                                entityInfo.SetValue(App.LogUserId);
                        }
                    }
                    /*** 删除生效 （只有行级事件） ***/
                    if (entityInfo.OperationType == DataFilterType.DeleteByObject)
                    {
                        //entityInfo.EntityValue 拿到所有实体对象
                    }
                };

                if (mutiDBOperate.EnableTimeConsumingSqlLog)
                {
                    //SQL执行完回调函数
                    db.Aop.OnLogExecuted = (sql, parameters) =>
                    {
                        //执行时间超过1秒
                        if (db.Ado.SqlExecutionTime.TotalSeconds >= mutiDBOperate.TimeConsumingSqlTotalSeconds)
                        {
                            string str1 = $"【耗时SQL语句】：{sql} \r\n {GetParas(parameters)} \r\n SqlExecutionTime:{db.Ado.SqlExecutionTime.TotalMilliseconds}ms";
                            log.LogError(str1);
                        }
                    };
                }
                if (mutiDBOperate.EnableSqlAOPLog)
                {
                    //SQL执行前回调函数
                    db.Aop.OnLogExecuting = (sql, pars) =>
                    {
                        SetSqlLog(sql, db, pars, "执行前");
                    };
                }

                //SQL执行错误函数
                db.Aop.OnError = (sql) =>
                {
                    log.LogError(sql.Message);

                    if (sql.Parametres == null) return;
                    var pars = db.Utilities.SerializeObject(((SugarParameter[])sql.Parametres).ToDictionary(it => it.ParameterName, it => it.Value));
                    log.LogError($"【错误SQL】{UtilMethods.GetSqlString(mutiDBOperate.DbType, sql.Sql, (SugarParameter[])sql.Parametres)}");
                };
            }
            catch (Exception ex)
            {
                log.LogError( ex, ex.Message);
            }
        }
        private void SetSqlLog(string sql, SqlSugarScopeProvider db, SugarParameter[] parameters, string str = "执行后")
        {
            try
            {
                string str1 = $"【{str}：SQL语句】：{sql} \r\n {GetParas(parameters)} \r\n SqlExecutionTime:{db.Ado.SqlExecutionTime.TotalMilliseconds}ms";
                log.LogWarning(str1);
            }
            catch (Exception ex)
            {
                log.LogError(ex, ex.Message);
            }
        }
        private string GetParas(SugarParameter[] pars)
        {
            string key = "【SQL参数】：";
            foreach (var param in pars)
            {
                key += $"{param.ParameterName}:{param.Value}\n";
            }
            return key;
        }
    }
}
