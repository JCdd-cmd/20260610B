namespace LTN.CS.BusinessForm
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btn_maximization = new Button();
            btn_minimizing = new Button();
            btn_close = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel8 = new Panel();
            panel10 = new Panel();
            labelTime1 = new AntdUI.LabelTime();
            panel_main = new Panel();
            button1 = new AntdUI.Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            button8 = new AntdUI.Button();
            button7 = new AntdUI.Button();
            button6 = new AntdUI.Button();
            button5 = new AntdUI.Button();
            button4 = new AntdUI.Button();
            button3 = new AntdUI.Button();
            button2 = new AntdUI.Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            panel10.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // btn_maximization
            // 
            btn_maximization.BackColor = Color.Transparent;
            btn_maximization.BackgroundImage = (Image)resources.GetObject("btn_maximization.BackgroundImage");
            btn_maximization.BackgroundImageLayout = ImageLayout.Center;
            btn_maximization.Dock = DockStyle.Top;
            btn_maximization.FlatAppearance.BorderSize = 0;
            btn_maximization.FlatStyle = FlatStyle.Flat;
            btn_maximization.Location = new Point(1856, 4);
            btn_maximization.Margin = new Padding(4, 4, 4, 4);
            btn_maximization.Name = "btn_maximization";
            btn_maximization.Size = new Size(50, 44);
            btn_maximization.TabIndex = 5;
            btn_maximization.UseVisualStyleBackColor = false;
            btn_maximization.Click += btn_maximization_Click;
            // 
            // btn_minimizing
            // 
            btn_minimizing.BackColor = Color.Transparent;
            btn_minimizing.BackgroundImage = (Image)resources.GetObject("btn_minimizing.BackgroundImage");
            btn_minimizing.BackgroundImageLayout = ImageLayout.Center;
            btn_minimizing.Dock = DockStyle.Top;
            btn_minimizing.FlatAppearance.BorderSize = 0;
            btn_minimizing.FlatStyle = FlatStyle.Flat;
            btn_minimizing.Location = new Point(1797, 4);
            btn_minimizing.Margin = new Padding(4, 4, 4, 4);
            btn_minimizing.Name = "btn_minimizing";
            btn_minimizing.Size = new Size(51, 44);
            btn_minimizing.TabIndex = 4;
            btn_minimizing.UseVisualStyleBackColor = false;
            btn_minimizing.Click += btn_minimizing_Click;
            // 
            // btn_close
            // 
            btn_close.BackColor = Color.Transparent;
            btn_close.BackgroundImage = (Image)resources.GetObject("btn_close.BackgroundImage");
            btn_close.BackgroundImageLayout = ImageLayout.Center;
            btn_close.Dock = DockStyle.Top;
            btn_close.FlatAppearance.BorderSize = 0;
            btn_close.FlatStyle = FlatStyle.Flat;
            btn_close.Location = new Point(1914, 4);
            btn_close.Margin = new Padding(4, 4, 4, 4);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(54, 44);
            btn_close.TabIndex = 3;
            btn_close.UseVisualStyleBackColor = false;
            btn_close.Click += btn_close_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("微软雅黑", 28F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(2, 83, 158);
            label1.Location = new Point(592, 13);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(747, 62);
            label1.TabIndex = 1;
            label1.Text = "特钢事业部高线厂炉前识别系统";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.MouseDown += tableLayoutPanel2_MouseDown;
            label1.MouseMove += tableLayoutPanel2_MouseMove;
            label1.MouseUp += tableLayoutPanel2_MouseUp;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Left;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(4, 11);
            pictureBox1.Margin = new Padding(4, 4, 4, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(552, 67);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.MouseDown += tableLayoutPanel2_MouseDown;
            pictureBox1.MouseMove += tableLayoutPanel2_MouseMove;
            pictureBox1.MouseUp += tableLayoutPanel2_MouseUp;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = SystemColors.ActiveCaption;
            tableLayoutPanel2.ColumnCount = 8;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41.6481056F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.15293241F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56.1487122F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 59F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.Controls.Add(pictureBox1, 0, 0);
            tableLayoutPanel2.Controls.Add(btn_close, 7, 0);
            tableLayoutPanel2.Controls.Add(btn_maximization, 6, 0);
            tableLayoutPanel2.Controls.Add(btn_minimizing, 5, 0);
            tableLayoutPanel2.Controls.Add(label1, 2, 0);
            tableLayoutPanel2.Controls.Add(panel8, 3, 0);
            tableLayoutPanel2.Controls.Add(panel10, 4, 0);
            tableLayoutPanel2.Dock = DockStyle.Top;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(4, 4, 4, 4);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(1972, 89);
            tableLayoutPanel2.TabIndex = 3;
            tableLayoutPanel2.MouseDown += tableLayoutPanel2_MouseDown;
            tableLayoutPanel2.MouseMove += tableLayoutPanel2_MouseMove;
            tableLayoutPanel2.MouseUp += tableLayoutPanel2_MouseUp;
            // 
            // panel8
            // 
            panel8.Dock = DockStyle.Fill;
            panel8.Location = new Point(1347, 4);
            panel8.Margin = new Padding(4, 4, 4, 4);
            panel8.Name = "panel8";
            panel8.Size = new Size(162, 81);
            panel8.TabIndex = 6;
            // 
            // panel10
            // 
            panel10.Controls.Add(labelTime1);
            panel10.Dock = DockStyle.Fill;
            panel10.Location = new Point(1517, 4);
            panel10.Margin = new Padding(4, 4, 4, 4);
            panel10.Name = "panel10";
            panel10.Size = new Size(272, 81);
            panel10.TabIndex = 7;
            // 
            // labelTime1
            // 
            labelTime1.BackColor = Color.Transparent;
            labelTime1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            labelTime1.ForeColor = Color.FromArgb(2, 83, 158);
            labelTime1.Location = new Point(4, 12);
            labelTime1.Margin = new Padding(4, 4, 4, 4);
            labelTime1.Name = "labelTime1";
            labelTime1.Size = new Size(269, 59);
            labelTime1.TabIndex = 1;
            labelTime1.Text = "labelTime1";
            // 
            // panel_main
            // 
            panel_main.Dock = DockStyle.Fill;
            panel_main.Location = new Point(0, 134);
            panel_main.Margin = new Padding(4, 4, 4, 4);
            panel_main.Name = "panel_main";
            panel_main.Size = new Size(1972, 1219);
            panel_main.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackExtend = "";
            button1.BackHover = Color.FromArgb(189, 212, 231);
            button1.Dock = DockStyle.Fill;
            button1.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(0, 0);
            button1.Margin = new Padding(0);
            button1.Name = "button1";
            button1.Size = new Size(246, 45);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.ToggleType = AntdUI.TTypeMini.Primary;
            button1.Type = AntdUI.TTypeMini.Primary;
            button1.Visible = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 8;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.Controls.Add(button8, 7, 0);
            tableLayoutPanel1.Controls.Add(button7, 6, 0);
            tableLayoutPanel1.Controls.Add(button6, 5, 0);
            tableLayoutPanel1.Controls.Add(button5, 4, 0);
            tableLayoutPanel1.Controls.Add(button4, 3, 0);
            tableLayoutPanel1.Controls.Add(button3, 2, 0);
            tableLayoutPanel1.Controls.Add(button2, 1, 0);
            tableLayoutPanel1.Controls.Add(button1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 89);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1972, 45);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // button8
            // 
            button8.BackExtend = "";
            button8.BackHover = Color.FromArgb(189, 212, 231);
            button8.Dock = DockStyle.Fill;
            button8.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button8.Location = new Point(1722, 0);
            button8.Margin = new Padding(0);
            button8.Name = "button8";
            button8.Size = new Size(250, 45);
            button8.TabIndex = 7;
            button8.Text = "button8";
            button8.ToggleType = AntdUI.TTypeMini.Primary;
            button8.Type = AntdUI.TTypeMini.Primary;
            button8.Visible = false;
            // 
            // button7
            // 
            button7.BackExtend = "";
            button7.BackHover = Color.FromArgb(189, 212, 231);
            button7.Dock = DockStyle.Fill;
            button7.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button7.Location = new Point(1476, 0);
            button7.Margin = new Padding(0);
            button7.Name = "button7";
            button7.Size = new Size(246, 45);
            button7.TabIndex = 6;
            button7.Text = "button7";
            button7.ToggleType = AntdUI.TTypeMini.Primary;
            button7.Type = AntdUI.TTypeMini.Primary;
            button7.Visible = false;
            // 
            // button6
            // 
            button6.BackExtend = "";
            button6.BackHover = Color.FromArgb(189, 212, 231);
            button6.Dock = DockStyle.Fill;
            button6.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button6.Location = new Point(1230, 0);
            button6.Margin = new Padding(0);
            button6.Name = "button6";
            button6.Size = new Size(246, 45);
            button6.TabIndex = 5;
            button6.Text = "button6";
            button6.ToggleType = AntdUI.TTypeMini.Primary;
            button6.Type = AntdUI.TTypeMini.Primary;
            button6.Visible = false;
            // 
            // button5
            // 
            button5.BackExtend = "";
            button5.BackHover = Color.FromArgb(189, 212, 231);
            button5.Dock = DockStyle.Fill;
            button5.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button5.Location = new Point(984, 0);
            button5.Margin = new Padding(0);
            button5.Name = "button5";
            button5.Size = new Size(246, 45);
            button5.TabIndex = 4;
            button5.Text = "button5";
            button5.ToggleType = AntdUI.TTypeMini.Primary;
            button5.Type = AntdUI.TTypeMini.Primary;
            button5.Visible = false;
            // 
            // button4
            // 
            button4.BackExtend = "";
            button4.BackHover = Color.FromArgb(189, 212, 231);
            button4.Dock = DockStyle.Fill;
            button4.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button4.Location = new Point(738, 0);
            button4.Margin = new Padding(0);
            button4.Name = "button4";
            button4.Size = new Size(246, 45);
            button4.TabIndex = 3;
            button4.Text = "button4";
            button4.ToggleType = AntdUI.TTypeMini.Primary;
            button4.Type = AntdUI.TTypeMini.Primary;
            button4.Visible = false;
            // 
            // button3
            // 
            button3.BackExtend = "";
            button3.BackHover = Color.FromArgb(189, 212, 231);
            button3.Dock = DockStyle.Fill;
            button3.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button3.Location = new Point(492, 0);
            button3.Margin = new Padding(0);
            button3.Name = "button3";
            button3.Size = new Size(246, 45);
            button3.TabIndex = 2;
            button3.Text = "button3";
            button3.ToggleType = AntdUI.TTypeMini.Primary;
            button3.Type = AntdUI.TTypeMini.Primary;
            button3.Visible = false;
            // 
            // button2
            // 
            button2.BackExtend = "";
            button2.BackHover = Color.FromArgb(189, 212, 231);
            button2.Dock = DockStyle.Fill;
            button2.Font = new Font("Microsoft YaHei UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button2.Location = new Point(246, 0);
            button2.Margin = new Padding(0);
            button2.Name = "button2";
            button2.Size = new Size(246, 45);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.ToggleType = AntdUI.TTypeMini.Primary;
            button2.Type = AntdUI.TTypeMini.Primary;
            button2.Visible = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1972, 1353);
            Controls.Add(panel_main);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(tableLayoutPanel2);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "识别系统";
            WindowState = FormWindowState.Maximized;
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            panel10.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pictureBox1;
        private Label label1;
        private Button btn_minimizing;
        private Button btn_close;
        private Button btn_maximization;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel8;
        private Panel panel10;
        private Panel panel_main;
        private TableLayoutPanel tableLayoutPanel1;
        private AntdUI.LabelTime labelTime1;
        private AntdUI.Button button1;
        private AntdUI.Button button8;
        private AntdUI.Button button7;
        private AntdUI.Button button6;
        private AntdUI.Button button5;
        private AntdUI.Button button4;
        private AntdUI.Button button3;
        private AntdUI.Button button2;
    }
}
