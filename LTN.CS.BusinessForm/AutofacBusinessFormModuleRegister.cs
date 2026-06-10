using Autofac;
using LTN.CS.BusinessForm.UserControls;

namespace LTN.CS.BusinessForm
{
    public class AutofacBusinessFormModuleRegister : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<MainForm>().As<Form>().Named<Form>("MainForm").SingleInstance();

            builder.RegisterType<PM_IdentifyResultUserControl>().As<BaseUserControl>().Named<BaseUserControl>("PM_IdentifyResultUserControl").InstancePerDependency();
            builder.RegisterType<ServerMainUserControl>().As<BaseUserControl>().Named<BaseUserControl>("ServerMainUserControl").SingleInstance();
            builder.RegisterType<ServerMaimTwoCameraUserControl>().As<BaseUserControl>().Named<BaseUserControl>("ServerMaimTwoCameraUserControl").SingleInstance();
            builder.RegisterType<OperationLogUserControl>().As<BaseUserControl>().Named<BaseUserControl>("OperationLogUserControl").InstancePerDependency();
            builder.RegisterType<ViewImageForm>().As<ViewImageForm>().Named<ViewImageForm>("ViewImageForm").InstancePerDependency();
            builder.RegisterType<SinteringIdentificationMainControl>().As<BaseUserControl>().Named<BaseUserControl>("SinteringIdentificationMainControl").InstancePerDependency();
        }
    }
}
