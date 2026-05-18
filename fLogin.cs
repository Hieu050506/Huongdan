using HuongDan.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HuongDan
{
    public partial class fLogin : Form
    {
        public fLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txbUserName.Text;
            string passWord = txbPassWord.Text;
            if (Login(userName, passWord))
            {
                DataRow accountRow = AccountDAO.Instance.GetAccountByUserName(userName);
                UserAccount account = new UserAccount
                {
                    EmployeeID = Convert.ToInt32(accountRow["MaNV"]),
                    UserName = accountRow["UseName"].ToString(),
                    DisplayName = accountRow["DisplayName"].ToString(),
                    Role = ResolveRole(accountRow)
                };

                fRestaurantManagement f = new fRestaurantManagement(account);
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Sai tên tài khoản hoặc mật khẩu!");
            }
        }

        bool Login(string userName, string passWord)
        {
            return AccountDAO.Instance.Login(userName, passWord);
        }

        private UserRole ResolveRole(DataRow accountRow)
        {
            string roleName = accountRow["TenChucVu"].ToString();
            if (roleName.Contains("Kho")) return UserRole.Stock;
            return Convert.ToInt32(accountRow["Type"]) == 1 ? UserRole.Admin : UserRole.Staff;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(MessageBox.Show("Bạn có thật sự muốn thoát không?", "Thông báo",MessageBoxButtons.OKCancel) != System.Windows.Forms.DialogResult.OK)
            {
                e.Cancel = true; //khong cho phep thuc thi 
            }
        }

        private void fLogin_Load(object sender, EventArgs e)
        {

        }

        private void lblLoginTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}
