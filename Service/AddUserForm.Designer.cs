namespace Service
{
    partial class AddUserForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddUserForm));
            username_txtBox = new TextBox();
            userRole_comboBox = new ComboBox();
            Add_btn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // username_txtBox
            // 
            username_txtBox.BackColor = Color.White;
            username_txtBox.BorderStyle = BorderStyle.FixedSingle;
            username_txtBox.Font = new Font("Segoe UI", 11F);
            username_txtBox.Location = new Point(35, 216);
            username_txtBox.Margin = new Padding(4);
            username_txtBox.Name = "username_txtBox";
            username_txtBox.Size = new Size(372, 37);
            username_txtBox.TabIndex = 22;
            // 
            // userRole_comboBox
            // 
            userRole_comboBox.Font = new Font("Segoe UI", 10F);
            userRole_comboBox.FormattingEnabled = true;
            userRole_comboBox.Items.AddRange(new object[] { "0", "1", "2" });
            userRole_comboBox.Location = new Point(35, 341);
            userRole_comboBox.Margin = new Padding(4);
            userRole_comboBox.Name = "userRole_comboBox";
            userRole_comboBox.Size = new Size(200, 36);
            userRole_comboBox.TabIndex = 24;
            // 
            // Add_btn
            // 
            Add_btn.BackColor = Color.SteelBlue;
            Add_btn.FlatStyle = FlatStyle.Flat;
            Add_btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Add_btn.ForeColor = Color.WhiteSmoke;
            Add_btn.Location = new Point(35, 429);
            Add_btn.Margin = new Padding(4);
            Add_btn.Name = "Add_btn";
            Add_btn.Size = new Size(100, 40);
            Add_btn.TabIndex = 25;
            Add_btn.Text = "Thêm";
            Add_btn.UseVisualStyleBackColor = false;
            Add_btn.Click += Add_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(35, 35);
            label1.Name = "label1";
            label1.Size = new Size(311, 41);
            label1.TabIndex = 26;
            label1.Text = "THÊM NGƯỜI DÙNG";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(35, 92);
            label2.Name = "label2";
            label2.Size = new Size(254, 28);
            label2.TabIndex = 27;
            label2.Text = "Nhập thông tin người dùng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(35, 169);
            label3.Name = "label3";
            label3.Size = new Size(144, 28);
            label3.TabIndex = 28;
            label3.Text = "Tên đăng nhập:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(35, 295);
            label4.Name = "label4";
            label4.Size = new Size(109, 28);
            label4.TabIndex = 29;
            label4.Text = "Cấp quyền:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.female_employee;
            pictureBox1.Location = new Point(442, 138);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(315, 331);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // AddUserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(795, 504);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Add_btn);
            Controls.Add(username_txtBox);
            Controls.Add(userRole_comboBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "AddUserForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm người dùng";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox userName_txtBox;
        private ComboBox userRole_comboBox;
        private Button Add_btn;
        private TextBox username_txtBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
    }
}