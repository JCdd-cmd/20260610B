using Autofac;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Base.Factory
{
    public class ServiceProviderFactory : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            if (App.Container != null)
            {
                if (App.Container.IsRegistered(serviceType))
                {
                   return App.Container.Resolve(serviceType);
                }
            }
            return default;
        }
    }
}
