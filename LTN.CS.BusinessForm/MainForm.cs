using HslCommunication;
using LTN.CS.Base;
using LTN.CS.Base.Models;
using LTN.CS.BusinessForm.UserControls;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LTN.CS.BusinessForm
{
    public partial class MainForm : Form
    {
        private const int DRAG_THRESHOLD = 5; // 鼠标移动的阈值
        private Point _lastDragPoint = new Point(); // 上一次拖动的位置
        private Size _startSize = new Size(0, 0);
        private bool _isDragging = false;
        private List<MenuInfo> menuInfos = new List<MenuInfo>();
        private readonly ILogger<MainForm> _logger;
        private System.Threading.Timer _timer;
        public MainForm(ILogger<MainForm> logger)
        {
            InitializeComponent();
            _logger = logger;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _timer = new System.Threading.Timer(CheckControlTimerCallback, null, 2000, 30000);

            var title = App.Configuration.GetSection("AppSettings:Title").Get<string>();
            if (!string.IsNullOrWhiteSpace(title))
            {
                label1.Text = title;
            }
            try
            {
                var directory = AppContext.BaseDirectory;
                directory = directory.Replace("\\", "/");

                if (!Directory.Exists(directory))
                {
                    var length = directory.IndexOf("/bin");
                    directory = $"{directory.Substring(0, length)}";
                }
                var filePath = $"{directory}/Settings/appMenuSettings.json";
                var configuration = App.BuilderConfiguration(filePath);
                string openForm = "";
                if (configuration != null)
                {
                    menuInfos = configuration.GetSection("Menus").Get<List<MenuInfo>>().Where(x => x.Enabled == true).ToList();
                    openForm = configuration.GetSection("OpenForm").Get<string>();
                }
                int index = 1;
                System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
                foreach (var item in menuInfos)
                {
                    try
                    {
                        if (index < tableLayoutPanel1.Controls.Count)
                        {
                            var controlName = $"button{index}";
                            var control = FindControlByName(tableLayoutPanel1, controlName);
                            if (control != null)
                            {
                                control.Text = item.Name;
                                control.Visible = true;
                                control.Tag = item;
                                control.Click += menuInfo_Click;
                                //if (resources != null && !string.IsNullOrEmpty(item.ImageUrl))
                                //{
                                //    control.BackgroundImage = (Image)resources.GetObject(item.ImageUrl);
                                //    control.BackColor = Color.FromArgb(255,255,255);
                                //}
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, ex.Message);
                    }
                    index++;
                }
                var openmenu = menuInfos.FirstOrDefault(x => x.Name == openForm);
                if (openmenu != null)
                {
                    var userControl = App.ResolveKeyed<BaseUserControl>(openmenu.UserControlKey);
                    if (userControl != null)
                    {
                        ShowPanel(userControl, openmenu);
                    }
                    else
                    {
                        _logger.LogError(openmenu.ToJsonString());
                        _logger.LogError("不存在");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void CheckControlTimerCallback(object? state)
        {
            try
            {
                bool isControlFree = false;
                var tempMenuInfo = panel_main.Tag as MenuInfo;
                if (tempMenuInfo != null && tempMenuInfo.IsDispose)
                {
                    foreach (Control child in panel_main.Controls)
                    {
                        if (child is BaseUserControl baseUserControl)
                        {
                            if (baseUserControl.CheckControlFreeState())
                            {
                                isControlFree = true;
                            }
                        }
                    }
                }
                if (isControlFree && tempMenuInfo != null)
                {
                    var userControl = App.ResolveKeyed<BaseUserControl>(tempMenuInfo.UserControlKey);
                    if (userControl != null)
                    {
                        this.Invoke(() =>
                        {
                            ShowPanel(userControl, tempMenuInfo);
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private Control FindControlByName(Control parent, string name)
        {
            foreach (Control child in parent.Controls)
            {
                if (child.Name == name)
                {
                    return child;
                }
                else if (child.HasChildren)
                {
                    Control found = FindControlByName(child, name);
                    if (found != null)
                    {
                        return found;
                    }
                }
            }
            return null;
        }


        public void ShowPanel(BaseUserControl control, MenuInfo menuInfo)
        {
            try
            {
                var tempMenuInfo = panel_main.Tag as MenuInfo;
                panel_main.Tag = menuInfo;
                if (tempMenuInfo != null && tempMenuInfo.IsDispose)
                {
                    foreach (Control child in panel_main.Controls)
                    {
                        if (child is BaseUserControl baseUserControl)
                        {
                            baseUserControl.Closed();
                        }
                        child.Dispose();
                    }
                }
                panel_main.Controls.Clear();
                control.Dock = DockStyle.Fill;
                panel_main.Controls.Add(control);
                control.Show();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void btn_minimizing_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btn_maximization_Click(object sender, EventArgs e)
        {
            if (WindowState != FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("您确定要注销登录吗", "注销", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Dispose();
                Application.Exit();
                Application.ExitThread();
            }
        }

        private void tableLayoutPanel2_MouseDown(object sender, MouseEventArgs e)
        {
            _startSize = new Size(e.X, e.Y);
            _lastDragPoint = this.PointToScreen(new Point(e.X, e.Y));
            _isDragging = true;
        }

        private void tableLayoutPanel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && e.Button == MouseButtons.Left)
            {
                Point currentPoint = this.PointToScreen(new Point(e.X, e.Y));
                Size difference = new Size(currentPoint.X - _lastDragPoint.X, currentPoint.Y - _lastDragPoint.Y);

                // 只有当移动距离大于阈值时才更新位置
                if (Math.Abs(difference.Width) > DRAG_THRESHOLD || Math.Abs(difference.Height) > DRAG_THRESHOLD)
                {
                    this.Location = new Point(this.Location.X + difference.Width, this.Location.Y + difference.Height);
                    _lastDragPoint = currentPoint; // 更新上一次拖动的位置
                }
            }
        }

        private void tableLayoutPanel2_MouseUp(object sender, MouseEventArgs e)
        {
            // 清除拖动标志
            _isDragging = false;
        }

        private void menuInfo_Click(object? sender, EventArgs e)
        {
            try
            {
                if (sender != null && sender is AntdUI.Button button)
                {
                    if (button.Tag is MenuInfo menuInfo1)
                    {
                        if (panel_main.Tag == null)
                        {
                            var userControl = App.ResolveKeyed<BaseUserControl>(menuInfo1.UserControlKey);
                            if (userControl != null)
                            {
                                ShowPanel(userControl, menuInfo1);
                            }
                        }
                        else if (panel_main.Tag is MenuInfo menuInfo2)
                        {
                            if (menuInfo1.Name != menuInfo2.Name)
                            {
                                var userControl = App.ResolveKeyed<BaseUserControl>(menuInfo1.UserControlKey);
                                if (userControl != null)
                                {
                                    ShowPanel(userControl, menuInfo1);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                _timer?.Change(Timeout.Infinite, Timeout.Infinite);
                _timer?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
    }
}
