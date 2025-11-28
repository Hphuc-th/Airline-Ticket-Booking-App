namespace Service
{
    partial class UserForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserForm));
            bookingTicket_Btn = new Button();
            username_txtBox = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            LookUp_Btn = new Button();
            setting_Btn = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            bunifuGradientPanel1 = new Bunifu.UI.WinForms.BunifuGradientPanel();
            button4 = new Button();
            button3 = new Button();
            label11 = new Label();
            pictureBox2 = new PictureBox();
            button1 = new Button();
            label4 = new Label();
            pictureBox3 = new PictureBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            bunifuGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // bookingTicket_Btn
            // 
            bookingTicket_Btn.BackColor = Color.White;
            bookingTicket_Btn.BackgroundImage = Properties.Resources.ticket;
            bookingTicket_Btn.BackgroundImageLayout = ImageLayout.Stretch;
            bookingTicket_Btn.Cursor = Cursors.Hand;
            bookingTicket_Btn.FlatAppearance.BorderSize = 0;
            bookingTicket_Btn.FlatStyle = FlatStyle.Flat;
            bookingTicket_Btn.Font = new Font("Segoe UI", 10F);
            bookingTicket_Btn.ForeColor = Color.WhiteSmoke;
            bookingTicket_Btn.Location = new Point(887, 512);
            bookingTicket_Btn.Margin = new Padding(4);
            bookingTicket_Btn.Name = "bookingTicket_Btn";
            bookingTicket_Btn.Size = new Size(120, 120);
            bookingTicket_Btn.TabIndex = 7;
            bookingTicket_Btn.TextAlign = ContentAlignment.BottomCenter;
            bookingTicket_Btn.UseVisualStyleBackColor = false;
            bookingTicket_Btn.Click += bookingTicket_Btn_Click;
            // 
            // username_txtBox
            // 
            username_txtBox.BackColor = Color.White;
            username_txtBox.BorderStyle = BorderStyle.None;
            username_txtBox.Enabled = false;
            username_txtBox.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            username_txtBox.ForeColor = Color.Black;
            username_txtBox.Location = new Point(898, 408);
            username_txtBox.Margin = new Padding(4);
            username_txtBox.Multiline = true;
            username_txtBox.Name = "username_txtBox";
            username_txtBox.PlaceholderText = "Đỗ Minh Nghiêm";
            username_txtBox.ReadOnly = true;
            username_txtBox.Size = new Size(262, 47);
            username_txtBox.TabIndex = 2;
            username_txtBox.TabStop = false;
            username_txtBox.TextAlign = HorizontalAlignment.Center;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(254, 245, 244);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            textBox2.Location = new Point(25, 56);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(747, 36);
            textBox2.TabIndex = 10;
            textBox2.TabStop = false;
            textBox2.Text = "Danh sách chuyến bay";
            textBox2.TextAlign = HorizontalAlignment.Center;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.FromArgb(254, 245, 244);
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            textBox3.Location = new Point(812, 282);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(471, 36);
            textBox3.TabIndex = 12;
            textBox3.TabStop = false;
            textBox3.Text = "Danh sách vé đã đặt";
            textBox3.TextAlign = HorizontalAlignment.Center;
            // 
            // LookUp_Btn
            // 
            LookUp_Btn.BackColor = Color.White;
            LookUp_Btn.BackgroundImage = Properties.Resources.history;
            LookUp_Btn.BackgroundImageLayout = ImageLayout.Stretch;
            LookUp_Btn.Cursor = Cursors.Hand;
            LookUp_Btn.FlatAppearance.BorderSize = 0;
            LookUp_Btn.FlatStyle = FlatStyle.Flat;
            LookUp_Btn.Font = new Font("Segoe UI", 10F);
            LookUp_Btn.ForeColor = Color.WhiteSmoke;
            LookUp_Btn.Location = new Point(1075, 531);
            LookUp_Btn.Margin = new Padding(4);
            LookUp_Btn.Name = "LookUp_Btn";
            LookUp_Btn.Size = new Size(85, 85);
            LookUp_Btn.TabIndex = 12;
            LookUp_Btn.TextAlign = ContentAlignment.BottomLeft;
            LookUp_Btn.UseVisualStyleBackColor = false;
            LookUp_Btn.Click += LookUp_Btn_Click;
            // 
            // setting_Btn
            // 
            setting_Btn.BackColor = Color.White;
            setting_Btn.BackgroundImage = Properties.Resources.user_setting;
            setting_Btn.BackgroundImageLayout = ImageLayout.Stretch;
            setting_Btn.Cursor = Cursors.Hand;
            setting_Btn.FlatAppearance.BorderSize = 0;
            setting_Btn.FlatStyle = FlatStyle.Flat;
            setting_Btn.Font = new Font("Segoe UI", 10F);
            setting_Btn.ForeColor = Color.WhiteSmoke;
            setting_Btn.Location = new Point(1220, 512);
            setting_Btn.Margin = new Padding(4);
            setting_Btn.Name = "setting_Btn";
            setting_Btn.Size = new Size(119, 118);
            setting_Btn.TabIndex = 13;
            setting_Btn.TextAlign = ContentAlignment.BottomLeft;
            setting_Btn.UseVisualStyleBackColor = false;
            setting_Btn.Click += setting_Btn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.person;
            pictureBox1.Location = new Point(964, 272);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(130, 129);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(912, 634);
            label1.Name = "label1";
            label1.Size = new Size(70, 28);
            label1.TabIndex = 20;
            label1.Text = "Đặt vé";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(1083, 634);
            label2.Name = "label2";
            label2.Size = new Size(77, 28);
            label2.TabIndex = 21;
            label2.Text = "Tra cứu";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(1242, 634);
            label3.Name = "label3";
            label3.Size = new Size(74, 28);
            label3.TabIndex = 22;
            label3.Text = "Cài đặt";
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
            bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            bunifuGradientPanel1.Quality = 10;
            bunifuGradientPanel1.Size = new Size(1420, 75);
            bunifuGradientPanel1.TabIndex = 28;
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
            button4.Location = new Point(1230, 13);
            button4.Name = "button4";
            button4.Size = new Size(45, 45);
            button4.TabIndex = 29;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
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
            button3.Location = new Point(1304, 10);
            button3.Name = "button3";
            button3.Size = new Size(50, 50);
            button3.TabIndex = 28;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ButtonHighlight;
            label11.Location = new Point(84, 15);
            label11.Name = "label11";
            label11.Size = new Size(164, 41);
            label11.TabIndex = 28;
            label11.Text = "AIRPLANE";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.plane_icon;
            pictureBox2.Location = new Point(19, 10);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 28;
            pictureBox2.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = Properties.Resources.planelist;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(718, 526);
            button1.Name = "button1";
            button1.Size = new Size(90, 90);
            button1.TabIndex = 29;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(706, 634);
            label4.Name = "label4";
            label4.Size = new Size(119, 28);
            label4.TabIndex = 30;
            label4.Text = "Chuyến bay";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.noidung;
            pictureBox3.Location = new Point(56, 208);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(581, 478);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 31;
            pictureBox3.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Variable Display", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DodgerBlue;
            label5.Location = new Point(83, 672);
            label5.Name = "label5";
            label5.Size = new Size(538, 80);
            label5.TabIndex = 32;
            label5.Text = "Airplane xin chào!";
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1378, 851);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(bunifuGradientPanel1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(username_txtBox);
            Controls.Add(setting_Btn);
            Controls.Add(LookUp_Btn);
            Controls.Add(bookingTicket_Btn);
            Controls.Add(pictureBox3);
            DoubleBuffered = true;
            ForeColor = SystemColors.HotTrack;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "UserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang chủ";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            bunifuGradientPanel1.ResumeLayout(false);
            bunifuGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStripMenuItem adminToolStripMenuItem;
        private ToolStripMenuItem staffToolStripMenuItem;
        private Button bookingTicket_Btn;
        private TextBox username_txtBox;
        private DataGridView flightDgv;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button LookUp_Btn;
        private Button setting_Btn;
        private TextBox textBox5;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Bunifu.UI.WinForms.BunifuGradientPanel bunifuGradientPanel1;
        private Button button4;
        private Button button3;
        private Label label11;
        private PictureBox pictureBox2;
        private Button button1;
        private Label label4;
        private PictureBox pictureBox3;
        private Label label5;
    }
}