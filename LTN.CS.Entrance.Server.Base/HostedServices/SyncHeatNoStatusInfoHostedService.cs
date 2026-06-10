
using LTN.CS.Base;
using LTN.CS.BusinessForm.UserControls;
using LTN.CS.DatabaseAccessor;
using LTN.CS.Entrance.Server.Base.Hubs;
using LTN.CS.Model.Dtos;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using LTN.CS.Tools.Extensions;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.Formula.Functions;
using StackExchange.Redis;
using System;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Timer = System.Threading.Timer;

namespace LTN.CS.Entrance.Server.Base.HostedServices
{
    public class SyncHeatNoStatusInfoHostedService : BackgroundService
    {
        private readonly ILogger<SyncHeatNoStatusInfoHostedService> _logger;
        public SyncHeatNoStatusInfoHostedService(ILogger<SyncHeatNoStatusInfoHostedService> logger)
        {
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _logger.LogError("222222");

                var dbContext = App.Resolve<DbContext>();
                var db = dbContext.GetSqlSugarClient().AsTenant().GetConnection("MainDb").CopyNew();
                for (int i = 1; i < 1000; i++)
                {
                    var list = await db.Queryable<HeatNoStatusInfoOld>()
                    .ToPageListAsync(i, 500);
                    if (list == null || !list.Any())
                    {
                        break;
                    }
                    List<HeatNoStatusInfo> heatNoStatusInfos = new List<HeatNoStatusInfo>();
                    foreach (var item in list)
                    {
                        HeatNoStatusInfo heatNoStatusInfo = JsonConvert.DeserializeObject<HeatNoStatusInfo>(JsonConvert.SerializeObject(item));
                        heatNoStatusInfo = heatNoStatusInfo ?? new HeatNoStatusInfo();
                        heatNoStatusInfo.insert_time = item.CreateTime;
                        heatNoStatusInfo.table_name = db.SplitHelper<HeatNoStatusInfo>().GetTableName(item.CreateTime);
                        heatNoStatusInfos.Add(heatNoStatusInfo);
                        _logger.LogError("44444");
                    }
                    db.CopyNew().Insertable<HeatNoStatusInfo>(heatNoStatusInfos).SplitTable().ExecuteCommand();
                }
                _logger.LogError("555555");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
    }
}
