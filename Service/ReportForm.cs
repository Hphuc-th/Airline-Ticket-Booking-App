using DataAccess.DAO;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using Excel = Microsoft.Office.Interop.Excel;

namespace Service
{
    public partial class ReportForm : Form
    {
        private BindingSource monthIncome = new BindingSource();
        private BindingSource yearIncome = new BindingSource();
        public ReportForm()
        {
            InitializeComponent();
            reportMonthDgv.DataSource = monthIncome;
            reportYearDgv.DataSource = yearIncome;
            this.reportMonthDgv.Hide();
            this.reportYearDgv.Show();
            this.monthComboBox.Hide();

            this.reportMonthDgv.ReadOnly = true;
            this.reportYearDgv.ReadOnly = true;
            this.totalIncome.ReadOnly = true;
            this.reportMonthDgv.TabStop = false;
            this.reportYearDgv.TabStop = false;
            this.totalIncome.TabStop = false;

            this.yearTxtBox.Width = 265;
            textBox2.Text = "";
            yearTxtBox.Visible = false;
            monthComboBox.Visible = false;
            Button_Panel.Visible = false;
            table_panel.Visible = false;
        }

        private void reportMonthBtn_Click(object sender, EventArgs e)
        {
            type = "";
            textBox2.Text = "Nhập thông tin tháng và năm: ";
            yearTxtBox.Visible = true;
            this.monthComboBox.Show();
            this.reportYearDgv.Hide();
            this.reportMonthDgv.Show();
            Button_Panel.Visible = true;
            table_panel.Visible = true;
            yearTxtBox.Location = new System.Drawing.Point(272, 277);
            this.yearTxtBox.Width = 206;
        }
        private void reportYearBtn_Click(object sender, EventArgs e)
        {
            type = "";
            textBox2.Text = "Nhập thông tin năm: ";
            yearTxtBox.Visible = true;
            this.monthComboBox.Hide();
            this.reportYearDgv.Show();
            this.reportMonthDgv.Hide();
            this.yearTxtBox.Width = 200;
            yearTxtBox.Location = new System.Drawing.Point(50, 275);
            Button_Panel.Visible = true;
            table_panel.Visible = true;
            monthComboBox.Visible = false;
        }

        private void Load_dtgv_reportYearDgv()
        {
            string year = this.yearTxtBox.Text;
            string query = "SELECT MONTH(NgayGioBay) as 'Tháng', COUNT(CHUYENBAY.MaChuyenBay) as 'Số chuyến bay', " +
                "SUM(DoanhThu) as 'Doanh thu', 100 * SUM(DoanhThu)/(SELECT SUM(DoanhThu) " +
                "from (select CHUYENBAY.MaChuyenBay, SUM(CHUYENBAY.GiaCoBan * HANGVE.TiLeGiaVe) as DoanhThu " +
                "from [dbo].CT_DATVE " +
                "join [dbo].CHUYENBAY on CT_DATVE.MaChuyenBay = CHUYENBAY.MaChuyenBay " +
                "join [dbo].HANGVE on CT_DATVE.MaHangVe = HANGVE.MaHangVe " +
                "where YEAR(NgayGioBay) = @year " +
                "GROUP BY CHUYENBAY.MaChuyenBay) temp ) " +
                "as 'Tỉ lệ' from [dbo].ChuyenBay " +
                "join (select CHUYENBAY.MaChuyenBay, SUM(CHUYENBAY.GiaCoBan * HANGVE.TiLeGiaVe) as DoanhThu " +
                "from [dbo].CT_DATVE join [dbo].CHUYENBAY on CT_DATVE.MaChuyenBay = CHUYENBAY.MaChuyenBay " +
                "join [dbo].HANGVE on CT_DATVE.MaHangVe = HANGVE.MaHangVe " +
                "GROUP BY CHUYENBAY.MaChuyenBay ) as temp2 on ChuyenBay.MaChuyenBay = temp2.MaChuyenBay " +
                "where YEAR(NgayGioBay) = @year2 " +
                "group by month(NgayGioBay) " +
                "order by month(NgayGioBay)";
            reportYearDgv.DataSource = DataProvider.Instance.ExecuteQuery(query, new object[] { year, year });
            int total = 0;
            for (int i = 0; i < reportYearDgv.Rows.Count; ++i)
            {
                total += Convert.ToInt32(reportYearDgv.Rows[i].Cells[2].Value);
            }
            this.totalIncome.Text = total.ToString();
        }

