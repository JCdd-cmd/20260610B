using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaClient;

namespace LTN.CS.OpcUa.Core
{
    partial class Client
    {
        /// <summary>
        /// Create a subscription.
        /// </summary>
        /// <param name="session">The DaSession instance.</param>
        /// <param name="nodeId">The node id.</param>
        /// <param name="dataChanged">The data changed event.</param>
        /// <returns>Return a instance of DaSubscription.</returns>
        Subscription CreateSubscription(Session session, string nodeId, DataChangedEventHandler dataChanged)
        {
            var subscription = new Subscription(session);
            subscription.PublishingEnabled = true;
            subscription.PublishingInterval = 100;
            subscription.DataChanged += dataChanged;
            subscription.Create();
            var monitoredItems = new List<MonitoredItem>
            {
                new DataMonitoredItem(NodeId.Parse(nodeId))
                {
                    DiscardOldest = true,
                    QueueSize = 1,
                    SamplingInterval = 100,
                    MonitoringMode = MonitoringMode.Reporting
                }
            };
            subscription.CreateMonitoredItems(monitoredItems);
            return subscription;
        }

        /// <summary>
        /// Create a subscription.
        /// </summary>
        /// <param name="session">The DaSession instance.</param>
        /// <param name="nodeIds">The node ids.</param>
        /// <param name="dataChanged">The data changed event.</param>
        /// <returns>Return a instance of DaSubscription.</returns>
        public Subscription CreateSubscription(Session session, List<string> nodeIds, DataChangedEventHandler dataChanged)
        {
            var subscription = new Subscription(session);
            subscription.PublishingEnabled = true;
            subscription.PublishingInterval = 100;
            subscription.DataChanged += dataChanged;
            subscription.Create();
            var monitoredItems = new List<MonitoredItem> { };
            foreach (var nodeId in nodeIds)
            {
                var dataMonitoredItem = new DataMonitoredItem(NodeId.Parse(nodeId))
                {
                    DiscardOldest = true,
                    QueueSize = 1,
                    SamplingInterval = 100,
                    MonitoringMode = MonitoringMode.Reporting
                };

                monitoredItems.Add(dataMonitoredItem);
            }

            subscription.CreateMonitoredItems(monitoredItems);
            return subscription;
        }

        /// <summary>
        /// Create a subscription.
        /// </summary>
        /// <param name="session">The DaSession instance.</param>
        /// <param name="nodeIds">The node id array.</param>
        /// <param name="interval">The data reading interval(ms).</param>
        /// <param name="notificationMessageReceived">The notification received event.</param>
        /// <returns>Return a instance of DaSubscription.</returns>
        Subscription CreateSubscription(Session session, string[] nodeIds, double interval, NotificationMessageReceivedEventHandler notificationMessageReceived)
        {
            var subscription = new Subscription(session);
            subscription.PublishingEnabled = true;
            subscription.PublishingInterval = interval;
            subscription.NotificationMessageReceived += notificationMessageReceived;
            subscription.MaxKeepAliveTime = interval;
            subscription.Create();
            var monitoredItems = new List<MonitoredItem>(nodeIds.Select(x => new DataMonitoredItem(NodeId.Parse(x))
            {
                DiscardOldest = true,
                QueueSize = 1,
                SamplingInterval = interval,
                MonitoringMode = MonitoringMode.Reporting,
            }));
            subscription.CreateMonitoredItems(monitoredItems);
            return subscription;
        }
    }
}
