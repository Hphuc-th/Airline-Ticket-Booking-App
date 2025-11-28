using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Service
{
    public partial class AdminForm : Form
    {
        private BindingSource userList = new BindingSource();
        public AdminForm()
        {
            InitializeComponent();
            user_dtgv.DataSource = userList;
            Add_Binding();
            Load_dtgv();
        }

        private void Add_Binding()
        {
            userName_txtBox.DataBindings.Add("Text", user_dtgv.DataSource, "Tên đăng nhập");
            ID_txtBox.DataBindings.Add("Text", user_dtgv.DataSource, "Định danh");
            Name_txtBox.DataBindings.Add("Text", user_dtgv.DataSource, "Họ và tên");
            phone_txtBox.DataBindings.Add("Text", user_dtgv.DataSource, "Số điện thoại");
            email_txtBox.DataBindings.Add("Text", user_dtgv.DataSource, "Email");
            userRole_comboBox.DataBindings.Add("Text", user_dtgv.DataSource, "Role");
        }

        private void Load_dtgv()
        {
            string query = "SELECT MaDangNhap as 'Tên đăng nhập', MaNhom as 'Role', TenNguoiDung as 'Họ và tên', DinhDanh as 'Định danh', SoDienThoai as 'Số điện thoại', Email FROM [dbo].NGUOIDUNG WHERE MaDangNhap like " + "'%" + DataProvider.LocDau(this.searchTxtBox.Text) + "%' ";
            userList.DataSource = DataProvider.Instance.ExecuteQuery(query);
        }

        private void findBtn_Click(object sender, EventArgs e)
        {
            Load_dtgv();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            string query1 = "UPDATE [dbo].NGUOIDUNG SET MaNhom = @role WHERE MaDangNhap = @MaDangNhap ";
            DataProvider.Instance.ExecuteNonQuery(query1, new object[] { this.userRole_comboBox.Text, this.userName_txtBox.Text });
            string query2 = "UPDATE [dbo].NGUOIDUNG SET DinhDanh = @id WHERE MaDangNhap = @MaDangNhap ";
            DataProvider.Instance.ExecuteNonQuery(query2, new object[] { this.ID_txtBox.Text, this.userName_txtBox.Text });
            string query3 = "UPDATE [dbo].NGUOIDUNG SET TenNguoiDung = @fullName WHERE MaDangNhap = @MaDangNhap ";
            DataProvider.Instance.ExecuteNonQuery(query3, new object[] { this.Name_txtBox.Text, this.userName_txtBox.Text });
            string query4 = "UPDATE [dbo].NGUOIDUNG SET SoDienThoai = @phoneNumber WHERE MaDangNhap = @MaDangNhap ";
            DataProvider.Instance.ExecuteNonQuery(query4, new object[] { this.phone_txtBox.Text, this.userName_txtBox.Text });
            string query5 = "UPDATE [dbo].NGUOIDUNG SET Email = @email WHERE MaDangNhap = @MaDangNhap ";
            DataProvider.Instance.ExecuteNonQuery(query5, new object[] { this.email_txtBox.Text, this.userName_txtBox.Text });
            MessageBox.Show("Quyền User đã được thay đổi!");
            Load_dtgv();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM [dbo].CT_DATVE WHERE MaNguoiDat = @MaDangNhap ";
            if (DataProvider.Instance.ExecuteQuery(query, new object[] { this.userName_txtBox.Text }).Rows.Count > 0)
            {
                MessageBox.Show("Không thể xóa user này!");
                return;
            }

            query = "DELETE FROM [dbo].NGUOIDUNG WHERE MaDangNhap = @MaDangNhap ";
            int i = DataProvider.Instance.ExecuteNonQuery(query, new object[] { this.userName_txtBox.Text });
            MessageBox.Show("User đã được xóa!");
            Load_dtgv();
        }

        private void Add_btn_Click(object sender, EventArgs e)
        {
            AddUserForm f = new AddUserForm();
            f.ShowDialog();
            Load_dtgv();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Notification", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }

            this.Close();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát?", "Notification", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }

            Application.Exit();
        }

        private void StatementTab_Click(object sender, EventArgs e)
        {

        }

        private void ID_txtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Name_txtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void userRole_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void email_txtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Notification", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }

            //IsLogout = true;
            this.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hiện chưa có thông báo nào!");
        }

        private void user_dtgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void userName_txtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Notification", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }

            //IsLogout = true;
            this.Close();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn hiện chưa có thông báo nào!");
        }
    }
}
