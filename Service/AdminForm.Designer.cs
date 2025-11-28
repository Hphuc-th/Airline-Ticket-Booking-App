namespace Service
{
    partial class AdminForm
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            email_txtBox = new TextBox();
            userName_txtBox = new TextBox();
            phone_txtBox = new TextBox();
            Name_txtBox = new TextBox();
            ID_txtBox = new TextBox();
            userRole_comboBox = new ComboBox();
            textBox3 = new TextBox();
            txtBox4 = new TextBox();
            textBox10 = new TextBox();
            textBox6 = new TextBox();
            textBox4 = new TextBox();
            textBox1 = new TextBox();
            deleteBtn = new Button();
            Add_btn = new Button();
            updateBtn = new Button();
            user_dtgv = new DataGridView();
            findBtn = new Button();
            searchTxtBox = new TextBox();
            label1 = new Label();
            bunifuGradientPanel1 = new Bunifu.UI.WinForms.BunifuGradientPanel();
            button4 = new Button();
            button3 = new Button();
            label11 = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            bunifuShadowPanel3 = new Bunifu.UI.WinForms.BunifuShadowPanel();
            ((System.ComponentModel.ISupportInitialize)user_dtgv).BeginInit();
            bunifuGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            bunifuShadowPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // email_txtBox
            // 
            email_txtBox.BackColor = Color.White;
            email_txtBox.BorderStyle = BorderStyle.FixedSingle;
            email_txtBox.Location = new Point(199, 248);
            email_txtBox.Margin = new Padding(4);
            email_txtBox.Name = "email_txtBox";
            email_txtBox.Size = new Size(324, 31);
            email_txtBox.TabIndex = 18;
            email_txtBox.UseWaitCursor = true;
            email_txtBox.TextChanged += email_txtBox_TextChanged;
            // 
            // userName_txtBox
            // 
            userName_txtBox.BackColor = Color.White;
            userName_txtBox.BorderStyle = BorderStyle.FixedSingle;
            userName_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userName_txtBox.Location = new Point(199, 28);
            userName_txtBox.Margin = new Padding(4);
            userName_txtBox.Name = "userName_txtBox";
            userName_txtBox.ReadOnly = true;
            userName_txtBox.Size = new Size(224, 34);
            userName_txtBox.TabIndex = 19;
            userName_txtBox.TextChanged += userName_txtBox_TextChanged;
            // 
            // phone_txtBox
            // 
            phone_txtBox.BackColor = Color.White;
            phone_txtBox.BorderStyle = BorderStyle.FixedSingle;
            phone_txtBox.Location = new Point(199, 196);
            phone_txtBox.Margin = new Padding(4);
            phone_txtBox.Name = "phone_txtBox";
            phone_txtBox.Size = new Size(324, 31);
            phone_txtBox.TabIndex = 17;
            // 
            // Name_txtBox
            // 
            Name_txtBox.BackColor = Color.White;
            Name_txtBox.BorderStyle = BorderStyle.FixedSingle;
            Name_txtBox.Location = new Point(199, 140);
            Name_txtBox.Margin = new Padding(4);
            Name_txtBox.Name = "Name_txtBox";
            Name_txtBox.Size = new Size(224, 31);
            Name_txtBox.TabIndex = 15;
            Name_txtBox.TextChanged += Name_txtBox_TextChanged;
            // 
            // ID_txtBox
            // 
            ID_txtBox.BackColor = Color.White;
            ID_txtBox.BorderStyle = BorderStyle.FixedSingle;
            ID_txtBox.Location = new Point(199, 85);
            ID_txtBox.Margin = new Padding(4);
            ID_txtBox.Name = "ID_txtBox";
            ID_txtBox.Size = new Size(224, 31);
            ID_txtBox.TabIndex = 14;
            ID_txtBox.TextChanged += ID_txtBox_TextChanged;
            // 
            // userRole_comboBox
            // 
            userRole_comboBox.FormattingEnabled = true;
            userRole_comboBox.Items.AddRange(new object[] { "0", "1", "2" });
            userRole_comboBox.Location = new Point(199, 302);
            userRole_comboBox.Margin = new Padding(4);
            userRole_comboBox.Name = "userRole_comboBox";
            userRole_comboBox.Size = new Size(143, 33);
            userRole_comboBox.TabIndex = 20;
            userRole_comboBox.SelectedIndexChanged += userRole_comboBox_SelectedIndexChanged;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI", 10F);
            textBox3.ForeColor = Color.Black;
            textBox3.Location = new Point(25, 302);
            textBox3.Margin = new Padding(4);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(114, 27);
            textBox3.TabIndex = 19;
            textBox3.TabStop = false;
            textBox3.Text = "Phân quyền:";
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // txtBox4
            // 
            txtBox4.BackColor = Color.White;
            txtBox4.BorderStyle = BorderStyle.None;
            txtBox4.Font = new Font("Segoe UI", 10F);
            txtBox4.ForeColor = Color.Black;
            txtBox4.Location = new Point(25, 28);
            txtBox4.Margin = new Padding(4);
            txtBox4.Name = "txtBox4";
            txtBox4.ReadOnly = true;
            txtBox4.Size = new Size(146, 27);
            txtBox4.TabIndex = 12;
            txtBox4.TabStop = false;
            txtBox4.Text = "Tên đăng nhập:";
            txtBox4.TextChanged += txtBox4_TextChanged;
            // 
            // textBox10
            // 
            textBox10.BackColor = Color.White;
            textBox10.BorderStyle = BorderStyle.None;
            textBox10.Font = new Font("Segoe UI", 10F);
            textBox10.ForeColor = Color.Black;
            textBox10.Location = new Point(25, 248);
            textBox10.Margin = new Padding(4);
            textBox10.Name = "textBox10";
            textBox10.ReadOnly = true;
            textBox10.Size = new Size(82, 27);
            textBox10.TabIndex = 8;
            textBox10.TabStop = false;
            textBox10.Text = "Email:";
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.White;
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Font = new Font("Segoe UI", 10F);
            textBox6.ForeColor = Color.Black;
            textBox6.Location = new Point(25, 195);
            textBox6.Margin = new Padding(4);
            textBox6.Name = "textBox6";
            textBox6.ReadOnly = true;
            textBox6.Size = new Size(154, 27);
            textBox6.TabIndex = 6;
            textBox6.TabStop = false;
            textBox6.Text = "Số điện thoại:";
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Font = new Font("Segoe UI", 10F);
            textBox4.ForeColor = Color.Black;
            textBox4.Location = new Point(25, 139);
            textBox4.Margin = new Padding(4);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(114, 27);
            textBox4.TabIndex = 2;
            textBox4.TabStop = false;
            textBox4.Text = "Họ và tên:";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(25, 84);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(146, 27);
            textBox1.TabIndex = 0;
            textBox1.TabStop = false;
            textBox1.Text = "ID/CCCD:";
            // 
            // deleteBtn
            // 
            deleteBtn.BackColor = Color.White;
            deleteBtn.FlatAppearance.BorderSize = 2;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            deleteBtn.ForeColor = Color.SteelBlue;
            deleteBtn.Location = new Point(1170, 708);
            deleteBtn.Margin = new Padding(4);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(140, 50);
            deleteBtn.TabIndex = 4;
            deleteBtn.Text = "Xóa";
            deleteBtn.UseVisualStyleBackColor = false;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // Add_btn
            // 
            Add_btn.BackColor = Color.SteelBlue;
            Add_btn.FlatStyle = FlatStyle.Flat;
            Add_btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            Add_btn.ForeColor = Color.WhiteSmoke;
            Add_btn.Location = new Point(845, 708);
            Add_btn.Margin = new Padding(4);
            Add_btn.Name = "Add_btn";
            Add_btn.Size = new Size(140, 50);
            Add_btn.TabIndex = 21;
            Add_btn.Text = "Thêm";
            Add_btn.UseVisualStyleBackColor = false;
            Add_btn.Click += Add_btn_Click;
            // 
            // updateBtn
            // 
            updateBtn.BackColor = Color.SteelBlue;
            updateBtn.FlatStyle = FlatStyle.Flat;
            updateBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            updateBtn.ForeColor = Color.White;
            updateBtn.Location = new Point(1008, 708);
            updateBtn.Margin = new Padding(4);
            updateBtn.Name = "updateBtn";
            updateBtn.Size = new Size(140, 50);
            updateBtn.TabIndex = 3;
            updateBtn.Text = "Cập nhật";
            updateBtn.UseVisualStyleBackColor = false;
            updateBtn.Click += updateBtn_Click;
            // 
            // user_dtgv
            // 
            user_dtgv.AllowUserToAddRows = false;
            user_dtgv.AllowUserToDeleteRows = false;
            user_dtgv.AllowUserToOrderColumns = true;
            user_dtgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            user_dtgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            user_dtgv.BackgroundColor = Color.White;
            user_dtgv.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Desktop;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            user_dtgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            user_dtgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            user_dtgv.DefaultCellStyle = dataGridViewCellStyle2;
            user_dtgv.GridColor = Color.SteelBlue;
            user_dtgv.Location = new Point(34, 222);
            user_dtgv.Margin = new Padding(4);
            user_dtgv.Name = "user_dtgv";
            user_dtgv.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            user_dtgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            user_dtgv.RowHeadersVisible = false;
            user_dtgv.RowHeadersWidth = 55;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            user_dtgv.RowsDefaultCellStyle = dataGridViewCellStyle4;
            user_dtgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            user_dtgv.Size = new Size(721, 588);
            user_dtgv.TabIndex = 0;
            user_dtgv.CellContentClick += user_dtgv_CellContentClick;
            // 
            // findBtn
            // 
            findBtn.BackColor = Color.White;
            findBtn.BackgroundImage = Properties.Resources.search;
            findBtn.BackgroundImageLayout = ImageLayout.Stretch;
            findBtn.FlatStyle = FlatStyle.Flat;
            findBtn.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            findBtn.ForeColor = Color.White;
            findBtn.Location = new Point(556, 146);
            findBtn.Margin = new Padding(4);
            findBtn.Name = "findBtn";
            findBtn.Size = new Size(56, 54);
            findBtn.TabIndex = 2;
            findBtn.UseVisualStyleBackColor = false;
            findBtn.Click += findBtn_Click;
            // 
            // searchTxtBox
            // 
            searchTxtBox.BorderStyle = BorderStyle.FixedSingle;
            searchTxtBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            searchTxtBox.Location = new Point(34, 156);
            searchTxtBox.Margin = new Padding(4);
            searchTxtBox.Name = "searchTxtBox";
            searchTxtBox.PlaceholderText = " Tên đăng nhập";
            searchTxtBox.Size = new Size(500, 37);
            searchTxtBox.TabIndex = 1;
            searchTxtBox.TextChanged += findBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(919, 222);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(304, 32);
            label1.TabIndex = 22;
            label1.Text = "THÔNG TIN NGƯỜI DÙNG";
            // 
            // bunifuGradientPanel1
            // 
            bunifuGradientPanel1.BackColor = Color.Transparent;
            bunifuGradientPanel1.BackgroundImage = (Image)resources.GetObject("bunifuGradientPanel1.BackgroundImage");
            bunifuGradientPanel1.BackgroundImageLayout = ImageLayout.Stretch;
            bunifuGradientPanel1.BorderRadius = 1;
            bunifuGradientPanel1.Controls.Add(button4);
            bunifuGradientPanel1.Controls.Add(button3);
            bunifuGradientPanel1.Controls.Add(label11);
            bunifuGradientPanel1.Controls.Add(pictureBox2);
            bunifuGradientPanel1.GradientBottomLeft = Color.MidnightBlue;
            bunifuGradientPanel1.GradientBottomRight = Color.MidnightBlue;
            bunifuGradientPanel1.GradientTopLeft = Color.SteelBlue;
            bunifuGradientPanel1.GradientTopRight = Color.SteelBlue;
            bunifuGradientPanel1.Location = new Point(-1, -1);
            bunifuGradientPanel1.Margin = new Padding(2);
            bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            bunifuGradientPanel1.Quality = 10;
            bunifuGradientPanel1.Size = new Size(1402, 75);
            bunifuGradientPanel1.TabIndex = 27;
            // 
            // button4
            // 
            button4.BackColor = Color.Transparent;
            button4.BackgroundImage = Properties.Resources.notibell;
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = SystemColors.ButtonHighlight;
            button4.Location = new Point(1243, 18);
            button4.Name = "button4";
            button4.Size = new Size(45, 45);
            button4.TabIndex = 33;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            button3.BackgroundImage = Properties.Resources.logout;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Location = new Point(1317, 15);
            button3.Name = "button3";
            button3.Size = new Size(50, 50);
            button3.TabIndex = 32;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click_1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ButtonHighlight;
            label11.Location = new Point(84, 15);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(164, 41);
            label11.TabIndex = 28;
            label11.Text = "AIRPLANE";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.plane_icon;
            pictureBox2.Location = new Point(19, 10);
            pictureBox2.Margin = new Padding(2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 28;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(34, 108);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(315, 32);
            label2.TabIndex = 28;
            label2.Text = "Nhập thông tin người dùng";
            // 
            // bunifuShadowPanel3
            // 
            bunifuShadowPanel3.BackColor = Color.Transparent;
            bunifuShadowPanel3.BorderColor = Color.FromArgb(224, 224, 224);
            bunifuShadowPanel3.BorderRadius = 1;
            bunifuShadowPanel3.BorderThickness = 1;
            bunifuShadowPanel3.Controls.Add(email_txtBox);
            bunifuShadowPanel3.Controls.Add(ID_txtBox);
            bunifuShadowPanel3.Controls.Add(userName_txtBox);
            bunifuShadowPanel3.Controls.Add(textBox1);
            bunifuShadowPanel3.Controls.Add(phone_txtBox);
            bunifuShadowPanel3.Controls.Add(textBox4);
            bunifuShadowPanel3.Controls.Add(Name_txtBox);
            bunifuShadowPanel3.Controls.Add(textBox6);
            bunifuShadowPanel3.Controls.Add(textBox10);
            bunifuShadowPanel3.Controls.Add(userRole_comboBox);
            bunifuShadowPanel3.Controls.Add(txtBox4);
            bunifuShadowPanel3.Controls.Add(textBox3);
            bunifuShadowPanel3.FillStyle = Bunifu.UI.WinForms.BunifuShadowPanel.FillStyles.Solid;
            bunifuShadowPanel3.GradientMode = Bunifu.UI.WinForms.BunifuShadowPanel.GradientModes.Vertical;
            bunifuShadowPanel3.Location = new Point(795, 294);
            bunifuShadowPanel3.Margin = new Padding(2);
            bunifuShadowPanel3.Name = "bunifuShadowPanel3";
            bunifuShadowPanel3.PanelColor = Color.White;
            bunifuShadowPanel3.PanelColor2 = Color.White;
            bunifuShadowPanel3.ShadowColor = Color.White;
            bunifuShadowPanel3.ShadowDept = 2;
            bunifuShadowPanel3.ShadowDepth = 5;
            bunifuShadowPanel3.ShadowStyle = Bunifu.UI.WinForms.BunifuShadowPanel.ShadowStyles.Surrounded;
            bunifuShadowPanel3.ShadowTopLeftVisible = false;
            bunifuShadowPanel3.Size = new Size(550, 362);
            bunifuShadowPanel3.Style = Bunifu.UI.WinForms.BunifuShadowPanel.BevelStyles.Flat;
            bunifuShadowPanel3.TabIndex = 73;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1378, 844);
            Controls.Add(bunifuShadowPanel3);
            Controls.Add(label2);
            Controls.Add(bunifuGradientPanel1);
            Controls.Add(label1);
            Controls.Add(deleteBtn);
            Controls.Add(findBtn);
            Controls.Add(searchTxtBox);
            Controls.Add(updateBtn);
            Controls.Add(Add_btn);
            Controls.Add(user_dtgv);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin";
            ((System.ComponentModel.ISupportInitialize)user_dtgv).EndInit();
            bunifuGradientPanel1.ResumeLayout(false);
            bunifuGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            bunifuShadowPanel3.ResumeLayout(false);
            bunifuShadowPanel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button findBtn;
        private TextBox searchTxtBox;
        private TextBox userName_txtBox;
        private TextBox email_txtBox;
        private TextBox phone_txtBox;
        private TextBox Name_txtBox;
        private TextBox ID_txtBox;
        private Button Add_btn;
        private Button deleteBtn;
        private Button updateBtn;
        private ComboBox userRole_comboBox;
        private TextBox textBox3;
        private TextBox txtBox4;
        private TextBox textBox10;
        private TextBox textBox6;
        private TextBox textBox4;
        private TextBox textBox1;
        private DataGridView user_dtgv;
        private Label label1;
        private Bunifu.UI.WinForms.BunifuGradientPanel bunifuGradientPanel1;
        private Label label11;
        private PictureBox pictureBox2;
        private Label label2;
        private Bunifu.UI.WinForms.BunifuShadowPanel bunifuShadowPanel3;
        private Button button4;
        private Button button3;
    }
}