using System.Net;
using System.Security.Cryptography;
using LTN.CS.Base.Systems;

namespace LTN.CS.Base.IDGenerator
{
    public class IDGeneratorServiceImpl : IIDGeneratorService
    {
        private static SnowFlakeNew snowFlake;

        public IDGeneratorServiceImpl(long machineId = 1)
        {
            try
            {
                var output = GetMachineId(machineId);
                snowFlake = SnowFlakeNew.GetInstance(output);
            }
            catch (Exception)
            {
                snowFlake = new SnowFlakeNew(machineId);
            }
        }

        private long GetMachineId(long machineId)
        {
            try
            {
                var ipString = SystemInfo.GetLocalUsedIP()?.ToString();

                string combinedString = ipString + machineId.ToString(); 

                using (SHA256 sha256Hash = SHA256.Create())
                {
                    byte[] hashBytes = sha256Hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(combinedString)); // 计算哈希值

                    int uniqueValue = BitConverter.ToInt32(hashBytes, 0); // 将哈希值转换为整数

                    int mappedValue = Math.Abs(uniqueValue % 1025); // 将整数取模映射到0-1024的范围

                    return mappedValue;
                }
            }
            catch (Exception)
            {

            }
            return 0;
        }


        public long GetLongId()
        {
            return snowFlake.GetLongId();
        }
        public string GetUniqueId()
        {
            return snowFlake.GetUniqueId();
        }

        public string GetUniqueShortId(int maxLength = 8)
        {
            return snowFlake.GetUniqueShortId(maxLength);
        }

        private long IpToLong(IPAddress ipAddress)
        {
            byte[] byts = ipAddress.GetAddressBytes();
            Array.Reverse(byts); // 需要倒置一次字节序
            long ip = BitConverter.ToUInt32(byts, 0);
            return ip;
        }

    }
}
