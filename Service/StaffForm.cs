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
    public partial class StaffForm : Form
    {
        public StaffForm(Account account)
        {
            InitializeComponent();

            this.account = account;
            fullName_txtBox.Text = account.TenNguoiDung;
        }

        Account account;

        private void makeReportBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReportForm f = new ReportForm();
            f.ShowDialog();
            this.Show();
        }

        private void LookUpBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            TraCuuChuyenBay tracuu = new TraCuuChuyenBay();
            tracuu.ShowDialog();
            this.Show();
        }

        private void RecordFlightBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            LichChuyenBayForm lichChuyenBayForm = new LichChuyenBayForm();
            lichChuyenBayForm.ShowDialog();
            this.Show();
        }

        private void changeRuleBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            ThayDoiQuyDinhForm f = new ThayDoiQuyDinhForm();
            f.ShowDialog();
            this.Show();
        }

        private void sellBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bill f = new Bill();
            f.ShowDialog();
            this.Show();
        }

        SHA512 sha512Hash = SHA512.Create();
        private string Convert_to_SHA512(string source)
        {
            byte[] sourceBytes = Encoding.UTF8.GetBytes(source);
            byte[] hashBytes = sha512Hash.ComputeHash(sourceBytes);
            string hash = BitConverter.ToString(hashBytes).Replace("-", String.Empty);

            return hash.ToString();
        }

        private static Regex email_validation()
        {
            string pattern = @"^(?!\.)(""([^""\r\\]|\\[""\r\\])*""|"
                + @"([-a-z0-9!#$%&'*+/=?^_`{|}~]|(?<!\.)\.)*)(?<!\.)"
                + @"@[a-z0-9][\w\.-]*[a-z0-9]\.[a-z][a-z\.]*[a-z]$";

            return new Regex(pattern, RegexOptions.IgnoreCase);
        }
        private bool IsLowerChar(char ch)
        {
            if ('a' <= ch && ch <= 'z') return true;
            return false;
        }

        private bool IsDigit(char ch)
        {
            if ('0' <= ch && ch <= '9') return true;
            return false;
        }

        public int CalculateAge(DateTime birthDate, DateTime now)
        {
            int age = now.Year - birthDate.Year;

            if (now.Month < birthDate.Month || (now.Month == birthDate.Month && now.Day < birthDate.Day))
                age--;

            return age;
        }



        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReportForm f = new ReportForm();
            f.ShowDialog();
            this.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bill f = new Bill();
            f.ShowDialog();
            this.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Hide();
            TraCuuChuyenBay tracuu = new TraCuuChuyenBay();
            tracuu.ShowDialog();
            this.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Hide();
            LichChuyenBayForm lichChuyenBayForm = new LichChuyenBayForm();
            lichChuyenBayForm.ShowDialog();
            this.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
            ThayDoiQuyDinhForm f = new ThayDoiQuyDinhForm();
            f.ShowDialog();
            this.Show();
        }

        private void publicAnnoucementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hiện chưa có thông báo nào!");
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Notification", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }

            //IsLogout = true;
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

        private void cancelTicket_Btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            TraCuuVeMayBayForm f = new TraCuuVeMayBayForm();
            f.ShowDialog();
            this.Show();
        }

        private void username_txtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void OldPassword_txtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void userInfo_pnl_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            StaffInfoForm f = new StaffInfoForm(account);
            f.ShowDialog();
            this.Show();
        }

        private void fullName_LB_Click(object sender, EventArgs e)
        {

        }

        private void StaffForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            XuLyDatVeForm f = new XuLyDatVeForm();
            f.ShowDialog();
            this.Show();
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

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Notification", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }

            //IsLogout = true;
            this.Close();

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Hiện chưa có thông báo nào!");
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn hiện chưa có thông báo nào!");
        }

        private void button3_Click_2(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Notification", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }

            //IsLogout = true;
            this.Close();
        }
    }
}
