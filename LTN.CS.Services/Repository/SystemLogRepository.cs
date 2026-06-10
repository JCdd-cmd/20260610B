using System.Data;
using System.Drawing.Printing;
using LTN.CS.Base;
using LTN.CS.DatabaseAccessor;
using LTN.CS.DatabaseAccessor.Repositories;
using LTN.CS.Model.Entities.Base;
using Microsoft.Extensions.DependencyInjection;
using SqlSugar;

namespace LTN.CS.Services.Repository
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Repository/PhotoelectricEventInfoRepository 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 17:00:56
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 17:00:56
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(ServiceType = typeof(SystemLogRepository), Lifetime = ServiceLifetime.Transient, InterfaceServiceType = false)]
    public class SystemLogRepository : SqlSugarRepository<SystemLog>
    {
        public SystemLogRepository(DbContext dbContext) : base(dbContext)
        {

        }
        public async Task<DataTable> QueryLogAsync(DateTime dateTime1, DateTime dateTime2)
        {
            DateTime beginDate = dateTime1.AddDays(-10);
            DateTime endDate = dateTime2.AddDays(1);
            return await Context.CopyNew().Queryable<SystemLog>()
                .Where(x=> SqlFunc.Between(x.InsertTime, dateTime1, dateTime2))
                   .SplitTable(beginDate, endDate)
                .OrderByDescending(x => x.InsertTime)
                .ToDataTableAsync();
        }


        public async Task<Tuple<DataTable, RefAsync<int>>> QueryLogAsync(DateTime dateTime1, DateTime dateTime2, int pagenumber = 1, int pageSize = 100)
        {
            DateTime beginDate = dateTime1.AddDays(-10);
            DateTime endDate = dateTime2.AddDays(1);
            RefAsync<int> total = 0;//REF和OUT不支持异步,想要真的异步这是最优解
            var ret = await Context.CopyNew().Queryable<SystemLog>()
                .Where(x => SqlFunc.Between(x.InsertTime, dateTime1, dateTime2))
                  .SplitTable(beginDate, endDate)
                .OrderByDescending(x => x.InsertTime)
                .ToDataTablePageAsync(pagenumber, pageSize, total);
            return Tuple.Create(ret, total);
        }

        public async Task<List<SystemLog>> QueryTopLogAsync()
        {
            return await Context.CopyNew().Queryable<SystemLog>()
                .Where(x=>SqlFunc.Between(x.InsertTime, DateTime.Now.AddHours(-2), DateTime.Now))
                .SplitTable(tabs => tabs.Take(1))
                .OrderByDescending(x=>x.InsertTime).Take(30).ToListAsync();
        }


        public async Task InsertLogDataAsync(SystemLog systemLog)
        {
            await Context.CopyNew().Insertable<SystemLog>(systemLog).SplitTable().ExecuteCommandAsync();
        }

        public void InsertLogData(SystemLog systemLog)
        {
            Context.CopyNew().Insertable<SystemLog>(systemLog).SplitTable().ExecuteCommand();
        }
    }
}
