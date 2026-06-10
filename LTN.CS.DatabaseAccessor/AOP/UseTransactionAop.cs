using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Autofac;
using Castle.DynamicProxy;
using LTN.CS.Base;
using LTN.CS.DatabaseAccessor.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace LTN.CS.DatabaseAccessor.AOP
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.DatabaseAccessor.AOP/UseTranAop 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/8/24 19:47:21
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/8/24 19:47:21
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(Lifetime = ServiceLifetime.Scoped, InterfaceServiceType = false)]
    public class UseTransactionAop : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            var method = invocation.MethodInvocationTarget ?? invocation.Method;
            var target = invocation.TargetType;
            var fields = target.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var item in fields)
            {
                //if (item.FieldType.BaseType != null)
                //{
                //    if (item.FieldType.BaseType.IsGenericType && item.FieldType.BaseType.GetGenericTypeDefinition() == typeof(SqlSugarRepository<>))
                //    {
                       
                //    }
                //    else if (item.FieldType.BaseType.IsSubclassOf(typeof(SqlSugarRepository)))
                //    {

                //    }
                //}
            }

            var useTranAttribute = method.GetCustomAttributes(true).FirstOrDefault(x => x.GetType() == typeof(UseTransactionAttribute));
            if (useTranAttribute != null && useTranAttribute is UseTransactionAttribute qUseTranAttribute)
            {

            }

            invocation.Proceed();
        }
    }
}
