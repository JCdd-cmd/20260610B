using System.Diagnostics;
using LTN.CS.Base;
using LTN.CS.Base.Extensions;
using LTN.CS.Services.Base;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LTN.CS.Services.Services.Implement
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2025 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Services.Implement/DeleteImageServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0016
    /// 
    ///  创建者：      028127 Administrator
    ///  创建时间：    2025/8/12 10:41:47
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2025/8/12 10:41:47
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(ServiceType = typeof(ITimerService), Lifetime = ServiceLifetime.Transient, Identifier = "DeleteImageServiceImpl")]
    public class DeleteImageServiceImpl : TimerServiceImpl, ITimerService
    {
        private readonly ILogger<DeleteImageServiceImpl> _logger;
        private SystemLogRepository _systemLogRepository;
        public DeleteImageServiceImpl(IServiceProvider serviceProvider,
            SystemLogRepository systemLogRepository,
            int period) : base(serviceProvider, systemLogRepository, period)
        {
            _logger = serviceProvider.GetService(typeof(ILogger<DeleteImageServiceImpl>)) as ILogger<DeleteImageServiceImpl>;
            _systemLogRepository = serviceProvider.GetService(typeof(SystemLogRepository)) as SystemLogRepository;
        }
        public override async Task TimerExecuteTaskAsync()
        {
            try
            {
                var saveDirectory = App.Configuration.GetSection("AppSettings:SaveDirectory").Get<string>();
                string driveLetter = Path.GetPathRoot(saveDirectory); 


                long threshold = 10L * 1024 * 1024 * 1024; // 10GB
                var minSpace = App.Configuration.GetSection("AppSettings:MinSpace").Get<int>();
                if(minSpace > 0)
                {
                    threshold = minSpace * 1024L * 1024 * 1024;
                }


                Stopwatch stopwatch1 = Stopwatch.StartNew();
                 //driveLetter = "D:\\";
                try
                {
                    // 获取磁盘可用空间
                    DriveInfo drive = new DriveInfo(driveLetter);
                    if (!drive.IsReady)
                    {
                        await AddLogContentAsync("磁盘未就绪或不存在。");
                    }
                    long freeSpace = drive.AvailableFreeSpace;
                    if (freeSpace < threshold)
                    {
                        await AddLogContentAsync($" 硬盘{drive}容量不足，当前剩余容量：${freeSpace/1024.0/1024.0/1024.0}GB");
                        if (!Directory.Exists(saveDirectory))
                        {
                            Console.WriteLine("目录不存在： " + saveDirectory);
                            return;
                        }
                        var folders = Directory.GetDirectories(saveDirectory)
                                  .Select(path => new DirectoryInfo(path))
                                  .OrderBy(dir => dir.Name) // 按文件夹名称排序
                                  .ToList();
                        if (folders != null && folders.Any())
                        {
                            string path = folders.FirstOrDefault().FullName;
                            if (Directory.Exists(path))
                            {
                                // 删除文件夹及其所有内容
                                try
                                {
                                    Directory.Delete(path, true);
                                    await AddLogContentAsync($"硬盘容量不足， 文件夹  {path}  已删除  耗时{stopwatch1.ElapsedMilliseconds}ms");
                                }

                                catch (Exception ex)
                                {
                                    if (folders.Count > 1)
                                    {
                                        path = folders[1].FullName;
                                        if (Directory.Exists(path))
                                        {
                                            Directory.Delete(path, true);
                                            await AddLogContentAsync($"硬盘容量不足， 文件夹  {path}  已删除  耗时{stopwatch1.ElapsedMilliseconds}ms");
                                        }
                                    }
                                }
                            }
                            else
                            {
                                await AddLogContentAsync($"文件夹  {path}  不存在  耗时{stopwatch1.ElapsedMilliseconds}ms");
                            }
                        }
                        else
                        {
                            await AddLogContentAsync($"路径  {saveDirectory}  不存在文件夹  耗时{stopwatch1.ElapsedMilliseconds}ms");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
                stopwatch1.Stop();
               // await AddLogContentAsync($" 耗时{stopwatch1.ElapsedMilliseconds}ms");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
       
        public bool GetConnectState()
        {
            return true;
        }
    }
}
