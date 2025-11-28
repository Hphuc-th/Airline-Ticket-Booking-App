namespace Service
{
    partial class UserInfoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserInfoForm));
            textBox1 = new TextBox();
            textBox11 = new TextBox();
            textBox10 = new TextBox();
            textBox9 = new TextBox();
            birthday_Dtp = new DateTimePicker();
            username_txtBox = new TextBox();
            fullname_txtBox = new TextBox();
            id_txtBox = new TextBox();
            email_txtBox = new TextBox();
            textBox7 = new TextBox();
            updateUserInfo_Btn = new Button();
            textBox2 = new TextBox();
            phonenumber_txtBox = new TextBox();
            label1 = new Label();
            textBox5 = new TextBox();
            textBox3 = new TextBox();
            oldPassword_txtBox = new TextBox();
            newPassword_txtBox = new TextBox();
            textBox8 = new TextBox();
            confirmnewPassword_txtBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            button8 = new Button();
            bunifuShadowPanel3 = new Bunifu.UI.WinForms.BunifuShadowPanel();
            password_panel = new Bunifu.UI.WinForms.BunifuShadowPanel();
            changePassword_chkBox = new Bunifu.UI.WinForms.BunifuCheckBox();
            bunifuShadowPanel3.SuspendLayout();
            password_panel.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(30, 162);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(114, 27);
            textBox1.TabIndex = 13;
            textBox1.TabStop = false;
            textBox1.Text = "Ngày sinh:";
            // 
            // textBox11
            // 
            textBox11.BackColor = Color.White;
            textBox11.BorderStyle = BorderStyle.None;
            textBox11.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox11.Location = new Point(29, 32);
            textBox11.Margin = new Padding(4);
            textBox11.Name = "textBox11";
            textBox11.ReadOnly = true;
            textBox11.Size = new Size(142, 27);
            textBox11.TabIndex = 12;
            textBox11.TabStop = false;
            textBox11.Text = "Tên đăng nhập:";
            // 
            // textBox10
            // 
            textBox10.BackColor = Color.White;
            textBox10.BorderStyle = BorderStyle.None;
            textBox10.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox10.Location = new Point(30, 96);
            textBox10.Margin = new Padding(4);
            textBox10.Name = "textBox10";
            textBox10.ReadOnly = true;
            textBox10.Size = new Size(93, 27);
            textBox10.TabIndex = 2;
            textBox10.TabStop = false;
            textBox10.Text = "Họ và tên:";
            // 
            // textBox9
            // 
            textBox9.BackColor = Color.White;
            textBox9.BorderStyle = BorderStyle.None;
            textBox9.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox9.Location = new Point(29, 294);
            textBox9.Margin = new Padding(4);
            textBox9.Name = "textBox9";
            textBox9.ReadOnly = true;
            textBox9.Size = new Size(57, 27);
            textBox9.TabIndex = 0;
            textBox9.TabStop = false;
            textBox9.Text = "Email:";
            // 
            // birthday_Dtp
            // 
            birthday_Dtp.Format = DateTimePickerFormat.Short;
            birthday_Dtp.Location = new Point(234, 160);
            birthday_Dtp.Margin = new Padding(4);
            birthday_Dtp.Name = "birthday_Dtp";
            birthday_Dtp.Size = new Size(355, 31);
            birthday_Dtp.TabIndex = 20;
            birthday_Dtp.TabStop = false;
            // 
            // username_txtBox
            // 
            username_txtBox.BackColor = Color.White;
            username_txtBox.BorderStyle = BorderStyle.FixedSingle;
            username_txtBox.Font = new Font("Segoe UI", 10F);
            username_txtBox.Location = new Point(233, 30);
            username_txtBox.Margin = new Padding(4);
            username_txtBox.Name = "username_txtBox";
            username_txtBox.ReadOnly = true;
            username_txtBox.Size = new Size(356, 34);
            username_txtBox.TabIndex = 19;
            username_txtBox.TabStop = false;
            username_txtBox.TextChanged += username_txtBox_TextChanged;
            // 
            // fullname_txtBox
            // 
            fullname_txtBox.BorderStyle = BorderStyle.FixedSingle;
            fullname_txtBox.Font = new Font("Segoe UI", 10F);
            fullname_txtBox.Location = new Point(234, 94);
            fullname_txtBox.Margin = new Padding(4);
            fullname_txtBox.Name = "fullname_txtBox";
            fullname_txtBox.Size = new Size(356, 34);
            fullname_txtBox.TabIndex = 1;
            fullname_txtBox.TabStop = false;
            // 
            // id_txtBox
            // 
            id_txtBox.BackColor = Color.White;
            id_txtBox.BorderStyle = BorderStyle.FixedSingle;
            id_txtBox.Font = new Font("Segoe UI", 10F);
            id_txtBox.Location = new Point(232, 224);
            id_txtBox.Margin = new Padding(4);
            id_txtBox.Name = "id_txtBox";
            id_txtBox.Size = new Size(356, 34);
            id_txtBox.TabIndex = 0;
            id_txtBox.TabStop = false;
            id_txtBox.TextChanged += id_txtBox_TextChanged;
            // 
            // email_txtBox
            // 
            email_txtBox.BackColor = Color.White;
            email_txtBox.BorderStyle = BorderStyle.FixedSingle;
            email_txtBox.Font = new Font("Segoe UI", 10F);
            email_txtBox.Location = new Point(233, 292);
            email_txtBox.Margin = new Padding(4);
            email_txtBox.Name = "email_txtBox";
            email_txtBox.Size = new Size(356, 34);
            email_txtBox.TabIndex = 2;
            email_txtBox.TabStop = false;
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.White;
            textBox7.BorderStyle = BorderStyle.None;
            textBox7.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox7.Location = new Point(28, 226);
            textBox7.Margin = new Padding(4);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(192, 27);
            textBox7.TabIndex = 0;
            textBox7.TabStop = false;
            textBox7.Text = "ID / CCCD:";
            // 
            // updateUserInfo_Btn
            // 
            updateUserInfo_Btn.BackColor = Color.SteelBlue;
            updateUserInfo_Btn.FlatAppearance.BorderSize = 0;
            updateUserInfo_Btn.FlatStyle = FlatStyle.Flat;
            updateUserInfo_Btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            updateUserInfo_Btn.ForeColor = Color.White;
            updateUserInfo_Btn.Location = new Point(1161, 747);
            updateUserInfo_Btn.Margin = new Padding(4);
            updateUserInfo_Btn.Name = "updateUserInfo_Btn";
            updateUserInfo_Btn.Size = new Size(166, 55);
            updateUserInfo_Btn.TabIndex = 8;
            updateUserInfo_Btn.Text = "Cập nhật";
            updateUserInfo_Btn.UseVisualStyleBackColor = false;
            updateUserInfo_Btn.Click += updateUserInfoBtn_Click;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(29, 358);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(159, 27);
            textBox2.TabIndex = 12;
            textBox2.TabStop = false;
            textBox2.Text = "Số điện thoại:";
            // 
            // phonenumber_txtBox
            // 
            phonenumber_txtBox.BackColor = Color.White;
            phonenumber_txtBox.BorderStyle = BorderStyle.FixedSingle;
            phonenumber_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            phonenumber_txtBox.Location = new Point(233, 359);
            phonenumber_txtBox.Margin = new Padding(4);
            phonenumber_txtBox.Name = "phonenumber_txtBox";
            phonenumber_txtBox.Size = new Size(355, 34);
            phonenumber_txtBox.TabIndex = 3;
            phonenumber_txtBox.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(49, 43);
            label1.Name = "label1";
            label1.Size = new Size(335, 41);
            label1.TabIndex = 21;
            label1.Text = "THÔNG TIN CÁ NHÂN";
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.White;
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox5.Location = new Point(28, 28);
            textBox5.Margin = new Padding(4);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(160, 27);
            textBox5.TabIndex = 2;
            textBox5.TabStop = false;
            textBox5.Text = "Mật khẩu cũ:";
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(28, 90);
            textBox3.Margin = new Padding(4);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(160, 27);
            textBox3.TabIndex = 4;
            textBox3.TabStop = false;
            textBox3.Text = "Mật khẩu mới:";
            // 
            // oldPassword_txtBox
            // 
            oldPassword_txtBox.BackColor = Color.White;
            oldPassword_txtBox.BorderStyle = BorderStyle.FixedSingle;
            oldPassword_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            oldPassword_txtBox.Location = new Point(233, 26);
            oldPassword_txtBox.Margin = new Padding(4);
            oldPassword_txtBox.Name = "oldPassword_txtBox";
            oldPassword_txtBox.Size = new Size(334, 34);
            oldPassword_txtBox.TabIndex = 5;
            oldPassword_txtBox.TabStop = false;
            oldPassword_txtBox.UseSystemPasswordChar = true;
            // 
            // newPassword_txtBox
            // 
            newPassword_txtBox.BackColor = Color.White;
            newPassword_txtBox.BorderStyle = BorderStyle.FixedSingle;
            newPassword_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            newPassword_txtBox.Location = new Point(233, 90);
            newPassword_txtBox.Margin = new Padding(4);
            newPassword_txtBox.Name = "newPassword_txtBox";
            newPassword_txtBox.Size = new Size(334, 34);
            newPassword_txtBox.TabIndex = 6;
            newPassword_txtBox.TabStop = false;
            newPassword_txtBox.UseSystemPasswordChar = true;
            // 
            // textBox8
            // 
            textBox8.BackColor = Color.White;
            textBox8.BorderStyle = BorderStyle.None;
            textBox8.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox8.Location = new Point(28, 155);
            textBox8.Margin = new Padding(4);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.Size = new Size(175, 27);
            textBox8.TabIndex = 13;
            textBox8.TabStop = false;
            textBox8.Text = "Nhập lại mật khẩu:";
            // 
            // confirmnewPassword_txtBox
            // 
            confirmnewPassword_txtBox.BackColor = Color.White;
            confirmnewPassword_txtBox.BorderStyle = BorderStyle.FixedSingle;
            confirmnewPassword_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            confirmnewPassword_txtBox.Location = new Point(233, 153);
            confirmnewPassword_txtBox.Margin = new Padding(4);
            confirmnewPassword_txtBox.Name = "confirmnewPassword_txtBox";
            confirmnewPassword_txtBox.Size = new Size(334, 34);
            confirmnewPassword_txtBox.TabIndex = 7;
            confirmnewPassword_txtBox.TabStop = false;
            confirmnewPassword_txtBox.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(726, 170);
            label2.Name = "label2";
            label2.Size = new Size(157, 30);
            label2.TabIndex = 23;
            label2.Text = "Đổi mật khẩu?";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(51, 119);
            label3.Name = "label3";
            label3.Size = new Size(298, 30);
            label3.TabIndex = 24;
            label3.Text = "Thông tin tài khoản cá nhân ";
            label3.Click += label3_Click;
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 2;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.SteelBlue;
            button8.Location = new Point(990, 747);
            button8.Name = "button8";
            button8.Size = new Size(150, 55);
            button8.TabIndex = 69;
            button8.Text = "Quay lại";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // bunifuShadowPanel3
            // 
            bunifuShadowPanel3.BackColor = Color.Transparent;
            bunifuShadowPanel3.BorderColor = Color.FromArgb(224, 224, 224);
            bunifuShadowPanel3.BorderRadius = 1;
            bunifuShadowPanel3.BorderThickness = 1;
            bunifuShadowPanel3.Controls.Add(id_txtBox);
            bunifuShadowPanel3.Controls.Add(textBox7);
            bunifuShadowPanel3.Controls.Add(textBox11);
            bunifuShadowPanel3.Controls.Add(textBox10);
            bunifuShadowPanel3.Controls.Add(textBox9);
            bunifuShadowPanel3.Controls.Add(birthday_Dtp);
            bunifuShadowPanel3.Controls.Add(username_txtBox);
            bunifuShadowPanel3.Controls.Add(phonenumber_txtBox);
            bunifuShadowPanel3.Controls.Add(fullname_txtBox);
            bunifuShadowPanel3.Controls.Add(textBox2);
            bunifuShadowPanel3.Controls.Add(email_txtBox);
            bunifuShadowPanel3.Controls.Add(textBox1);
            bunifuShadowPanel3.FillStyle = Bunifu.UI.WinForms.BunifuShadowPanel.FillStyles.Solid;
            bunifuShadowPanel3.GradientMode = Bunifu.UI.WinForms.BunifuShadowPanel.GradientModes.Vertical;
            bunifuShadowPanel3.Location = new Point(51, 170);
            bunifuShadowPanel3.Name = "bunifuShadowPanel3";
            bunifuShadowPanel3.PanelColor = Color.White;
            bunifuShadowPanel3.PanelColor2 = Color.White;
            bunifuShadowPanel3.ShadowColor = Color.White;
            bunifuShadowPanel3.ShadowDept = 2;
            bunifuShadowPanel3.ShadowDepth = 5;
            bunifuShadowPanel3.ShadowStyle = Bunifu.UI.WinForms.BunifuShadowPanel.ShadowStyles.Surrounded;
            bunifuShadowPanel3.ShadowTopLeftVisible = false;
            bunifuShadowPanel3.Size = new Size(627, 632);
            bunifuShadowPanel3.Style = Bunifu.UI.WinForms.BunifuShadowPanel.BevelStyles.Flat;
            bunifuShadowPanel3.TabIndex = 73;
            // 
            // password_panel
            // 
            password_panel.BackColor = Color.Transparent;
            password_panel.BorderColor = Color.FromArgb(224, 224, 224);
            password_panel.BorderRadius = 1;
            password_panel.BorderThickness = 1;
            password_panel.Controls.Add(newPassword_txtBox);
            password_panel.Controls.Add(confirmnewPassword_txtBox);
            password_panel.Controls.Add(textBox8);
            password_panel.Controls.Add(textBox5);
            password_panel.Controls.Add(oldPassword_txtBox);
            password_panel.Controls.Add(textBox3);
            password_panel.FillStyle = Bunifu.UI.WinForms.BunifuShadowPanel.FillStyles.Solid;
            password_panel.GradientMode = Bunifu.UI.WinForms.BunifuShadowPanel.GradientModes.Vertical;
            password_panel.Location = new Point(726, 219);
            password_panel.Name = "password_panel";
            password_panel.PanelColor = Color.White;
            password_panel.PanelColor2 = Color.White;
            password_panel.ShadowColor = Color.White;
            password_panel.ShadowDept = 2;
            password_panel.ShadowDepth = 5;
            password_panel.ShadowStyle = Bunifu.UI.WinForms.BunifuShadowPanel.ShadowStyles.Surrounded;
            password_panel.ShadowTopLeftVisible = false;
            password_panel.Size = new Size(595, 217);
            password_panel.Style = Bunifu.UI.WinForms.BunifuShadowPanel.BevelStyles.Flat;
            password_panel.TabIndex = 74;
            // 
            // changePassword_chkBox
            // 
            changePassword_chkBox.AllowBindingControlAnimation = true;
            changePassword_chkBox.AllowBindingControlColorChanges = false;
            changePassword_chkBox.AllowBindingControlLocation = true;
            changePassword_chkBox.AllowCheckBoxAnimation = false;
            changePassword_chkBox.AllowCheckmarkAnimation = true;
            changePassword_chkBox.AllowOnHoverStates = true;
            changePassword_chkBox.AutoCheck = true;
            changePassword_chkBox.BackColor = Color.Transparent;
            changePassword_chkBox.BackgroundImage = (Image)resources.GetObject("changePassword_chkBox.BackgroundImage");
            changePassword_chkBox.BackgroundImageLayout = ImageLayout.Zoom;
            changePassword_chkBox.BindingControlPosition = Bunifu.UI.WinForms.BunifuCheckBox.BindingControlPositions.Right;
            changePassword_chkBox.BorderRadius = 12;
            changePassword_chkBox.Checked = true;
            changePassword_chkBox.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked;
            changePassword_chkBox.CustomCheckmarkImage = null;
            changePassword_chkBox.Location = new Point(889, 170);
            changePassword_chkBox.MinimumSize = new Size(17, 17);
            changePassword_chkBox.Name = "changePassword_chkBox";
            changePassword_chkBox.OnCheck.BorderColor = Color.SteelBlue;
            changePassword_chkBox.OnCheck.BorderRadius = 12;
            changePassword_chkBox.OnCheck.BorderThickness = 2;
            changePassword_chkBox.OnCheck.CheckBoxColor = Color.SteelBlue;
            changePassword_chkBox.OnCheck.CheckmarkColor = Color.White;
            changePassword_chkBox.OnCheck.CheckmarkThickness = 2;
            changePassword_chkBox.OnDisable.BorderColor = Color.LightGray;
            changePassword_chkBox.OnDisable.BorderRadius = 12;
            changePassword_chkBox.OnDisable.BorderThickness = 2;
            changePassword_chkBox.OnDisable.CheckBoxColor = Color.Transparent;
            changePassword_chkBox.OnDisable.CheckmarkColor = Color.LightGray;
            changePassword_chkBox.OnDisable.CheckmarkThickness = 2;
            changePassword_chkBox.OnHoverChecked.BorderColor = Color.FromArgb(105, 181, 255);
            changePassword_chkBox.OnHoverChecked.BorderRadius = 12;
            changePassword_chkBox.OnHoverChecked.BorderThickness = 2;
            changePassword_chkBox.OnHoverChecked.CheckBoxColor = Color.FromArgb(105, 181, 255);
            changePassword_chkBox.OnHoverChecked.CheckmarkColor = Color.White;
            changePassword_chkBox.OnHoverChecked.CheckmarkThickness = 2;
            changePassword_chkBox.OnHoverUnchecked.BorderColor = Color.FromArgb(105, 181, 255);
            changePassword_chkBox.OnHoverUnchecked.BorderRadius = 12;
            changePassword_chkBox.OnHoverUnchecked.BorderThickness = 1;
            changePassword_chkBox.OnHoverUnchecked.CheckBoxColor = Color.Transparent;
            changePassword_chkBox.OnUncheck.BorderColor = Color.DarkGray;
            changePassword_chkBox.OnUncheck.BorderRadius = 12;
            changePassword_chkBox.OnUncheck.BorderThickness = 1;
            changePassword_chkBox.OnUncheck.CheckBoxColor = Color.Transparent;
            changePassword_chkBox.Size = new Size(32, 32);
            changePassword_chkBox.Style = Bunifu.UI.WinForms.BunifuCheckBox.CheckBoxStyles.Bunifu;
            changePassword_chkBox.TabIndex = 75;
            changePassword_chkBox.ThreeState = false;
            changePassword_chkBox.ToolTipText = null;
            changePassword_chkBox.CheckedChanged += changePassword_chkBox_CheckedChanged;
            // 
            // UserInfoForm
            // 
            AcceptButton = updateUserInfo_Btn;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1378, 844);
            Controls.Add(changePassword_chkBox);
            Controls.Add(label2);
            Controls.Add(password_panel);
            Controls.Add(bunifuShadowPanel3);
            Controls.Add(button8);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(updateUserInfo_Btn);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "UserInfoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chỉnh sửa thông tin";
            bunifuShadowPanel3.ResumeLayout(false);
            bunifuShadowPanel3.PerformLayout();
            password_panel.ResumeLayout(false);
            password_panel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button updateUserInfo_Btn;
        private TextBox username_txtBox;
        private TextBox fullname_txtBox;
        private TextBox id_txtBox;
        private TextBox textBox2;
        private TextBox phonenumber_txtBox;
        private TextBox email_txtBox;
        private TextBox textBox7;
        private TextBox textBox9;
        private TextBox textBox10;
        private TextBox textBox11;
        private TextBox textBox1;
        private TextBox NgaySinh_txtBox;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker birthday_Dtp;
        private Label label1;
        private TextBox textBox5;
        private TextBox textBox3;
        private TextBox oldPassword_txtBox;
        private TextBox newPassword_txtBox;
        private TextBox textBox8;
        private TextBox confirmnewPassword_txtBox;
        private Label label2;
        private Label label3;
        private Button button8;
        private Bunifu.UI.WinForms.BunifuShadowPanel bunifuShadowPanel3;
        private Bunifu.UI.WinForms.BunifuShadowPanel password_panel;
        private Bunifu.UI.WinForms.BunifuCheckBox changePassword_chkBox;
    }
}