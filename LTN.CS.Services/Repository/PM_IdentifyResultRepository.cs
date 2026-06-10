using LTN.CS.Base;
using LTN.CS.DatabaseAccessor;
using LTN.CS.DatabaseAccessor.Repositories;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Model.Enum;
using Microsoft.Extensions.DependencyInjection;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnifiedAutomation.UaBase;

namespace LTN.CS.Services.Repository
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Repository/PM_IdentifyResultRepository 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0016
    /// 
    ///  创建者：      028127 Administrator
    ///  创建时间：    2025/8/6 15:31:03
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/8/6 15:31:03
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(ServiceType = typeof(PM_IdentifyResultRepository), Lifetime = ServiceLifetime.Transient, InterfaceServiceType = false)]
    public class PM_IdentifyResultRepository : SqlSugarRepository<PM_IdentifyResult>
    {
        public PM_IdentifyResultRepository(DbContext dbContext) : base(dbContext)
        {
        }
        internal string GetTableName(DateTime insert_time)
        {
            return Context.SplitHelper<PM_IdentifyResult>().GetTableName(insert_time);
        }
        public async Task<int> InsertAsync(PM_IdentifyResult entity)
        {
            return await Context.CopyNew()
                .Insertable(entity)
                .SplitTable()
                .ExecuteCommandAsync();
        }

        public async Task<DataTable> QueryIdentificationRecordDataAsync(DateTime dateTime1, DateTime dateTime2, string cameraInfo, IdentifyState identifyState)
        {
            DateTime beginDate = dateTime1.AddDays(-10);
            DateTime endDate = dateTime2.AddDays(1);
            return await Context.CopyNew().Queryable<PM_IdentifyResult>()
                .Where(x => SqlFunc.Between(x.insert_time, dateTime1, dateTime2))
                .WhereIF(identifyState != IdentifyState.None, x => x.identifyState == identifyState)
                .WhereIF(!string.IsNullOrEmpty(cameraInfo), x => x.camera_number == cameraInfo)
                  .SplitTable(beginDate, endDate)
                .OrderByDescending(x => x.insert_time)
                .ToDataTableAsync();
        }



        public async Task<Tuple<DataTable, RefAsync<int>>> QueryIdentificationRecordDataAsync(DateTime dateTime1, DateTime dateTime2, string cameraInfo, IdentifyState identifyState, int pagenumber = 1, int pageSize = 100)
        {
            RefAsync<int> total = 0;//REF和OUT不支持异步,想要真的异步这是最优解
            DateTime beginDate = dateTime1.AddDays(-10);
            DateTime endDate = dateTime2.AddDays(1);
            var ret = await Context.CopyNew().Queryable<PM_IdentifyResult>()
                .Where(x => SqlFunc.Between(x.insert_time, dateTime1, dateTime2))
                .WhereIF(identifyState != IdentifyState.None, x => x.identifyState == identifyState)
                .WhereIF(!string.IsNullOrEmpty(cameraInfo), x => x.camera_number == cameraInfo)
                  .SplitTable(beginDate, endDate)
                .OrderByDescending(x => x.insert_time)
               .ToDataTablePageAsync(pagenumber, pageSize, total);

            return Tuple.Create(ret, total);
        }
    }
}
