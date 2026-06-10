using System.Globalization;
using System.Text;
using System.Threading;
using Autofac;
using LTN.CS.Base;
using LTN.CS.Base.Factory;
using LTN.CS.Base.Logging;
using LTN.CS.BusinessForm;
using LTN.CS.HardSDK;

namespace LTN.CS.Entrance.Client
{
    internal static class Program
    {
        static Mutex mutex = new Mutex(true, "ClientEntranceMutex");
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

                //启动控件视觉样式
                Application.EnableVisualStyles();

                //在应用程序范围内设置控件显示文本的默认方式(可以设为使用新的GDI+ ,还是旧的GDI) true-GDI+ false-GDI
                Application.SetCompatibleTextRenderingDefault(false);

                //设置应用程序处理异常方式：ThreadException处理
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                //处理UI线程异常
                Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
                //处理非UI线程异常
                AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

                //获取系统信息
                System.OperatingSystem osInfo = System.Environment.OSVersion;
                //获取操作系统ID
                System.PlatformID platformID = osInfo.Platform;
                //设定当前线程的语言域
                Thread.CurrentThread.CurrentCulture = new CultureInfo("zh-Hans");
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("zh-Hans");

                App.Init();
                ApplicationConfiguration.Initialize();
                using (var formScope = AutofacFactory.ContainerInstance.BeginLifetimeScope())
                {
                    var MainForm = formScope.ResolveKeyed<Form>("MainForm");
                    Application.Run(MainForm);
                }
            }
            else
            {
                MessageBox.Show("应用程序已经在运行中！");
            }
        }

        static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            string str = GetExceptionMsg(e.Exception, e.ToString());
            if (App.isRunningInVS)
            {
                MessageBox.Show(str, "系统错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            string str = GetExceptionMsg(e.ExceptionObject as Exception, e.ToString());
            if (App.isRunningInVS)
            {
                MessageBox.Show(str, "系统错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        /// <summary>
        /// 生成自定义异常消息
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <param name="backStr">备用异常消息：当ex为null时有效</param>
        /// <returns>异常字符串文本</returns>
        static string GetExceptionMsg(Exception ex, string backStr)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("****************************异常文本****************************");
            sb.AppendLine("【出现时间】：" + DateTime.Now.ToString());
            if (ex != null)
            {
                sb.AppendLine("【异常类型】：" + ex.GetType().Name);
                sb.AppendLine("【异常信息】：" + ex.Message);
                sb.AppendLine("【堆栈调用】：" + ex.StackTrace);
            }
            else
            {
                sb.AppendLine("【未处理异常】：" + backStr);
            }
            sb.AppendLine("***************************************************************");
            File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SystemException.log"), sb.ToString());
            return sb.ToString();
        }
    }
}                                                                                         




