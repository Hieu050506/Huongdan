using HuongDan.DAO;
using System;
using System.Data;
using System.Windows.Forms;

namespace HuongDan
{
    public partial class fMyaLogin : Form
    {
        public fMyaLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            Login();
        }

        private void txbPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Login();
            }
        }

        private void Login()
        {
            if (!AccountDAO.Instance.Login(txbUserName.Text.Trim(), txbPassword.Text))
            {
                lblMessage.Text = "Sai tên đăng nhập hoặc mật khẩu.";
                return;
            }

            DataRow accountRow = AccountDAO.Instance.GetAccountByUserName(txbUserName.Text.Trim());
            UserAccount account = new UserAccount
            {
                EmployeeID = Convert.ToInt32(accountRow["MaNV"]),
                UserName = accountRow["UseName"].ToString(),
                DisplayName = accountRow["DisplayName"].ToString(),
                Role = accountRow["TenChucVu"].ToString().Contains("Kho")
                    ? UserRole.Stock
                    : (Convert.ToInt32(accountRow["Type"]) == 1 ? UserRole.Admin : UserRole.Staff)
            };

            Hide();
            using (var main = new fRestaurantManagement(account))
            {
                main.ShowDialog();
            }
            Close();
        }
    }
}
