using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileSystemGlobbing;

namespace LTN.CS.Base.Factory
{
    public static class ConfigurationFactory
    {
        private static IConfiguration _configuration;
        /// <summary>
        ///
        /// </summary>
        static ConfigurationFactory()
        {
            string env = Environment.GetEnvironmentVariable("NETCORE_ENVIRONMENT"); //Development  Production
            var fileName = string.IsNullOrEmpty(env) || env == "Production" ? "appsettings.json" : $"appsettings.{env}.json";
            var directory = AppContext.BaseDirectory;
            directory = directory.Replace("\\", "/");

            var filePath = $"{directory}/{fileName}";
            if (!File.Exists(filePath))
            {
                var length = directory.IndexOf("/bin");
                filePath = $"{directory.Substring(0, length)}/{fileName}";
            }

            var builder = new ConfigurationBuilder()
                .AddJsonFile(filePath, false, true);

            _configuration = builder.Build();
        }
    }
}
