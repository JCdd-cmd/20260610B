using Autofac;
using Autofac.Extensions.DependencyInjection;
using LTN.CS.Base;
using LTN.CS.Base.Logging;
using LTN.CS.Entrance.Server.Base;
using LTN.CS.HardSDK;
using Serilog;
using System.Globalization;
using System.Runtime;
using System.Text;

namespace LTN.CS.Entrance.Server.Zb
{
    internal static class Program
    {
        static Mutex mutex = new Mutex(true, "ServerEntranceMutex");
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (mutex.WaitOne(TimeSpan.Zero, true))
            {
                LoggerConfig.CreateLogger();
                HSL_Authorization.SetAuthorizationCode();

                Task task = Task.Factory.StartNew(() =>
                {
                    Host.CreateDefaultBuilder(null)
                    .ConfigureWebHostDefaults(webBuilder =>
                    {
                        webBuilder.UseKestrel(opt => opt.Limits.MaxRequestBodySize = long.MaxValue);
                        webBuilder.UseStartup<Startup>();
                    })
                    .UseSerilog()
                    .UseServiceProviderFactory(new AutofacServiceProviderFactory())
                    .ConfigureContainer<ContainerBuilder>(builder =>
                    {
                        //builder.RegisterAssemblyModules(App.Assemblies.ToArray());
                    })
                    .Start();
                }, TaskCreationOptions.LongRunning);

                StartEntryHelper.ApplicationInit();

                ApplicationConfiguration.Initialize();
                var form = App.ResolveKeyed<Form>("MainForm");
                Application.Run(form);
            }
            else
            {
                MessageBox.Show("应用程序已经在运行中！");
            }
        }
    }
}                                                                                         




