using LTN.CS.Base.Extensions;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using Sunny.UI;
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
    public partial class OperationLogUserControl : BaseUserControl
    {
        public SystemLogRepository _systemLogRepository;
        public OperationLogUserControl(SystemLogRepository systemLogRepository)
        {
            InitializeComponent();
            _systemLogRepository = systemLogRepository;
        }

        private void OperationLogUserControl_Load(object sender, EventArgs e)
        {

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd";
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "yyyy-MM-dd";

            this.dataGridView1.AutoGenerateColumns = false; // 关闭自动生成功能
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.RowsDefaultCellStyle.Font = new Font("宋体", 16);
            dataGridView1.RowsDefaultCellStyle.ForeColor = Color.Black;

            dateTimePicker1.Value = DateTime.Now.AddHours(-1);
            dateTimePicker2.Value = DateTime.Now.AddHours(1);

            //设置分页控件总数
            uiPagination1.PageSize = 100;
            uiPagination1.ButtonInterval = 8;
            uiPagination1.PageChanged += uiPagination1_PageChanged;
            uiPagination1.ActivePage = 1;

            Task.Run(async () =>
            {
                var ret = await _systemLogRepository.QueryLogAsync(new DateTime(dateTimePicker1.Value.Year, dateTimePicker1.Value.Month, dateTimePicker1.Value.Day,0, 0, 0),
                  new DateTime(dateTimePicker2.Value.Year, dateTimePicker2.Value.Month, dateTimePicker2.Value.Day, 23, 59, 59), uiPagination1.ActivePage, uiPagination1.PageSize);
                // 绑定到 DataGridView
                await Task.Delay(1000);

                if (this.IsHandleCreated)
                {
                    this.Invoke(new Action(() =>
                    {
                        uiPagination1.TotalCount = ret.Item2;
                        dataGridView1.DataSource = ret.Item1;
                    }));
                }
            });
        }
        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            QueryData();
        }

        private void QueryData()
        {
            Task.Run(async () =>
            {
                try
                {
                    var ret = await _systemLogRepository.QueryLogAsync(new DateTime(dateTimePicker1.Value.Year, dateTimePicker1.Value.Month, dateTimePicker1.Value.Day, 0, 0, 0),
                   new DateTime(dateTimePicker2.Value.Year, dateTimePicker2.Value.Month, dateTimePicker2.Value.Day, 23, 59, 59), uiPagination1.ActivePage, uiPagination1.PageSize);
                    // 绑定到 DataGridView
                    if (this.IsHandleCreated)
                    {
                        this.Invoke(new Action(() =>
                        {
                            uiPagination1.TotalCount = ret.Item2;
                            dataGridView1.DataSource = ret.Item1;
                        }));
                    }
                }
                catch (Exception)
                {

                }
            });
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].DataPropertyName == "InsertTime")
            {
                if (e.Value == null || e.Value == DBNull.Value)
                {
                    e.Value = string.Empty; // 或者你想要的任何默认值
                    e.FormattingApplied = true;
                }
                else
                {
                    DateTime dateValue = (DateTime)e.Value;
                    e.Value = dateValue.ToString("yyyy-MM-dd HH:mm:ss.fff"); // 自定义你的日期格式
                    e.FormattingApplied = true;
                }
            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void uiPagination1_PageChanged(object sender, object pagingSource, int pageIndex, int count)
        {
            try
            {
                QueryData();
            }
            catch (Exception)
            {

            }
        }
    }
}
