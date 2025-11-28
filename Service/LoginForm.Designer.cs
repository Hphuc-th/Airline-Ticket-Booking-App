namespace Service
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            Username_txtBox = new TextBox();
            Password_txtBox = new TextBox();
            Login_Btn = new Button();
            Register_Btn = new Button();
            rmb_chkBox = new CheckBox();
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            bunifuGradientPanel1 = new Bunifu.UI.WinForms.BunifuGradientPanel();
            label4 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox12 = new PictureBox();
            pictureBox13 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox11 = new PictureBox();
            panel1.SuspendLayout();
            bunifuGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            SuspendLayout();
            // 
            // Username_txtBox
            // 
            Username_txtBox.BorderStyle = BorderStyle.FixedSingle;
            Username_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Username_txtBox.Location = new Point(106, 223);
            Username_txtBox.Margin = new Padding(4);
            Username_txtBox.MaxLength = 255;
            Username_txtBox.Name = "Username_txtBox";
            Username_txtBox.PlaceholderText = "  username";
            Username_txtBox.Size = new Size(400, 34);
            Username_txtBox.TabIndex = 0;
            // 
            // Password_txtBox
            // 
            Password_txtBox.BorderStyle = BorderStyle.FixedSingle;
            Password_txtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Password_txtBox.Location = new Point(106, 323);
            Password_txtBox.Margin = new Padding(4);
            Password_txtBox.MaxLength = 255;
            Password_txtBox.Name = "Password_txtBox";
            Password_txtBox.PlaceholderText = "  password";
            Password_txtBox.Size = new Size(400, 34);
            Password_txtBox.TabIndex = 1;
            Password_txtBox.UseSystemPasswordChar = true;
            // 
            // Login_Btn
            // 
            Login_Btn.BackColor = Color.FromArgb(36, 58, 167);
            Login_Btn.Cursor = Cursors.Hand;
            Login_Btn.FlatAppearance.BorderColor = Color.White;
            Login_Btn.FlatAppearance.BorderSize = 0;
            Login_Btn.FlatStyle = FlatStyle.Flat;
            Login_Btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            Login_Btn.ForeColor = Color.White;
            Login_Btn.Location = new Point(106, 469);
            Login_Btn.Margin = new Padding(4);
            Login_Btn.Name = "Login_Btn";
            Login_Btn.Size = new Size(400, 50);
            Login_Btn.TabIndex = 2;
            Login_Btn.Text = "Đăng Nhập";
            Login_Btn.UseVisualStyleBackColor = false;
            Login_Btn.Click += login_Btn_Click;
            // 
            // Register_Btn
            // 
            Register_Btn.Cursor = Cursors.Hand;
            Register_Btn.FlatStyle = FlatStyle.Flat;
            Register_Btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            Register_Btn.ForeColor = Color.FromArgb(36, 58, 167);
            Register_Btn.Location = new Point(106, 539);
            Register_Btn.Margin = new Padding(4);
            Register_Btn.Name = "Register_Btn";
            Register_Btn.Size = new Size(400, 50);
            Register_Btn.TabIndex = 3;
            Register_Btn.Text = "Đăng Ký";
            Register_Btn.UseVisualStyleBackColor = true;
            Register_Btn.Click += Register_Btn_Click;
            // 
            // rmb_chkBox
            // 
            rmb_chkBox.AutoSize = true;
            rmb_chkBox.BackColor = Color.Transparent;
            rmb_chkBox.Cursor = Cursors.Hand;
            rmb_chkBox.Font = new Font("Segoe UI", 10F);
            rmb_chkBox.ForeColor = Color.Black;
            rmb_chkBox.Location = new Point(106, 389);
            rmb_chkBox.Margin = new Padding(4);
            rmb_chkBox.Name = "rmb_chkBox";
            rmb_chkBox.Size = new Size(107, 32);
            rmb_chkBox.TabIndex = 4;
            rmb_chkBox.Text = "Ghi nhớ";
            rmb_chkBox.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BackgroundImageLayout = ImageLayout.None;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(Username_txtBox);
            panel1.Controls.Add(Password_txtBox);
            panel1.Controls.Add(Register_Btn);
            panel1.Controls.Add(rmb_chkBox);
            panel1.Controls.Add(Login_Btn);
            panel1.Location = new Point(712, 71);
            panel1.Name = "panel1";
            panel1.Size = new Size(599, 712);
            panel1.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(106, 281);
            label3.Name = "label3";
            label3.Size = new Size(98, 28);
            label3.TabIndex = 7;
            label3.Text = "Mật khẩu:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(106, 182);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 6;
            label2.Text = "Tên đăng nhập:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(36, 58, 167);
            label1.Location = new Point(175, 66);
            label1.Name = "label1";
            label1.Size = new Size(268, 54);
            label1.TabIndex = 5;
            label1.Text = "ĐĂNG NHẬP";
            // 
            // bunifuGradientPanel1
            // 
            bunifuGradientPanel1.BackColor = Color.Transparent;
            bunifuGradientPanel1.BackgroundImage = (Image)resources.GetObject("bunifuGradientPanel1.BackgroundImage");
            bunifuGradientPanel1.BackgroundImageLayout = ImageLayout.Stretch;
            bunifuGradientPanel1.BorderRadius = 1;
            bunifuGradientPanel1.Controls.Add(label4);
            bunifuGradientPanel1.Controls.Add(pictureBox3);
            bunifuGradientPanel1.Controls.Add(pictureBox12);
            bunifuGradientPanel1.Controls.Add(pictureBox13);
            bunifuGradientPanel1.Controls.Add(pictureBox10);
            bunifuGradientPanel1.Controls.Add(pictureBox9);
            bunifuGradientPanel1.Controls.Add(pictureBox8);
            bunifuGradientPanel1.Controls.Add(pictureBox7);
            bunifuGradientPanel1.Controls.Add(pictureBox1);
            bunifuGradientPanel1.Controls.Add(pictureBox11);
            bunifuGradientPanel1.GradientBottomLeft = Color.FromArgb(36, 58, 167);
            bunifuGradientPanel1.GradientBottomRight = Color.LightSkyBlue;
            bunifuGradientPanel1.GradientTopLeft = Color.MidnightBlue;
            bunifuGradientPanel1.GradientTopRight = Color.FromArgb(0, 0, 64);
            bunifuGradientPanel1.Location = new Point(0, 0);
            bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            bunifuGradientPanel1.Quality = 10;
            bunifuGradientPanel1.Size = new Size(1400, 900);
            bunifuGradientPanel1.TabIndex = 17;
            bunifuGradientPanel1.Click += bunifuGradientPanel1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.LightSkyBlue;
            label4.Location = new Point(214, 608);
            label4.Name = "label4";
            label4.Size = new Size(273, 67);
            label4.TabIndex = 8;
            label4.Text = "AIRPLANE";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.snow;
            pictureBox3.Location = new Point(231, 49);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(60, 60);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 14;
            pictureBox3.TabStop = false;
            // 
            // pictureBox12
            // 
            pictureBox12.Image = Properties.Resources.snow;
            pictureBox12.Location = new Point(105, 306);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(60, 60);
            pictureBox12.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox12.TabIndex = 11;
            pictureBox12.TabStop = false;
            // 
            // pictureBox13
            // 
            pictureBox13.Image = Properties.Resources.snow;
            pictureBox13.Location = new Point(1317, 394);
            pictureBox13.Name = "pictureBox13";
            pictureBox13.Size = new Size(60, 60);
            pictureBox13.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox13.TabIndex = 12;
            pictureBox13.TabStop = false;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = Properties.Resources.snow;
            pictureBox10.Location = new Point(530, 723);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(60, 60);
            pictureBox10.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox10.TabIndex = 9;
            pictureBox10.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = Properties.Resources.snow;
            pictureBox9.Location = new Point(1292, 32);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(60, 60);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 8;
            pictureBox9.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = Properties.Resources.snow;
            pictureBox8.Location = new Point(674, 306);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(60, 60);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 7;
            pictureBox8.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.snow;
            pictureBox7.Location = new Point(30, 540);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(95, 95);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 6;
            pictureBox7.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.plane_icon;
            pictureBox1.Location = new Point(157, 236);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(394, 369);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox11
            // 
            pictureBox11.Image = Properties.Resources.snow;
            pictureBox11.Location = new Point(1158, 752);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(60, 60);
            pictureBox11.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox11.TabIndex = 10;
            pictureBox11.TabStop = false;
            // 
            // LoginForm
            // 
            AcceptButton = Login_Btn;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1378, 844);
            Controls.Add(panel1);
            Controls.Add(bunifuGradientPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            bunifuGradientPanel1.ResumeLayout(false);
            bunifuGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox Username_txtBox;
        private TextBox Password_txtBox;
        private Button Login_Btn;
        private Button Register_Btn;
        private CheckBox rmb_chkBox;
        private Panel panel1;
        private Bunifu.UI.WinForms.BunifuGradientPanel bunifuGradientPanel1;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox12;
        private PictureBox pictureBox10;
        private PictureBox pictureBox9;
        private PictureBox pictureBox8;
        private PictureBox pictureBox7;
        private PictureBox pictureBox11;
        private PictureBox pictureBox3;
        private PictureBox pictureBox13;
        private Label label4;
    }
}