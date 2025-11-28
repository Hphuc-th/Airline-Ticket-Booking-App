namespace Service
{
    partial class KH_DanhSachChuyenBay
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KH_DanhSachChuyenBay));
            flights_Dgv = new DataGridView();
            UpcomingFlights_lable = new TextBox();
            button8 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)flights_Dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // flights_Dgv
            // 
            flights_Dgv.AllowUserToAddRows = false;
            flights_Dgv.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.SteelBlue;
            flights_Dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            flights_Dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            flights_Dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            flights_Dgv.BackgroundColor = Color.White;
            flights_Dgv.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.Transparent;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            flights_Dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            flights_Dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlDarkDark;
            dataGridViewCellStyle3.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            flights_Dgv.DefaultCellStyle = dataGridViewCellStyle3;
            flights_Dgv.GridColor = Color.SteelBlue;
            flights_Dgv.Location = new Point(62, 151);
            flights_Dgv.Margin = new Padding(4);
            flights_Dgv.Name = "flights_Dgv";
            flights_Dgv.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            flights_Dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            flights_Dgv.RowHeadersVisible = false;
            flights_Dgv.RowHeadersWidth = 51;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            flights_Dgv.RowsDefaultCellStyle = dataGridViewCellStyle5;
            flights_Dgv.RowTemplate.Height = 29;
            flights_Dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            flights_Dgv.Size = new Size(691, 642);
            flights_Dgv.TabIndex = 12;
            flights_Dgv.CellContentClick += flights_Dgv_CellContentClick;
            // 
            // UpcomingFlights_lable
            // 
            UpcomingFlights_lable.BackColor = Color.White;
            UpcomingFlights_lable.BorderStyle = BorderStyle.None;
            UpcomingFlights_lable.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UpcomingFlights_lable.ForeColor = Color.FromArgb(44, 140, 216);
            UpcomingFlights_lable.Location = new Point(62, 58);
            UpcomingFlights_lable.Margin = new Padding(4);
            UpcomingFlights_lable.Name = "UpcomingFlights_lable";
            UpcomingFlights_lable.ReadOnly = true;
            UpcomingFlights_lable.Size = new Size(458, 40);
            UpcomingFlights_lable.TabIndex = 19;
            UpcomingFlights_lable.TabStop = false;
            UpcomingFlights_lable.Text = "THÔNG TIN CÁC CHUYẾN BAY";
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 2;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.SteelBlue;
            button8.Location = new Point(1173, 58);
            button8.Name = "button8";
            button8.Size = new Size(150, 55);
            button8.TabIndex = 70;
            button8.Text = "Quay lại";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.noidung;
            pictureBox1.Location = new Point(774, 214);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(586, 517);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 71;
            pictureBox1.TabStop = false;
            // 
            // KH_DanhSachChuyenBay
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1378, 844);
            Controls.Add(pictureBox1);
            Controls.Add(button8);
            Controls.Add(UpcomingFlights_lable);
            Controls.Add(flights_Dgv);
            ForeColor = SystemColors.ControlDarkDark;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "KH_DanhSachChuyenBay";
            Text = "KH_DanhSachChuyenBay";
            ((System.ComponentModel.ISupportInitialize)flights_Dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView flights_Dgv;
        private TextBox UpcomingFlights_lable;
        private Button button8;
        private PictureBox pictureBox1;
    }
}