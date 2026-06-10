using System.Collections.Generic;
using LTN.CS.OpcUa.Enum;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaClient;

namespace LTN.CS.OpcUa.Interface
{
    public interface IOpcClientService
    {
        Session CreateSession(string sessionKey, string url, bool isSecurity, bool UseAuthent, string userName, string password);
        ClientState Connect(string sessionKey, Session session, string url, bool isSecurity, bool UseAuthent, string userName, string password, bool logging = true);
        (bool, string) ConnectionTest(string url, bool isSecurity, string userName, string password);
        void SessionDisconnect(Session session);
        ClientState Shutdown();
        List<DataValue> ReadDataValues(Session session, List<string> nodeIds);
        DataValue ReadDataValue(Session session, string nodeId);

        Subscription CreateSubscription(Session session, List<string> nodeIds, DataChangedEventHandler dataChanged);
    }
}
