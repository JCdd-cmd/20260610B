using AntdUI;
using Autofac;
using LTN.CS.Base;
using LTN.CS.Base.Extensions;
using LTN.CS.Base.Redis;
using LTN.CS.HardSDK.Models;
using LTN.CS.Model.Configs;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Implement.Sj;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MvCameraControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTN.CS.BusinessForm.UserControls
{
    public partial class SinteringIdentificationMainControl : BaseUserControl
    {

        private SystemLogRepository _systemLogRepository;
        private ITimerService _industrialCameraPhotoService1;
        private System.Threading.Timer _timer;
        private System.Threading.Timer _systemLogTimer;
        private long _systemLogLocker = 0;
        private long _locker = 0;
        private int imageIndex = 0;
        public IRedisRepository redisRepository = new RedisRepository();
        private readonly ILogger<SinteringIdentificationMainControl> _logger;
        public SinteringIdentificationMainControl(ILogger<SinteringIdentificationMainControl> logger, SystemLogRepository systemLogRepository)
        {
            InitializeComponent();
            _systemLogRepository = systemLogRepository;
            _logger = logger;

            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint, true);
            UpdateStyles();

            var item1 = App.Configuration.GetSection("IndustrialCameraConfig1").Get<IndustrialCameraConfig>();
            label17.Text = item1.Name;
            var pw = redisRepository.HashGet<string>($"{KeyConstants.valueKeyPDI}", KeyConstants.LocalPDIHeatNoPW);


        }

        public override void Closed()
        {
            try
            {
                _timer?.Change(Timeout.Infinite, Timeout.Infinite);
                _timer?.Dispose();

                _systemLogTimer?.Change(Timeout.Infinite, Timeout.Infinite);
                _systemLogTimer?.Dispose();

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

        private void SinteringIdentificationMainControl_Load(object sender, EventArgs e)
        {
            try
            {
                redisRepository.Remove($"{KeyConstants.valueKey}");
                _industrialCameraPhotoService1 = App.ResolveKeyed<ITimerService>("Sj1IndustrialCameraPhotoService", new Autofac.Core.Parameter[]
               {
                    new TypedParameter(typeof(int), 20)
               });
                if (_industrialCameraPhotoService1 is Sj1IndustrialCameraPhotoServiceImpl photoServiceImpl)
                {
                    photoServiceImpl.ShowPhotoEvent += industrialCameraPhoto1ServiceImpl_ShowPhotoEvent;
                    photoServiceImpl.IdentifyEndEvent += industrialCameraPhoto1ServiceImpl_IdentifyEndEvent;
                }
                if (_industrialCameraPhotoService1 != null)
                {
                    CommonMemoryCache.timerServiceDic.TryAdd(Model.Enum.DeviceType.IndustrialCamera, _industrialCameraPhotoService1);
                }
            }
            catch (Exception ex )
            {

                _logger.LogError(ex, ex.Message);
            }
            _timer = new System.Threading.Timer(CheckCallback, null, 0, 200);
            _systemLogTimer = new System.Threading.Timer(async (state) =>
            {
                try
                {
                    if (Interlocked.Read(ref _systemLogLocker) == 0)
                    {
                        Interlocked.Exchange(ref _systemLogLocker, 1);
                        try
                        {
                            var ret = await _systemLogRepository.QueryTopLogAsync();
                            if (ret != null)
                            {
                                string str = string.Join(Environment.NewLine, ret.Select(x => $"{x.InsertTime.ToString("MM-dd HH:mm:ss.fff")} {x.LogContent}")); ;
                                this.Invoke(new Action(() =>
                                {
                                    richTextBox1.Text = str;
                                }));
                            }

                            //if (_station == "Zb")
                            //{
                            //    //轨道连锁信号显示
                            //    var collectDataValue = redisRepository.HashGetAsync<CollectDataValue>($"{KeyConstants.valueKey}", KeyConstants.TrackDisplaySignal1);
                            //    if (collectDataValue != null && collectDataValue.Result.CollectValue != null)
                            //    {
                            //        if (!collectDataValue.Result.CollectValue.ParseToBool())
                            //        {
                            //            trackButton.BackColor = Color.Green;
                            //            trackButton.Text = label9.Text + "轨道启动";
                            //        }
                            //        else
                            //        {
                            //            trackButton.BackColor = Color.Red;
                            //            trackButton.Text = label9.Text + "轨道停止";
                            //        }
                            //    }

                            //    //轨道连锁信号显示
                            //    collectDataValue = redisRepository.HashGetAsync<CollectDataValue>($"{KeyConstants.valueKey}", KeyConstants.TrackDisplaySignal2);
                            //    if (collectDataValue != null && collectDataValue.Result.CollectValue != null)
                            //    {
                            //        if (!collectDataValue.Result.CollectValue.ParseToBool())
                            //        {
                            //            button4.BackColor = Color.Green;
                            //            button4.Text = label13.Text + "轨道启动";
                            //        }
                            //        else
                            //        {
                            //            button4.BackColor = Color.Red;
                            //            button4.Text = label13.Text + "轨道停止";
                            //        }
                            //    }

                            //    //轨道连锁信号显示
                            //    collectDataValue = redisRepository.HashGetAsync<CollectDataValue>($"{KeyConstants.valueKey}", KeyConstants.TrackDisplaySignal3);
                            //    if (collectDataValue != null && collectDataValue.Result.CollectValue != null)
                            //    {
                            //        if (!collectDataValue.Result.CollectValue.ParseToBool())
                            //        {
                            //            button5.BackColor = Color.Green;
                            //            button5.Text = label14.Text + "轨道启动";
                            //        }
                            //        else
                            //        {
                            //            button5.BackColor = Color.Red;
                            //            button5.Text = label14.Text + "轨道停止";
                            //        }
                            //    }
                            //}
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, ex.Message);
                        }
                        finally
                        {
                            Interlocked.Exchange(ref _systemLogLocker, 0);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }, null, 0, 2000);

        }

        private void CheckCallback(object? state)
        {
            //try
            {
                if (Interlocked.Read(ref _locker) == 0)
                {
                    Interlocked.Exchange(ref _locker, 1);
                    //try
                    {
                        this.Invoke(new Action(() =>
                        {
                            if (_industrialCameraPhotoService1 != null)
                            {
                                if (_industrialCameraPhotoService1.GetConnectState())
                                {
                                    panel7.BackColor = Color.Green;
                                }
                                else
                                {
                                    panel7.BackColor = Color.Red;
                                }
                                redisRepository.HashSet($"{KeyConstants.connectStateKey}", KeyConstants.industrialCameraPhotoKey, new CollectDataValue()
                                {
                                    CollectValue = _industrialCameraPhotoService1.GetConnectState().ToString(),
                                    TagName = "相机1连接状态"
                                });
                            }
                            else
                            {
                                panel2.BackColor = Color.Brown;
                                redisRepository.HashSet($"{KeyConstants.connectStateKey}", KeyConstants.industrialCameraPhotoKey, new CollectDataValue()
                                {
                                    CollectValue = Boolean.FalseString,
                                    TagName = "相机1连接状态"
                                });
                            }

                            //if (_industrialCameraPhotoService2 != null)
                            //{
                            //    if (_industrialCameraPhotoService2.GetConnectState())
                            //    {
                            //        panel5.BackColor = Color.Green;
                            //    }
                            //    else
                            //    {
                            //        panel5.BackColor = Color.Red;
                            //    }
                            //    redisRepository.HashSet($"{KeyConstants.connectStateKey}", KeyConstants.industrialCameraPhotoKey2, new CollectDataValue()
                            //    {
                            //        CollectValue = _industrialCameraPhotoService2.GetConnectState().ToString(),
                            //        TagName = "相机2连接状态"
                            //    });
                            //}
                            //else
                            //{
                            //    panel5.BackColor = Color.Brown;
                            //    redisRepository.HashSet($"{KeyConstants.connectStateKey}", KeyConstants.industrialCameraPhotoKey2, new CollectDataValue()
                            //    {
                            //        CollectValue = Boolean.FalseString,
                            //        TagName = "相机2连接状态"
                            //    });
                            //}

                            //if (_industrialCameraPhotoService3 != null)
                            //{
                            //    if (_industrialCameraPhotoService3.GetConnectState())
                            //    {
                            //        panel9.BackColor = Color.Green;
                            //    }
                            //    else
                            //    {
                            //        panel9.BackColor = Color.Red;
                            //    }
                            //    redisRepository.HashSet($"{KeyConstants.connectStateKey}", KeyConstants.industrialCameraPhotoKey3, new CollectDataValue()
                            //    {
                            //        CollectValue = _industrialCameraPhotoService3.GetConnectState().ToString(),
                            //        TagName = "相机3连接状态"
                            //    });
                            //}
                            //else
                            //{
                            //    panel9.BackColor = Color.Brown;
                            //    redisRepository.HashSet($"{KeyConstants.connectStateKey}", KeyConstants.industrialCameraPhotoKey3, new CollectDataValue()
                            //    {
                            //        CollectValue = Boolean.FalseString,
                            //        TagName = "相机3连接状态"
                            //    });
                            //}

                            //if (_station == "Gx")
                            //{
                            //    if (_gXLocalSiemensS7ServiceImpl != null)
                            //    {
                            //        bool valve = false;
                            //        if (_gXLocalSiemensS7ServiceImpl.GetConnectState())
                            //        {
                            //            panel12.BackColor = Color.Green;
                            //            panel3.BackColor = Color.Green;
                            //            panel4.BackColor = Color.Green;
                            //            valve = true;
                            //        }
                            //        else
                            //        {
                            //            panel12.BackColor = Color.Red;
                            //            panel3.BackColor = Color.Red;
                            //            panel4.BackColor = Color.Red;
                            //            valve = false;
                            //        }
                            //        redisRepository.HashSet($"{KeyConstants.connectStateKey}", KeyConstants.localPlc1Key, new CollectDataValue()
                            //        {
                            //            CollectValue = valve.ToString(),
                            //            TagName = "PLC1连接状态"
                            //        });
                            //    }
                            //    else
                            //    {
                            //        redisRepository.HashSet($"{KeyConstants.connectStateKey}", KeyConstants.localPlc1Key, new CollectDataValue()
                            //        {
                            //            CollectValue = Boolean.FalseString,
                            //            TagName = "PLC1连接状态"
                            //        });
                            //        panel12.BackColor = Color.Brown;
                            //        panel3.BackColor = Color.Brown;
                            //        panel4.BackColor = Color.Brown;
                            //    }
                            //}

                            //var photoelectricValue = redisRepository.HashGet<CollectDataValue>($"{KeyConstants.valueKey}", KeyConstants.photoelectricKey1);
                            //if (photoelectricValue != null)
                            //{
                            //    if (photoelectricValue.CollectValue.ParseToBool())
                            //    {
                            //        panel10.BackColor = Color.Green;
                            //    }
                            //    else
                            //    {
                            //        panel10.BackColor = Color.Red;
                            //    }
                            //}
                            //else
                            //{
                            //    panel10.BackColor = Color.Brown;
                            //}

                            //var photoelectricValue2 = redisRepository.HashGet<CollectDataValue>($"{KeyConstants.valueKey}", KeyConstants.photoelectricKey2);
                            //if (photoelectricValue2 != null)
                            //{
                            //    if (photoelectricValue2.CollectValue.ParseToBool())
                            //    {
                            //        panel13.BackColor = Color.Green;
                            //    }
                            //    else
                            //    {
                            //        panel13.BackColor = Color.Red;
                            //    }
                            //}
                            //else
                            //{
                            //    panel13.BackColor = Color.Brown;
                            //}

                            //var photoelectricValue3 = redisRepository.HashGet<CollectDataValue>($"{KeyConstants.valueKey}", KeyConstants.photoelectricKey3);
                            //if (photoelectricValue3 != null)
                            //{
                            //    if (photoelectricValue3.CollectValue.ParseToBool())
                            //    {
                            //        panel18.BackColor = Color.Green;
                            //    }
                            //    else
                            //    {
                            //        panel18.BackColor = Color.Red;
                            //    }
                            //}
                            //else
                            //{
                            //    panel18.BackColor = Color.Brown;
                            //}

                            //var values = redisRepository.HashValues<CollectDataValue>($"{KeyConstants.valueKey}");
                            //// 绑定到 DataGridView
                            //dataGridView1.DataSource = values?.OrderBy(x => x.TagName)
                            //.Select(c => new { TagName = c.TagName, CollectValue = c.CollectValue?.ToString(), Time = c.Time.ToString("MM-dd HH:mm:ss.fff"), IsSucceed = c.IsSucceed, Msg = c.Msg })
                            //.ToDataTable();
                        }));
                    }
                    //catch (Exception ex)
                    //{
                    //    _logger.LogError(ex, ex.Message);
                    //}
                    //finally
                    {
                        Interlocked.Exchange(ref _locker, 0);
                    }
                }
            }
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, ex.Message);
            //}
        }

        private void industrialCameraPhoto1ServiceImpl_ShowPhotoEvent(IImageRender imageRender, IImageSaver imageSaver, IImage image)
        {
            try
            {
                if (imageRender != null && image != null)
                {
                    imageRender.DisplayOneFrame(pictureBox2.Handle, image);

                    if (imageIndex++ >= 3)
                    {
                        if (CommonMemoryCache.industrialCameraPhotoQueue1.Count > 100)
                        {
                            CommonMemoryCache.industrialCameraPhotoQueue1.Clear();

                            _logger.LogError("缓存图片超出大小");
                        }
                        imageIndex = 0;
                        var bitmap = image.ToBitmap();
                        CommonMemoryCache.industrialCameraPhotoQueue1.Enqueue(bitmap);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void industrialCameraPhoto1ServiceImpl_IdentifyEndEvent(object? sender, EventArgs e)
        {
            try
            {
                //if (sender is HeatNoStatusInfo heatNoStatusInfo)
                //{
                //    string address = heatNoStatusInfo.identify_photo_address;
                //    CommonMemoryCache.heatNoStatusInfoQueue1.Enqueue(heatNoStatusInfo);
                //    if (pictureBox5.InvokeRequired)
                //    {
                //        if (!string.IsNullOrWhiteSpace(address))
                //        {
                //            pictureBox5.Load(address);
                //            pictureBox5.Tag = address;
                //        }
                //    }
                //    else
                //    {
                //        this.Invoke(new Action(() =>
                //        {
                //            if (!string.IsNullOrWhiteSpace(address))
                //            {
                //                pictureBox5.Load(address);
                //                pictureBox5.Tag = address;
                //            }
                //        }));
                //    }
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }


    }
}
