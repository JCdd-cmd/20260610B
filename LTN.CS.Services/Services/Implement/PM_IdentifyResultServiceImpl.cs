using LTN.CS.Base;
using LTN.CS.Services.Base;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Services.Services.Implement
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Services.Implement/PM_IdentifyResultServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0016
    /// 
    ///  创建者：      028127 Administrator
    ///  创建时间：    2025/8/6 15:45:18
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/8/6 15:45:18
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(ServiceType = typeof(IPM_IdentifyResultService), Lifetime = ServiceLifetime.Scoped, Identifier = "IPM_IdentifyResultService")]

    public class PM_IdentifyResultServiceImpl : IPM_IdentifyResultService
    {

    }
}
