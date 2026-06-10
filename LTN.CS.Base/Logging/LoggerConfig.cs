using System;
using Serilog;
using Serilog.Events;

namespace LTN.CS.Base.Logging
{
    public static class LoggerConfig
    {
        public static void CreateLogger(LogEventLevel minimumLevel = LogEventLevel.Debug)
        {
            //第三方log工具serilog的相关配置
            var logPath = $"{AppContext.BaseDirectory}\\Logs\\log_.log";
            string logOutputTemplate = "{Timestamp:HH:mm:ss.fff zzz} || {Level} || {SourceContext} || {Message} || {Exception} ||end {NewLine}" + new string('-', 100) + "{NewLine}";
            var logger = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .MinimumLevel.Override("Default", LogEventLevel.Information)
                .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                //输出到控制台
                .WriteTo.Console(outputTemplate: logOutputTemplate)
                .WriteTo.File(logPath,
                       restrictedToMinimumLevel: minimumLevel, //最小写入级别
                       rollingInterval: RollingInterval.Hour,/*按小时生成日志文件*/
                       outputTemplate: logOutputTemplate,
                       fileSizeLimitBytes: 5 * 1024 * 1024,
                       rollOnFileSizeLimit: true,
                       retainedFileCountLimit: 100,
                       retainedFileTimeLimit: TimeSpan.FromDays(14));

            switch (minimumLevel)
            {
                case LogEventLevel.Verbose:
                    logger.MinimumLevel.Verbose();
                    break;
                case LogEventLevel.Debug:
                    logger.MinimumLevel.Debug();
                    break;
                case LogEventLevel.Information:
                    logger.MinimumLevel.Information();
                    break;
                case LogEventLevel.Warning:
                    logger.MinimumLevel.Warning();
                    break;
                case LogEventLevel.Error:
                    logger.MinimumLevel.Error();
                    break;
                case LogEventLevel.Fatal:
                    logger.MinimumLevel.Fatal();
                    break;
                default:
                    break;
            }
            Log.Logger = logger.CreateLogger();
        }

        public static ILogger GetLogger<TSource>()
        {
            return Log.Logger.ForContext<TSource>();
        }

        public static ILogger GetLogger(Type type)
        {
            return Log.Logger.ForContext(type);
        }

        public static ILogger GetLogger()
        {
            return Log.Logger;
        }
    }
}
