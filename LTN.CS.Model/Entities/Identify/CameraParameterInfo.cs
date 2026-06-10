using LTN.CS.Data.DatabaseAccessor.BaseEntity;
using LTN.CS.DatabaseAccessor;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model.Entities.Identify
{
    [CodeFirst]
    [SysDataTable]
    [SugarIndex("index_{table}_name", nameof(CameraParameterInfo.Key), OrderByType.Asc)]
    [SugarTable("Camera_Parameter_Info", TableDescription = "参数表")]
    public class CameraParameterInfo : DEntityBaseNoDataFlag
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
