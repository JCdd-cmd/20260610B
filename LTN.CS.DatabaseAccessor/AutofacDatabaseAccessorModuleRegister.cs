using Autofac;
using Autofac.Extras.DynamicProxy;
using LTN.CS.DatabaseAccessor.AOP;
using LTN.CS.DatabaseAccessor.Repositories;
using LTN.CS.DatabaseAccessor.Services;
using LTN.CS.DatabaseAccessor.UnitOfWorks;

namespace LTN.CS.DatabaseAccessor
{
    public class AutofacDatabaseAccessorModuleRegister : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            List<Type> aopTypes = new List<Type>();
            aopTypes.Add(typeof(UseTransactionAop));

            builder.RegisterGeneric(typeof(SqlSugarRepository<>)).InstancePerDependency().AsSelf(); //注册仓储
            builder.RegisterType(typeof(SqlSugarRepository)).InstancePerDependency().AsSelf();
                //.PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);     //注册仓储

            builder.RegisterGeneric(typeof(BaseService<>)).As(typeof(IBaseService<>)).InstancePerDependency().AsSelf()
                //.PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies)
                .EnableInterfaceInterceptors() 
                .InterceptedBy(aopTypes.ToArray());     //注册服务

            builder.RegisterType(typeof(BaseService)).As(typeof(IBaseService)).InstancePerDependency().AsSelf()
                .EnableInterfaceInterceptors()
                .InterceptedBy(aopTypes.ToArray());     //注册服务

            builder.RegisterType<UnitOfWorkManage>().As<IUnitOfWorkManage>()
              .AsImplementedInterfaces()
              .InstancePerLifetimeScope();
             // .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<DbContext>()
             .SingleInstance();
            // .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);



            Console.WriteLine("注册"  );
        }
    }
}
