using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Autofac;
using Autofac.Core;
using LTN.CS.Base.DependencyInjection;
using LTN.CS.Base.Factory;
using LTN.CS.Base.IDGenerator;
using LTN.CS.Base.Logging;
using LTN.CS.Base.Reflection;
using Microsoft.Extensions.Configuration;

namespace LTN.CS.Base
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Base/App 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/8/29 19:45:12
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/8/29 19:45:12
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public static class App
    {
        private static Serilog.ILogger log = LoggerConfig.GetLogger(typeof(App));
        public static IContainer Container => AutofacFactory.ContainerInstance;
        private static IConfiguration _configuration;
        /// <summary>
        /// 配置对象
        /// </summary>
        public static IConfiguration Configuration
        {
            get
            {
                try
                {
                    if (_configuration == null)
                    {
                        var fileName = string.IsNullOrEmpty(EnvironmentVariable) || EnvironmentVariable == "Production" ? "appsettings.json" : $"appsettings.{EnvironmentVariable}.json";
                        var directory = AppContext.BaseDirectory;
                        directory = directory.Replace("\\", "/");

                        var filePath = $"{directory}/Settings/{fileName}";
                        if (!File.Exists(filePath))
                        {
                            var length = directory.IndexOf("/bin");
                            filePath = $"{directory.Substring(0, length)}/Settings/{fileName}";
                        }
                        var builder = new ConfigurationBuilder()
                            .AddJsonFile(filePath, false, false);
                        _configuration = builder.Build();
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, ex.Message);
                }
                return _configuration;
            }
        }

        private static IIDGeneratorService _iIDGeneratorService;
        public static IIDGeneratorService IDGenerator
        {
            get
            {
                try
                {
                    if (_iIDGeneratorService == null)
                    {
                        var WorkerId = Configuration.GetSection("SnowId:WorkerId").Get<int>();
                        _iIDGeneratorService = new IDGeneratorServiceImpl(WorkerId);
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, ex.Message);
                }
                return _iIDGeneratorService;
            }
        }


        /// <summary>
        /// 登录的用户
        /// </summary>
        public static object LogUser { get; set; }
        public static object UserConfig { get; set; }
        public static long LogUserId { get; set; }
        public static string LogUserName { get; set; }

        /// <summary>
        /// 是否在VS中运行
        /// </summary>
        public static bool isRunningInVS
        {
            get
            {
                if (EnvironmentVariable.StartsWith("Development", StringComparison.OrdinalIgnoreCase) || System.Diagnostics.Debugger.IsAttached)
                {
                    return true;
                }
                return false;
            }
        }
        /// <summary>
        ///登录时间
        /// </summary>
        public static DateTime LoginTimed { get; set; }

        /// <summary>
        /// 登录机器Mac地址
        /// </summary>
        public static string MacAddress { get; private set; }
        /// <summary>
        /// 选中的一级目录
        /// </summary>
        public static string SelectPageName { get; set; }
        /// <summary>
        /// 登录机器的IP
        /// </summary>
        public static string IP { get; private set; }

        /// <summary>
        /// 应用有效程序集
        /// </summary>
        public static readonly IEnumerable<Assembly> Assemblies;

        /// <summary>
        /// 有效程序集类型
        /// </summary>
        public static readonly IEnumerable<Type> EffectiveTypes;


        public static string EnvironmentVariable
        {
            get
            {
                string configFilePath = "";
                string environmentVariable = Environment.GetEnvironmentVariable("JH4N_Config");
                if (!string.IsNullOrWhiteSpace(environmentVariable))
                {
                    if (environmentVariable.Trim().Equals("Development", StringComparison.CurrentCultureIgnoreCase) || environmentVariable.Trim().StartsWith("Dev", StringComparison.CurrentCultureIgnoreCase))
                    {
                        configFilePath = "Development";
                    }
                    else if (environmentVariable.Trim().Equals("Production", StringComparison.CurrentCultureIgnoreCase) || environmentVariable.Trim().StartsWith("Prod", StringComparison.CurrentCultureIgnoreCase))
                    {
                        configFilePath = "Production";
                    }
                    else
                    {
                        configFilePath = environmentVariable;
                    }
                }
                else if (System.Diagnostics.Debugger.IsAttached)
                {
                    configFilePath = "Development";
                }
                return configFilePath;
            }
        }

        /// 构造函数
        /// </summary>
        static App()
        {
            try
            {
                //// 加载程序集
                Assemblies = GetAssemblies();
                if (Assemblies != null)
                {
                    //// 获取有效的类型集合 a.IsAbstract && a.IsSealed
                    EffectiveTypes = Assemblies.SelectMany(GetTypes).ToList();
                }

            }
            catch (Exception ex)
            {
                log.Error(ex, ex.Message);
            }
        }
        public static void Init()
        {
            AutofacFactory.BuildContainer();
        }

        public static List<string> ReadConfigFile(string folder = "")
        {
            var directory = AppContext.BaseDirectory;
            directory = directory.Replace("\\", "/");

            //判断路径     ConfigurationScanDirectories
            var configurationScanDirectories = Configuration.GetSection("AppSettings:ConfigurationScanDirectories").Get<string>();
            var variable = string.IsNullOrEmpty(EnvironmentVariable) ? "Production" : $"{EnvironmentVariable}";
            var filePath = $"{directory}/{variable}";
            if (!string.IsNullOrWhiteSpace(configurationScanDirectories))
            {
                filePath = $"{directory}/{configurationScanDirectories}/{variable}";
            }
            if (!string.IsNullOrWhiteSpace(folder))
            {
                filePath += $"/{folder}";
            }

            if (!Directory.Exists(filePath))
            {
                var length = directory.IndexOf("/bin");
                filePath = $"{directory.Substring(0, length)}/{configurationScanDirectories}/{variable}";
            }
            var files = Directory.EnumerateFiles(filePath).Where(x => x.EndsWith(".json")).Select(x => x.Replace("\\", "/")).ToList();
            return files;
        }

        public static IConfiguration BuilderConfiguration(string filePath)
        {
            try
            {
                var builder = new ConfigurationBuilder()
                    .AddJsonFile(filePath, false, false);
                return builder.Build();
            }
            catch (Exception ex)
            {
                log.Error(ex, ex.Message);
            }
            return null;
        }
        /// <summary>
        /// 获取当前线程 Id
        /// </summary>
        /// <returns></returns>
        public static int GetThreadId()
        {
            return Environment.CurrentManagedThreadId;
        }
        /// <summary>
        /// 获取一段代码执行耗时
        /// </summary>
        /// <param name="action">委托</param>
        /// <returns><see cref="long"/></returns>
        public static long GetExecutionTime(Action action)
        {
            // 空检查
            if (action == null) throw new ArgumentNullException(nameof(action));
            // 计算接口执行时间
            var timeOperation = Stopwatch.StartNew();
            action();
            timeOperation.Stop();
            return timeOperation.ElapsedMilliseconds;
        }

        /// <summary>
        /// 获取应用有效程序集
        /// </summary>
        /// <returns>IEnumerable</returns>
        private static IEnumerable<Assembly> GetAssemblies()
        {
            IEnumerable<Assembly> scanAssemblies = default;

            try
            {
                // 获取入口程序集
                var entryAssembly = Assembly.GetEntryAssembly();

                IEnumerable<Assembly> fixedSingleFileAssemblies = new[] { entryAssembly };

                // 扫描实现 ISingleFilePublish 接口的类型
                var singleFilePublishTypes = entryAssembly.GetTypes()
                                                    .Where(u => u.IsClass && !u.IsInterface && !u.IsAbstract && typeof(ISingleFilePublish).IsAssignableFrom(u));
                if (singleFilePublishTypes != null)
                {
                    foreach (var singleFilePublishType in singleFilePublishTypes)
                    {
                        try
                        {
                            var singleFilePublish = Activator.CreateInstance(singleFilePublishType) as ISingleFilePublish;

                            // 加载用户自定义配置单文件所需程序集
                            var nativeAssemblies = singleFilePublish.IncludeAssemblies();
                            var loadAssemblies = singleFilePublish.IncludeAssemblyNames()
                                                            .Select(u => Reflect.GetAssembly(u));

                            fixedSingleFileAssemblies = fixedSingleFileAssemblies.Concat(nativeAssemblies)
                                                                        .Concat(loadAssemblies);
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex, ex.Message);
                        }
                    }
                }

                // 通过 AppDomain.CurrentDomain 扫描，默认为延迟加载 和 入口程序集（启动层）
                scanAssemblies = AppDomain.CurrentDomain.GetAssemblies()
                                        .Where(ass =>
                                                // 排除 System，Microsoft，netstandard 开头的程序集
                                                !ass.FullName.StartsWith(nameof(System))
                                                && !ass.FullName.StartsWith(nameof(Microsoft))
                                                && !ass.FullName.StartsWith("netstandard"))
                                        .Concat(fixedSingleFileAssemblies)
                                        .Distinct();
            }
            catch (Exception ex)
            {
                log.Error(ex, ex.Message);
            }
            return scanAssemblies;
        }
        /// <summary>
        /// 加载程序集中的所有类型
        /// </summary>
        /// <param name="ass"></param>
        /// <returns></returns>
        private static IEnumerable<Type> GetTypes(Assembly ass)
        {
            var types = Array.Empty<Type>();
            if (ass != null && !ass.FullName.Contains("LTN.CS.HardSDK"))
            {
                try
                {
                    types = ass.GetTypes();
                }
                catch (Exception ex)
                {
                    log.Error(ex, ex.Message);
                }
                return types.Where(u => u.IsPublic && !u.IsDefined(typeof(SuppressSnifferAttribute), false));
            }
            return types;
        }

        /// <summary>
        /// 从IOC容器内取回指定的对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static TService Resolve<TService>(Parameter[] parameters = null)
        {
            try
            {
                if (Container.IsRegistered<TService>())
                {
                    if (parameters == null)
                    {
                        return Container.Resolve<TService>();
                    }
                    else
                    {
                        return Container.Resolve<TService>(parameters);
                    }
                }
                else
                {
                    log.Information("服务未注册:" + typeof(TService).FullName);
                    return default(TService);
                }

            }
            catch (Exception ex)
            {
                log.Error(ex, ex.Message);
                return default(TService);
            }
        }

        public static TService Resolve<TService>(Type type, Parameter[] parameters = null)
        {
            try
            {
                if (Container.IsRegistered(type))
                {
                    if (parameters == null)
                    {
                        return (TService)Container.Resolve(type);
                    }
                    else
                    {
                        return (TService)Container.Resolve(type, parameters);
                    }
                }
                else
                {
                    log.Information("服务未注册:" + typeof(TService).FullName);
                    return default(TService);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, ex.Message);
                return default(TService);
            }
        }

        public static TService ResolveKeyed<TService>(string serviceKey, Parameter[] parameters = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(serviceKey))
                {
                    return default(TService);
                }
                if (Container.IsRegisteredWithName<TService>(serviceKey))
                {
                    if (parameters == null)
                    {
                        return Container.ResolveKeyed<TService>(serviceKey);
                    }
                    else
                    {
                        return Container.ResolveKeyed<TService>(serviceKey, parameters);
                    }

                }
                else if (Container.IsRegistered<IEnumerable<TService>>())
                {
                    IEnumerable<TService> list;
                    if (parameters == null)
                    {
                        list = Container.Resolve<IEnumerable<TService>>();
                    }
                    else
                    {
                        list = Container.Resolve<IEnumerable<TService>>(parameters);
                    }
                    log.Information("服务未注册:" + typeof(TService).FullName + " serviceKey:" + serviceKey);
                    return default(TService);
                }
                else
                {
                    return default(TService);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine( ex.Message );
                log.Error(ex, ex.Message);
                return default(TService);
            }
        }
    }
}
