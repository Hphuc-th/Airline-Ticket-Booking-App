namespace Service
{
    partial class TraCuuVeMayBayForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TraCuuVeMayBayForm));
            to_comboBox = new ComboBox();
            flight_comboBox = new ComboBox();
            from_comboBox = new ComboBox();
            bookinglist_Dgv = new DataGridView();
            LookUp_label = new Label();
            delete_Btn = new Button();
            bookingdate_Dtp = new DateTimePicker();
            button8 = new Button();
            filter_panel = new Bunifu.UI.WinForms.BunifuPanel();
            button2 = new Button();
            bunifuCheckBox4 = new Bunifu.UI.WinForms.BunifuCheckBox();
            bunifuCheckBox3 = new Bunifu.UI.WinForms.BunifuCheckBox();
            flightdate_chkBox = new Bunifu.UI.WinForms.BunifuCheckBox();
            bunifuCheckBox2 = new Bunifu.UI.WinForms.BunifuCheckBox();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            textBox10 = new TextBox();
            textBox11 = new TextBox();
            textBox12 = new TextBox();
            textBox13 = new TextBox();
            bookingdate_chkBox = new CheckBox();
            flightdate_Dtp = new DateTimePicker();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)bookinglist_Dgv).BeginInit();
            filter_panel.SuspendLayout();
            SuspendLayout();
            // 
            // to_comboBox
            // 
            to_comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            to_comboBox.FormattingEnabled = true;
            to_comboBox.Location = new Point(14, 584);
            to_comboBox.Margin = new Padding(4);
            to_comboBox.Name = "to_comboBox";
            to_comboBox.Size = new Size(414, 36);
            to_comboBox.TabIndex = 7;
            to_comboBox.TabStop = false;
            to_comboBox.SelectedIndexChanged += to_comboBox_SelectedIndexChanged;
            // 
            // flight_comboBox
            // 
            flight_comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            flight_comboBox.FormattingEnabled = true;
            flight_comboBox.Location = new Point(14, 315);
            flight_comboBox.Margin = new Padding(4);
            flight_comboBox.Name = "flight_comboBox";
            flight_comboBox.Size = new Size(414, 36);
            flight_comboBox.TabIndex = 21;
            flight_comboBox.TabStop = false;
            flight_comboBox.SelectedIndexChanged += flight_comboBox_SelectedIndexChanged;
            // 
            // from_comboBox
            // 
            from_comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            from_comboBox.FormattingEnabled = true;
            from_comboBox.Location = new Point(14, 490);
            from_comboBox.Margin = new Padding(4);
            from_comboBox.Name = "from_comboBox";
            from_comboBox.Size = new Size(414, 36);
            from_comboBox.TabIndex = 22;
            from_comboBox.TabStop = false;
            from_comboBox.SelectedIndexChanged += from_comboBox_SelectedIndexChanged;
            // 
            // bookinglist_Dgv
            // 
            bookinglist_Dgv.AllowUserToAddRows = false;
            bookinglist_Dgv.AllowUserToDeleteRows = false;
            bookinglist_Dgv.AllowUserToResizeColumns = false;
            bookinglist_Dgv.AllowUserToResizeRows = false;
            bookinglist_Dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            bookinglist_Dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            bookinglist_Dgv.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(86, 146, 154);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(86, 146, 154);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            bookinglist_Dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            bookinglist_Dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            bookinglist_Dgv.DefaultCellStyle = dataGridViewCellStyle2;
            bookinglist_Dgv.EnableHeadersVisualStyles = false;
            bookinglist_Dgv.GridColor = Color.White;
            bookinglist_Dgv.Location = new Point(45, 169);
            bookinglist_Dgv.Margin = new Padding(4);
            bookinglist_Dgv.MultiSelect = false;
            bookinglist_Dgv.Name = "bookinglist_Dgv";
            bookinglist_Dgv.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.SteelBlue;
            dataGridViewCellStyle3.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            bookinglist_Dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            bookinglist_Dgv.RowHeadersVisible = false;
            bookinglist_Dgv.RowHeadersWidth = 51;
            bookinglist_Dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            bookinglist_Dgv.Size = new Size(1287, 557);
            bookinglist_Dgv.TabIndex = 23;
            bookinglist_Dgv.TabStop = false;
            // 
            // LookUp_label
            // 
            LookUp_label.AutoSize = true;
            LookUp_label.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LookUp_label.ForeColor = Color.SteelBlue;
            LookUp_label.Location = new Point(45, 42);
            LookUp_label.Margin = new Padding(4, 0, 4, 0);
            LookUp_label.Name = "LookUp_label";
            LookUp_label.Size = new Size(257, 41);
            LookUp_label.TabIndex = 24;
            LookUp_label.Text = "LỊCH SỬ MUA VÉ";
            // 
            // delete_Btn
            // 
            delete_Btn.BackColor = Color.SteelBlue;
            delete_Btn.FlatStyle = FlatStyle.Flat;
            delete_Btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            delete_Btn.ForeColor = Color.White;
            delete_Btn.Location = new Point(1212, 750);
            delete_Btn.Margin = new Padding(4);
            delete_Btn.Name = "delete_Btn";
            delete_Btn.Size = new Size(120, 50);
            delete_Btn.TabIndex = 47;
            delete_Btn.Text = "Hủy Vé";
            delete_Btn.UseVisualStyleBackColor = false;
            delete_Btn.Click += delete_Btn_Click;
            // 
            // bookingdate_Dtp
            // 
            bookingdate_Dtp.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bookingdate_Dtp.Format = DateTimePickerFormat.Short;
            bookingdate_Dtp.Location = new Point(14, 403);
            bookingdate_Dtp.Margin = new Padding(4);
            bookingdate_Dtp.Name = "bookingdate_Dtp";
            bookingdate_Dtp.Size = new Size(414, 34);
            bookingdate_Dtp.TabIndex = 49;
            bookingdate_Dtp.TabStop = false;
            bookingdate_Dtp.ValueChanged += bookingdate_Dtp_ValueChanged;
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 2;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.SteelBlue;
            button8.Location = new Point(1212, 42);
            button8.Margin = new Padding(2);
            button8.Name = "button8";
            button8.Size = new Size(120, 50);
            button8.TabIndex = 69;
            button8.Text = "Quay lại";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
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
            filter_panel.Controls.Add(bookingdate_Dtp);
            filter_panel.Controls.Add(flightdate_chkBox);
            filter_panel.Controls.Add(from_comboBox);
            filter_panel.Controls.Add(bunifuCheckBox2);
            filter_panel.Controls.Add(textBox6);
            filter_panel.Controls.Add(textBox5);
            filter_panel.Controls.Add(to_comboBox);
            filter_panel.Controls.Add(textBox4);
            filter_panel.Controls.Add(textBox3);
            filter_panel.Controls.Add(flight_comboBox);
            filter_panel.Controls.Add(textBox2);
            filter_panel.Controls.Add(textBox1);
            filter_panel.Controls.Add(textBox10);
            filter_panel.Controls.Add(textBox11);
            filter_panel.Controls.Add(textBox12);
            filter_panel.Controls.Add(textBox13);
            filter_panel.ForeColor = Color.White;
            filter_panel.Location = new Point(201, 100);
            filter_panel.Name = "filter_panel";
            filter_panel.ShowBorders = true;
            filter_panel.Size = new Size(442, 711);
            filter_panel.TabIndex = 71;
            filter_panel.Click += filter_panel_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(14, 649);
            button2.Name = "button2";
            button2.Size = new Size(414, 40);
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
            // bunifuCheckBox2
            // 
            bunifuCheckBox2.AllowBindingControlAnimation = true;
            bunifuCheckBox2.AllowBindingControlColorChanges = false;
            bunifuCheckBox2.AllowBindingControlLocation = true;
            bunifuCheckBox2.AllowCheckBoxAnimation = false;
            bunifuCheckBox2.AllowCheckmarkAnimation = true;
            bunifuCheckBox2.AllowOnHoverStates = true;
            bunifuCheckBox2.AutoCheck = true;
            bunifuCheckBox2.BackColor = Color.Transparent;
            bunifuCheckBox2.BackgroundImage = (Image)resources.GetObject("bunifuCheckBox2.BackgroundImage");
            bunifuCheckBox2.BackgroundImageLayout = ImageLayout.Zoom;
            bunifuCheckBox2.BindingControlPosition = Bunifu.UI.WinForms.BunifuCheckBox.BindingControlPositions.Right;
            bunifuCheckBox2.BorderRadius = 12;
            bunifuCheckBox2.Checked = true;
            bunifuCheckBox2.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked;
            bunifuCheckBox2.CustomCheckmarkImage = null;
            bunifuCheckBox2.Location = new Point(11, 49);
            bunifuCheckBox2.MinimumSize = new Size(17, 17);
            bunifuCheckBox2.Name = "bunifuCheckBox2";
            bunifuCheckBox2.OnCheck.BorderColor = Color.DodgerBlue;
            bunifuCheckBox2.OnCheck.BorderRadius = 12;
            bunifuCheckBox2.OnCheck.BorderThickness = 2;
            bunifuCheckBox2.OnCheck.CheckBoxColor = Color.DodgerBlue;
            bunifuCheckBox2.OnCheck.CheckmarkColor = Color.White;
            bunifuCheckBox2.OnCheck.CheckmarkThickness = 2;
            bunifuCheckBox2.OnDisable.BorderColor = Color.LightGray;
            bunifuCheckBox2.OnDisable.BorderRadius = 12;
            bunifuCheckBox2.OnDisable.BorderThickness = 2;
            bunifuCheckBox2.OnDisable.CheckBoxColor = Color.Transparent;
            bunifuCheckBox2.OnDisable.CheckmarkColor = Color.LightGray;
            bunifuCheckBox2.OnDisable.CheckmarkThickness = 2;
            bunifuCheckBox2.OnHoverChecked.BorderColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox2.OnHoverChecked.BorderRadius = 12;
            bunifuCheckBox2.OnHoverChecked.BorderThickness = 2;
            bunifuCheckBox2.OnHoverChecked.CheckBoxColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox2.OnHoverChecked.CheckmarkColor = Color.White;
            bunifuCheckBox2.OnHoverChecked.CheckmarkThickness = 2;
            bunifuCheckBox2.OnHoverUnchecked.BorderColor = Color.FromArgb(105, 181, 255);
            bunifuCheckBox2.OnHoverUnchecked.BorderRadius = 12;
            bunifuCheckBox2.OnHoverUnchecked.BorderThickness = 1;
            bunifuCheckBox2.OnHoverUnchecked.CheckBoxColor = Color.Transparent;
            bunifuCheckBox2.OnUncheck.BorderColor = Color.DarkGray;
            bunifuCheckBox2.OnUncheck.BorderRadius = 12;
            bunifuCheckBox2.OnUncheck.BorderThickness = 1;
            bunifuCheckBox2.OnUncheck.CheckBoxColor = Color.Transparent;
            bunifuCheckBox2.Size = new Size(32, 32);
            bunifuCheckBox2.Style = Bunifu.UI.WinForms.BunifuCheckBox.CheckBoxStyles.Bunifu;
            bunifuCheckBox2.TabIndex = 52;
            bunifuCheckBox2.ThreeState = false;
            bunifuCheckBox2.ToolTipText = null;
            bunifuCheckBox2.CheckedChanged += bunifuCheckBox2_CheckedChanged;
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
            textBox5.Location = new Point(14, 249);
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
            textBox1.Location = new Point(14, 15);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(138, 27);
            textBox1.TabIndex = 46;
            textBox1.TabStop = false;
            textBox1.Text = "Tìm kiếm theo";
            // 
            // textBox10
            // 
            textBox10.BackColor = Color.White;
            textBox10.BorderStyle = BorderStyle.None;
            textBox10.Font = new Font("Segoe UI", 10F);
            textBox10.Location = new Point(11, 280);
            textBox10.Margin = new Padding(4);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(112, 27);
            textBox10.TabIndex = 42;
            textBox10.TabStop = false;
            textBox10.Text = "Chuyến bay:";
            // 
            // textBox11
            // 
            textBox11.BackColor = Color.White;
            textBox11.BorderStyle = BorderStyle.None;
            textBox11.Font = new Font("Segoe UI", 10F);
            textBox11.Location = new Point(14, 455);
            textBox11.Margin = new Padding(4);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(172, 27);
            textBox11.TabIndex = 40;
            textBox11.TabStop = false;
            textBox11.Text = "Sân bay khởi hành:";
            // 
            // textBox12
            // 
            textBox12.BackColor = Color.White;
            textBox12.BorderStyle = BorderStyle.None;
            textBox12.Font = new Font("Segoe UI", 10F);
            textBox12.Location = new Point(14, 368);
            textBox12.Margin = new Padding(4);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(149, 27);
            textBox12.TabIndex = 41;
            textBox12.TabStop = false;
            textBox12.Text = "Ngày khởi hành:";
            // 
            // textBox13
            // 
            textBox13.BackColor = Color.White;
            textBox13.BorderStyle = BorderStyle.None;
            textBox13.Font = new Font("Segoe UI", 10F);
            textBox13.Location = new Point(14, 549);
            textBox13.Margin = new Padding(4);
            textBox13.Name = "textBox13";
            textBox13.Size = new Size(126, 27);
            textBox13.TabIndex = 39;
            textBox13.TabStop = false;
            textBox13.Text = "Sân bay đến:";
            // 
            // bookingdate_chkBox
            // 
            bookingdate_chkBox.AutoSize = true;
            bookingdate_chkBox.Location = new Point(82, 771);
            bookingdate_chkBox.Margin = new Padding(4);
            bookingdate_chkBox.Name = "bookingdate_chkBox";
            bookingdate_chkBox.Size = new Size(22, 21);
            bookingdate_chkBox.TabIndex = 50;
            bookingdate_chkBox.UseVisualStyleBackColor = true;
            bookingdate_chkBox.Visible = false;
            bookingdate_chkBox.CheckedChanged += bookingdate_chkBox_CheckedChanged;
            // 
            // flightdate_Dtp
            // 
            flightdate_Dtp.Checked = false;
            flightdate_Dtp.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            flightdate_Dtp.Format = DateTimePickerFormat.Short;
            flightdate_Dtp.ImeMode = ImeMode.NoControl;
            flightdate_Dtp.Location = new Point(45, 766);
            flightdate_Dtp.Margin = new Padding(4);
            flightdate_Dtp.Name = "flightdate_Dtp";
            flightdate_Dtp.Size = new Size(29, 34);
            flightdate_Dtp.TabIndex = 9;
            flightdate_Dtp.TabStop = false;
            flightdate_Dtp.Visible = false;
            flightdate_Dtp.ValueChanged += flightdate_Dtp_ValueChanged;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(45, 100);
            button1.Name = "button1";
            button1.Size = new Size(132, 44);
            button1.TabIndex = 72;
            button1.Text = "Chọn bộ lọc";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // TraCuuVeMayBayForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1378, 844);
            Controls.Add(button1);
            Controls.Add(filter_panel);
            Controls.Add(button8);
            Controls.Add(bookingdate_chkBox);
            Controls.Add(delete_Btn);
            Controls.Add(LookUp_label);
            Controls.Add(bookinglist_Dgv);
            Controls.Add(flightdate_Dtp);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "TraCuuVeMayBayForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tra cứu vé máy bay";
            Load += TraCuuVeMayBayForm_Load;
            ((System.ComponentModel.ISupportInitialize)bookinglist_Dgv).EndInit();
            filter_panel.ResumeLayout(false);
            filter_panel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox to_comboBox;
        private ComboBox flight_comboBox;
        private ComboBox from_comboBox;
        private DataGridView bookinglist_Dgv;
        private Label LookUp_label;
        //private CheckBox flightdate_chkBox;
        private Button delete_Btn;
        private DateTimePicker bookingdate_Dtp;
        private Button button8;
        private Bunifu.UI.WinForms.BunifuPanel filter_panel;
        private Button button2;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox4;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox3;
        private Bunifu.UI.WinForms.BunifuCheckBox flightdate_chkBox;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox2;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private TextBox textBox10;
        private TextBox textBox11;
        private TextBox textBox12;
        private TextBox textBox13;
        private CheckBox bookingdate_chkBox;
        private DateTimePicker flightdate_Dtp;
        private Button button1;
    }
}