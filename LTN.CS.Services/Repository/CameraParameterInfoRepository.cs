using LTN.CS.Base;
using LTN.CS.DatabaseAccessor;
using LTN.CS.DatabaseAccessor.Repositories;
using LTN.CS.Model.Entities.Identify;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Services.Repository
{
    [AppService(ServiceType = typeof(FeedingEventInfoRepository), Lifetime = ServiceLifetime.Transient, InterfaceServiceType = false)]
    public class CameraParameterInfoRepository : SqlSugarRepository<CameraParameterInfo>
    {
        public CameraParameterInfoRepository(DbContext dbContext) : base(dbContext)
        {
        }

    }
}
