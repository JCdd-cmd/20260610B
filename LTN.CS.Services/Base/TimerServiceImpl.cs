using System.Collections.Concurrent;
using System.Diagnostics;
using LTN.CS.Base;
using LTN.CS.Base.Extensions;
using LTN.CS.Base.Redis;
using LTN.CS.Model.Configs;
using LTN.CS.Model.Entities.Base;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LTN.CS.Services.Base
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Base/TimerServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/3 8:28:00
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/3 8:28:00
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class TimerServiceImpl
    {
        private readonly ILogger<TimerServiceImpl> _baseLogger;
        public IServiceProvider _serviceProvider;
        private Timer _timer;
        private long _locker = 0;
        private int _period;
        public bool _isCancellationRequested = false;
        private bool isInit = false;
        public IRedisRepository redisRepository = new RedisRepository();

        private ConcurrentDictionary<string, CollectDataValue> _collectDataValueDic = new ConcurrentDictionary<string, CollectDataValue>();
        private SystemLogRepository _systemLogRepository;
        public TimerServiceImpl(IServiceProvider serviceProvider, SystemLogRepository systemLogRepository, int period)
        {
            _serviceProvider = serviceProvider;
            _systemLogRepository = systemLogRepository;
            _baseLogger = _serviceProvider.GetService(typeof(ILogger<TimerServiceImpl>)) as ILogger<TimerServiceImpl>;
            _period = period;
            try
            {
                InitTimer();
            }
            catch (Exception ex)
            {
                _baseLogger.LogError(ex, ex.Message);
            }
        }
        public virtual async Task<bool> ExecuteAsync()
        {
            await Task.CompletedTask;
            return false;
        }
        public virtual void SetPhotoTriggerConfig(bool _isContinues)
        {

        }

        public virtual async Task InitServiceAsync()
        {
            await Task.CompletedTask;
        }

        public virtual void SetParameter()
        {

        }
        public virtual Dictionary<string, string> GetParameter()
        {
            return default;
        }
        public virtual void Dispose()
        {
            _isCancellationRequested = true;
            _timer?.Change(Timeout.Infinite, Timeout.Infinite);
            _timer?.Dispose();
        }

        public void AddLogContent(string logContent)
        {
            SystemLog systemLog = new SystemLog();
            systemLog.LogContent = logContent;
            _systemLogRepository.InsertLogData(systemLog);
        }
        public async Task AddLogContentAsync(string logContent)
        {
            SystemLog systemLog = new SystemLog();
            systemLog.LogContent = logContent;
            await _systemLogRepository.InsertLogDataAsync(systemLog);
        }
        public bool SaveCollectDataValue(string key, object collectValue, string tagName = "")
        {
            if (_collectDataValueDic.TryGetValue(key, out var collectDataValue))
            {
                if (collectDataValue.CollectValue != collectValue.ToString())
                {
                    collectDataValue.ChangeTime = collectDataValue.Time;
                }
                _collectDataValueDic[key] = collectDataValue;
            }
            else
            {
                collectDataValue = new CollectDataValue();
                collectDataValue.TagName = tagName;
                _collectDataValueDic.TryAdd(key, collectDataValue);
            }
            collectDataValue.IsSucceed = true;
            collectDataValue.Time = DateTime.Now;
            collectDataValue.CollectValue = collectValue.ToString();
            redisRepository.HashSet<CollectDataValue>($"{KeyConstants.ValueKey}", key, collectDataValue);
            return true;
        }
        public async Task SaveCollectDataValue(string key, string tagName, bool isSucceed, object collectValue, string message)
        {
            try
            {
                CollectDataValue collectDataValue3 = new CollectDataValue();
                collectDataValue3.TagName = tagName;
                collectDataValue3.IsSucceed = isSucceed;
                if (isSucceed)
                {
                    if (collectValue != null)
                    {
                        collectDataValue3.CollectValue = collectValue.ToString();
                    }

                    if (_collectDataValueDic.TryGetValue(key, out var collectDataValue))
                    {
                        if (collectDataValue.CollectValue != collectDataValue3.CollectValue)
                        {
                            collectDataValue3.ChangeTime = collectDataValue3.Time;
                            CommonMemoryCache.collectDataValueDic.AddOrUpdate(key, collectDataValue3, (k, v) => collectDataValue3);
                        }
                        _collectDataValueDic[key] = collectDataValue3;
                    }
                    else
                    {
                        _collectDataValueDic.TryAdd(key, collectDataValue3);
                    }
                }
                collectDataValue3.Msg = message;
                collectDataValue3.Time = DateTime.Now;
                await redisRepository.HashSetAsync<CollectDataValue>($"{KeyConstants.ValueKey}", key, collectDataValue3);
            }
            catch (Exception ex)
            {
                _baseLogger.LogError(ex, ex.Message);
            }
        }

        public async Task<CollectDataValue> GetCollectDataValue(string key)
        {
            return await redisRepository.HashGetAsync<CollectDataValue>($"{KeyConstants.ValueKey}", key);
        }

        public virtual void InitTimer()
        {
            _timer = new Timer(async (state) =>
            {
                try
                {
                    if (Interlocked.Read(ref _locker) == 0)
                    {
                        Interlocked.Exchange(ref _locker, 1);
                        try
                        {
                            Stopwatch stopwatch = Stopwatch.StartNew();
                            if (!isInit)
                            {
                                isInit = true;
                                await InitServiceAsync();
                            }
                            await TimerExecuteTaskAsync();
                            stopwatch.Stop();
                            if (stopwatch.Elapsed >= TimeSpan.FromMilliseconds(2000))
                            {
                                _baseLogger.LogWarning($"TimerExecuteTaskAsync 耗时 {stopwatch.ElapsedMilliseconds}  period{_period} ms {DateTime.Now} ");
                            }
                        }
                        catch (Exception ex)
                        {
                            _baseLogger.LogError(ex, ex.Message);
                        }
                        finally
                        {
                            Interlocked.Exchange(ref _locker, 0);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _baseLogger.LogError(ex, ex.Message);
                }
            }, null, 1000, _period);
        }

        public virtual async Task TimerExecuteTaskAsync()
        {
            await Task.CompletedTask;
        }
    }
}
