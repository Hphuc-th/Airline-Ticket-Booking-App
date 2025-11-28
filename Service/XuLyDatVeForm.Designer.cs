namespace Service
{
    partial class XuLyDatVeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XuLyDatVeForm));
            bookingdate_Dtp = new DateTimePicker();
            BookingDate_txtBox = new TextBox();
            LookUp_label = new Label();
            bookinglist_Dgv = new DataGridView();
            from_comboBox = new ComboBox();
            flight_comboBox = new ComboBox();
            flightdate_Dtp = new DateTimePicker();
            to_comboBox = new ComboBox();
            confirm_DatVe_Btn = new Button();
            button8 = new Button();
            textBox1 = new TextBox();
            flightdate_chkBox = new Bunifu.UI.WinForms.BunifuCheckBox();
            bookingdate_chkBox = new Bunifu.UI.WinForms.BunifuCheckBox();
            filter_panel = new Bunifu.UI.WinForms.BunifuPanel();
            textBox8 = new TextBox();
            textBox7 = new TextBox();
            textBox5 = new TextBox();
            button2 = new Button();
            bunifuCheckBox4 = new Bunifu.UI.WinForms.BunifuCheckBox();
            bunifuCheckBox3 = new Bunifu.UI.WinForms.BunifuCheckBox();
            bunifuCheckBox2 = new Bunifu.UI.WinForms.BunifuCheckBox();
            textBox6 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox11 = new TextBox();
            textBox12 = new TextBox();
            textBox13 = new TextBox();
            textBox14 = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)bookinglist_Dgv).BeginInit();
            filter_panel.SuspendLayout();
            SuspendLayout();
            // 
            // bookingdate_Dtp
            // 
            bookingdate_Dtp.Font = new Font("Segoe UI", 10F);
            bookingdate_Dtp.Format = DateTimePickerFormat.Short;
            bookingdate_Dtp.Location = new Point(14, 480);
            bookingdate_Dtp.Margin = new Padding(4);
            bookingdate_Dtp.Name = "bookingdate_Dtp";
            bookingdate_Dtp.Size = new Size(414, 34);
            bookingdate_Dtp.TabIndex = 64;
            bookingdate_Dtp.TabStop = false;
            bookingdate_Dtp.ValueChanged += bookingdate_Dtp_ValueChanged;
            // 
            // BookingDate_txtBox
            // 
            BookingDate_txtBox.BackColor = Color.White;
            BookingDate_txtBox.BorderStyle = BorderStyle.None;
            BookingDate_txtBox.Font = new Font("Segoe UI", 10F);
            BookingDate_txtBox.Location = new Point(50, 128);
            BookingDate_txtBox.Margin = new Padding(4);
            BookingDate_txtBox.Name = "BookingDate_txtBox";
            BookingDate_txtBox.Size = new Size(115, 27);
            BookingDate_txtBox.TabIndex = 63;
            BookingDate_txtBox.TabStop = false;
            BookingDate_txtBox.Text = "Ngày đặt vé:";
            // 
            // LookUp_label
            // 
            LookUp_label.AutoSize = true;
            LookUp_label.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LookUp_label.ForeColor = Color.SteelBlue;
            LookUp_label.Location = new Point(50, 46);
            LookUp_label.Margin = new Padding(4, 0, 4, 0);
            LookUp_label.Name = "LookUp_label";
            LookUp_label.Size = new Size(406, 41);
            LookUp_label.TabIndex = 60;
            LookUp_label.Text = "DANH SÁCH PHIẾU ĐẶT VÉ";
            LookUp_label.Click += LookUp_label_Click;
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
            dataGridViewCellStyle1.ForeColor = Color.SteelBlue;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.SelectionForeColor = Color.SteelBlue;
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
            bookinglist_Dgv.Location = new Point(62, 171);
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
            bookinglist_Dgv.Size = new Size(1260, 550);
            bookinglist_Dgv.TabIndex = 59;
            bookinglist_Dgv.TabStop = false;
            bookinglist_Dgv.CellContentClick += bookinglist_Dgv_CellContentClick;
            // 
            // from_comboBox
            // 
            from_comboBox.Font = new Font("Segoe UI", 10F);
            from_comboBox.FormattingEnabled = true;
            from_comboBox.Location = new Point(14, 557);
            from_comboBox.Margin = new Padding(4);
            from_comboBox.Name = "from_comboBox";
            from_comboBox.Size = new Size(414, 36);
            from_comboBox.TabIndex = 58;
            from_comboBox.TabStop = false;
            from_comboBox.SelectedIndexChanged += from_comboBox_SelectedIndexChanged;
            // 
            // flight_comboBox
            // 
            flight_comboBox.Font = new Font("Segoe UI", 10F);
            flight_comboBox.FormattingEnabled = true;
            flight_comboBox.Location = new Point(14, 324);
            flight_comboBox.Margin = new Padding(4);
            flight_comboBox.Name = "flight_comboBox";
            flight_comboBox.Size = new Size(414, 36);
            flight_comboBox.TabIndex = 57;
            flight_comboBox.TabStop = false;
            flight_comboBox.SelectedIndexChanged += flight_comboBox_SelectedIndexChanged;
            // 
            // flightdate_Dtp
            // 
            flightdate_Dtp.Font = new Font("Segoe UI", 10F);
            flightdate_Dtp.Format = DateTimePickerFormat.Short;
            flightdate_Dtp.Location = new Point(14, 403);
            flightdate_Dtp.Margin = new Padding(4);
            flightdate_Dtp.Name = "flightdate_Dtp";
            flightdate_Dtp.Size = new Size(414, 34);
            flightdate_Dtp.TabIndex = 52;
            flightdate_Dtp.TabStop = false;
            flightdate_Dtp.ValueChanged += flightdate_Dtp_ValueChanged;
            // 
            // to_comboBox
            // 
            to_comboBox.Font = new Font("Segoe UI", 10F);
            to_comboBox.FormattingEnabled = true;
            to_comboBox.Location = new Point(14, 636);
            to_comboBox.Margin = new Padding(4);
            to_comboBox.Name = "to_comboBox";
            to_comboBox.Size = new Size(414, 36);
            to_comboBox.TabIndex = 51;
            to_comboBox.TabStop = false;
            to_comboBox.SelectedIndexChanged += to_comboBox_SelectedIndexChanged;
            // 
            // confirm_DatVe_Btn
            // 
            confirm_DatVe_Btn.BackColor = Color.SteelBlue;
            confirm_DatVe_Btn.FlatAppearance.BorderSize = 0;
            confirm_DatVe_Btn.FlatStyle = FlatStyle.Flat;
            confirm_DatVe_Btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            confirm_DatVe_Btn.ForeColor = Color.White;
            confirm_DatVe_Btn.Location = new Point(1202, 748);
            confirm_DatVe_Btn.Margin = new Padding(4);
            confirm_DatVe_Btn.Name = "confirm_DatVe_Btn";
            confirm_DatVe_Btn.Size = new Size(120, 50);
            confirm_DatVe_Btn.TabIndex = 66;
            confirm_DatVe_Btn.Text = "Xác nhận";
            confirm_DatVe_Btn.UseVisualStyleBackColor = false;
            confirm_DatVe_Btn.Click += buttonConfirmDatVe_Click;
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 2;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.SteelBlue;
            button8.Location = new Point(1202, 37);
            button8.Name = "button8";
            button8.Size = new Size(120, 50);
            button8.TabIndex = 68;
            button8.Text = "Quay lại";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.SteelBlue;
            textBox1.Location = new Point(62, 106);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(336, 32);
            textBox1.TabIndex = 69;
            textBox1.TabStop = false;
            textBox1.Text = "Danh sách phiếu đặt vé online";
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
            flightdate_chkBox.Location = new Point(11, 90);
            flightdate_chkBox.MinimumSize = new Size(17, 17);
            flightdate_chkBox.Name = "flightdate_chkBox";
            flightdate_chkBox.OnCheck.BorderColor = Color.SteelBlue;
            flightdate_chkBox.OnCheck.BorderRadius = 12;
            flightdate_chkBox.OnCheck.BorderThickness = 2;
            flightdate_chkBox.OnCheck.CheckBoxColor = Color.SteelBlue;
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
            flightdate_chkBox.TabIndex = 70;
            flightdate_chkBox.ThreeState = false;
            flightdate_chkBox.ToolTipText = null;
            flightdate_chkBox.CheckedChanged += flightdate_chkBox_CheckedChanged;
            // 
            // bookingdate_chkBox
            // 
            bookingdate_chkBox.AllowBindingControlAnimation = true;
            bookingdate_chkBox.AllowBindingControlColorChanges = false;
            bookingdate_chkBox.AllowBindingControlLocation = true;
            bookingdate_chkBox.AllowCheckBoxAnimation = false;
            bookingdate_chkBox.AllowCheckmarkAnimation = true;
            bookingdate_chkBox.AllowOnHoverStates = true;
            bookingdate_chkBox.AutoCheck = true;
            bookingdate_chkBox.BackColor = Color.Transparent;
            bookingdate_chkBox.BackgroundImage = (Image)resources.GetObject("bookingdate_chkBox.BackgroundImage");
            bookingdate_chkBox.BackgroundImageLayout = ImageLayout.Zoom;
            bookingdate_chkBox.BindingControlPosition = Bunifu.UI.WinForms.BunifuCheckBox.BindingControlPositions.Right;
            bookingdate_chkBox.BorderRadius = 12;
            bookingdate_chkBox.Checked = true;
            bookingdate_chkBox.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked;
            bookingdate_chkBox.CustomCheckmarkImage = null;
            bookingdate_chkBox.Location = new Point(11, 128);
            bookingdate_chkBox.MinimumSize = new Size(17, 17);
            bookingdate_chkBox.Name = "bookingdate_chkBox";
            bookingdate_chkBox.OnCheck.BorderColor = Color.SteelBlue;
            bookingdate_chkBox.OnCheck.BorderRadius = 12;
            bookingdate_chkBox.OnCheck.BorderThickness = 2;
            bookingdate_chkBox.OnCheck.CheckBoxColor = Color.SteelBlue;
            bookingdate_chkBox.OnCheck.CheckmarkColor = Color.White;
            bookingdate_chkBox.OnCheck.CheckmarkThickness = 2;
            bookingdate_chkBox.OnDisable.BorderColor = Color.LightGray;
            bookingdate_chkBox.OnDisable.BorderRadius = 12;
            bookingdate_chkBox.OnDisable.BorderThickness = 2;
            bookingdate_chkBox.OnDisable.CheckBoxColor = Color.Transparent;
            bookingdate_chkBox.OnDisable.CheckmarkColor = Color.LightGray;
            bookingdate_chkBox.OnDisable.CheckmarkThickness = 2;
            bookingdate_chkBox.OnHoverChecked.BorderColor = Color.FromArgb(105, 181, 255);
            bookingdate_chkBox.OnHoverChecked.BorderRadius = 12;
            bookingdate_chkBox.OnHoverChecked.BorderThickness = 2;
            bookingdate_chkBox.OnHoverChecked.CheckBoxColor = Color.FromArgb(105, 181, 255);
            bookingdate_chkBox.OnHoverChecked.CheckmarkColor = Color.White;
            bookingdate_chkBox.OnHoverChecked.CheckmarkThickness = 2;
            bookingdate_chkBox.OnHoverUnchecked.BorderColor = Color.FromArgb(105, 181, 255);
            bookingdate_chkBox.OnHoverUnchecked.BorderRadius = 12;
            bookingdate_chkBox.OnHoverUnchecked.BorderThickness = 1;
            bookingdate_chkBox.OnHoverUnchecked.CheckBoxColor = Color.Transparent;
            bookingdate_chkBox.OnUncheck.BorderColor = Color.DarkGray;
            bookingdate_chkBox.OnUncheck.BorderRadius = 12;
            bookingdate_chkBox.OnUncheck.BorderThickness = 1;
            bookingdate_chkBox.OnUncheck.CheckBoxColor = Color.Transparent;
            bookingdate_chkBox.Size = new Size(32, 32);
            bookingdate_chkBox.Style = Bunifu.UI.WinForms.BunifuCheckBox.CheckBoxStyles.Bunifu;
            bookingdate_chkBox.TabIndex = 71;
            bookingdate_chkBox.ThreeState = false;
            bookingdate_chkBox.ToolTipText = null;
            bookingdate_chkBox.CheckedChanged += bookingdate_chkBox_CheckedChanged;
            // 
            // filter_panel
            // 
            filter_panel.BackgroundColor = Color.Transparent;
            filter_panel.BackgroundImage = (Image)resources.GetObject("filter_panel.BackgroundImage");
            filter_panel.BackgroundImageLayout = ImageLayout.Stretch;
            filter_panel.BorderColor = Color.WhiteSmoke;
            filter_panel.BorderRadius = 10;
            filter_panel.BorderThickness = 2;
            filter_panel.Controls.Add(textBox8);
            filter_panel.Controls.Add(textBox7);
            filter_panel.Controls.Add(textBox5);
            filter_panel.Controls.Add(button2);
            filter_panel.Controls.Add(bookingdate_chkBox);
            filter_panel.Controls.Add(bunifuCheckBox4);
            filter_panel.Controls.Add(flightdate_chkBox);
            filter_panel.Controls.Add(bookingdate_Dtp);
            filter_panel.Controls.Add(bunifuCheckBox3);
            filter_panel.Controls.Add(bunifuCheckBox2);
            filter_panel.Controls.Add(textBox6);
            filter_panel.Controls.Add(BookingDate_txtBox);
            filter_panel.Controls.Add(textBox4);
            filter_panel.Controls.Add(flight_comboBox);
            filter_panel.Controls.Add(from_comboBox);
            filter_panel.Controls.Add(textBox3);
            filter_panel.Controls.Add(textBox2);
            filter_panel.Controls.Add(textBox11);
            filter_panel.Controls.Add(to_comboBox);
            filter_panel.Controls.Add(flightdate_Dtp);
            filter_panel.Controls.Add(textBox12);
            filter_panel.Controls.Add(textBox13);
            filter_panel.Controls.Add(textBox14);
            filter_panel.ForeColor = Color.White;
            filter_panel.Location = new Point(556, 46);
            filter_panel.Name = "filter_panel";
            filter_panel.ShowBorders = true;
            filter_panel.Size = new Size(442, 764);
            filter_panel.TabIndex = 72;
            // 
            // textBox8
            // 
            textBox8.Anchor = AnchorStyles.Left;
            textBox8.BackColor = Color.White;
            textBox8.BorderStyle = BorderStyle.None;
            textBox8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox8.ForeColor = Color.SteelBlue;
            textBox8.Location = new Point(16, 254);
            textBox8.Margin = new Padding(4);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(227, 27);
            textBox8.TabIndex = 74;
            textBox8.TabStop = false;
            textBox8.Text = "Nhập thông tin tìm kiếm";
            // 
            // textBox7
            // 
            textBox7.Anchor = AnchorStyles.Left;
            textBox7.BackColor = Color.White;
            textBox7.BorderStyle = BorderStyle.None;
            textBox7.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox7.ForeColor = Color.SteelBlue;
            textBox7.Location = new Point(16, 15);
            textBox7.Margin = new Padding(4);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(138, 27);
            textBox7.TabIndex = 73;
            textBox7.TabStop = false;
            textBox7.Text = "Tìm kiếm theo";
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.White;
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Font = new Font("Segoe UI", 10F);
            textBox5.Location = new Point(16, 445);
            textBox5.Margin = new Padding(4);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(149, 27);
            textBox5.TabIndex = 72;
            textBox5.TabStop = false;
            textBox5.Text = "Ngày đặt vé:";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(14, 706);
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
            bunifuCheckBox4.Location = new Point(11, 203);
            bunifuCheckBox4.MinimumSize = new Size(17, 17);
            bunifuCheckBox4.Name = "bunifuCheckBox4";
            bunifuCheckBox4.OnCheck.BorderColor = Color.SteelBlue;
            bunifuCheckBox4.OnCheck.BorderRadius = 12;
            bunifuCheckBox4.OnCheck.BorderThickness = 2;
            bunifuCheckBox4.OnCheck.CheckBoxColor = Color.SteelBlue;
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
            bunifuCheckBox3.Location = new Point(11, 165);
            bunifuCheckBox3.MinimumSize = new Size(17, 17);
            bunifuCheckBox3.Name = "bunifuCheckBox3";
            bunifuCheckBox3.OnCheck.BorderColor = Color.SteelBlue;
            bunifuCheckBox3.OnCheck.BorderRadius = 12;
            bunifuCheckBox3.OnCheck.BorderThickness = 2;
            bunifuCheckBox3.OnCheck.CheckBoxColor = Color.SteelBlue;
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
            bunifuCheckBox2.OnCheck.BorderColor = Color.SteelBlue;
            bunifuCheckBox2.OnCheck.BorderRadius = 12;
            bunifuCheckBox2.OnCheck.BorderThickness = 2;
            bunifuCheckBox2.OnCheck.CheckBoxColor = Color.SteelBlue;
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
            textBox3.Location = new Point(50, 203);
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
            textBox2.Location = new Point(50, 165);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(172, 27);
            textBox2.TabIndex = 47;
            textBox2.TabStop = false;
            textBox2.Text = "Sân bay khởi hành:";
            // 
            // textBox11
            // 
            textBox11.BackColor = Color.White;
            textBox11.BorderStyle = BorderStyle.None;
            textBox11.Font = new Font("Segoe UI", 10F);
            textBox11.Location = new Point(14, 289);
            textBox11.Margin = new Padding(4);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(112, 27);
            textBox11.TabIndex = 42;
            textBox11.TabStop = false;
            textBox11.Text = "Chuyến bay:";
            // 
            // textBox12
            // 
            textBox12.BackColor = Color.White;
            textBox12.BorderStyle = BorderStyle.None;
            textBox12.Font = new Font("Segoe UI", 10F);
            textBox12.Location = new Point(14, 522);
            textBox12.Margin = new Padding(4);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(172, 27);
            textBox12.TabIndex = 40;
            textBox12.TabStop = false;
            textBox12.Text = "Sân bay khởi hành:";
            // 
            // textBox13
            // 
            textBox13.BackColor = Color.White;
            textBox13.BorderStyle = BorderStyle.None;
            textBox13.Font = new Font("Segoe UI", 10F);
            textBox13.Location = new Point(14, 368);
            textBox13.Margin = new Padding(4);
            textBox13.Name = "textBox13";
            textBox13.Size = new Size(149, 27);
            textBox13.TabIndex = 41;
            textBox13.TabStop = false;
            textBox13.Text = "Ngày khởi hành:";
            // 
            // textBox14
            // 
            textBox14.BackColor = Color.White;
            textBox14.BorderStyle = BorderStyle.None;
            textBox14.Font = new Font("Segoe UI", 10F);
            textBox14.Location = new Point(14, 601);
            textBox14.Margin = new Padding(4);
            textBox14.Name = "textBox14";
            textBox14.Size = new Size(126, 27);
            textBox14.TabIndex = 39;
            textBox14.TabStop = false;
            textBox14.Text = "Sân bay đến:";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(405, 101);
            button1.Name = "button1";
            button1.Size = new Size(132, 44);
            button1.TabIndex = 73;
            button1.Text = "Chọn bộ lọc";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // XuLyDatVeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1378, 844);
            Controls.Add(button1);
            Controls.Add(filter_panel);
            Controls.Add(textBox1);
            Controls.Add(button8);
            Controls.Add(confirm_DatVe_Btn);
            Controls.Add(LookUp_label);
            Controls.Add(bookinglist_Dgv);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "XuLyDatVeForm";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)bookinglist_Dgv).EndInit();
            filter_panel.ResumeLayout(false);
            filter_panel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DateTimePicker bookingdate_Dtp;
        private TextBox BookingDate_txtBox;
        private Label LookUp_label;
        private DataGridView bookinglist_Dgv;
        private ComboBox from_comboBox;
        private ComboBox flight_comboBox;
        private DateTimePicker flightdate_Dtp;
        private ComboBox to_comboBox;
        private Button confirm_DatVe_Btn;
        private Button button8;
        private TextBox textBox1;
        private Bunifu.UI.WinForms.BunifuCheckBox flightdate_chkBox;
        private Bunifu.UI.WinForms.BunifuCheckBox bookingdate_chkBox;
        private Bunifu.UI.WinForms.BunifuPanel filter_panel;
        private Button button2;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox4;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox3;
        private Bunifu.UI.WinForms.BunifuCheckBox bunifuCheckBox2;
        private TextBox textBox6;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox11;
        private TextBox textBox12;
        private TextBox textBox13;
        private TextBox textBox14;
        private TextBox textBox5;
        private Button button1;
        private TextBox textBox7;
        private TextBox textBox8;
    }
}