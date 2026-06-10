using Autofac;
using LTN.CS.OpcUa.Core;
using LTN.CS.OpcUa.Interface;

namespace LTN.CS.OpcUa
{
    public class AutofacOpcUaModuleRegister : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType(typeof(Client)).As(typeof(IOpcClientService)).InstancePerDependency().AsSelf().PropertiesAutowired();     //注册服务
        }
    }
}
