using LTN.CS.Base;
using LTN.CS.Base.Extensions;
using LTN.CS.Model.Enum;
using LTN.CS.Services.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UnifiedAutomation.UaBase;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LTN.CS.BusinessForm.UserControls
{
    public partial class PM_IdentifyResultUserControl : BaseUserControl
    {
        private PM_IdentifyResultRepository pM_IdentifyResultRepository;
        public PM_IdentifyResultUserControl(PM_IdentifyResultRepository pM_IdentifyResultRepository)
        {
            InitializeComponent();
            this.pM_IdentifyResultRepository = pM_IdentifyResultRepository;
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
                    string cameraInfo = textBox1.Text;
                    var sourceTypeDic = EnumExt.GetDescriptionAndValue(typeof(IdentifyState));
                    sourceTypeDic.TryGetValue(comboBox3.Text, out var sourceTypeValue);
                    IdentifyState identifyState = (IdentifyState)sourceTypeValue;
                    if (string.IsNullOrWhiteSpace(comboBox3.Text))
                    {
                        identifyState = IdentifyState.None;
                    }

                    var ret = await pM_IdentifyResultRepository.QueryIdentificationRecordDataAsync(new DateTime(dateTimePicker1.Value.Year, dateTimePicker1.Value.Month, dateTimePicker1.Value.Day, 0, 0, 0),
                  new DateTime(dateTimePicker2.Value.Year, dateTimePicker2.Value.Month, dateTimePicker2.Value.Day, 23, 59, 59), cameraInfo, identifyState, uiPagination1.ActivePage, uiPagination1.PageSize);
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
        private void PM_IdentifyResultUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                dateTimePicker1.Format = DateTimePickerFormat.Custom;
                dateTimePicker1.CustomFormat = "yyyy-MM-dd";
                dateTimePicker2.Format = DateTimePickerFormat.Custom;
                dateTimePicker2.CustomFormat = "yyyy-MM-dd";

                this.dataGridView1.AutoGenerateColumns = false; // 关闭自动生成功能
                this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
                dataGridView1.RowsDefaultCellStyle.Font = new Font("宋体", 16);
                dataGridView1.RowsDefaultCellStyle.ForeColor = Color.Black;
                comboBox3.Items.AddRange(EnumExt.GetDescriptionAndValue(typeof(IdentifyState)).Keys.ToArray());

                uiPagination1.PageSize = 100;
                uiPagination1.ButtonInterval = 8;
                uiPagination1.PageChanged += uiPagination1_PageChanged;
                uiPagination1.ActivePage = 1;


                Task.Run(async () =>
                {
                    var ret = await pM_IdentifyResultRepository.QueryIdentificationRecordDataAsync(new DateTime(dateTimePicker1.Value.Year, dateTimePicker1.Value.Month, dateTimePicker1.Value.Day, 0, 0, 0),
                 new DateTime(dateTimePicker2.Value.Year, dateTimePicker2.Value.Month, dateTimePicker2.Value.Day, 23, 59, 59), "", IdentifyState.None, uiPagination1.ActivePage, uiPagination1.PageSize);
                    // 绑定到 DataGridView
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
            catch (Exception)
            {

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 检查是否点击的是有效的行和列
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string identify_photo_address = selectedRow.Cells["Column18"].Value?.ToString() ?? "";
                var _viewImageForm = App.ResolveKeyed<ViewImageForm>("ViewImageForm");
                if (_viewImageForm != null)
                {
                    this.Invoke(new Action(() =>
                    {
                        _viewImageForm.TopMost = true;
                        if (!string.IsNullOrWhiteSpace(identify_photo_address))
                        {
                            _viewImageForm.Init(identify_photo_address);
                        }
                        _viewImageForm.Show();
                    }));
                }
            }
            else
            {
                MessageBox.Show("请选择一行数据");
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].DataPropertyName == "abnormal_state")
            {
                SiteAbnormalityDetectionStatus enumValue = (SiteAbnormalityDetectionStatus)e.Value;
                e.Value = enumValue.GetDescription();
            }
            else if (dataGridView1.Columns[e.ColumnIndex].DataPropertyName == "alarm_result_flag")
            {
                DustRemovalLevelAssessment enumValue = (DustRemovalLevelAssessment)e.Value;
                e.Value = enumValue.GetDescription();
            }
        }
    }
}
