using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace LTN.CS.Base
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Base.Attribute/AppServiceAttribute 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/8/20 10:33:54
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/8/20 10:33:54
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    /// <summary>
    /// 标记服务
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
    public class AppServiceAttribute : Attribute
    {
        /// <summary>
        /// 生命周期
        /// </summary>
        public ServiceLifetime Lifetime { get; set; } = ServiceLifetime.Singleton;
        /// <summary>
        /// 指定服务类型
        /// </summary>
        public Type ServiceType { get; set; }

        /// <summary>
        /// 是否可以从第一个接口获取服务类型，优先性低于ServiceType
        /// </summary>
        public bool InterfaceServiceType { get; set; } = true;

       

        /// <summary>
        /// 是否使用基类作为服务类型，优先性低于InterfaceServiceType，如果基类是object，则不生效
        /// </summary>
        public bool BaseServiceType { get; set; }
        /// <summary>
        /// 服务(实现)唯一标识
        /// </summary>
        public string Identifier { get; set; }

        public AppServiceAttribute()
        {
        }

        public AppServiceAttribute(Type serviceType) : this(serviceType, ServiceLifetime.Singleton, null, false)
        {
        }

        public AppServiceAttribute(ServiceLifetime serviceLifetime) : this(null, serviceLifetime, null, true)
        {
        }

        public AppServiceAttribute(string identifier) : this(null, ServiceLifetime.Singleton, identifier, true)
        {
        }

        private AppServiceAttribute(Type serviceType, ServiceLifetime serviceLifetime, string identifier,
            bool interfaceServiceType)
        {
            ServiceType = serviceType;
            Lifetime = serviceLifetime;
            Identifier = identifier;
            InterfaceServiceType = interfaceServiceType;
        }
    }
}
