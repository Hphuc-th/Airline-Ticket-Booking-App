namespace Service
{
    partial class TraCuuChuyenBay
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TraCuuChuyenBay));
            flight_comboBox = new ComboBox();
            from_comboBox = new ComboBox();
            textBox16 = new TextBox();
            textBox9 = new TextBox();
            textBox8 = new TextBox();
            textBox7 = new TextBox();
            flightdate_Dtp = new DateTimePicker();
            to_comboBox = new ComboBox();
            LookUp_label = new Label();
            flight_Dgv = new DataGridView();
            button8 = new Button();
            button1 = new Button();
            filter_panel = new Bunifu.UI.WinForms.BunifuPanel();
            button2 = new Button();
            bunifuCheckBox4 = new Bunifu.UI.WinForms.BunifuCheckBox();
            bunifuCheckBox3 = new Bunifu.UI.WinForms.BunifuCheckBox();
            flightdate_chkBox = new Bunifu.UI.WinForms.BunifuCheckBox();
            bunifuCheckBox1 = new Bunifu.UI.WinForms.BunifuCheckBox();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)flight_Dgv).BeginInit();
            filter_panel.SuspendLayout();
            SuspendLayout();
            // 
            // flight_comboBox
            // 
            flight_comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            flight_comboBox.FormattingEnabled = true;
            flight_comboBox.Location = new Point(11, 315);
            flight_comboBox.Margin = new Padding(4);
            flight_comboBox.Name = "flight_comboBox";
            flight_comboBox.Size = new Size(429, 36);
            flight_comboBox.TabIndex = 44;
            flight_comboBox.SelectedIndexChanged += flight_comboBox_SelectedIndexChanged;
            // 
            // from_comboBox
            // 
            from_comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            from_comboBox.FormattingEnabled = true;
            from_comboBox.Location = new Point(14, 490);
            from_comboBox.Margin = new Padding(4);
            from_comboBox.Name = "from_comboBox";
            from_comboBox.Size = new Size(426, 36);
            from_comboBox.TabIndex = 43;
            from_comboBox.SelectedIndexChanged += from_comboBox_SelectedIndexChanged;
            // 
            // textBox16
            // 
            textBox16.BackColor = Color.White;
            textBox16.BorderStyle = BorderStyle.None;
            textBox16.Font = new Font("Segoe UI", 10F);
            textBox16.Location = new Point(11, 280);
            textBox16.Margin = new Padding(4);
            textBox16.Name = "textBox16";
            textBox16.Size = new Size(112, 27);
            textBox16.TabIndex = 42;
            textBox16.TabStop = false;
            textBox16.Text = "Chuyến bay:";
            // 
            // textBox9
            // 
            textBox9.BackColor = Color.White;
            textBox9.BorderStyle = BorderStyle.None;
            textBox9.Font = new Font("Segoe UI", 10F);
            textBox9.Location = new Point(14, 368);
            textBox9.Margin = new Padding(4);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(149, 27);
            textBox9.TabIndex = 41;
            textBox9.TabStop = false;
            textBox9.Text = "Ngày khởi hành:";
            // 
            // textBox8
            // 
            textBox8.BackColor = Color.White;
            textBox8.BorderStyle = BorderStyle.None;
            textBox8.Font = new Font("Segoe UI", 10F);
            textBox8.Location = new Point(14, 455);
            textBox8.Margin = new Padding(4);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(172, 27);
            textBox8.TabIndex = 40;
            textBox8.TabStop = false;
            textBox8.Text = "Sân bay khởi hành:";
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.White;
            textBox7.BorderStyle = BorderStyle.None;
            textBox7.Font = new Font("Segoe UI", 10F);
            textBox7.Location = new Point(14, 549);
            textBox7.Margin = new Padding(4);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(126, 27);
            textBox7.TabIndex = 39;
            textBox7.TabStop = false;
            textBox7.Text = "Sân bay đến:";
            // 
            // flightdate_Dtp
            // 
            flightdate_Dtp.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            flightdate_Dtp.Format = DateTimePickerFormat.Short;
            flightdate_Dtp.Location = new Point(14, 403);
            flightdate_Dtp.Margin = new Padding(4);
            flightdate_Dtp.Name = "flightdate_Dtp";
            flightdate_Dtp.Size = new Size(426, 34);
            flightdate_Dtp.TabIndex = 38;
            flightdate_Dtp.ValueChanged += flightdate_Dtp_ValueChanged;
            // 
            // to_comboBox
            // 
            to_comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            to_comboBox.FormattingEnabled = true;
            to_comboBox.Location = new Point(14, 584);
            to_comboBox.Margin = new Padding(4);
            to_comboBox.Name = "to_comboBox";
            to_comboBox.Size = new Size(426, 36);
            to_comboBox.TabIndex = 37;
            to_comboBox.SelectedIndexChanged += to_comboBox_SelectedIndexChanged;
            // 
            // LookUp_label
            // 
            LookUp_label.AutoSize = true;
            LookUp_label.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LookUp_label.ForeColor = Color.SteelBlue;
            LookUp_label.Location = new Point(49, 47);
            LookUp_label.Margin = new Padding(4, 0, 4, 0);
            LookUp_label.Name = "LookUp_label";
            LookUp_label.Size = new Size(390, 41);
            LookUp_label.TabIndex = 36;
            LookUp_label.Text = "DANH SÁCH CHUYẾN BAY";
            // 
            // flight_Dgv
            // 
            flight_Dgv.AllowUserToAddRows = false;
            flight_Dgv.AllowUserToDeleteRows = false;
            flight_Dgv.AllowUserToResizeColumns = false;
            flight_Dgv.AllowUserToResizeRows = false;
            flight_Dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            flight_Dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            flight_Dgv.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            flight_Dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            flight_Dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            flight_Dgv.DefaultCellStyle = dataGridViewCellStyle2;
            flight_Dgv.EnableHeadersVisualStyles = false;
            flight_Dgv.GridColor = Color.SteelBlue;
            flight_Dgv.Location = new Point(49, 176);
            flight_Dgv.Margin = new Padding(4);
            flight_Dgv.MultiSelect = false;
            flight_Dgv.Name = "flight_Dgv";
            flight_Dgv.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            flight_Dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            flight_Dgv.RowHeadersWidth = 51;
            flight_Dgv.RowTemplate.Height = 29;
            flight_Dgv.Size = new Size(1279, 623);
            flight_Dgv.TabIndex = 35;
            flight_Dgv.TabStop = false;
            flight_Dgv.CellContentClick += flight_Dgv_CellContentClick;
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 2;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.SteelBlue;
            button8.Location = new Point(1203, 47);
            button8.Name = "button8";
            button8.Size = new Size(125, 50);
            button8.TabIndex = 68;
            button8.Text = "Quay lại";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(49, 104);
            button1.Name = "button1";
            button1.Size = new Size(132, 44);
            button1.TabIndex = 69;
            button1.Text = "Chọn bộ lọc";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // filter_panel
            // 
            filter_panel.BackgroundColor = Color.Transparent;
            filter_panel.BackgroundImage = (Image)resources.GetObject("filter_panel.BackgroundImage");
            filter_panel.BackgroundImageLayout = ImageLayout.Stretch;
            filter_panel.BorderColor = Color.WhiteSmoke;
            filter_panel.BorderRadius = 10;
            filter_panel.BorderThickness = 2;
            filter_panel.Controls.Add(button2);
            filter_panel.Controls.Add(bunifuCheckBox4);
            filter_panel.Controls.Add(bunifuCheckBox3);
            filter_panel.Controls.Add(flightdate_chkBox);
            filter_panel.Controls.Add(bunifuCheckBox1);
            filter_panel.Controls.Add(textBox6);
            filter_panel.Controls.Add(textBox5);
            filter_panel.Controls.Add(textBox4);
            filter_panel.Controls.Add(textBox3);
            filter_panel.Controls.Add(textBox2);
            filter_panel.Controls.Add(textBox1);
            filter_panel.Controls.Add(textBox16);
            filter_panel.Controls.Add(flight_comboBox);
            filter_panel.Controls.Add(textBox8);
            filter_panel.Controls.Add(from_comboBox);
            filter_panel.Controls.Add(to_comboBox);
            filter_panel.Controls.Add(flightdate_Dtp);
            filter_panel.Controls.Add(textBox9);
            filter_panel.Controls.Add(textBox7);
            filter_panel.ForeColor = Color.White;
            filter_panel.Location = new Point(223, 104);
            filter_panel.Name = "filter_panel";
            filter_panel.ShowBorders = true;
            filter_panel.Size = new Size(453, 44);
            filter_panel.TabIndex = 70;
            filter_panel.Click += bunifuPanel1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(14, 645);
            button2.Name = "button2";
            button2.Size = new Size(426, 40);
            button2.TabIndex = 56;
            button2.Text = "Đóng";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // bunifuCheckBox4
            // 
            bunifuCheckBox4.AllowBindingControlAnimation = true;
            bunifuCheckBox4.AllowBindingControlColorChanges = false;
            bunifuCheckBox4.AllowBindingControlLocation = true;
            bunifuCheckBox4.AllowCheckBoxAnimation = false;
            bunifuCheckBox4.AllowCheckmarkAnimation = true;
            bunifuCheckBox4.AllowOnHoverStates = true;
            bunifuCheckBox4.AutoCheck = true;
            bunifuCheckBox4.BackColor = Color.Transparent;
            bunifuCheckBox4.BackgroundImage = (Image)resources.GetObject("bunifuCheckBox4.BackgroundImage");
            bunifuCheckBox4.BackgroundImageLayout = ImageLayout.Zoom;
            bunifuCheckBox4.BindingControlPosition = Bunifu.UI.WinForms.BunifuCheckBox.BindingControlPositions.Right;
            bunifuCheckBox4.BorderRadius = 12;
            bunifuCheckBox4.Checked = true;
            bunifuCheckBox4.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked;
            bunifuCheckBox4.CustomCheckmarkImage = null;
            bunifuCheckBox4.Location = new Point(11, 163);
            bunifuCheckBox4.MinimumSize = new Size(17, 17);
            bunifuCheckBox4.Name = "bunifuCheckBox4";
            bunifuCheckBox4.OnCheck.BorderColor = Color.DodgerBlue;
            bunifuCheckBox4.OnCheck.BorderRadius = 12;
            bunifuCheckBox4.OnCheck.BorderThickness = 2;
            bunifuCheckBox4.OnCheck.CheckBoxColor = Color.DodgerBlue;
            bunifuCheckBox4.OnCheck.CheckmarkColor = Color.White;
            bunifuCheckBox4.OnCheck.CheckmarkThickness = 2;
            bunifuCheckBox4.OnDisable.BorderColor = Color.LightGray;
            bunifuCheckBox4.OnDisable.BorderRadius = 12;
            bunifuCheckBox4.OnDisable.BorderThickness = 2;
            bunifuCheckBox4.OnDisable.CheckBoxColor = Color.Transparent;
            bunifuCheckBox4.OnDisable.CheckmarkColor = Color.LightGray;
            bunifuCheckBox4.OnDisable.CheckmarkThickness = 2;
            bunifuCheckBox4.OnHoverChecked.BorderColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox4.OnHoverChecked.BorderRadius = 12;
            bunifuCheckBox4.OnHoverChecked.BorderThickness = 2;
            bunifuCheckBox4.OnHoverChecked.CheckBoxColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox4.OnHoverChecked.CheckmarkColor = Color.White;
            bunifuCheckBox4.OnHoverChecked.CheckmarkThickness = 2;
            bunifuCheckBox4.OnHoverUnchecked.BorderColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox4.OnHoverUnchecked.BorderRadius = 12;
            bunifuCheckBox4.OnHoverUnchecked.BorderThickness = 1;
            bunifuCheckBox4.OnHoverUnchecked.CheckBoxColor = Color.Transparent;
            bunifuCheckBox4.OnUncheck.BorderColor = Color.DarkGray;
            bunifuCheckBox4.OnUncheck.BorderRadius = 12;
            bunifuCheckBox4.OnUncheck.BorderThickness = 1;
            bunifuCheckBox4.OnUncheck.CheckBoxColor = Color.Transparent;
            bunifuCheckBox4.Size = new Size(32, 32);
            bunifuCheckBox4.Style = Bunifu.UI.WinForms.BunifuCheckBox.CheckBoxStyles.Bunifu;
            bunifuCheckBox4.TabIndex = 55;
            bunifuCheckBox4.ThreeState = false;
            bunifuCheckBox4.ToolTipText = null;
            bunifuCheckBox4.CheckedChanged += bunifuCheckBox4_CheckedChanged;
            // 
            // bunifuCheckBox3
            // 
            bunifuCheckBox3.AllowBindingControlAnimation = true;
            bunifuCheckBox3.AllowBindingControlColorChanges = false;
            bunifuCheckBox3.AllowBindingControlLocation = true;
            bunifuCheckBox3.AllowCheckBoxAnimation = false;
            bunifuCheckBox3.AllowCheckmarkAnimation = true;
            bunifuCheckBox3.AllowOnHoverStates = true;
            bunifuCheckBox3.AutoCheck = true;
            bunifuCheckBox3.BackColor = Color.Transparent;
            bunifuCheckBox3.BackgroundImage = (Image)resources.GetObject("bunifuCheckBox3.BackgroundImage");
            bunifuCheckBox3.BackgroundImageLayout = ImageLayout.Zoom;
            bunifuCheckBox3.BindingControlPosition = Bunifu.UI.WinForms.BunifuCheckBox.BindingControlPositions.Right;
            bunifuCheckBox3.BorderRadius = 12;
            bunifuCheckBox3.Checked = true;
            bunifuCheckBox3.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked;
            bunifuCheckBox3.CustomCheckmarkImage = null;
            bunifuCheckBox3.Location = new Point(11, 125);
            bunifuCheckBox3.MinimumSize = new Size(17, 17);
            bunifuCheckBox3.Name = "bunifuCheckBox3";
            bunifuCheckBox3.OnCheck.BorderColor = Color.DodgerBlue;
            bunifuCheckBox3.OnCheck.BorderRadius = 12;
            bunifuCheckBox3.OnCheck.BorderThickness = 2;
            bunifuCheckBox3.OnCheck.CheckBoxColor = Color.DodgerBlue;
            bunifuCheckBox3.OnCheck.CheckmarkColor = Color.White;
            bunifuCheckBox3.OnCheck.CheckmarkThickness = 2;
            bunifuCheckBox3.OnDisable.BorderColor = Color.LightGray;
            bunifuCheckBox3.OnDisable.BorderRadius = 12;
            bunifuCheckBox3.OnDisable.BorderThickness = 2;
            bunifuCheckBox3.OnDisable.CheckBoxColor = Color.Transparent;
            bunifuCheckBox3.OnDisable.CheckmarkColor = Color.LightGray;
            bunifuCheckBox3.OnDisable.CheckmarkThickness = 2;
            bunifuCheckBox3.OnHoverChecked.BorderColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox3.OnHoverChecked.BorderRadius = 12;
            bunifuCheckBox3.OnHoverChecked.BorderThickness = 2;
            bunifuCheckBox3.OnHoverChecked.CheckBoxColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox3.OnHoverChecked.CheckmarkColor = Color.White;
            bunifuCheckBox3.OnHoverChecked.CheckmarkThickness = 2;
            bunifuCheckBox3.OnHoverUnchecked.BorderColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox3.OnHoverUnchecked.BorderRadius = 12;
            bunifuCheckBox3.OnHoverUnchecked.BorderThickness = 1;
            bunifuCheckBox3.OnHoverUnchecked.CheckBoxColor = Color.Transparent;
            bunifuCheckBox3.OnUncheck.BorderColor = Color.DarkGray;
            bunifuCheckBox3.OnUncheck.BorderRadius = 12;
            bunifuCheckBox3.OnUncheck.BorderThickness = 1;
            bunifuCheckBox3.OnUncheck.CheckBoxColor = Color.Transparent;
            bunifuCheckBox3.Size = new Size(32, 32);
            bunifuCheckBox3.Style = Bunifu.UI.WinForms.BunifuCheckBox.CheckBoxStyles.Bunifu;
            bunifuCheckBox3.TabIndex = 54;
            bunifuCheckBox3.ThreeState = false;
            bunifuCheckBox3.ToolTipText = null;
            bunifuCheckBox3.CheckedChanged += bunifuCheckBox3_CheckedChanged;
            // 
            // flightdate_chkBox
            // 
            flightdate_chkBox.AllowBindingControlAnimation = true;
            flightdate_chkBox.AllowBindingControlColorChanges = false;
            flightdate_chkBox.AllowBindingControlLocation = true;
            flightdate_chkBox.AllowCheckBoxAnimation = false;
            flightdate_chkBox.AllowCheckmarkAnimation = true;
            flightdate_chkBox.AllowOnHoverStates = true;
            flightdate_chkBox.AutoCheck = true;
            flightdate_chkBox.BackColor = Color.Transparent;
            flightdate_chkBox.BackgroundImage = (Image)resources.GetObject("flightdate_chkBox.BackgroundImage");
            flightdate_chkBox.BackgroundImageLayout = ImageLayout.Zoom;
            flightdate_chkBox.BindingControlPosition = Bunifu.UI.WinForms.BunifuCheckBox.BindingControlPositions.Right;
            flightdate_chkBox.BorderRadius = 12;
            flightdate_chkBox.Checked = true;
            flightdate_chkBox.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked;
            flightdate_chkBox.CustomCheckmarkImage = null;
            flightdate_chkBox.Location = new Point(11, 87);
            flightdate_chkBox.MinimumSize = new Size(17, 17);
            flightdate_chkBox.Name = "flightdate_chkBox";
            flightdate_chkBox.OnCheck.BorderColor = Color.DodgerBlue;
            flightdate_chkBox.OnCheck.BorderRadius = 12;
            flightdate_chkBox.OnCheck.BorderThickness = 2;
            flightdate_chkBox.OnCheck.CheckBoxColor = Color.DodgerBlue;
            flightdate_chkBox.OnCheck.CheckmarkColor = Color.White;
            flightdate_chkBox.OnCheck.CheckmarkThickness = 2;
            flightdate_chkBox.OnDisable.BorderColor = Color.LightGray;
            flightdate_chkBox.OnDisable.BorderRadius = 12;
            flightdate_chkBox.OnDisable.BorderThickness = 2;
            flightdate_chkBox.OnDisable.CheckBoxColor = Color.Transparent;
            flightdate_chkBox.OnDisable.CheckmarkColor = Color.LightGray;
            flightdate_chkBox.OnDisable.CheckmarkThickness = 2;
            flightdate_chkBox.OnHoverChecked.BorderColor = Color.FromArgb(105, 181, 255);
            flightdate_chkBox.OnHoverChecked.BorderRadius = 12;
            flightdate_chkBox.OnHoverChecked.BorderThickness = 2;
            flightdate_chkBox.OnHoverChecked.CheckBoxColor = Color.FromArgb(105, 181, 255);
            flightdate_chkBox.OnHoverChecked.CheckmarkColor = Color.White;
            flightdate_chkBox.OnHoverChecked.CheckmarkThickness = 2;
            flightdate_chkBox.OnHoverUnchecked.BorderColor = Color.FromArgb(105, 181, 255);
            flightdate_chkBox.OnHoverUnchecked.BorderRadius = 12;
            flightdate_chkBox.OnHoverUnchecked.BorderThickness = 1;
            flightdate_chkBox.OnHoverUnchecked.CheckBoxColor = Color.Transparent;
            flightdate_chkBox.OnUncheck.BorderColor = Color.DarkGray;
            flightdate_chkBox.OnUncheck.BorderRadius = 12;
            flightdate_chkBox.OnUncheck.BorderThickness = 1;
            flightdate_chkBox.OnUncheck.CheckBoxColor = Color.Transparent;
            flightdate_chkBox.Size = new Size(32, 32);
            flightdate_chkBox.Style = Bunifu.UI.WinForms.BunifuCheckBox.CheckBoxStyles.Bunifu;
            flightdate_chkBox.TabIndex = 53;
            flightdate_chkBox.ThreeState = false;
            flightdate_chkBox.ToolTipText = null;
            flightdate_chkBox.CheckedChanged += flightdate_chkBox_CheckedChanged;
            // 
            // bunifuCheckBox1
            // 
            bunifuCheckBox1.AllowBindingControlAnimation = true;
            bunifuCheckBox1.AllowBindingControlColorChanges = false;
            bunifuCheckBox1.AllowBindingControlLocation = true;
            bunifuCheckBox1.AllowCheckBoxAnimation = false;
            bunifuCheckBox1.AllowCheckmarkAnimation = true;
            bunifuCheckBox1.AllowOnHoverStates = true;
            bunifuCheckBox1.AutoCheck = true;
            bunifuCheckBox1.BackColor = Color.Transparent;
            bunifuCheckBox1.BackgroundImage = (Image)resources.GetObject("bunifuCheckBox1.BackgroundImage");
            bunifuCheckBox1.BackgroundImageLayout = ImageLayout.Zoom;
            bunifuCheckBox1.BindingControlPosition = Bunifu.UI.WinForms.BunifuCheckBox.BindingControlPositions.Right;
            bunifuCheckBox1.BorderRadius = 12;
            bunifuCheckBox1.Checked = true;
            bunifuCheckBox1.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked;
            bunifuCheckBox1.CustomCheckmarkImage = null;
            bunifuCheckBox1.Location = new Point(11, 49);
            bunifuCheckBox1.MinimumSize = new Size(17, 17);
            bunifuCheckBox1.Name = "bunifuCheckBox1";
            bunifuCheckBox1.OnCheck.BorderColor = Color.DodgerBlue;
            bunifuCheckBox1.OnCheck.BorderRadius = 12;
            bunifuCheckBox1.OnCheck.BorderThickness = 2;
            bunifuCheckBox1.OnCheck.CheckBoxColor = Color.DodgerBlue;
            bunifuCheckBox1.OnCheck.CheckmarkColor = Color.White;
            bunifuCheckBox1.OnCheck.CheckmarkThickness = 2;
            bunifuCheckBox1.OnDisable.BorderColor = Color.LightGray;
            bunifuCheckBox1.OnDisable.BorderRadius = 12;
            bunifuCheckBox1.OnDisable.BorderThickness = 2;
            bunifuCheckBox1.OnDisable.CheckBoxColor = Color.Transparent;
            bunifuCheckBox1.OnDisable.CheckmarkColor = Color.LightGray;
            bunifuCheckBox1.OnDisable.CheckmarkThickness = 2;
            bunifuCheckBox1.OnHoverChecked.BorderColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox1.OnHoverChecked.BorderRadius = 12;
            bunifuCheckBox1.OnHoverChecked.BorderThickness = 2;
            bunifuCheckBox1.OnHoverChecked.CheckBoxColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox1.OnHoverChecked.CheckmarkColor = Color.White;
            bunifuCheckBox1.OnHoverChecked.CheckmarkThickness = 2;
            bunifuCheckBox1.OnHoverUnchecked.BorderColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox1.OnHoverUnchecked.BorderRadius = 12;
            bunifuCheckBox1.OnHoverUnchecked.BorderThickness = 1;
            bunifuCheckBox1.OnHoverUnchecked.CheckBoxColor = Color.Transparent;
            bunifuCheckBox1.OnUncheck.BorderColor = Color.DarkGray;
            bunifuCheckBox1.OnUncheck.BorderRadius = 12;
            bunifuCheckBox1.OnUncheck.BorderThickness = 1;
            bunifuCheckBox1.OnUncheck.CheckBoxColor = Color.Transparent;
            bunifuCheckBox1.Size = new Size(32, 32);
            bunifuCheckBox1.Style = Bunifu.UI.WinForms.BunifuCheckBox.CheckBoxStyles.Bunifu;
            bunifuCheckBox1.TabIndex = 52;
            bunifuCheckBox1.ThreeState = false;
            bunifuCheckBox1.ToolTipText = null;
            bunifuCheckBox1.CheckedChanged += bunifuCheckBox1_CheckedChanged;
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.White;
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Font = new Font("Segoe UI", 10F);
            textBox6.Location = new Point(50, 55);
            textBox6.Margin = new Padding(4);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(159, 27);
            textBox6.TabIndex = 51;
            textBox6.TabStop = false;
            textBox6.Text = "Tất cả chuyến bay";
            // 
            // textBox5
            // 
            textBox5.Anchor = AnchorStyles.Left;
            textBox5.BackColor = Color.White;
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox5.ForeColor = Color.SteelBlue;
            textBox5.Location = new Point(11, -94);
            textBox5.Margin = new Padding(4);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(227, 27);
            textBox5.TabIndex = 50;
            textBox5.TabStop = false;
            textBox5.Text = "Nhập thông tin tìm kiếm";
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Font = new Font("Segoe UI", 10F);
            textBox4.Location = new Point(50, 90);
            textBox4.Margin = new Padding(4);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(149, 27);
            textBox4.TabIndex = 49;
            textBox4.TabStop = false;
            textBox4.Text = "Ngày khởi hành:";
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI", 10F);
            textBox3.Location = new Point(50, 163);
            textBox3.Margin = new Padding(4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(126, 27);
            textBox3.TabIndex = 48;
            textBox3.TabStop = false;
            textBox3.Text = "Sân bay đến:";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(50, 125);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(172, 27);
            textBox2.TabIndex = 47;
            textBox2.TabStop = false;
            textBox2.Text = "Sân bay khởi hành:";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Left;
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.SteelBlue;
            textBox1.Location = new Point(14, -324);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(138, 27);
            textBox1.TabIndex = 46;
            textBox1.TabStop = false;
            textBox1.Text = "Tìm kiếm theo";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // TraCuuChuyenBay
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1378, 844);
            Controls.Add(filter_panel);
            Controls.Add(button1);
            Controls.Add(button8);
            Controls.Add(LookUp_label);
            Controls.Add(flight_Dgv);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "TraCuuChuyenBay";
            Text = "Tra cứu chuyến bay";
            ((System.ComponentModel.ISupportInitialize)flight_Dgv).EndInit();
            filter_panel.ResumeLayout(false);
            filter_panel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox ChuyenBay_comboBox;
        private ComboBox SanBayDi_comboBox;
        private TextBox textBox16;
        private TextBox textBox9;
        private TextBox textBox8;
        private TextBox textBox7;
        private DateTimePicker NgayBay_datetime;
        private ComboBox SanBayDen_comboBox;
        private Label label1;
        private DataGridView FullInfo;
        private CheckBox NgayBay_chkBox;
        private ComboBox flight_comboBox;
        private ComboBox from_comboBox;
        private DateTimePicker flightdate_Dtp;
        private ComboBox to_comboBox;
        private Label LookUp_label;
        //private CheckBox flightdate_chkBox;
        private DataGridView flight_Dgv;
        private Button button8;
        private Button button1;
        private Bunifu.UI.WinForms.BunifuPanel filter_panel;
        private TextBox textBox1;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox4;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox3;
        private Bunifu.UI.WinForms.BunifuCheckBox flightdate_chkBox;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox1;
        private TextBox textBox6;
        private Button button2;
    }
}