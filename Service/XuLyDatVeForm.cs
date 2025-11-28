using DataAccess.DAO;
using DataAccess.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Service
{
    public partial class XuLyDatVeForm : Form
    {
        private DataTable dt;

        public XuLyDatVeForm()
        {
            InitializeComponent();
            string query;

            query = "SELECT * FROM [dbo].CT_DATVE";
            dt = DataProvider.Instance.ExecuteQuery(query);

            flight_comboBox.BeginUpdate();
            flight_comboBox.Items.Clear();
            flight_comboBox.Items.Add("All");

            foreach (DataRow dr in dt.Rows)
            {
                flight_comboBox.Items.Add(dr["MaChuyenBay"].ToString());
            }
            flight_comboBox.EndUpdate();

            from_comboBox.BeginUpdate();
            from_comboBox.Items.Clear();
            from_comboBox.BeginUpdate();
            to_comboBox.Items.Clear();

            query = "SELECT * FROM [dbo].SANBAY ";
            dt = DataProvider.Instance.ExecuteQuery(query);

            from_comboBox.Items.Add("All");
            to_comboBox.Items.Add("All");

            foreach (DataRow dr in dt.Rows)
            {
                from_comboBox.Items.Add(dr["MaSanBay"].ToString().TrimEnd() + " | " + dr["TenSanBay"].ToString());
                to_comboBox.Items.Add(dr["MaSanBay"].ToString().TrimEnd() + " | " + dr["TenSanBay"].ToString());
            }

            from_comboBox.EndUpdate();
            to_comboBox.EndUpdate();

            to_comboBox.SelectedItem = "All";
            from_comboBox.SelectedItem = "All";
            flight_comboBox.SelectedItem = "All";

            flightdate_chkBox.Checked = false;
            bookingdate_chkBox.Checked = false;
            flightdate_Dtp.Enabled = false;
            bookingdate_Dtp.Enabled = false;

            filter_panel.Visible = false;

            flightdate_chkBox.Checked = false;
            bookingdate_chkBox.Checked = false;
            bunifuCheckBox3.Checked = false;
            bunifuCheckBox4.Checked = false;

            ListAll();
        }

        private string get_Ma(string inp)
        {
            if (inp.Length == 0 || inp == "All") return inp;
            return inp.Substring(0, inp.IndexOf('|') - 1);
        }

        private void ListAll()
        {
            string MaChuyenBay = "All", SanBayDi = "All", SanBayDen = "All";
            if (flight_comboBox.SelectedItem != null && flight_comboBox.SelectedItem.ToString() != "All") MaChuyenBay = flight_comboBox.SelectedItem.ToString();
            if (from_comboBox.SelectedItem != null && from_comboBox.SelectedItem.ToString() != "All") SanBayDi = get_Ma(from_comboBox.SelectedItem.ToString());
            if (to_comboBox.SelectedItem != null && to_comboBox.SelectedItem.ToString() != "All") SanBayDen = get_Ma(to_comboBox.SelectedItem.ToString());

            string MaChuyenBay1 = MaChuyenBay, SanBayDi1 = SanBayDi, SanBayDen1 = SanBayDen;

            bookinglist_Dgv.Rows.Clear();

            string query = "SELECT * FROM [dbo].CT_DATVE " +
                           "JOIN [dbo].CHUYENBAY ON CHUYENBAY.MaChuyenBay = CT_DATVE.MaChuyenBay " +
                           "JOIN [dbo].HANGVE ON HANGVE.MaHangVe = CT_DATVE.MaHangVe " +
                           " WHERE ( @MaChuyenBay = 'All' OR @MaChuyenBay1 = CT_DATVE.MaChuyenBay ) " +
                           "AND ( @SanBayDi = 'All' OR @SanBayDi1 = CHUYENBAY.MaSanBayDi ) " +
                           "AND ( @SanBayDen = 'All' OR @SanBayDen1 = CHUYENBAY.MaSanBayDen ) ";

            if (!flightdate_chkBox.Checked)
            {
                if (!bookingdate_chkBox.Checked)
                {
                    dt = DataProvider.Instance.ExecuteQuery(query, new object[] { MaChuyenBay, MaChuyenBay1, SanBayDi, SanBayDi1, SanBayDen, SanBayDen1 });
                }
                else
                {
                    string NgayDatMin = bookingdate_Dtp.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00.000";
                    string NgayDatMax = bookingdate_Dtp.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59.999";

                    query = query + " AND ( @NgayDatMin <= NgayLap ) AND ( NgayLap <= @NgayDatMax ) ";
                    dt = DataProvider.Instance.ExecuteQuery(query, new object[] { MaChuyenBay, MaChuyenBay1, SanBayDi, SanBayDi1, SanBayDen, SanBayDen1, NgayDatMin, NgayDatMax });
                }
            }
            else
            {
                string NgayBayMin = flightdate_Dtp.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00.000";
                string NgayBayMax = flightdate_Dtp.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59.999";

                query = query + " AND ( @NgayBayMin <= NgayGioBay ) AND ( NgayGioBay <= @NgayBayMax ) ";

                if (!bookingdate_chkBox.Checked)
                {
                    dt = DataProvider.Instance.ExecuteQuery(query, new object[] { MaChuyenBay, MaChuyenBay1, SanBayDi, SanBayDi1, SanBayDen, SanBayDen1, NgayBayMin, NgayBayMax });
                }
                else
                {
                    string NgayDatMin = bookingdate_Dtp.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00.000";
                    string NgayDatMax = bookingdate_Dtp.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59.999";

                    query = query + " AND ( @NgayDatMin <= NgayLap ) AND ( NgayLap <= @NgayDatMax ) ";
                    dt = DataProvider.Instance.ExecuteQuery(query, new object[] { MaChuyenBay, MaChuyenBay1, SanBayDi, SanBayDi1, SanBayDen, SanBayDen1, NgayBayMin, NgayBayMax, NgayDatMin, NgayDatMax });
                }
            }

            bookinglist_Dgv.ColumnCount = 9;
            bookinglist_Dgv.Columns[0].Name = "Mã đặt vé";
            bookinglist_Dgv.Columns[1].Name = "Mã chuyến bay";
            bookinglist_Dgv.Columns[2].Name = "Bay từ";
            bookinglist_Dgv.Columns[3].Name = "Bay đến";
            bookinglist_Dgv.Columns[4].Name = "Ngày giờ bay";
            bookinglist_Dgv.Columns[5].Name = "Thời gian bay";
            bookinglist_Dgv.Columns[6].Name = "Hạng vé";
            bookinglist_Dgv.Columns[7].Name = "Ngày đặt vé";
            bookinglist_Dgv.Columns[8].Name = "Tình trạng vé";

            foreach (DataRow dr in dt.Rows)
            {
                bookinglist_Dgv.Rows.Add(dr["MaChiTietDatVe"], dr["MaChuyenBay"].ToString(), dr["MaSanBayDi"].ToString(), dr["MaSanBayDen"].ToString(), dr["NgayGioBay"].ToString(), dr["ThoiGianBay"].ToString(), dr["TenHangVe"].ToString(), dr["NgayLap"].ToString(), dr["TinhTrang"].ToString());
            }

        }

        private void flight_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListAll();
        }

        private void from_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListAll();
        }

        private void to_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListAll();
        }

        private void flightdate_Dtp_ValueChanged(object sender, EventArgs e)
        {
            ListAll();
        }

        private void bookingdate_Dtp_ValueChanged(object sender, EventArgs e)
        {
            ListAll();
        }

        private void bookinglist_Dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LookUp_label_Click(object sender, EventArgs e)
        {

        }

        private void flightdate_chkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (flightdate_chkBox.Checked) flightdate_Dtp.Enabled = true;
            else flightdate_Dtp.Enabled = false;
            ListAll();
        }

        private void bookingdate_chkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (bookingdate_chkBox.Checked) bookingdate_Dtp.Enabled = true;
            else bookingdate_Dtp.Enabled = false;
            ListAll();
        }

        private void buttonConfirmDatVe_Click(object sender, EventArgs e)
        {
            if (bookinglist_Dgv.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in bookinglist_Dgv.SelectedRows)
                {
                    string maDatVe = row.Cells["Mã đặt vé"].Value.ToString();
                    string query = "UPDATE [dbo].CT_DATVE SET TinhTrang = N'Đã xác nhận' WHERE MaChiTietDatVe = @MaChiTietDatVe";
                    DataProvider.Instance.ExecuteNonQuery(query, new object[] { maDatVe });
                }
                ListAll();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng muốn xác nhận.");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void flightdate_chkBox_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs e)
        {
            if (flightdate_chkBox.Checked) flightdate_Dtp.Enabled = true;
            else flightdate_Dtp.Enabled = false;
            ListAll();

        }

        private void bookingdate_chkBox_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs e)
        {
            if (bookingdate_chkBox.Checked) bookingdate_Dtp.Enabled = true;
            else bookingdate_Dtp.Enabled = false;
            ListAll();
        }

        private void bunifuCheckBox2_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs e)
        {
            ListAll();
        }

        private void bunifuCheckBox3_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs e)
        {
            if (bunifuCheckBox3.Checked) from_comboBox.Enabled = true;
            else { from_comboBox.Enabled = false; from_comboBox.SelectedItem = "All"; }

            ListAll();
        }

        private void bunifuCheckBox4_CheckedChanged(object sender, Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs e)
        {
            if (bunifuCheckBox4.Checked) to_comboBox.Enabled = true;
            else { to_comboBox.Enabled = false; to_comboBox.SelectedItem = "All"; }

            ListAll();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            filter_panel.Visible = true;
            filter_panel.Location = new System.Drawing.Point(556, 46);
            filter_panel.Size = new System.Drawing.Size(442, 764);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            filter_panel.Visible = false;
        }
    }
}

