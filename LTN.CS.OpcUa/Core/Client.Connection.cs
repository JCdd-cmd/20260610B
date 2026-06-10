using System;
using LTN.CS.OpcUa.Enum;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaClient;

namespace LTN.CS.OpcUa.Core
{
    partial class Client
    {
        public (bool, string) ConnectionTest(string url, bool isSecurity, string userName, string password)
        {
            var security = isSecurity ? SecuritySelection.BestAvailable : SecuritySelection.None;
            using (var session = new Session(ApplicationInstanceBase.Default))
            {
                try
                {
                    if (!string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(password))
                    {
                        session.UserIdentity = new UserIdentity
                        {
                            IdentityType = UserIdentityType.UserName,
                            UserName = userName,
                            Password = password
                        };
                    }
                    session.SessionTimeout = 5000;
                    session.ReconnectTimeout = 5000;
                    session.UseDnsNameAndPortFromDiscoveryUrl = true;
                    session.AllowInsecureCredentials = true;
                    session.Connect(url, security);
                    if (session.ConnectionStatus != ServerConnectionStatus.Connected)
                    {
                        return (false, "连接失败");
                    }

                    session.Disconnect();
                    return (true, "");
                }
                catch (Exception ex)
                {
                    Output($"\n{DateTime.Now.ToLocalTime()} Failed connected to {url} : {ex.Message}");
                    LogException(ex, ex.Message);
                    return (false, ex.Message);
                }
            }
        }

        public ClientState Connect(string sessionKey, Session session, string url, bool isSecurity,bool UseAuthent, string userName, string password, bool logging = true)
        {
            try
            {
                var key = GetSessionName(sessionKey);
                if (UseAuthent)
                {
                    session.UserIdentity = new UserIdentity
                    {
                        IdentityType = UserIdentityType.UserName,
                        UserName = userName,
                        Password = password
                    };
                }
                session.SessionTimeout = 5000;
                session.ReconnectTimeout = 5000;
                //! [Simple Connect]
                session.Connect(url, isSecurity ? SecuritySelection.BestAvailable : SecuritySelection.None);
                //! [Simple Connect]
                if (logging)
                {
                    Output($"\n{DateTime.Now.ToLocalTime()} Successfully connected to {url}");
                    LogInfo($"Successfully connected to {url}");
                }
                OPCUASessions.AddOrUpdate(key, session, (k, v) => session);
                return ClientState.Connected;
            }
            catch (Exception e)
            {
                if (logging)
                {
                    Output($"\n{DateTime.Now.ToLocalTime()} Failed connected to {url} : {e.Message}");
                    LogException(e, $"Connecting to {0} failed");
                }
            }

            return ClientState.Disconnected;
        }
    }
}
