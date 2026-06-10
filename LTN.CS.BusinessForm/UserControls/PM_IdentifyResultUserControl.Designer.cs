namespace LTN.CS.BusinessForm.UserControls
{
    partial class PM_IdentifyResultUserControl
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label5 = new Label();
            comboBox3 = new ComboBox();
            textBox1 = new TextBox();
            label8 = new Label();
            button2 = new Button();
            button1 = new Button();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            uiPagination1 = new Sunny.UI.UIPagination();
            CreateTime = new DataGridViewTextBoxColumn();
            Column29 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column21 = new DataGridViewTextBoxColumn();
            Column28 = new DataGridViewTextBoxColumn();
            Column31 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column18 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label5);
            panel1.Controls.Add(comboBox3);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 3, 2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1760, 100);
            panel1.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("微软雅黑", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(682, 18);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(84, 25);
            label5.TabIndex = 27;
            label5.Text = "识别状态";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(771, 18);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(92, 25);
            comboBox3.TabIndex = 26;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Window;
            textBox1.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(564, 18);
            textBox1.Margin = new Padding(2, 3, 2, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(92, 23);
            textBox1.TabIndex = 23;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("微软雅黑", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(513, 19);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(48, 25);
            label8.TabIndex = 22;
            label8.Text = "工位";
            // 
            // button2
            // 
            button2.BackColor = Color.RoyalBlue;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("微软雅黑", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.White;
            button2.Location = new Point(129, 60);
            button2.Margin = new Padding(2, 3, 2, 3);
            button2.Name = "button2";
            button2.Size = new Size(88, 31);
            button2.TabIndex = 11;
            button2.Text = "查看图片";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.RoyalBlue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("微软雅黑", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(21, 60);
            button1.Margin = new Padding(2, 3, 2, 3);
            button1.Name = "button1";
            button1.Size = new Size(88, 31);
            button1.TabIndex = 4;
            button1.Text = "查询";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CalendarFont = new Font("微软雅黑", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePicker2.Location = new Point(338, 19);
            dateTimePicker2.Margin = new Padding(2, 3, 2, 3);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(138, 23);
            dateTimePicker2.TabIndex = 3;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("微软雅黑", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePicker1.Location = new Point(108, 19);
            dateTimePicker1.Margin = new Padding(2, 3, 2, 3);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(138, 23);
            dateTimePicker1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("微软雅黑", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(250, 18);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(84, 25);
            label2.TabIndex = 1;
            label2.Text = "结束时间";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("微软雅黑", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(21, 18);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(84, 25);
            label1.TabIndex = 0;
            label1.Text = "开始时间";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("微软雅黑", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { CreateTime, Column29, Column5, Column6, Column7, Column8, Column21, Column28, Column31, Column3, Column4, Column2, Column18, Column1 });
            dataGridView1.Cursor = Cursors.Hand;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 100);
            dataGridView1.Margin = new Padding(0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1760, 581);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            // 
            // uiPagination1
            // 
            uiPagination1.ButtonFillSelectedColor = Color.FromArgb(64, 128, 204);
            uiPagination1.ButtonStyleInherited = false;
            uiPagination1.Dock = DockStyle.Bottom;
            uiPagination1.Font = new Font("微软雅黑", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            uiPagination1.Location = new Point(0, 681);
            uiPagination1.Margin = new Padding(3, 4, 3, 4);
            uiPagination1.MinimumSize = new Size(1, 1);
            uiPagination1.Name = "uiPagination1";
            uiPagination1.RectSides = ToolStripStatusLabelBorderSides.None;
            uiPagination1.ShowText = false;
            uiPagination1.Size = new Size(1760, 37);
            uiPagination1.TabIndex = 28;
            uiPagination1.Text = "uiPagination1";
            uiPagination1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // CreateTime
            // 
            CreateTime.DataPropertyName = "insert_time";
            dataGridViewCellStyle2.Format = "G";
            dataGridViewCellStyle2.NullValue = null;
            CreateTime.DefaultCellStyle = dataGridViewCellStyle2;
            CreateTime.HeaderText = "时间";
            CreateTime.MinimumWidth = 6;
            CreateTime.Name = "CreateTime";
            CreateTime.ReadOnly = true;
            CreateTime.Width = 300;
            // 
            // Column29
            // 
            Column29.DataPropertyName = "station_id";
            Column29.HeaderText = "检测工位";
            Column29.MinimumWidth = 6;
            Column29.Name = "Column29";
            Column29.ReadOnly = true;
            Column29.Width = 130;
            // 
            // Column5
            // 
            Column5.DataPropertyName = "white_smoke_area";
            Column5.HeaderText = "白烟区域面积";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 200;
            // 
            // Column6
            // 
            Column6.DataPropertyName = "thick_smoke_area";
            Column6.HeaderText = "浓烟区域面积";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Width = 200;
            // 
            // Column7
            // 
            Column7.DataPropertyName = "abnormal_state";
            Column7.HeaderText = "异常情况";
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            Column7.Width = 200;
            // 
            // Column8
            // 
            Column8.DataPropertyName = "alarm_result_flag";
            Column8.HeaderText = "除尘等级";
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            Column8.Width = 200;
            // 
            // Column21
            // 
            Column21.DataPropertyName = "read_picture_flag";
            Column21.HeaderText = "图像是否解析成功";
            Column21.MinimumWidth = 6;
            Column21.Name = "Column21";
            Column21.ReadOnly = true;
            Column21.Width = 220;
            // 
            // Column28
            // 
            Column28.DataPropertyName = "abnormal_state";
            Column28.HeaderText = "检测状态";
            Column28.MinimumWidth = 6;
            Column28.Name = "Column28";
            Column28.ReadOnly = true;
            Column28.Visible = false;
            Column28.Width = 200;
            // 
            // Column31
            // 
            Column31.DataPropertyName = "alarm_result_flag";
            Column31.HeaderText = "判定结果";
            Column31.MinimumWidth = 6;
            Column31.Name = "Column31";
            Column31.ReadOnly = true;
            Column31.Width = 200;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "identify_info";
            Column3.HeaderText = "识别消息";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 400;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "identifyState";
            Column4.HeaderText = "识别状态";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "camera_number";
            Column2.HeaderText = "相机编号";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 130;
            // 
            // Column18
            // 
            Column18.DataPropertyName = "photo_address";
            Column18.HeaderText = "图片地址";
            Column18.MinimumWidth = 6;
            Column18.Name = "Column18";
            Column18.ReadOnly = true;
            Column18.Width = 200;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "file_name";
            Column1.HeaderText = "文件名称";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 200;
            // 
            // PM_IdentifyResultUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridView1);
            Controls.Add(uiPagination1);
            Controls.Add(panel1);
            Margin = new Padding(3);
            Name = "PM_IdentifyResultUserControl";
            Size = new Size(1760, 718);
            Load += PM_IdentifyResultUserControl_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox textBox1;
        private Label label8;
        private Button button2;
        private Button button1;
        internal DateTimePicker dateTimePicker2;
        internal DateTimePicker dateTimePicker1;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
        private Label label5;
        private ComboBox comboBox3;
        private Sunny.UI.UIPagination uiPagination1;
        private DataGridViewTextBoxColumn CreateTime;
        private DataGridViewTextBoxColumn Column29;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column21;
        private DataGridViewTextBoxColumn Column28;
        private DataGridViewTextBoxColumn Column31;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column18;
        private DataGridViewTextBoxColumn Column1;
    }
}
