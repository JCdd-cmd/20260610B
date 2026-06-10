using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LTN.CS.Base;
using LTN.CS.DatabaseAccessor.Repositories;
using LTN.CS.DatabaseAccessor;
using Microsoft.Extensions.DependencyInjection;
using LTN.CS.Model.Entities.Identify;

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
    [AppService(ServiceType = typeof(FeedingEventInfoRepository), Lifetime = ServiceLifetime.Transient, InterfaceServiceType = false)]
    public class FeedingEventInfoRepository : SqlSugarRepository<FeedingEventInfo>
    {
        public FeedingEventInfoRepository(DbContext dbContext) : base(dbContext)
        {
        }

        public async Task InsertEventDataAsync(FeedingEventInfo feedingEventInfo)
        {
            await Context.Insertable<FeedingEventInfo>(feedingEventInfo).SplitTable().ExecuteCommandAsync();
        }
    }
}
