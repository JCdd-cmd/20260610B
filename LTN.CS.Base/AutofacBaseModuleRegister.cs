using System.Reflection;
using Autofac;
using Autofac.Extras.DynamicProxy;
using Castle.Core.Logging;
using LTN.CS.Base.Factory;
using LTN.CS.Base.Logging;
using LTN.CS.Base.Redis;
using Microsoft.Extensions.Logging;
using Serilog.Extensions.Logging;

namespace LTN.CS.Base
{
    public class AutofacBaseModuleRegister : Autofac.Module
    {
        private static Serilog.ILogger log = LoggerConfig.GetLogger();
        protected override void Load(ContainerBuilder builder)
        {
            try
            {
                builder.RegisterType(typeof(RedisRepository)).As(typeof(IRedisRepository)).InstancePerLifetimeScope().AsImplementedInterfaces().PropertiesAutowired();
                builder.RegisterType(typeof(ServiceProviderFactory)).As(typeof(IServiceProvider)).InstancePerLifetimeScope().AsImplementedInterfaces().PropertiesAutowired();


                builder.RegisterInstance(new SerilogLoggerFactory())
                            .As<Microsoft.Extensions.Logging.ILoggerFactory>();

                builder.RegisterGeneric(typeof(Logger<>))
                   .As(typeof(ILogger<>))
                   .SingleInstance();

                var types = App.EffectiveTypes.Where(t => t.IsClass && !t.IsAbstract && t.GetCustomAttribute<AppServiceAttribute>() != null);
                foreach (var typeImpl in types)
                {
                    try
                    {
                        foreach (var serviceAttribute in typeImpl.GetCustomAttributes<AppServiceAttribute>())
                        {
                            try
                            {
                                List<Type> interceptedTypes = new List<Type>();
                                var interceptedAtt =  typeImpl.GetCustomAttributes<InterceptedAttribute>(true).FirstOrDefault();
                                if (interceptedAtt != null)
                                {
                                    interceptedTypes.AddRange(interceptedAtt.AopTypes);
                                }

                                var serviceType = serviceAttribute.ServiceType;
                                //类型检查,如果 type 不是 serviceType 的实现或子类或本身
                                //运行时 type 将无法解析为 serviceType 的实例
                                if (serviceType != null && !serviceType.IsAssignableFrom(typeImpl))
                                {
                                    serviceType = null;
                                }

                                if (serviceType == null && serviceAttribute.InterfaceServiceType)
                                {
                                    serviceType = typeImpl.GetInterfaces().FirstOrDefault();
                                }

                                if (serviceType == null && serviceAttribute.BaseServiceType &&
                                    typeImpl.BaseType != typeof(object))
                                {
                                    serviceType = typeImpl.BaseType;
                                }

                                if (serviceType == null)
                                {
                                    serviceType = typeImpl;
                                }
                                if (typeImpl.BaseType != null)
                                {
                                    var _interceptedTypes = typeImpl.BaseType.GetCustomAttributes<InterceptedAttribute>(true).FirstOrDefault();
                                    if (_interceptedTypes != null)
                                    {
                                        interceptedTypes.AddRange(_interceptedTypes.AopTypes);
                                    }
                                }
                                switch (serviceAttribute.Lifetime)
                                {
                                    case Microsoft.Extensions.DependencyInjection.ServiceLifetime.Singleton:
                                        {
                                            var temp = builder.RegisterType(typeImpl).As(serviceType);
                                            if (!string.IsNullOrWhiteSpace(serviceAttribute.Identifier))
                                            {
                                                temp.Named(serviceAttribute.Identifier, serviceType);
                                            }
                                            temp.AsImplementedInterfaces() // 注册为它实现的所有接口
                                            .SingleInstance();
                                            // .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                                            if (interceptedTypes != null && interceptedTypes.Any())
                                            {
                                                temp.EnableInterfaceInterceptors()       //引用Autofac.Extras.DynamicProxy;
                                                  .InterceptedBy(interceptedTypes.ToArray()); //允许将拦截器服务的列表分配给注册。
                                            }
                                        }
                                        break;
                                    case Microsoft.Extensions.DependencyInjection.ServiceLifetime.Scoped:
                                        {
                                            var temp = builder.RegisterType(typeImpl).As(serviceType);
                                            if (!string.IsNullOrWhiteSpace(serviceAttribute.Identifier))
                                            {
                                                temp.Named(serviceAttribute.Identifier, serviceType);
                                            }
                                            temp.AsImplementedInterfaces() // 注册为它实现的所有接口
                                            .InstancePerLifetimeScope();
                                           // .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                                            // .PropertiesAutowired();
                                            if (interceptedTypes != null && interceptedTypes.Any())
                                            {
                                                temp.EnableInterfaceInterceptors()       //引用Autofac.Extras.DynamicProxy;
                                                  .InterceptedBy(interceptedTypes.ToArray()); //允许将拦截器服务的列表分配给注册。
                                            }
                                        }
                                        break;
                                    case Microsoft.Extensions.DependencyInjection.ServiceLifetime.Transient:
                                        {
                                            var temp = builder.RegisterType(typeImpl).As(serviceType);
                                            if (!string.IsNullOrWhiteSpace(serviceAttribute.Identifier))
                                            {
                                                temp.Named(serviceAttribute.Identifier, serviceType);
                                            }
                                            temp.AsImplementedInterfaces() // 注册为它实现的所有接口
                                              .InstancePerDependency();
                                             // .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                                            if (interceptedTypes != null && interceptedTypes.Any())
                                            {
                                                temp.EnableInterfaceInterceptors()       //引用Autofac.Extras.DynamicProxy;
                                                  .InterceptedBy(interceptedTypes.ToArray()); //允许将拦截器服务的列表分配给注册。
                                            }
                                        }
                                        break;
                                    default:
                                        {
                                            var temp = builder.RegisterType(typeImpl).As(serviceType);
                                              
                                            if (!string.IsNullOrWhiteSpace(serviceAttribute.Identifier))
                                            {
                                                temp.Named(serviceAttribute.Identifier, serviceType);
                                            }
                                            temp.AsImplementedInterfaces() // 注册为它实现的所有接口
                                              .InstancePerDependency();
                                             // .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                                            if (interceptedTypes != null && interceptedTypes.Any())
                                            {
                                                temp.EnableInterfaceInterceptors()       //引用Autofac.Extras.DynamicProxy;
                                                  .InterceptedBy(interceptedTypes.ToArray()); //允许将拦截器服务的列表分配给注册。
                                            }
                                        }
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex.Message, ex);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex.Message, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message, ex);
            }
            base.Load(builder);
        }
    }
}
