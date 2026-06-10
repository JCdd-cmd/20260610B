using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Base.Redis
{
    /// <summary>
    /// Redis访问层接口
    /// </summary>
    public interface IRedisRepository
    {
        void ChangeDatabase(int dbNum = -1);
        IDatabase GetDatabase(int dbNum = -1);

        #region 异步
        Task<bool> SetAsync(string key, object value, DateTime expiry);

        Task<bool> SetAsync(string key, object value, TimeSpan? expiry = null);

        Task<bool> SetAsync(List<KeyValuePair<RedisKey, RedisValue>> keyValues);

        Task<string> GetValueAsync(string key);

        Task<T> GetValueAsync<T>(string key);

        Task<RedisValue[]> GetValueAsync(List<string> listKey);

        Task<bool> ExistAsync(string key);

        Task<bool> RemoveAsync(string key);

        Task ClearAsync();

        Task<bool> HashExistsAsync(string key, string dataKey);

        Task<bool> HashSetAsync<T>(string key, string dataKey, T t);

        Task<bool> HashDeleteAsync(string key, string dataKey);

        Task<long> HashDeleteAsync(string key, List<RedisValue> dataKeys);

        Task<T> HashGetAsync<T>(string key, string dataKey);

        Task<double> HashIncrementAsync(string key, string dataKey, double val = 1.0);

        Task<double> HashDecrementAsync(string key, string dataKey, double val = 1.0);

        Task<List<T>> HashKeysAsync<T>(string key);

        Task<List<T>> HashValuesAsync<T>(string key);

        Task<HashEntry[]> HashValueAllAsync(string key);

        Task<long> ListRemoveAsync<T>(string key, T value);

        Task<List<T>> ListRangeAsync<T>(string key);

        Task<long> ListRightPushAsync<T>(string key, T value);

        Task<T> ListRightPopAsync<T>(string key);

        Task<long> ListLeftPushAsync<T>(string key, T value);

        Task<T> ListLeftPopAsync<T>(string key);

        Task<long> ListLengthAsync(string key);

        Task<bool> SortedSetAddAsync<T>(string key, T value, double score);

        Task<bool> SortedSetRemoveAsync<T>(string key, T value);

        Task<List<T>> SortedSetRangeByRankAsync<T>(string key);

        Task<long> SortedSetLengthAsync(string key);

        void SubscribeAsync(string subChannel, Action<RedisChannel, RedisValue> handler = null);

        Task<long> PublishAsync<T>(string channel, T msg);

        void UnsubscribeAsync(string channel);
        void UnsubscribeAllAsync();
        #endregion

        #region 同步
        void UnsubscribeAll();
        void Unsubscribe(string channel);

        long Publish<T>(string channel, T msg);
        void Subscribe(string subChannel, Action<RedisChannel, RedisValue> handler = null);
        bool Set(string key, object value, DateTime expiry);

        bool Set(string key, object value, TimeSpan? expiry = null);

        bool Set(List<KeyValuePair<RedisKey, RedisValue>> keyValues);

        string GetValue(string key);

        T GetValue<T>(string key);

        RedisValue[] GetValue(List<string> listKey);

        bool Exist(string key);

        bool Remove(string key);

        void Clear();

        bool HashExists(string key, string dataKey);

        bool HashSet<T>(string key, string dataKey, T t);

        bool HashDelete(string key, string dataKey);

        long HashDelete(string key, List<RedisValue> dataKeys);

        T HashGet<T>(string key, string dataKey);

        double HashIncrement(string key, string dataKey, double val = 1.0);

        double HashDecrement(string key, string dataKey, double val = 1.0);

        List<T>HashKeys<T>(string key);

        List<T>HashValues<T>(string key);

        HashEntry[]HashValueAll(string key);

        long ListRemove<T>(string key, T value);

        List<T>ListRange<T>(string key);

        long ListRightPush<T>(string key, T value);

        T ListRightPop<T>(string key);

        long ListLeftPush<T>(string key, T value);

        T ListLeftPop<T>(string key);

        long ListLength(string key);

        bool SortedSetAdd<T>(string key, T value, double score);

        bool SortedSetRemove<T>(string key, T value);

        List<T>SortedSetRangeByRank<T>(string key);

        long SortedSetLength(string key);

        #endregion
    }
}
