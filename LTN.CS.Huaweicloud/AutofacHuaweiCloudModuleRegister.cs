using Autofac;
using LTN.CS.Huaweicloud.Repositories;

namespace LTN.CS.Huaweicloud
{
    public class AutofacHuaweiCloudModuleRegister : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<HuaweiCloudObsRepository>().As<IHuaweiCloudObsRepository>()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
        }
    }
}
