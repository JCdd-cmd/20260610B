using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LTN.CS.Tools.Extensions
{
    public static class JsonSerializerExtensions
    {
        public static string SerializeObject(this object obj)
        {
            if (obj is string)
            {
                return obj.ToString();
            }
            JsonSerializerSettings settings = DefaultJsonSettings();
            return JsonConvert.SerializeObject(obj, Formatting.None, settings);
        }

        public static string Serialize(this object obj)
        {
            return SerializeObject(obj);
        }

        public static T DeserializeObject<T>(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return default(T);
            }
            JsonSerializerSettings settings = DefaultJsonSettings();
            return JsonConvert.DeserializeObject<T>(value, settings);
        }

        public static T Deserialize<T>(this string value)
        {
            return DeserializeObject<T>(value);
        }

        public static byte[] SerializeBytes(this object obj)
        {
            JsonSerializerSettings settings = DefaultJsonSettings();
            string s = JsonConvert.SerializeObject(obj, Formatting.None, settings);
            return Encoding.UTF8.GetBytes(s);
        }

        public static T DeserializeBytes<T>(this byte[] data)
        {
            return Encoding.UTF8.GetString(data).DeserializeObject<T>();
        }

        private static JsonSerializerSettings DefaultJsonSettings()
        {
            JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
            jsonSerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            jsonSerializerSettings.MissingMemberHandling = MissingMemberHandling.Ignore;
            jsonSerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss.fff";
            jsonSerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Local;
            return jsonSerializerSettings;
        }
    }
}
