namespace Service
{
    partial class DatVeForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DatVeForm));
            fromComboBox = new ComboBox();
            toComboBox = new ComboBox();
            ngayBayDtp = new DateTimePicker();
            airportBindingSource = new BindingSource(components);
            flightDtgv = new DataGridView();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox5 = new TextBox();
            timeGoneTxtBox = new TextBox();
            timeGoTxtBox = new TextBox();
            ticketDtgv = new DataGridView();
            maChuyenBay_txtBox = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            textBox11 = new TextBox();
            ID_txtBox = new TextBox();
            ngSinhBox = new DateTimePicker();
            textBox15 = new TextBox();
            phone_txtBox = new TextBox();
            textBox12 = new TextBox();
            name_txtBox = new TextBox();
            textBox16 = new TextBox();
            textBox17 = new TextBox();
            ExitBtn = new Button();
            bookingBtn = new Button();
            textBox1 = new TextBox();
            textBox10 = new TextBox();
            filter_panel = new Bunifu.UI.WinForms.BunifuShadowPanel();
            button2 = new Button();
            textBox14 = new TextBox();
            bunifuShadowPanel1 = new Bunifu.UI.WinForms.BunifuShadowPanel();
            intermediaryDtgv = new DataGridView();
            textBox19 = new TextBox();
            textBox18 = new TextBox();
            hang2_txtBox = new TextBox();
            hang1_txtBox = new TextBox();
            bunifuShadowPanel2 = new Bunifu.UI.WinForms.BunifuShadowPanel();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)airportBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)flightDtgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ticketDtgv).BeginInit();
            filter_panel.SuspendLayout();
            bunifuShadowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)intermediaryDtgv).BeginInit();
            bunifuShadowPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // fromComboBox
            // 
            fromComboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fromComboBox.FormattingEnabled = true;
            fromComboBox.Location = new Point(18, 92);
            fromComboBox.Margin = new Padding(4);
            fromComboBox.Name = "fromComboBox";
            fromComboBox.Size = new Size(237, 36);
            fromComboBox.TabIndex = 1;
            fromComboBox.SelectedIndexChanged += fromComboBox_SelectedIndexChanged;
            // 
            // toComboBox
            // 
            toComboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toComboBox.FormattingEnabled = true;
            toComboBox.Location = new Point(19, 187);
            toComboBox.Margin = new Padding(4);
            toComboBox.Name = "toComboBox";
            toComboBox.Size = new Size(236, 36);
            toComboBox.TabIndex = 2;
            toComboBox.SelectedIndexChanged += toComboBox_SelectedIndexChanged;
            // 
            // ngayBayDtp
            // 
            ngayBayDtp.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ngayBayDtp.Format = DateTimePickerFormat.Short;
            ngayBayDtp.Location = new Point(19, 286);
            ngayBayDtp.Margin = new Padding(4);
            ngayBayDtp.Name = "ngayBayDtp";
            ngayBayDtp.Size = new Size(236, 34);
            ngayBayDtp.TabIndex = 3;
            ngayBayDtp.Value = new DateTime(2022, 12, 31, 15, 0, 6, 969);
            ngayBayDtp.ValueChanged += ngayBayDtp_ValueChanged;
            // 
            // airportBindingSource
            // 
            airportBindingSource.DataSource = typeof(DataAccess.DTO.Airport);
            // 
            // flightDtgv
            // 
            flightDtgv.AllowUserToAddRows = false;
            flightDtgv.AllowUserToDeleteRows = false;
            flightDtgv.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.LightBlue;
            flightDtgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            flightDtgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            flightDtgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            flightDtgv.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            flightDtgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            flightDtgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            flightDtgv.DefaultCellStyle = dataGridViewCellStyle3;
            flightDtgv.GridColor = Color.LightBlue;
            flightDtgv.Location = new Point(40, 164);
            flightDtgv.Margin = new Padding(4);
            flightDtgv.Name = "flightDtgv";
            flightDtgv.ReadOnly = true;
            flightDtgv.RowHeadersVisible = false;
            flightDtgv.RowHeadersWidth = 51;
            flightDtgv.RowTemplate.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            flightDtgv.RowTemplate.Height = 29;
            flightDtgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            flightDtgv.Size = new Size(647, 634);
            flightDtgv.TabIndex = 14;
            flightDtgv.TabStop = false;
            flightDtgv.CellClick += flightDtgv_CellClick;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox4.ForeColor = Color.Black;
            textBox4.Location = new Point(19, 251);
            textBox4.Margin = new Padding(4);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(181, 27);
            textBox4.TabIndex = 13;
            textBox4.TabStop = false;
            textBox4.Text = "Thời gian khởi hành:";
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.ForeColor = Color.Black;
            textBox3.Location = new Point(18, 152);
            textBox3.Margin = new Padding(4);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(151, 27);
            textBox3.TabIndex = 12;
            textBox3.TabStop = false;
            textBox3.Text = "Sân bay đến:";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.Black;
            textBox2.Location = new Point(18, 57);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(151, 27);
            textBox2.TabIndex = 11;
            textBox2.TabStop = false;
            textBox2.Text = "Sân bay đi:";
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.White;
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            textBox5.ForeColor = Color.SteelBlue;
            textBox5.Location = new Point(727, 164);
            textBox5.Margin = new Padding(4);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(261, 32);
            textBox5.TabIndex = 12;
            textBox5.TabStop = false;
            textBox5.Text = "Thông tin chuyến bay";
            // 
            // timeGoneTxtBox
            // 
            timeGoneTxtBox.BackColor = Color.White;
            timeGoneTxtBox.BorderStyle = BorderStyle.None;
            timeGoneTxtBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            timeGoneTxtBox.Location = new Point(219, 115);
            timeGoneTxtBox.Margin = new Padding(4);
            timeGoneTxtBox.Name = "timeGoneTxtBox";
            timeGoneTxtBox.ReadOnly = true;
            timeGoneTxtBox.Size = new Size(277, 27);
            timeGoneTxtBox.TabIndex = 20;
            timeGoneTxtBox.TabStop = false;
            timeGoneTxtBox.TextChanged += timeGoneTxtBox_TextChanged;
            // 
            // timeGoTxtBox
            // 
            timeGoTxtBox.BackColor = Color.White;
            timeGoTxtBox.BorderStyle = BorderStyle.None;
            timeGoTxtBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            timeGoTxtBox.Location = new Point(219, 66);
            timeGoTxtBox.Margin = new Padding(4);
            timeGoTxtBox.Name = "timeGoTxtBox";
            timeGoTxtBox.ReadOnly = true;
            timeGoTxtBox.Size = new Size(277, 27);
            timeGoTxtBox.TabIndex = 19;
            timeGoTxtBox.TabStop = false;
            timeGoTxtBox.TextChanged += timeGoTxtBox_TextChanged;
            // 
            // ticketDtgv
            // 
            ticketDtgv.AllowUserToAddRows = false;
            ticketDtgv.AllowUserToDeleteRows = false;
            ticketDtgv.AllowUserToOrderColumns = true;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.SteelBlue;
            ticketDtgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            ticketDtgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ticketDtgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            ticketDtgv.BackgroundColor = Color.White;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            ticketDtgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            ticketDtgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            ticketDtgv.DefaultCellStyle = dataGridViewCellStyle6;
            ticketDtgv.GridColor = Color.LightBlue;
            ticketDtgv.Location = new Point(775, 497);
            ticketDtgv.Margin = new Padding(4);
            ticketDtgv.Name = "ticketDtgv";
            ticketDtgv.ReadOnly = true;
            ticketDtgv.RowHeadersVisible = false;
            ticketDtgv.RowHeadersWidth = 51;
            ticketDtgv.RowTemplate.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            ticketDtgv.RowTemplate.Height = 29;
            ticketDtgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ticketDtgv.Size = new Size(82, 19);
            ticketDtgv.TabIndex = 17;
            ticketDtgv.TabStop = false;
            ticketDtgv.Visible = false;
            ticketDtgv.CellContentClick += ticketDtgv_CellContentClick;
            // 
            // maChuyenBay_txtBox
            // 
            maChuyenBay_txtBox.BackColor = Color.White;
            maChuyenBay_txtBox.BorderStyle = BorderStyle.None;
            maChuyenBay_txtBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            maChuyenBay_txtBox.Location = new Point(219, 15);
            maChuyenBay_txtBox.Margin = new Padding(4);
            maChuyenBay_txtBox.Name = "maChuyenBay_txtBox";
            maChuyenBay_txtBox.ReadOnly = true;
            maChuyenBay_txtBox.Size = new Size(176, 27);
            maChuyenBay_txtBox.TabIndex = 15;
            maChuyenBay_txtBox.TabStop = false;
            maChuyenBay_txtBox.TextChanged += maChuyenBay_txtBox_TextChanged;
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.White;
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Font = new Font("Segoe UI", 10F);
            textBox6.ForeColor = Color.Black;
            textBox6.Location = new Point(22, 68);
            textBox6.Margin = new Padding(4);
            textBox6.Name = "textBox6";
            textBox6.ReadOnly = true;
            textBox6.Size = new Size(176, 27);
            textBox6.TabIndex = 13;
            textBox6.TabStop = false;
            textBox6.Text = "Thời gian khởi hành:";
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.White;
            textBox7.BorderStyle = BorderStyle.None;
            textBox7.Font = new Font("Segoe UI", 10F);
            textBox7.ForeColor = Color.Black;
            textBox7.Location = new Point(22, 117);
            textBox7.Margin = new Padding(4);
            textBox7.Name = "textBox7";
            textBox7.ReadOnly = true;
            textBox7.Size = new Size(151, 27);
            textBox7.TabIndex = 12;
            textBox7.TabStop = false;
            textBox7.Text = "Thời gian đến:";
            textBox7.TextChanged += textBox7_TextChanged;
            // 
            // textBox8
            // 
            textBox8.BackColor = Color.White;
            textBox8.BorderStyle = BorderStyle.None;
            textBox8.Font = new Font("Segoe UI", 10F);
            textBox8.ForeColor = Color.Black;
            textBox8.Location = new Point(21, 17);
            textBox8.Margin = new Padding(4);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.Size = new Size(109, 27);
            textBox8.TabIndex = 11;
            textBox8.TabStop = false;
            textBox8.Text = "Chuyến bay:";
            // 
            // textBox11
            // 
            textBox11.BackColor = Color.White;
            textBox11.BorderStyle = BorderStyle.None;
            textBox11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            textBox11.ForeColor = Color.SteelBlue;
            textBox11.Location = new Point(727, 484);
            textBox11.Margin = new Padding(4);
            textBox11.Name = "textBox11";
            textBox11.ReadOnly = true;
            textBox11.Size = new Size(261, 32);
            textBox11.TabIndex = 14;
            textBox11.TabStop = false;
            textBox11.Text = "Thông tin khách hàng";
            // 
            // ID_txtBox
            // 
            ID_txtBox.BackColor = Color.White;
            ID_txtBox.BorderStyle = BorderStyle.FixedSingle;
            ID_txtBox.Font = new Font("Segoe UI", 10F);
            ID_txtBox.Location = new Point(21, 142);
            ID_txtBox.Margin = new Padding(4);
            ID_txtBox.Name = "ID_txtBox";
            ID_txtBox.ReadOnly = true;
            ID_txtBox.Size = new Size(225, 34);
            ID_txtBox.TabIndex = 20;
            ID_txtBox.TabStop = false;
            // 
            // ngSinhBox
            // 
            ngSinhBox.CustomFormat = "MM/dd/yyyy";
            ngSinhBox.Enabled = false;
            ngSinhBox.Font = new Font("Segoe UI", 10F);
            ngSinhBox.Format = DateTimePickerFormat.Custom;
            ngSinhBox.Location = new Point(296, 56);
            ngSinhBox.Margin = new Padding(4);
            ngSinhBox.Name = "ngSinhBox";
            ngSinhBox.Size = new Size(226, 34);
            ngSinhBox.TabIndex = 19;
            ngSinhBox.TabStop = false;
            ngSinhBox.Value = new DateTime(2022, 12, 21, 12, 43, 4, 0);
            // 
            // textBox15
            // 
            textBox15.BackColor = Color.White;
            textBox15.BorderStyle = BorderStyle.None;
            textBox15.Font = new Font("Segoe UI", 10F);
            textBox15.ForeColor = Color.Black;
            textBox15.Location = new Point(296, 21);
            textBox15.Margin = new Padding(4);
            textBox15.Name = "textBox15";
            textBox15.ReadOnly = true;
            textBox15.Size = new Size(122, 27);
            textBox15.TabIndex = 18;
            textBox15.TabStop = false;
            textBox15.Text = "Ngày sinh:";
            // 
            // phone_txtBox
            // 
            phone_txtBox.BackColor = Color.White;
            phone_txtBox.BorderStyle = BorderStyle.FixedSingle;
            phone_txtBox.Font = new Font("Segoe UI", 10F);
            phone_txtBox.Location = new Point(296, 142);
            phone_txtBox.Margin = new Padding(4);
            phone_txtBox.Name = "phone_txtBox";
            phone_txtBox.ReadOnly = true;
            phone_txtBox.Size = new Size(225, 34);
            phone_txtBox.TabIndex = 17;
            phone_txtBox.TabStop = false;
            // 
            // textBox12
            // 
            textBox12.BackColor = Color.White;
            textBox12.BorderStyle = BorderStyle.None;
            textBox12.Font = new Font("Segoe UI", 10F);
            textBox12.ForeColor = Color.Black;
            textBox12.Location = new Point(296, 107);
            textBox12.Margin = new Padding(4);
            textBox12.Name = "textBox12";
            textBox12.ReadOnly = true;
            textBox12.Size = new Size(151, 27);
            textBox12.TabIndex = 16;
            textBox12.TabStop = false;
            textBox12.Text = "Số điện thoại:";
            // 
            // name_txtBox
            // 
            name_txtBox.BackColor = Color.White;
            name_txtBox.BorderStyle = BorderStyle.FixedSingle;
            name_txtBox.Font = new Font("Segoe UI", 10F);
            name_txtBox.Location = new Point(22, 56);
            name_txtBox.Margin = new Padding(4);
            name_txtBox.Name = "name_txtBox";
            name_txtBox.ReadOnly = true;
            name_txtBox.Size = new Size(225, 34);
            name_txtBox.TabIndex = 15;
            name_txtBox.TabStop = false;
            // 
            // textBox16
            // 
            textBox16.BackColor = Color.White;
            textBox16.BorderStyle = BorderStyle.None;
            textBox16.Font = new Font("Segoe UI", 10F);
            textBox16.ForeColor = Color.Black;
            textBox16.Location = new Point(22, 107);
            textBox16.Margin = new Padding(4);
            textBox16.Name = "textBox16";
            textBox16.ReadOnly = true;
            textBox16.Size = new Size(204, 27);
            textBox16.TabIndex = 12;
            textBox16.TabStop = false;
            textBox16.Text = "CMND:";
            // 
            // textBox17
            // 
            textBox17.BackColor = Color.White;
            textBox17.BorderStyle = BorderStyle.None;
            textBox17.Font = new Font("Segoe UI", 10F);
            textBox17.ForeColor = Color.Black;
            textBox17.Location = new Point(22, 21);
            textBox17.Margin = new Padding(4);
            textBox17.Name = "textBox17";
            textBox17.ReadOnly = true;
            textBox17.Size = new Size(122, 27);
            textBox17.TabIndex = 11;
            textBox17.TabStop = false;
            textBox17.Text = "Họ và tên:";
            // 
            // ExitBtn
            // 
            ExitBtn.BackColor = Color.White;
            ExitBtn.FlatAppearance.BorderSize = 2;
            ExitBtn.FlatStyle = FlatStyle.Flat;
            ExitBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            ExitBtn.ForeColor = Color.SteelBlue;
            ExitBtn.Location = new Point(903, 748);
            ExitBtn.Margin = new Padding(4);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(150, 50);
            ExitBtn.TabIndex = 2;
            ExitBtn.Text = "Quay lại";
            ExitBtn.UseVisualStyleBackColor = false;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // bookingBtn
            // 
            bookingBtn.BackColor = Color.SteelBlue;
            bookingBtn.FlatAppearance.BorderSize = 0;
            bookingBtn.FlatStyle = FlatStyle.Flat;
            bookingBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            bookingBtn.ForeColor = Color.White;
            bookingBtn.Location = new Point(733, 748);
            bookingBtn.Margin = new Padding(4);
            bookingBtn.Name = "bookingBtn";
            bookingBtn.Size = new Size(150, 50);
            bookingBtn.TabIndex = 0;
            bookingBtn.Text = "Đặt Vé";
            bookingBtn.UseVisualStyleBackColor = false;
            bookingBtn.Click += bookingBtn_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.SteelBlue;
            textBox1.Location = new Point(39, 31);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(307, 40);
            textBox1.TabIndex = 21;
            textBox1.TabStop = false;
            textBox1.Text = "ĐẶT VÉ CHUYẾN BAY";
            // 
            // textBox10
            // 
            textBox10.BackColor = Color.White;
            textBox10.BorderStyle = BorderStyle.None;
            textBox10.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox10.ForeColor = Color.Black;
            textBox10.Location = new Point(22, 163);
            textBox10.Margin = new Padding(4);
            textBox10.Name = "textBox10";
            textBox10.ReadOnly = true;
            textBox10.Size = new Size(161, 27);
            textBox10.TabIndex = 24;
            textBox10.TabStop = false;
            textBox10.Text = "Số lượng hạng vé:";
            textBox10.TextChanged += textBox10_TextChanged;
            // 
            // filter_panel
            // 
            filter_panel.BackColor = Color.Transparent;
            filter_panel.BorderColor = Color.FromArgb(224, 224, 224);
            filter_panel.BorderRadius = 1;
            filter_panel.BorderThickness = 1;
            filter_panel.Controls.Add(button2);
            filter_panel.Controls.Add(textBox14);
            filter_panel.Controls.Add(ngayBayDtp);
            filter_panel.Controls.Add(textBox2);
            filter_panel.Controls.Add(fromComboBox);
            filter_panel.Controls.Add(textBox3);
            filter_panel.Controls.Add(toComboBox);
            filter_panel.Controls.Add(textBox4);
            filter_panel.FillStyle = Bunifu.UI.WinForms.BunifuShadowPanel.FillStyles.Solid;
            filter_panel.GradientMode = Bunifu.UI.WinForms.BunifuShadowPanel.GradientModes.Vertical;
            filter_panel.Location = new Point(201, 83);
            filter_panel.Name = "filter_panel";
            filter_panel.PanelColor = Color.White;
            filter_panel.PanelColor2 = Color.White;
            filter_panel.ShadowColor = Color.White;
            filter_panel.ShadowDept = 2;
            filter_panel.ShadowDepth = 5;
            filter_panel.ShadowStyle = Bunifu.UI.WinForms.BunifuShadowPanel.ShadowStyles.Surrounded;
            filter_panel.ShadowTopLeftVisible = false;
            filter_panel.Size = new Size(272, 412);
            filter_panel.Style = Bunifu.UI.WinForms.BunifuShadowPanel.BevelStyles.Flat;
            filter_panel.TabIndex = 73;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(19, 354);
            button2.Name = "button2";
            button2.Size = new Size(236, 40);
            button2.TabIndex = 57;
            button2.Text = "Đóng";
            button2.UseVisualStyleBackColor = false;
            button2.UseWaitCursor = true;
            button2.Click += button2_Click;
            // 
            // textBox14
            // 
            textBox14.BackColor = Color.White;
            textBox14.BorderStyle = BorderStyle.None;
            textBox14.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox14.ForeColor = Color.SteelBlue;
            textBox14.Location = new Point(18, 22);
            textBox14.Margin = new Padding(4);
            textBox14.Name = "textBox14";
            textBox14.ReadOnly = true;
            textBox14.Size = new Size(237, 27);
            textBox14.TabIndex = 14;
            textBox14.TabStop = false;
            textBox14.Text = "Nhập thông tin tìm kiếm";
            // 
            // bunifuShadowPanel1
            // 
            bunifuShadowPanel1.BackColor = Color.Transparent;
            bunifuShadowPanel1.BorderColor = Color.FromArgb(224, 224, 224);
            bunifuShadowPanel1.BorderRadius = 1;
            bunifuShadowPanel1.BorderThickness = 1;
            bunifuShadowPanel1.Controls.Add(intermediaryDtgv);
            bunifuShadowPanel1.Controls.Add(textBox19);
            bunifuShadowPanel1.Controls.Add(textBox18);
            bunifuShadowPanel1.Controls.Add(hang2_txtBox);
            bunifuShadowPanel1.Controls.Add(hang1_txtBox);
            bunifuShadowPanel1.Controls.Add(textBox8);
            bunifuShadowPanel1.Controls.Add(textBox6);
            bunifuShadowPanel1.Controls.Add(textBox10);
            bunifuShadowPanel1.Controls.Add(maChuyenBay_txtBox);
            bunifuShadowPanel1.Controls.Add(textBox7);
            bunifuShadowPanel1.Controls.Add(timeGoTxtBox);
            bunifuShadowPanel1.Controls.Add(timeGoneTxtBox);
            bunifuShadowPanel1.FillStyle = Bunifu.UI.WinForms.BunifuShadowPanel.FillStyles.Solid;
            bunifuShadowPanel1.GradientMode = Bunifu.UI.WinForms.BunifuShadowPanel.GradientModes.Vertical;
            bunifuShadowPanel1.Location = new Point(727, 205);
            bunifuShadowPanel1.Name = "bunifuShadowPanel1";
            bunifuShadowPanel1.PanelColor = Color.White;
            bunifuShadowPanel1.PanelColor2 = Color.White;
            bunifuShadowPanel1.ShadowColor = Color.White;
            bunifuShadowPanel1.ShadowDept = 2;
            bunifuShadowPanel1.ShadowDepth = 5;
            bunifuShadowPanel1.ShadowStyle = Bunifu.UI.WinForms.BunifuShadowPanel.ShadowStyles.Surrounded;
            bunifuShadowPanel1.ShadowTopLeftVisible = false;
            bunifuShadowPanel1.Size = new Size(641, 263);
            bunifuShadowPanel1.Style = Bunifu.UI.WinForms.BunifuShadowPanel.BevelStyles.Flat;
            bunifuShadowPanel1.TabIndex = 74;
            bunifuShadowPanel1.ControlAdded += bunifuShadowPanel1_ControlAdded;
            // 
            // intermediaryDtgv
            // 
            intermediaryDtgv.AllowUserToAddRows = false;
            intermediaryDtgv.AllowUserToDeleteRows = false;
            intermediaryDtgv.AllowUserToOrderColumns = true;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = Color.LightBlue;
            intermediaryDtgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            intermediaryDtgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            intermediaryDtgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            intermediaryDtgv.BackgroundColor = Color.White;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            intermediaryDtgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            intermediaryDtgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Window;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            intermediaryDtgv.DefaultCellStyle = dataGridViewCellStyle9;
            intermediaryDtgv.GridColor = SystemColors.ActiveCaption;
            intermediaryDtgv.Location = new Point(574, 203);
            intermediaryDtgv.Margin = new Padding(4);
            intermediaryDtgv.Name = "intermediaryDtgv";
            intermediaryDtgv.ReadOnly = true;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle10.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle10.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
            intermediaryDtgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
            intermediaryDtgv.RowHeadersVisible = false;
            intermediaryDtgv.RowHeadersWidth = 51;
            intermediaryDtgv.RowTemplate.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            intermediaryDtgv.RowTemplate.Height = 29;
            intermediaryDtgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            intermediaryDtgv.Size = new Size(43, 39);
            intermediaryDtgv.TabIndex = 14;
            intermediaryDtgv.TabStop = false;
            intermediaryDtgv.Visible = false;
            intermediaryDtgv.CellContentClick += intermediaryDtgv_CellContentClick;
            // 
            // textBox19
            // 
            textBox19.BorderStyle = BorderStyle.None;
            textBox19.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox19.Location = new Point(220, 203);
            textBox19.Name = "textBox19";
            textBox19.Size = new Size(85, 27);
            textBox19.TabIndex = 28;
            // 
            // textBox18
            // 
            textBox18.BorderStyle = BorderStyle.None;
            textBox18.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox18.Location = new Point(220, 163);
            textBox18.Name = "textBox18";
            textBox18.Size = new Size(85, 27);
            textBox18.TabIndex = 27;
            textBox18.TextChanged += textBox18_TextChanged;
            // 
            // hang2_txtBox
            // 
            hang2_txtBox.BorderStyle = BorderStyle.None;
            hang2_txtBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hang2_txtBox.Location = new Point(311, 203);
            hang2_txtBox.Name = "hang2_txtBox";
            hang2_txtBox.Size = new Size(88, 27);
            hang2_txtBox.TabIndex = 26;
            // 
            // hang1_txtBox
            // 
            hang1_txtBox.BorderStyle = BorderStyle.None;
            hang1_txtBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hang1_txtBox.Location = new Point(311, 163);
            hang1_txtBox.Name = "hang1_txtBox";
            hang1_txtBox.Size = new Size(88, 27);
            hang1_txtBox.TabIndex = 25;
            // 
            // bunifuShadowPanel2
            // 
            bunifuShadowPanel2.BackColor = Color.Transparent;
            bunifuShadowPanel2.BorderColor = Color.FromArgb(224, 224, 224);
            bunifuShadowPanel2.BorderRadius = 1;
            bunifuShadowPanel2.BorderThickness = 1;
            bunifuShadowPanel2.Controls.Add(phone_txtBox);
            bunifuShadowPanel2.Controls.Add(textBox17);
            bunifuShadowPanel2.Controls.Add(name_txtBox);
            bunifuShadowPanel2.Controls.Add(textBox15);
            bunifuShadowPanel2.Controls.Add(textBox16);
            bunifuShadowPanel2.Controls.Add(ngSinhBox);
            bunifuShadowPanel2.Controls.Add(textBox12);
            bunifuShadowPanel2.Controls.Add(ID_txtBox);
            bunifuShadowPanel2.FillStyle = Bunifu.UI.WinForms.BunifuShadowPanel.FillStyles.Solid;
            bunifuShadowPanel2.GradientMode = Bunifu.UI.WinForms.BunifuShadowPanel.GradientModes.Vertical;
            bunifuShadowPanel2.Location = new Point(727, 523);
            bunifuShadowPanel2.Name = "bunifuShadowPanel2";
            bunifuShadowPanel2.PanelColor = Color.White;
            bunifuShadowPanel2.PanelColor2 = Color.White;
            bunifuShadowPanel2.ShadowColor = Color.White;
            bunifuShadowPanel2.ShadowDept = 2;
            bunifuShadowPanel2.ShadowDepth = 5;
            bunifuShadowPanel2.ShadowStyle = Bunifu.UI.WinForms.BunifuShadowPanel.ShadowStyles.Surrounded;
            bunifuShadowPanel2.ShadowTopLeftVisible = false;
            bunifuShadowPanel2.Size = new Size(641, 199);
            bunifuShadowPanel2.Style = Bunifu.UI.WinForms.BunifuShadowPanel.BevelStyles.Flat;
            bunifuShadowPanel2.TabIndex = 75;
            bunifuShadowPanel2.ControlAdded += bunifuShadowPanel2_ControlAdded;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(39, 89);
            button1.Name = "button1";
            button1.Size = new Size(132, 44);
            button1.TabIndex = 76;
            button1.Text = "Chọn bộ lọc";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // DatVeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1405, 844);
            Controls.Add(filter_panel);
            Controls.Add(button1);
            Controls.Add(bunifuShadowPanel2);
            Controls.Add(bunifuShadowPanel1);
            Controls.Add(textBox1);
            Controls.Add(ExitBtn);
            Controls.Add(bookingBtn);
            Controls.Add(flightDtgv);
            Controls.Add(textBox11);
            Controls.Add(textBox5);
            Controls.Add(ticketDtgv);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "DatVeForm";
            Text = "Đặt vé";
            Load += DatVeForm_Load;
            ((System.ComponentModel.ISupportInitialize)airportBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)flightDtgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)ticketDtgv).EndInit();
            filter_panel.ResumeLayout(false);
            filter_panel.PerformLayout();
            bunifuShadowPanel1.ResumeLayout(false);
            bunifuShadowPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)intermediaryDtgv).EndInit();
            bunifuShadowPanel2.ResumeLayout(false);
            bunifuShadowPanel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox fromComboBox;
        private ComboBox toComboBox;
        private DateTimePicker ngayBayDtp;
        private BindingSource airportBindingSource;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private DataGridView flightDtgv;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private TextBox maChuyenBay_txtBox;
        private DataGridView ticketDtgv;
        private TextBox textBox11;
        private TextBox name_txtBox;
        private TextBox textBox16;
        private TextBox textBox17;
        private TextBox textBox12;
        private TextBox phone_txtBox;
        private TextBox textBox15;
        internal DateTimePicker ngSinhBox;
        private TextBox ID_txtBox;
        private Button bookingBtn;
        private Button ExitBtn;
        private TextBox timeGoneTxtBox;
        private TextBox timeGoTxtBox;
        private TextBox textBox1;
        private TextBox textBox10;
        private Bunifu.UI.WinForms.BunifuShadowPanel filter_panel;
        private Bunifu.UI.WinForms.BunifuShadowPanel bunifuShadowPanel1;
        private Bunifu.UI.WinForms.BunifuShadowPanel bunifuShadowPanel2;
        private TextBox textBox14;
        private Button button2;
        private Button button1;
        private TextBox hang2_txtBox;
        private TextBox hang1_txtBox;
        private TextBox textBox18;
        private TextBox textBox19;
        private DataGridView intermediaryDtgv;
    }
}