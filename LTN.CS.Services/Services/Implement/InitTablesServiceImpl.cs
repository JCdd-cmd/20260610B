using LTN.CS.Base;
using LTN.CS.Services.Base;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LTN.CS.Services.Services.Implement
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Services.Implement/InitTablesServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2025/10/31 20:59:18
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/10/31 20:59:18
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(ServiceType = typeof(ITimerService), Lifetime = ServiceLifetime.Transient, Identifier = "InitTablesService")]
    public class InitTablesServiceImpl : TimerServiceImpl, ITimerService
    {
        private readonly ILogger<InitTablesServiceImpl> _logger;

        private InitTablesRepository _initTablesRepository;
        public InitTablesServiceImpl(IServiceProvider serviceProvider, InitTablesRepository initTablesRepository,
               SystemLogRepository systemLogRepository,
            int period)
            : base(serviceProvider, systemLogRepository, period)
        {
            _logger = _serviceProvider.GetService(typeof(ILogger<InitTablesServiceImpl>)) as ILogger<InitTablesServiceImpl>;
            _serviceProvider = serviceProvider;
            _initTablesRepository = initTablesRepository;
        }

        public bool GetConnectState()
        {
            return true;
        }

        public override async Task TimerExecuteTaskAsync()
        {
            try
            {
                _initTablesRepository.InitTables();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            await Task.CompletedTask;
        }
    }
}
