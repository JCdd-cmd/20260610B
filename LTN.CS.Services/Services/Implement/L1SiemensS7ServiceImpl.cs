using LTN.CS.Base;
using LTN.CS.HardSDK.DeviceClientImpl;
using LTN.CS.HardSDK.Models;
using LTN.CS.Model.Configs;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Services.Base;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Services.Services.Implement
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Services.Implement/L1SiemensS7ServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0016
    /// 
    ///  创建者：      028127 Administrator
    ///  创建时间：    2025/10/16 9:21:39
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/10/16 9:21:39
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(ServiceType = typeof(ITimerService), Lifetime = ServiceLifetime.Transient, Identifier = "L1SiemensS7ServiceImpl")]
    public class L1SiemensS7ServiceImpl : TimerServiceImpl, ITimerService
    {
        private SiemensS7Client totalSiemensS7Client;
        private SiemensS7Client SiemensS7Client1;
        private SiemensS7Client SiemensS7Client2;
        private SiemensS7Client SiemensS7Client3;

        private readonly ILogger<L1SiemensS7ServiceImpl> _logger;
        private SystemLogRepository _systemLogRepository;
        private short watchdog = 0;
        private short watchdog1 = 0;
        private short watchdog2 = 0;
        private short watchdog3 = 0;
        public L1SiemensS7ServiceImpl(IServiceProvider serviceProvider,
            SystemLogRepository systemLogRepository,
            int period) : base(serviceProvider, systemLogRepository, period)
        {
            _logger = serviceProvider.GetService(typeof(ILogger<L1SiemensS7ServiceImpl>)) as ILogger<L1SiemensS7ServiceImpl>;
            _systemLogRepository = serviceProvider.GetService(typeof(SystemLogRepository)) as SystemLogRepository;
        }
        public override async Task InitServiceAsync()
        {
            //开始连接
            var l1Plc = App.Configuration.GetSection("SiemensPlcConfig1").Get<SiemensPlcConfig>();
            totalSiemensS7Client = new SiemensS7Client(_serviceProvider, l1Plc);

            l1Plc = App.Configuration.GetSection("SiemensPlcConfig2").Get<SiemensPlcConfig>();
            SiemensS7Client1 = new SiemensS7Client(_serviceProvider, l1Plc);

            l1Plc = App.Configuration.GetSection("SiemensPlcConfig3").Get<SiemensPlcConfig>();
            SiemensS7Client2 = new SiemensS7Client(_serviceProvider, l1Plc);

            l1Plc = App.Configuration.GetSection("SiemensPlcConfig4").Get<SiemensPlcConfig>();
            SiemensS7Client3 = new SiemensS7Client(_serviceProvider, l1Plc);

            await Task.CompletedTask;
        }
        public override async Task TimerExecuteTaskAsync()
        {
            try
            {
                var bof1Camera = App.Configuration.GetSection("IndustrialCameraConfig1").Get<HicSetConfig>();
                var bof1IdentifyResult = await redisRepository.HashGetAsync<PM_IdentifyResult>(KeyConstants.IdentifyResultKey, bof1Camera.Name);

                var bof2Camera = App.Configuration.GetSection("IndustrialCameraConfig2").Get<HicSetConfig>();
                var bof2IdentifyResult = await redisRepository.HashGetAsync<PM_IdentifyResult>(KeyConstants.IdentifyResultKey, bof2Camera.Name);

                var bof3Camera = App.Configuration.GetSection("IndustrialCameraConfig3").Get<HicSetConfig>();
                var bof3IdentifyResult = await redisRepository.HashGetAsync<PM_IdentifyResult>(KeyConstants.IdentifyResultKey, bof3Camera.Name);

                await WriteTotalPlcInfo(bof2IdentifyResult, bof1IdentifyResult, bof3IdentifyResult);


                var writeAllPlcInfo = App.Configuration.GetSection("AppSettings:WriteAllPlcInfo").Get<bool>();
                if(writeAllPlcInfo)
                {
                    //await WriteCamera1PlcInfo(bof1IdentifyResult);
                    //await WriteCamera2PlcInfo(bof2IdentifyResult);
                    //await WriteCamera3PlcInfo(bof3IdentifyResult);
                    await WriteSingleCameraPlcInfo(bof2IdentifyResult, SiemensS7Client1, watchdog1, "DB641.62", "DB641.64", "DB641.68");
                    await WriteSingleCameraPlcInfo(bof1IdentifyResult, SiemensS7Client2, watchdog2, "DB595.62", "DB595.64", "DB595.68");
                    await WriteSingleCameraPlcInfo(bof3IdentifyResult, SiemensS7Client3, watchdog3,"DB595.62", "DB595.64", "DB595.68");
                    watchdog1++;
                    watchdog2++;
                    watchdog3++;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private async Task WriteSingleCameraPlcInfo(PM_IdentifyResult bofIdentifyResult, SiemensS7Client siemensS7Client,int watchDog, string db1, string db2,string db3)
        {
            try
            {
                if (siemensS7Client == null)
                {
                    _logger.LogError($"siemensS7Client 为空");
                    return;
                }
                var siemensS7Net = siemensS7Client.GetSiemensS7Net();
                var blookId = await siemensS7Net.WriteAsync(db1, watchDog);
                if (blookId.IsSuccess)
                {
                    siemensS7Client.SetIsConnect(true);
                    if (bofIdentifyResult != null)
                    {
                        var tmp1 = await siemensS7Net.WriteAsync(db2, (int)bofIdentifyResult.alarm_result_flag);

                        var res = bofIdentifyResult.thick_smoke_area == 0 ? bofIdentifyResult.white_smoke_area : bofIdentifyResult.thick_smoke_area;
                        var tmp2 = await siemensS7Net.WriteAsync(db3, res);
                    }
                }
                else
                {
                    siemensS7Client.SetIsConnect(false);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private async Task WriteTotalPlcInfo(PM_IdentifyResult bof1IdentifyResult, PM_IdentifyResult bof2IdentifyResult, PM_IdentifyResult bof3IdentifyResult)
        {
            try
            {
                if (totalSiemensS7Client == null)
                {
                    _logger.LogError($"totalSiemensS7Client 为空");
                    return;
                }
                var siemensS7Net = totalSiemensS7Client.GetSiemensS7Net();
                var blookId = await siemensS7Net.WriteAsync("DB1000.0", watchdog);
                if (blookId.IsSuccess)
                {
                    totalSiemensS7Client.SetIsConnect(true);
                    if (bof1IdentifyResult != null)
                    {
                        var tmp1 = await siemensS7Net.WriteAsync("DB1000.2", (int)bof1IdentifyResult.alarm_result_flag);

                        var res = bof1IdentifyResult.thick_smoke_area == 0 ? bof1IdentifyResult.white_smoke_area : bof1IdentifyResult.thick_smoke_area;
                        var tmp2 = await siemensS7Net.WriteAsync("DB1000.6", res);
                    }
                    if (bof2IdentifyResult != null)
                    {
                        var tmp1 = await siemensS7Net.WriteAsync("DB1000.10", (int)bof2IdentifyResult.alarm_result_flag);

                        var res = bof2IdentifyResult.thick_smoke_area == 0 ?  bof2IdentifyResult.white_smoke_area : bof2IdentifyResult.thick_smoke_area;
                        var tmp2 = await siemensS7Net.WriteAsync("DB1000.14", res);
                    }
                    if (bof3IdentifyResult != null)
                    {
                        var tmp1 = await siemensS7Net.WriteAsync("DB1000.18", (int)bof3IdentifyResult.alarm_result_flag);

                        var res = bof3IdentifyResult.thick_smoke_area == 0 ?  bof3IdentifyResult.white_smoke_area : bof3IdentifyResult.thick_smoke_area;
                        var tmp2 = await siemensS7Net.WriteAsync("DB1000.22", res);
                    }
                }
                else
                {
                    totalSiemensS7Client.SetIsConnect(false);
                }
                watchdog++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        public bool GetConnectState()
        {
            return true;
        }

        public (bool totalState, bool state1, bool state2, bool state3) GetPlcConnectState()
        {
            return (totalSiemensS7Client.GetIsConnect(),SiemensS7Client1.GetIsConnect(), SiemensS7Client2.GetIsConnect(), SiemensS7Client3.GetIsConnect());
        }

    }
}
