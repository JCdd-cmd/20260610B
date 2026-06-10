using Autofac;
using LTN.CS.Base.Logging;
using System.Diagnostics;
using System.Reflection;
using IContainer = Autofac.IContainer;

namespace LTN.CS.Base.Factory
{
    [SuppressSniffer]
    public class AutofacHostFactory
    {
        private static Serilog.ILogger log = LoggerConfig.GetLogger();
        /// <summary>
        /// 单例对象
        /// </summary>
        public static IContainer ContainerInstance { get; private set; }
        public static ContainerBuilder ContainerBuilderInstance { get; private set; }
        public static void ConfigureContainer(ContainerBuilder containerBuilder = null)
        {
            if (containerBuilder == null)
            {
                containerBuilder = new ContainerBuilder();
            }
            ContainerBuilderInstance = containerBuilder;
            ContainerBuilderInstance.RegisterBuildCallback(scope =>
            {
                ContainerInstance = (IContainer)scope;
            });
            ContainerBuilderInstance.RegisterAssemblyModules(App.Assemblies.ToArray());
        }

        public static IContainer BuildContainer()
        {
            ConfigureContainer();
            ContainerInstance = ContainerBuilderInstance.Build();
            return ContainerInstance;
        }
    }
}
