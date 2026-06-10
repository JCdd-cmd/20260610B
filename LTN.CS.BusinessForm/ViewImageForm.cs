using LTN.CS.Base.Extensions;
using LTN.CS.Base;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTN.CS.BusinessForm
{
    public partial class ViewImageForm : Form
    {
        private readonly ILogger<ViewImageForm> _logger;
        private string imagePath;
        public ViewImageForm(ILogger<ViewImageForm> logger)
        {
            InitializeComponent();
            _logger = logger;
        }

        public void Init(Image image)
        {
            pictureBox1.Image = image;
        }

        public void Init(string path)
        {
            try
            {
                imagePath = path;
                if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    pictureBox1.Load(imagePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"操作失败 {ex.Message}");
            }
        }
    }
}
