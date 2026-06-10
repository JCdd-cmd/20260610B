using LTN.CS.Base.Logging;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace LTN.CS.Base.Redis
{
    /// <summary>
    /// Redis工具类
    /// </summary>
    public class RedisConnectPool
    {
        private static Serilog.ILogger log = LoggerConfig.GetLogger();
        /// <summary>
        /// 私有化构造函数
        /// 用于单例模式
        /// </summary>
        private RedisConnectPool() { }
        public static bool EnableRedis { get; internal set; }
        /// <summary>
        /// Lazy对象
        /// </summary>
        private static readonly Lazy<ConnectionMultiplexer> LazyInstance = new Lazy<ConnectionMultiplexer>(() =>
        {
            try
            {
                ConnectionMultiplexer connectionMultiplexer = null;
                var redisConfig = App.Configuration.GetSection("RedisConfig:ConnectionString").Get<string>();
                if (!string.IsNullOrWhiteSpace(redisConfig))
                {
                    ConfigurationOptions configurationOptions = ConfigurationOptions.Parse(redisConfig, ignoreUnknown: true);
                    configurationOptions.AbortOnConnectFail = true;
                    configurationOptions.AsyncTimeout = (int)TimeSpan.FromSeconds(10).TotalMilliseconds;
                    configurationOptions.SyncTimeout = (int)TimeSpan.FromSeconds(10).TotalMilliseconds;
                    configurationOptions.AllowAdmin = true;
                    connectionMultiplexer = ConnectionMultiplexer.Connect(configurationOptions);
                    connectionMultiplexer.ConnectionFailed += MuxerConnectionFailed;
                    connectionMultiplexer.ConnectionRestored += MuxerConnectionRestored;
                    connectionMultiplexer.ErrorMessage += MuxerErrorMessage;
                    connectionMultiplexer.ConfigurationChanged += MuxerConfigurationChanged;
                    connectionMultiplexer.HashSlotMoved += MuxerHashSlotMoved;
                    connectionMultiplexer.InternalError += MuxerInternalError;
                    EnableRedis = true;
                }
                return connectionMultiplexer;
            }
            catch (Exception ex)
            {
                log.Error(ex, ex.Message);
            }
            return null;
        });

        /// <summary>
        /// 单例对象
        /// </summary>
        public static ConnectionMultiplexer Instance { get { return LazyInstance?.Value; } }


        public static IDatabase RedisDatabase { get { return Instance.GetDatabase(); } }

        /// <summary>
        /// 是否已创建
        /// </summary>
        public static bool IsInstanceCreated { get { return LazyInstance.IsValueCreated; } }



        private static void MuxerConfigurationChanged(object sender, EndPointEventArgs e)
        {
            log.Warning("Configuration changed: " + e.EndPoint);
        }

        private static void MuxerErrorMessage(object sender, RedisErrorEventArgs e)
        {
            log.Warning("ErrorMessage: " + e.Message);
        }

        private static void MuxerConnectionRestored(object sender, ConnectionFailedEventArgs e)
        {
            log.Warning("ConnectionRestored: " + e.EndPoint);
        }

        private static void MuxerConnectionFailed(object sender, ConnectionFailedEventArgs e)
        {
            log.Warning("重新连接：Endpoint failed: " + e.EndPoint?.ToString() + ", " + e.FailureType.ToString() + ((e.Exception == null) ? "" : (", " + e.Exception.Message)));
        }

        private static void MuxerHashSlotMoved(object sender, HashSlotMovedEventArgs e)
        {
            log.Warning("HashSlotMoved:NewEndPoint" + e.NewEndPoint?.ToString() + ", OldEndPoint" + e.OldEndPoint);
        }

        private static void MuxerInternalError(object sender, InternalErrorEventArgs e)
        {
            log.Warning("InternalError:Message" + e.Exception.Message);
        }

        /// <summary>
        /// 分布式锁
        /// </summary>
        /// <param name="lockKey">锁名称，不可重复</param>
        /// <param name="action">委托事件</param>
        /// <returns>bool</returns>
        public static bool LockTake(String lockKey, Action action)
        {
            var result = false;
            //token用来标识谁拥有该锁并用来释放锁。
            RedisValue token = Environment.MachineName;
            //TimeSpan表示该锁的有效时间。10秒后自动释放，避免死锁。
            if (RedisDatabase.LockTake(lockKey, token, TimeSpan.FromSeconds(10)))
            {
                try
                {
                    action();
                    result = true;
                }
                finally
                {
                    RedisDatabase.LockRelease(lockKey, token);//释放锁
                }
            }

            return result;
        }




        public static ISubscriber GetSubscriber()
        {
            return Instance.GetSubscriber();
        }
        public static IServer GetServer()
        {
            var temp = Instance.GetServers();
            if (temp != null && temp.Length > 0)
            {
                return temp[0];
            }
            return null;
        }
        /// <summary>
        /// 模糊匹配
        /// </summary>
        /// <param name="pattern">匹配表达式</param>
        /// <returns>RedisKey列表</returns>
        public static List<RedisKey> PatternSearch(String pattern, int database = 0)
        {
            var list = new List<RedisKey>();
            foreach (var endPoint in Instance.GetEndPoints())
            {
                var _server = Instance.GetServer(endPoint);
                //StackExchange.Redis 会根据redis版本决定用keys还是scan(>2.8)
                var keys = _server.Keys(database: database, pattern: pattern);
                list.AddRange(keys.ToList());
            }
            return list;
        }

    }
}
