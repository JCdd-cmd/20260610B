using System.Collections.Concurrent;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using LTN.CS.OpcUa.Enum;
using LTN.CS.OpcUa.Interface;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaClient;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Linq;
using Serilog.Core;
using Microsoft.Extensions.DependencyInjection;

namespace LTN.CS.OpcUa.Core
{
    public partial class Client : IOpcClientService
    {
        private static readonly object ConsoleLock = new object();
        private static readonly object SubscribeLock = new object();
        private static readonly object UpdateLock = new object();
        private IServiceProvider serviceProvider;
        private Session _browserSession;
        private ILogger<Client> _logger;
        public static ConcurrentDictionary<string, Session> OPCUASessions = new ConcurrentDictionary<string, Session>();
        public ClientState State { get; set; }

        private Session BrowserSession
        {
            get
            {
                if (_browserSession == null)
                {
                    _browserSession = CreateSession();
                }
                return _browserSession;
            }
            set { _browserSession = value; }
        }
        public Client(IServiceProvider serviceProvider)
        {
            State = ClientState.Disconnected;
            this.serviceProvider = serviceProvider;
            _logger = serviceProvider.GetService(typeof(ILogger<Client>)) as ILogger<Client>;
        }

        public Session CreateSession(string sessionKey, string url, bool isSecurity, bool UseAuthent, string userName, string password)
        {
            var key = GetSessionName(sessionKey);
            if (OPCUASessions.TryRemove(key, out var session1))
            {
                SessionDisconnect(session1);
            }
            var session = CreateSession();
            session.SessionName = key;

            var state = Connect(sessionKey, session, url, isSecurity, UseAuthent, userName, password);
            if (state != ClientState.Connected)
            {
                LogException(new Exception("Enable Server Failed."), "Enable Server Failed.");
            }
            OPCUASessions.AddOrUpdate(key, session, (k, v) => session);
            return session;
        }
        public ClientState Shutdown()
        {
            Unsubscribe();
            return ClientState.Shutdown;
        }
        private void Run(object args)
        {
            UpdateSubscriptions();
            while (true)
            {
                Console.ReadKey();
                Thread.Sleep(100);
            }
        }

        ClientState UpdateSubscriptions(bool reset = true)
        {
            lock (UpdateLock)
            {
                if (reset)
                {
                    Unsubscribe();
                }
                return DoNothing();
            }
        }

        public void SessionDisconnect(Session session)
        {
            try
            {
                if (session.ConnectionStatus != ServerConnectionStatus.Disconnected)
                {
                    session.Disconnect();
                    Unsubscribe(session.Subscriptions.ToList());
                    session.Subscriptions.Clear();
                }
                session.Dispose();
            }
            catch (Exception e)
            {
                LogException(e, "Session disconnected failed");
            }
        }
        ClientState Unsubscribe()
        {
            lock (SubscribeLock)
            {
                if (!OPCUASessions.Any())
                {
                    return DoNothing();
                }
                foreach (var session in OPCUASessions)
                {
                    SessionDisconnect(session.Value);
                }
                OPCUASessions.Clear();
                return ToDisconnectedState();
            }
        }

        void Unsubscribe(List<Subscription> unSubscriptionList)
        {
            foreach (var subscription in unSubscriptionList)
            {
                try
                {
                    var session = subscription.Session;
                    subscription.DeleteMonitoredItems(subscription.MonitoredItems);
                    subscription.Delete();
                    session.Subscriptions.Remove(subscription);
                }
                catch (Exception e)
                {
                    LogException(e, "Clear subscriptions failed");
                }
            }
        }
        public string GetSessionName(string projectId)
        {
            return $"{projectId.ToUpper()}$##";
        }

        ClientState DoNothing()
        {
            return State;
        }

        ClientState ToConnectedState()
        {
            return ClientState.Connected;
        }

        ClientState ToDisconnectedState()
        {
            return ClientState.Disconnected;
        }

        void Output(string line, params object[] args)
        {
            lock (ConsoleLock)
            {
                LogInfo(string.Format(line, args));
            }
        }

        void LogInfo(string message)
        {
            _logger.LogInformation(message);
        }

        void LogException(Exception e, string message)
        {
            StatusException s = e as StatusException;
            if (s != null)
            {
                _logger.LogError($"{message} with Status {s.StatusCode} and message {s.Message}", e);
            }
            else
            {
                _logger.LogError($"{message} with message {e.Message}", e);
            }
            if (e.InnerException != null)
            {
                LogInnerException(e.InnerException);
            }

        }

        void LogInnerException(Exception e)
        {
            Exception innerException = e;
            while (innerException.InnerException != null)
            {
                innerException = innerException.InnerException;
            }
            if (innerException is StatusException)
            {
                _logger.LogError($"InnerException: [{(innerException as StatusException).StatusCode}]: {innerException.Message}");
            }
            else
            {
                _logger.LogError($"InnerException: {innerException.Message}");
            }
        }
    }
}
