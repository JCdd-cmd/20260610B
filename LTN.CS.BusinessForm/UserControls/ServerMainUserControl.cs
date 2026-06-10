using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Autofac;
using LTN.CS.Base;
using LTN.CS.Base.Redis;
using LTN.CS.Model.Configs;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.Logging;

namespace LTN.CS.BusinessForm.UserControls
{
    public partial class ServerMainUserControl : BaseUserControl
    {
        private SystemLogRepository _systemLogRepository;

        private ITimerService _networkCameraPhotoService;

        private readonly ILogger<ServerMainUserControl> _logger;
        private IServiceProvider _serviceProvider;
        private List<ITimerService> _timerServices = new List<ITimerService>();

        private System.Threading.Timer _timer;
        private long _locker = 0;
        private long _systemLogLocker = 0;
        private int imageIndex = 0;

        public IRedisRepository redisRepository = new RedisRepository();
        public ServerMainUserControl(ILogger<ServerMainUserControl> logger, IServiceProvider serviceProvider, SystemLogRepository systemLogRepository)
        {
            InitializeComponent();
            _systemLogRepository = systemLogRepository;
            _logger = logger;
            _serviceProvider = serviceProvider;

            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint, true);
            UpdateStyles();
        }

        public override void Closed()
        {
            try
            {
                _timer?.Change(Timeout.Infinite, Timeout.Infinite);
                _timer?.Dispose();

                foreach (var item in CommonMemoryCache.timerServiceDic.Values)
                {
                    item?.Dispose();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            CommonMemoryCache.timerServiceDic.Clear();
            base.Closed();
        }

        private void ServerMainUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                redisRepository.Remove($"{KeyConstants.ValueKey}");
                _networkCameraPhotoService = App.ResolveKeyed<ITimerService>("HkNetworkCameraService", new Autofac.Core.Parameter[]
                {
                      new TypedParameter(typeof(int), 500),
                      new TypedParameter(typeof(IntPtr), panel4.Handle)
                });
                _timerServices.Add(_networkCameraPhotoService);


                _timer = new System.Threading.Timer(CheckCallback, null, 1000, 200);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void CheckCallback(object? state)
        {
            try
            {
                if (Interlocked.Read(ref _locker) == 0)
                {
                    Interlocked.Exchange(ref _locker, 1);
                    try
                    {
                        this.Invoke(new Action(() =>
                        {
                            if (_networkCameraPhotoService != null)
                            {
                                if (_networkCameraPhotoService.GetConnectState())
                                {
                                    panel2.BackColor = Color.Green;
                                }
                                else
                                {
                                    panel2.BackColor = Color.Red;
                                }
                            }
                            else
                            {
                                panel2.BackColor = Color.Brown;
                            }
                        }));
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                    finally
                    {
                        Interlocked.Exchange(ref _locker, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void pictureBox2_DoubleClick(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