        private void Load_dtgv_reportMonthDgv()
        {
            string year = this.yearTxtBox.Text;
            string month = this.monthComboBox.Text;
            string query = "SELECT CT_DATVE.MaChuyenBay as 'Mã chuyến bay', " +
                "COUNT(*) as 'Số vé', SUM(CHUYENBAY.GiaCoBan * HANGVE.TiLeGiaVe) as 'Doanh thu', " +
                "SUM(CHUYENBAY.GiaCoBan * HANGVE.TiLeGiaVe) * 100 as 'Tỉ Lệ' " +
                "FROM CT_DATVE JOIN CHUYENBAY on CT_DATVE.MaChuyenBay = CHUYENBAY.MaChuyenBay " +
                "JOIN HANGVE on CT_DATVE.MaHangVe = HANGVE.MaHangVe " +
                "where YEAR(CHUYENBAY.NgayGioBay) = @year AND MONTH(CHUYENBAY.NgayGioBay) = @month " +
                "GROUP BY CT_DATVE.MaChuyenBay";
            reportMonthDgv.DataSource = DataProvider.Instance.ExecuteQuery(query, new object[] { year, month });
            int total = 0;
            for (int i = 0; i < reportMonthDgv.Rows.Count; ++i)
            {
                total += Convert.ToInt32(reportMonthDgv.Rows[i].Cells[2].Value);
            }
            this.totalIncome.Text = total.ToString();
            if (total > 0)
                for (int i = 0; i < reportMonthDgv.Rows.Count; ++i)
                    reportMonthDgv.Rows[i].Cells[3].Value = Math.Round(Convert.ToDecimal(reportMonthDgv.Rows[i].Cells[3].Value) / total, 15);
        }

        string type = "";

        private void makeReportBtn_Click(object sender, EventArgs e)
        {
            if (this.reportYearDgv.Visible)
                if (this.reportYearDgv.Visible)
                {
                    string year = yearTxtBox.Text.ToString().TrimEnd();

                    if (year.Length == 0)
                    {
                        MessageBox.Show("Chưa nhập năm báo cáo!");
                        return;
                    }

                    if (!year.All(char.IsDigit) || (year.Length > 1 && year[0] == '0'))
                    {
                        MessageBox.Show("Năm báo cáo không đúng định dạng!");
                        return;
                    }

                    type = "Year";
                    Load_dtgv_reportYearDgv();
                }
                else if (this.reportMonthDgv.Visible)
                {
                    string year = yearTxtBox.Text.ToString().TrimEnd();

                    if (year.Length == 0)
                    {
                        MessageBox.Show("Chưa nhập năm báo cáo!");
                        return;
                    }

                    if (!year.All(char.IsDigit) || (year.Length > 1 && year[0] == '0'))
                    {
                        MessageBox.Show("Năm báo cáo không đúng định dạng!");
                        return;
                    }

                    if (monthComboBox.SelectedItem == null)
                    {
                        MessageBox.Show("Chưa chọn tháng báo cáo!");
                        return;
                    }

                    type = "Month";
                    Load_dtgv_reportMonthDgv();
                }
                else
                    return;
        }

        private void exportToExcelBtn_Click(object sender, EventArgs e)
        {
            try
            {
                DataGridView selectedDgv = this.reportYearDgv.Visible ? reportYearDgv : reportMonthDgv;

                if (selectedDgv.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!");
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Lưu báo cáo dưới dạng Excel",
                    FileName = "Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    Excel.Application excelApp = new Excel.Application();
                    Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                    Excel.Worksheet worksheet = workbook.ActiveSheet;
                    worksheet.Name = "Report";

                    // Xuất header
                    for (int i = 1; i <= selectedDgv.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i] = selectedDgv.Columns[i - 1].HeaderText;
                    }

                    // Xuất dữ liệu
                    for (int i = 0; i < selectedDgv.Rows.Count; i++)
                    {
                        for (int j = 0; j < selectedDgv.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 2, j + 1] = selectedDgv.Rows[i].Cells[j].Value?.ToString() ?? "";
                        }
                    }

                    // Lưu file Excel
                    workbook.SaveAs(filePath);
                    workbook.Close();
                    excelApp.Quit();

                    MessageBox.Show("Xuất báo cáo thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xuất báo cáo: " + ex.Message);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {

        }

        private void totalIncome_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button_Panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void monthComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
