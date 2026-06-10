using System;
using System.Collections.Generic;
using System.Text;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaClient;

namespace LTN.CS.OpcUa.Core
{
    partial class Client
    {
        /// <summary>
        /// Create a instance of Session.
        /// </summary>
        /// <returns>Return a instance of Session.</returns>
        Session CreateSession()
        {
            var session = new Session(ApplicationInstanceBase.Default)
            {
                UseDnsNameAndPortFromDiscoveryUrl = true,
                AllowInsecureCredentials = true
            };
            session.ConnectionStatusUpdate += OnConnectionStatusUpdate;
            return session;
        }

        void OnConnectionStatusUpdate(Session sender, ServerConnectionStatusUpdateEventArgs e)
        {
            if(e.Status == ServerConnectionStatus.Connecting || sender.ConnectionStatus == e.Status) return;
            Output("\n" + DateTime.Now.ToLocalTime() + "ConnectionStatusUpdate: " + sender.SessionName.ToString() + " : " + e.PreviousStatus.ToString() + " -> " + e.Status.ToString());
            LogInfo(DateTime.Now.ToLocalTime() + "ConnectionStatusUpdate: " + sender.SessionName.ToString() + " : " + e.PreviousStatus.ToString() + " -> " + e.Status.ToString());
        }
    }
}
