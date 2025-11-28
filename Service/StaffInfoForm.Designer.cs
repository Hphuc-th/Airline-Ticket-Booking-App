using DataAccess.DAO;
using DataAccess.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Service
{
    partial class StaffInfoForm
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
            ComponentResourceManager resources = new ComponentResourceManager(typeof(StaffInfoForm));
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            phoneNumber_txtBox = new TextBox();
            ID_txtBox = new TextBox();
            textBox4 = new TextBox();
            fullName_txtBox = new TextBox();
            UpdateInfo_Btn = new Button();
            textBox1 = new TextBox();
            email_txtBox = new TextBox();
            textBox12 = new TextBox();
            BirthDay = new DateTimePicker();
            label1 = new Label();
            label3 = new Label();
            username_txtBox = new TextBox();
            textBox7 = new TextBox();
            NewPassword_txtBox = new TextBox();
            label2 = new Label();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox8 = new TextBox();
            ConfirmNewPassword_txtBox = new TextBox();
            OldPassword_txtBox = new TextBox();
            button8 = new Button();
            panel1 = new Panel();
            ChangePass_chkBox = new Bunifu.UI.WinForms.BunifuCheckBox();
            password_panel = new Bunifu.UI.WinForms.BunifuShadowPanel();
            bunifuShadowPanel1 = new Bunifu.UI.WinForms.BunifuShadowPanel();
            panel1.SuspendLayout();
            password_panel.SuspendLayout();
            bunifuShadowPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI", 10F);
            textBox3.ForeColor = Color.Black;
            textBox3.Location = new Point(32, 376);
            textBox3.Margin = new Padding(4);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 11;
            textBox3.TabStop = false;
            textBox3.Text = "Số điện thoại:";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.ForeColor = Color.Black;
            textBox2.Location = new Point(33, 233);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(124, 27);
            textBox2.TabIndex = 10;
            textBox2.TabStop = false;
            textBox2.Text = "ID/ CCCD:";
            // 
            // phoneNumber_txtBox
            // 
            phoneNumber_txtBox.BackColor = Color.White;
            phoneNumber_txtBox.BorderStyle = BorderStyle.FixedSingle;
            phoneNumber_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            phoneNumber_txtBox.ForeColor = Color.Black;
            phoneNumber_txtBox.Location = new Point(186, 374);
            phoneNumber_txtBox.Margin = new Padding(4);
            phoneNumber_txtBox.Name = "phoneNumber_txtBox";
            phoneNumber_txtBox.Size = new Size(350, 34);
            phoneNumber_txtBox.TabIndex = 8;
            phoneNumber_txtBox.TabStop = false;
            // 
            // ID_txtBox
            // 
            ID_txtBox.BackColor = Color.White;
            ID_txtBox.BorderStyle = BorderStyle.FixedSingle;
            ID_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID_txtBox.ForeColor = Color.Black;
            ID_txtBox.Location = new Point(186, 231);
            ID_txtBox.Margin = new Padding(4);
            ID_txtBox.Name = "ID_txtBox";
            ID_txtBox.Size = new Size(350, 34);
            ID_txtBox.TabIndex = 7;
            ID_txtBox.TabStop = false;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Font = new Font("Segoe UI", 10F);
            textBox4.ForeColor = Color.Black;
            textBox4.Location = new Point(33, 302);
            textBox4.Margin = new Padding(4);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 4;
            textBox4.TabStop = false;
            textBox4.Text = "Email:";
            // 
            // fullName_txtBox
            // 
            fullName_txtBox.BackColor = Color.White;
            fullName_txtBox.BorderStyle = BorderStyle.FixedSingle;
            fullName_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fullName_txtBox.ForeColor = Color.Black;
            fullName_txtBox.Location = new Point(186, 101);
            fullName_txtBox.Margin = new Padding(4);
            fullName_txtBox.Name = "fullName_txtBox";
            fullName_txtBox.Size = new Size(350, 34);
            fullName_txtBox.TabIndex = 3;
            fullName_txtBox.TabStop = false;
            fullName_txtBox.TextChanged += fullName_txtBox_TextChanged;
            // 
            // UpdateInfo_Btn
            // 
            UpdateInfo_Btn.BackColor = Color.SteelBlue;
            UpdateInfo_Btn.FlatStyle = FlatStyle.Flat;
            UpdateInfo_Btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UpdateInfo_Btn.ForeColor = Color.White;
            UpdateInfo_Btn.Location = new Point(1171, 731);
            UpdateInfo_Btn.Margin = new Padding(4);
            UpdateInfo_Btn.Name = "UpdateInfo_Btn";
            UpdateInfo_Btn.Size = new Size(150, 55);
            UpdateInfo_Btn.TabIndex = 20;
            UpdateInfo_Btn.Text = "Cập nhật";
            UpdateInfo_Btn.UseVisualStyleBackColor = false;
            UpdateInfo_Btn.Click += UpdateInfo_Btn_Click_1;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(32, 100);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 2;
            textBox1.TabStop = false;
            textBox1.Text = "Họ và tên:";
            // 
            // email_txtBox
            // 
            email_txtBox.BackColor = Color.White;
            email_txtBox.BorderStyle = BorderStyle.FixedSingle;
            email_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            email_txtBox.ForeColor = Color.Black;
            email_txtBox.Location = new Point(186, 300);
            email_txtBox.Margin = new Padding(4);
            email_txtBox.Name = "email_txtBox";
            email_txtBox.Size = new Size(350, 34);
            email_txtBox.TabIndex = 5;
            email_txtBox.TabStop = false;
            // 
            // textBox12
            // 
            textBox12.BackColor = Color.White;
            textBox12.BorderStyle = BorderStyle.None;
            textBox12.Font = new Font("Segoe UI", 10F);
            textBox12.ForeColor = Color.Black;
            textBox12.Location = new Point(31, 171);
            textBox12.Margin = new Padding(4);
            textBox12.Name = "textBox12";
            textBox12.ReadOnly = true;
            textBox12.Size = new Size(125, 27);
            textBox12.TabIndex = 23;
            textBox12.TabStop = false;
            textBox12.Text = "Ngày sinh:";
            // 
            // BirthDay
            // 
            BirthDay.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BirthDay.Format = DateTimePickerFormat.Short;
            BirthDay.Location = new Point(186, 166);
            BirthDay.Margin = new Padding(4);
            BirthDay.Name = "BirthDay";
            BirthDay.Size = new Size(350, 34);
            BirthDay.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(70, 63);
            label1.Name = "label1";
            label1.Size = new Size(335, 41);
            label1.TabIndex = 25;
            label1.Text = "THÔNG TIN CÁ NHÂN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(70, 130);
            label3.Name = "label3";
            label3.Size = new Size(292, 30);
            label3.TabIndex = 26;
            label3.Text = "Thông tin tài khoản cá nhân";
            // 
            // username_txtBox
            // 
            username_txtBox.BorderStyle = BorderStyle.FixedSingle;
            username_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            username_txtBox.Location = new Point(186, 33);
            username_txtBox.Name = "username_txtBox";
            username_txtBox.Size = new Size(350, 34);
            username_txtBox.TabIndex = 27;
            username_txtBox.TextChanged += username_txtBox_TextChanged_1;
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.White;
            textBox7.BorderStyle = BorderStyle.None;
            textBox7.Font = new Font("Segoe UI", 10F);
            textBox7.ForeColor = Color.Black;
            textBox7.Location = new Point(32, 35);
            textBox7.Margin = new Padding(4);
            textBox7.Name = "textBox7";
            textBox7.ReadOnly = true;
            textBox7.Size = new Size(147, 27);
            textBox7.TabIndex = 28;
            textBox7.TabStop = false;
            textBox7.Text = "Tên đăng nhập:";
            // 
            // NewPassword_txtBox
            // 
            NewPassword_txtBox.BackColor = Color.White;
            NewPassword_txtBox.BorderStyle = BorderStyle.FixedSingle;
            NewPassword_txtBox.Enabled = false;
            NewPassword_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NewPassword_txtBox.ForeColor = Color.Black;
            NewPassword_txtBox.Location = new Point(258, 98);
            NewPassword_txtBox.Margin = new Padding(4);
            NewPassword_txtBox.Name = "NewPassword_txtBox";
            NewPassword_txtBox.Size = new Size(334, 34);
            NewPassword_txtBox.TabIndex = 18;
            NewPassword_txtBox.TabStop = false;
            NewPassword_txtBox.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(695, 181);
            label2.Name = "label2";
            label2.Size = new Size(157, 30);
            label2.TabIndex = 29;
            label2.Text = "Đổi mật khẩu?";
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.White;
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Font = new Font("Segoe UI", 10F);
            textBox6.ForeColor = Color.Black;
            textBox6.Location = new Point(29, 30);
            textBox6.Margin = new Padding(4);
            textBox6.Name = "textBox6";
            textBox6.ReadOnly = true;
            textBox6.Size = new Size(125, 27);
            textBox6.TabIndex = 14;
            textBox6.TabStop = false;
            textBox6.Text = "Mật khẩu cũ:";
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.White;
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Font = new Font("Segoe UI", 10F);
            textBox5.ForeColor = Color.Black;
            textBox5.Location = new Point(29, 100);
            textBox5.Margin = new Padding(4);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 15;
            textBox5.TabStop = false;
            textBox5.Text = "Mật khẩu mới:";
            // 
            // textBox8
            // 
            textBox8.BackColor = Color.White;
            textBox8.BorderStyle = BorderStyle.None;
            textBox8.Font = new Font("Segoe UI", 10F);
            textBox8.ForeColor = Color.Black;
            textBox8.Location = new Point(29, 168);
            textBox8.Margin = new Padding(4);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.Size = new Size(221, 27);
            textBox8.TabIndex = 16;
            textBox8.TabStop = false;
            textBox8.Text = "Xác nhận mật khẩu mới:";
            // 
            // ConfirmNewPassword_txtBox
            // 
            ConfirmNewPassword_txtBox.BackColor = Color.White;
            ConfirmNewPassword_txtBox.BorderStyle = BorderStyle.FixedSingle;
            ConfirmNewPassword_txtBox.Enabled = false;
            ConfirmNewPassword_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConfirmNewPassword_txtBox.ForeColor = Color.Black;
            ConfirmNewPassword_txtBox.Location = new Point(258, 166);
            ConfirmNewPassword_txtBox.Margin = new Padding(4);
            ConfirmNewPassword_txtBox.Name = "ConfirmNewPassword_txtBox";
            ConfirmNewPassword_txtBox.Size = new Size(334, 34);
            ConfirmNewPassword_txtBox.TabIndex = 17;
            ConfirmNewPassword_txtBox.TabStop = false;
            ConfirmNewPassword_txtBox.UseSystemPasswordChar = true;
            // 
            // OldPassword_txtBox
            // 
            OldPassword_txtBox.BackColor = Color.White;
            OldPassword_txtBox.BorderStyle = BorderStyle.FixedSingle;
            OldPassword_txtBox.Enabled = false;
            OldPassword_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OldPassword_txtBox.ForeColor = Color.Black;
            OldPassword_txtBox.Location = new Point(258, 28);
            OldPassword_txtBox.Margin = new Padding(4);
            OldPassword_txtBox.Name = "OldPassword_txtBox";
            OldPassword_txtBox.Size = new Size(334, 34);
            OldPassword_txtBox.TabIndex = 19;
            OldPassword_txtBox.TabStop = false;
            OldPassword_txtBox.UseSystemPasswordChar = true;
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 2;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.SteelBlue;
            button8.Location = new Point(1005, 731);
            button8.Name = "button8";
            button8.Size = new Size(150, 55);
            button8.TabIndex = 68;
            button8.Text = "Quay lại";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(ChangePass_chkBox);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(password_panel);
            panel1.Controls.Add(bunifuShadowPanel1);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(UpdateInfo_Btn);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1400, 900);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // ChangePass_chkBox
            // 
            ChangePass_chkBox.AllowBindingControlAnimation = true;
            ChangePass_chkBox.AllowBindingControlColorChanges = false;
            ChangePass_chkBox.AllowBindingControlLocation = true;
            ChangePass_chkBox.AllowCheckBoxAnimation = false;
            ChangePass_chkBox.AllowCheckmarkAnimation = true;
            ChangePass_chkBox.AllowOnHoverStates = true;
            ChangePass_chkBox.AutoCheck = true;
            ChangePass_chkBox.BackColor = Color.Transparent;
            ChangePass_chkBox.BackgroundImage = (Image)resources.GetObject("ChangePass_chkBox.BackgroundImage");
            ChangePass_chkBox.BackgroundImageLayout = ImageLayout.Zoom;
            ChangePass_chkBox.BindingControlPosition = Bunifu.UI.WinForms.BunifuCheckBox.BindingControlPositions.Right;
            ChangePass_chkBox.BorderRadius = 12;
            ChangePass_chkBox.Checked = true;
            ChangePass_chkBox.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked;
            ChangePass_chkBox.CustomCheckmarkImage = null;
            ChangePass_chkBox.Location = new Point(858, 181);
            ChangePass_chkBox.MinimumSize = new Size(17, 17);
            ChangePass_chkBox.Name = "ChangePass_chkBox";
            ChangePass_chkBox.OnCheck.BorderColor = Color.SteelBlue;
            ChangePass_chkBox.OnCheck.BorderRadius = 12;
            ChangePass_chkBox.OnCheck.BorderThickness = 2;
            ChangePass_chkBox.OnCheck.CheckBoxColor = Color.SteelBlue;
            ChangePass_chkBox.OnCheck.CheckmarkColor = Color.White;
            ChangePass_chkBox.OnCheck.CheckmarkThickness = 2;
            ChangePass_chkBox.OnDisable.BorderColor = Color.LightGray;
            ChangePass_chkBox.OnDisable.BorderRadius = 12;
            ChangePass_chkBox.OnDisable.BorderThickness = 2;
            ChangePass_chkBox.OnDisable.CheckBoxColor = Color.Transparent;
            ChangePass_chkBox.OnDisable.CheckmarkColor = Color.LightGray;
            ChangePass_chkBox.OnDisable.CheckmarkThickness = 2;
            ChangePass_chkBox.OnHoverChecked.BorderColor = Color.FromArgb(105, 181, 255);
            ChangePass_chkBox.OnHoverChecked.BorderRadius = 12;
            ChangePass_chkBox.OnHoverChecked.BorderThickness = 2;
            ChangePass_chkBox.OnHoverChecked.CheckBoxColor = Color.FromArgb(105, 181, 255);
            ChangePass_chkBox.OnHoverChecked.CheckmarkColor = Color.White;
            ChangePass_chkBox.OnHoverChecked.CheckmarkThickness = 2;
            ChangePass_chkBox.OnHoverUnchecked.BorderColor = Color.FromArgb(105, 181, 255);
            ChangePass_chkBox.OnHoverUnchecked.BorderRadius = 12;
            ChangePass_chkBox.OnHoverUnchecked.BorderThickness = 1;
            ChangePass_chkBox.OnHoverUnchecked.CheckBoxColor = Color.Transparent;
            ChangePass_chkBox.OnUncheck.BorderColor = Color.DarkGray;
            ChangePass_chkBox.OnUncheck.BorderRadius = 12;
            ChangePass_chkBox.OnUncheck.BorderThickness = 1;
            ChangePass_chkBox.OnUncheck.CheckBoxColor = Color.Transparent;
            ChangePass_chkBox.Size = new Size(32, 32);
            ChangePass_chkBox.Style = Bunifu.UI.WinForms.BunifuCheckBox.CheckBoxStyles.Bunifu;
            ChangePass_chkBox.TabIndex = 72;
            ChangePass_chkBox.ThreeState = false;
            ChangePass_chkBox.ToolTipText = null;
            ChangePass_chkBox.CheckedChanged += ChangePass_chkBox_CheckedChanged;
            // 
            // password_panel
            // 
            password_panel.BackColor = Color.Transparent;
            password_panel.BorderColor = Color.FromArgb(224, 224, 224);
            password_panel.BorderRadius = 1;
            password_panel.BorderThickness = 1;
            password_panel.Controls.Add(NewPassword_txtBox);
            password_panel.Controls.Add(OldPassword_txtBox);
            password_panel.Controls.Add(ConfirmNewPassword_txtBox);
            password_panel.Controls.Add(textBox6);
            password_panel.Controls.Add(textBox8);
            password_panel.Controls.Add(textBox5);
            password_panel.FillStyle = Bunifu.UI.WinForms.BunifuShadowPanel.FillStyles.Solid;
            password_panel.GradientMode = Bunifu.UI.WinForms.BunifuShadowPanel.GradientModes.Vertical;
            password_panel.Location = new Point(696, 231);
            password_panel.Name = "password_panel";
            password_panel.PanelColor = Color.White;
            password_panel.PanelColor2 = Color.White;
            password_panel.ShadowColor = Color.White;
            password_panel.ShadowDept = 2;
            password_panel.ShadowDepth = 5;
            password_panel.ShadowStyle = Bunifu.UI.WinForms.BunifuShadowPanel.ShadowStyles.Surrounded;
            password_panel.ShadowTopLeftVisible = false;
            password_panel.Size = new Size(625, 233);
            password_panel.Style = Bunifu.UI.WinForms.BunifuShadowPanel.BevelStyles.Flat;
            password_panel.TabIndex = 71;
            // 
            // bunifuShadowPanel1
            // 
            bunifuShadowPanel1.BackColor = Color.White;
            bunifuShadowPanel1.BorderColor = Color.FromArgb(224, 224, 224);
            bunifuShadowPanel1.BorderRadius = 1;
            bunifuShadowPanel1.BorderThickness = 1;
            bunifuShadowPanel1.Controls.Add(BirthDay);
            bunifuShadowPanel1.Controls.Add(textBox3);
            bunifuShadowPanel1.Controls.Add(textBox2);
            bunifuShadowPanel1.Controls.Add(phoneNumber_txtBox);
            bunifuShadowPanel1.Controls.Add(textBox7);
            bunifuShadowPanel1.Controls.Add(ID_txtBox);
            bunifuShadowPanel1.Controls.Add(username_txtBox);
            bunifuShadowPanel1.Controls.Add(textBox4);
            bunifuShadowPanel1.Controls.Add(fullName_txtBox);
            bunifuShadowPanel1.Controls.Add(textBox1);
            bunifuShadowPanel1.Controls.Add(email_txtBox);
            bunifuShadowPanel1.Controls.Add(textBox12);
            bunifuShadowPanel1.FillStyle = Bunifu.UI.WinForms.BunifuShadowPanel.FillStyles.Solid;
            bunifuShadowPanel1.GradientMode = Bunifu.UI.WinForms.BunifuShadowPanel.GradientModes.Vertical;
            bunifuShadowPanel1.Location = new Point(70, 181);
            bunifuShadowPanel1.Name = "bunifuShadowPanel1";
            bunifuShadowPanel1.PanelColor = Color.White;
            bunifuShadowPanel1.PanelColor2 = Color.White;
            bunifuShadowPanel1.ShadowColor = Color.White;
            bunifuShadowPanel1.ShadowDept = 2;
            bunifuShadowPanel1.ShadowDepth = 5;
            bunifuShadowPanel1.ShadowStyle = Bunifu.UI.WinForms.BunifuShadowPanel.ShadowStyles.Surrounded;
            bunifuShadowPanel1.ShadowTopLeftVisible = false;
            bunifuShadowPanel1.Size = new Size(570, 605);
            bunifuShadowPanel1.Style = Bunifu.UI.WinForms.BunifuShadowPanel.BevelStyles.Flat;
            bunifuShadowPanel1.TabIndex = 70;
            // 
            // StaffInfoForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1378, 844);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "StaffInfoForm";
            Text = "StaffInfoForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            password_panel.ResumeLayout(false);
            password_panel.PerformLayout();
            bunifuShadowPanel1.ResumeLayout(false);
            bunifuShadowPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox phoneNumber_txtBox;
        private TextBox ID_txtBox;
        private TextBox textBox4;
        private TextBox fullName_txtBox;
        private Button UpdateInfo_Btn;
        private TextBox textBox1;
        private TextBox email_txtBox;
        private TextBox textBox12;
        private DateTimePicker BirthDay;
        private Label label1;
        private Label label3;
        private TextBox username_txtBox;
        private TextBox textBox7;
        private TextBox NewPassword_txtBox;
        private Label label2;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox8;
        private TextBox ConfirmNewPassword_txtBox;
        //private CheckBox ChangePass_chkBox;
        private TextBox OldPassword_txtBox;
        private Button button8;
        private Panel panel1;
        private Bunifu.UI.WinForms.BunifuShadowPanel bunifuShadowPanel1;
        private Bunifu.UI.WinForms.BunifuShadowPanel password_panel;
        private Bunifu.UI.WinForms.BunifuCheckBox ChangePass_chkBox;
    }
}