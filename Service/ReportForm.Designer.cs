namespace Service
{
    partial class ReportForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportForm));
            textBox1 = new TextBox();
            totalIncome = new TextBox();
            exportToExcelBtn = new Button();
            monthComboBox = new ComboBox();
            reportYearBtn = new Button();
            reportMonthBtn = new Button();
            makeReportBtn = new Button();
            yearTxtBox = new TextBox();
            reportMonthDgv = new DataGridView();
            reportYearDgv = new DataGridView();
            Report_label = new Label();
            textBox2 = new TextBox();
            button8 = new Button();
            Button_Panel = new Panel();
            textBox3 = new TextBox();
            table_panel = new Panel();
            ((System.ComponentModel.ISupportInitialize)reportMonthDgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)reportYearDgv).BeginInit();
            Button_Panel.SuspendLayout();
            table_panel.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(4, 614);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(155, 27);
            textBox1.TabIndex = 17;
            textBox1.Text = "Tổng doanh thu:";
            // 
            // totalIncome
            // 
            totalIncome.BackColor = Color.White;
            totalIncome.BorderStyle = BorderStyle.None;
            totalIncome.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalIncome.ForeColor = Color.SteelBlue;
            totalIncome.Location = new Point(180, 607);
            totalIncome.Margin = new Padding(4);
            totalIncome.Name = "totalIncome";
            totalIncome.Size = new Size(177, 40);
            totalIncome.TabIndex = 16;
            totalIncome.TextChanged += totalIncome_TextChanged;
            // 
            // exportToExcelBtn
            // 
            exportToExcelBtn.BackColor = SystemColors.ActiveCaption;
            exportToExcelBtn.FlatStyle = FlatStyle.Flat;
            exportToExcelBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exportToExcelBtn.ForeColor = Color.White;
            exportToExcelBtn.Location = new Point(18, 75);
            exportToExcelBtn.Margin = new Padding(4);
            exportToExcelBtn.Name = "exportToExcelBtn";
            exportToExcelBtn.Size = new Size(434, 49);
            exportToExcelBtn.TabIndex = 14;
            exportToExcelBtn.Text = "In báo cáo";
            exportToExcelBtn.UseVisualStyleBackColor = false;
            exportToExcelBtn.Click += exportToExcelBtn_Click;
            // 
            // monthComboBox
            // 
            monthComboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            monthComboBox.FormattingEnabled = true;
            monthComboBox.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
            monthComboBox.Location = new Point(50, 275);
            monthComboBox.Margin = new Padding(4);
            monthComboBox.Name = "monthComboBox";
            monthComboBox.Size = new Size(206, 36);
            monthComboBox.TabIndex = 11;
            monthComboBox.Text = "Tháng";
            monthComboBox.SelectedIndexChanged += monthComboBox_SelectedIndexChanged;
            // 
            // reportYearBtn
            // 
            reportYearBtn.BackColor = Color.RoyalBlue;
            reportYearBtn.FlatStyle = FlatStyle.Flat;
            reportYearBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            reportYearBtn.ForeColor = Color.White;
            reportYearBtn.Location = new Point(272, 141);
            reportYearBtn.Margin = new Padding(4);
            reportYearBtn.Name = "reportYearBtn";
            reportYearBtn.Size = new Size(206, 50);
            reportYearBtn.TabIndex = 10;
            reportYearBtn.Text = "Báo cáo theo năm";
            reportYearBtn.UseVisualStyleBackColor = false;
            reportYearBtn.Click += reportYearBtn_Click;
            // 
            // reportMonthBtn
            // 
            reportMonthBtn.BackColor = Color.SlateBlue;
            reportMonthBtn.FlatStyle = FlatStyle.Flat;
            reportMonthBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            reportMonthBtn.ForeColor = Color.White;
            reportMonthBtn.Location = new Point(50, 141);
            reportMonthBtn.Margin = new Padding(4);
            reportMonthBtn.Name = "reportMonthBtn";
            reportMonthBtn.Size = new Size(206, 50);
            reportMonthBtn.TabIndex = 9;
            reportMonthBtn.Text = "Báo cáo theo tháng";
            reportMonthBtn.UseVisualStyleBackColor = false;
            reportMonthBtn.Click += reportMonthBtn_Click;
            // 
            // makeReportBtn
            // 
            makeReportBtn.BackColor = SystemColors.ActiveCaption;
            makeReportBtn.FlatStyle = FlatStyle.Flat;
            makeReportBtn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            makeReportBtn.ForeColor = Color.White;
            makeReportBtn.Location = new Point(18, 18);
            makeReportBtn.Margin = new Padding(4);
            makeReportBtn.Name = "makeReportBtn";
            makeReportBtn.Size = new Size(434, 49);
            makeReportBtn.TabIndex = 18;
            makeReportBtn.Text = "Lập báo cáo";
            makeReportBtn.UseVisualStyleBackColor = false;
            makeReportBtn.Click += makeReportBtn_Click;
            // 
            // yearTxtBox
            // 
            yearTxtBox.BorderStyle = BorderStyle.FixedSingle;
            yearTxtBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            yearTxtBox.Location = new Point(272, 277);
            yearTxtBox.Margin = new Padding(4);
            yearTxtBox.Name = "yearTxtBox";
            yearTxtBox.PlaceholderText = "  Năm";
            yearTxtBox.Size = new Size(206, 34);
            yearTxtBox.TabIndex = 19;
            // 
            // reportMonthDgv
            // 
            reportMonthDgv.AllowUserToAddRows = false;
            reportMonthDgv.AllowUserToDeleteRows = false;
            reportMonthDgv.AllowUserToResizeColumns = false;
            reportMonthDgv.AllowUserToResizeRows = false;
            reportMonthDgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reportMonthDgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            reportMonthDgv.BackgroundColor = Color.White;
            reportMonthDgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            reportMonthDgv.EnableHeadersVisualStyles = false;
            reportMonthDgv.Location = new Point(0, 10);
            reportMonthDgv.Margin = new Padding(4);
            reportMonthDgv.MultiSelect = false;
            reportMonthDgv.Name = "reportMonthDgv";
            reportMonthDgv.ReadOnly = true;
            reportMonthDgv.RowHeadersWidth = 51;
            reportMonthDgv.RowTemplate.Height = 29;
            reportMonthDgv.Size = new Size(784, 575);
            reportMonthDgv.TabIndex = 20;
            reportMonthDgv.TabStop = false;
            // 
            // reportYearDgv
            // 
            reportYearDgv.AllowUserToAddRows = false;
            reportYearDgv.AllowUserToDeleteRows = false;
            reportYearDgv.AllowUserToResizeColumns = false;
            reportYearDgv.AllowUserToResizeRows = false;
            reportYearDgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reportYearDgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            reportYearDgv.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            reportYearDgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            reportYearDgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            reportYearDgv.DefaultCellStyle = dataGridViewCellStyle2;
            reportYearDgv.EnableHeadersVisualStyles = false;
            reportYearDgv.GridColor = Color.SteelBlue;
            reportYearDgv.Location = new Point(0, 10);
            reportYearDgv.Margin = new Padding(4);
            reportYearDgv.MultiSelect = false;
            reportYearDgv.Name = "reportYearDgv";
            reportYearDgv.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            reportYearDgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            reportYearDgv.RowHeadersWidth = 51;
            reportYearDgv.RowTemplate.Height = 29;
            reportYearDgv.Size = new Size(784, 575);
            reportYearDgv.TabIndex = 21;
            reportYearDgv.TabStop = false;
            // 
            // Report_label
            // 
            Report_label.AutoSize = true;
            Report_label.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Report_label.ForeColor = Color.SteelBlue;
            Report_label.Location = new Point(43, 36);
            Report_label.Margin = new Padding(4, 0, 4, 0);
            Report_label.Name = "Report_label";
            Report_label.Size = new Size(344, 41);
            Report_label.TabIndex = 22;
            Report_label.Text = "BÁO CÁO DOANH THU";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(50, 222);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(428, 27);
            textBox2.TabIndex = 23;
            textBox2.Text = "Nhập thông tin tháng: ";
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 2;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.SteelBlue;
            button8.Location = new Point(1208, 36);
            button8.Name = "button8";
            button8.Size = new Size(125, 50);
            button8.TabIndex = 68;
            button8.Text = "Quay lại";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // Button_Panel
            // 
            Button_Panel.Controls.Add(exportToExcelBtn);
            Button_Panel.Controls.Add(makeReportBtn);
            Button_Panel.Location = new Point(30, 339);
            Button_Panel.Name = "Button_Panel";
            Button_Panel.Size = new Size(472, 143);
            Button_Panel.TabIndex = 69;
            Button_Panel.Paint += Button_Panel_Paint;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox3.ForeColor = Color.SteelBlue;
            textBox3.Location = new Point(50, 91);
            textBox3.Margin = new Padding(4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(204, 32);
            textBox3.TabIndex = 24;
            textBox3.Text = "Chọn loại báo cáo";
            // 
            // table_panel
            // 
            table_panel.Controls.Add(reportYearDgv);
            table_panel.Controls.Add(reportMonthDgv);
            table_panel.Controls.Add(totalIncome);
            table_panel.Controls.Add(textBox1);
            table_panel.Location = new Point(549, 131);
            table_panel.Name = "table_panel";
            table_panel.Size = new Size(784, 669);
            table_panel.TabIndex = 70;
            // 
            // ReportForm
            // 
            AcceptButton = makeReportBtn;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1378, 844);
            Controls.Add(yearTxtBox);
            Controls.Add(table_panel);
            Controls.Add(monthComboBox);
            Controls.Add(textBox2);
            Controls.Add(textBox3);
            Controls.Add(Button_Panel);
            Controls.Add(button8);
            Controls.Add(Report_label);
            Controls.Add(reportYearBtn);
            Controls.Add(reportMonthBtn);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "ReportForm";
            Text = "Lập báo cáo";
            Load += ReportForm_Load;
            ((System.ComponentModel.ISupportInitialize)reportMonthDgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)reportYearDgv).EndInit();
            Button_Panel.ResumeLayout(false);
            table_panel.ResumeLayout(false);
            table_panel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox totalIncome;
        private Button exportToExcelBtn;
        private ComboBox monthComboBox;
        private Button reportYearBtn;
        private Button reportMonthBtn;
        private Button makeReportBtn;
        private TextBox yearTxtBox;
        private DataGridView reportMonthDgv;
        private DataGridView reportYearDgv;
        private Label label1;
        private Label Report_label;
        private TextBox textBox2;
        private Button button8;
        private Panel Button_Panel;
        private TextBox textBox3;
        private Panel table_panel;
    }
}