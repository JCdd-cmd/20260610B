using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Services.Services.Interface
{
    public interface ITimerService : IDisposable
    {
        bool SaveCollectDataValue(string key, object collectValue, string tagName = "");
        bool GetConnectState();
        Task<bool> ExecuteAsync();
        void SetParameter();
        Dictionary<string, string> GetParameter();
        void SetPhotoTriggerConfig(bool _isContinues);
    }
}
