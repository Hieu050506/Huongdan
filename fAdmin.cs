using HuongDan.DAO;
using System;
using System.Data;
using System.Windows.Forms;

namespace HuongDan
{
    public partial class fAdmin : Form
    {
        private BindingSource foodList = new BindingSource();
        private BindingSource categoryList = new BindingSource();
        private BindingSource tableList = new BindingSource();
        private BindingSource accountList = new BindingSource();

        public fAdmin()
        {
            InitializeComponent();
            BindEvents();
        }

        private void BindEvents()
        {
            btnViewBill.Click += btnViewBill_Click;
            btnShowFood.Click += btnShowFood_Click;
            btnAddFood.Click += btnAddFood_Click;
            btnEditFood.Click += btnEditFood_Click;
            btnDeleteFood.Click += btnDeleteFood_Click;
            btnSearchFood.Click += btnSearchFood_Click;

            btnShowCategory.Click += btnShowCategory_Click;
            btnAddCategory.Click += btnAddCategory_Click;
            btnEditCategory.Click += btnEditCategory_Click;
            btnDeleteCategory.Click += btnDeleteCategory_Click;
            button5.Click += btnSearchCategory_Click;

            btnShowTable.Click += btnShowTable_Click;
            btnAddTable.Click += btnAddTable_Click;
            btnEditTable.Click += btnEditTable_Click;
            btnDeleteTable.Click += btnDeleteTable_Click;
            button1.Click += btnSearchTable_Click;

            btnShowAccount.Click += btnShowAccount_Click;
            btnEditAccount.Click += btnEditAccount_Click;
            btnDeleteAccount.Click += btnDeleteAccount_Click;
            btnResetPassword.Click += btnResetPassword_Click;
        }

        private void fAdmin_Load(object sender, EventArgs e)
        {
            PrepareControls();
            LoadAllData();
            tcAccount.SelectedIndex = 0;
        }

        private void PrepareControls()
        {
            nmFoodPrice.Maximum = 1000000000;
            nmFoodPrice.ThousandsSeparator = true;
            cbTableStatus.Items.Clear();
            cbTableStatus.Items.AddRange(new object[] { "Trống", "Có người" });
            cbAccountType.Items.Clear();
            cbAccountType.Items.AddRange(new object[] { 0, 1 });

            txbUserName.ReadOnly = false;

            dtgvFood.AutoGenerateColumns = true;
            dtgvCategoryID.AutoGenerateColumns = true;
            dtgvTable.AutoGenerateColumns = true;
            dtgvAccount.AutoGenerateColumns = true;
            dtgvBill.AutoGenerateColumns = true;

            dtgvFood.DataSource = foodList;
            dtgvCategoryID.DataSource = categoryList;
            dtgvTable.DataSource = tableList;
            dtgvAccount.DataSource = accountList;

            AddBinding(txbFoodID, "Text", foodList, "id");
            AddBinding(txbSearchFoodName, "Text", foodList, "NAME");
            AddBinding(cbFoodCategory, "SelectedValue", foodList, "idCategory");
            AddBinding(nmFoodPrice, "Value", foodList, "price");

            AddBinding(txbCategoryID, "Text", categoryList, "id");
            AddBinding(textBox1, "Text", categoryList, "NAME");

            AddBinding(textBox5, "Text", tableList, "id");
            AddBinding(txbTableName, "Text", tableList, "name");
            AddBinding(cbTableStatus, "Text", tableList, "status");

            AddBinding(txbUserName, "Text", accountList, "UseName");
            AddBinding(txbDisplayName, "Text", accountList, "DisplayName");
            AddBinding(cbAccountType, "Text", accountList, "Type");
        }

        private void AddBinding(Control control, string propertyName, BindingSource source, string dataMember)
        {
            control.DataBindings.Clear();
            control.DataBindings.Add(propertyName, source, dataMember, true, DataSourceUpdateMode.Never);
        }

        private void LoadAllData()
        {
            LoadBillList();
            LoadCategoryList();
            LoadFoodList();
            LoadTableList();
            LoadAccountList();
        }

        private void LoadBillList()
        {
            dtgvBill.DataSource = BillDAO.Instance.GetBillListByDate(dtpkFromDate.Value, dtpkToDate.Value);
        }

        private void LoadFoodList()
        {
            foodList.DataSource = FoodDAO.Instance.GetListFood();
        }

        private void LoadCategoryList()
        {
            DataTable categories = FoodCategoryDAO.Instance.GetListCategory();
            categoryList.DataSource = categories;
            cbFoodCategory.DataSource = categories.Copy();
            cbFoodCategory.DisplayMember = "NAME";
            cbFoodCategory.ValueMember = "id";
        }

        private void LoadTableList()
        {
            tableList.DataSource = TableDAO.Instance.GetListTable();
        }

        private void LoadAccountList()
        {
            accountList.DataSource = AccountDAO.Instance.GetListAccount();
        }

        private bool TryGetInt(string value, string fieldName, out int number)
        {
            if (int.TryParse(value, out number)) return true;
            MessageBox.Show("Vui lòng chọn hoặc nhập đúng " + fieldName + ".");
            return false;
        }

        private bool HasText(string value, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(value)) return true;
            MessageBox.Show("Vui lòng nhập " + fieldName + ".");
            return false;
        }

        private void RunCrud(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thao tác dữ liệu: " + ex.Message);
            }
        }

        private void btnViewBill_Click(object sender, EventArgs e)
        {
            RunCrud(LoadBillList);
        }

        private void btnShowFood_Click(object sender, EventArgs e)
        {
            RunCrud(LoadFoodList);
        }

        private void btnSearchFood_Click(object sender, EventArgs e)
        {
            RunCrud(() => foodList.DataSource = FoodDAO.Instance.SearchFoodByName(txbFoodName.Text.Trim()));
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                if (!HasText(txbSearchFoodName.Text, "tên món")) return;
                FoodDAO.Instance.InsertFood(txbSearchFoodName.Text.Trim(), Convert.ToInt32(cbFoodCategory.SelectedValue), Convert.ToDouble(nmFoodPrice.Value));
                LoadFoodList();
            });
        }

        private void btnEditFood_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                int id;
                if (!TryGetInt(txbFoodID.Text, "ID món", out id) || !HasText(txbSearchFoodName.Text, "tên món")) return;
                FoodDAO.Instance.UpdateFood(id, txbSearchFoodName.Text.Trim(), Convert.ToInt32(cbFoodCategory.SelectedValue), Convert.ToDouble(nmFoodPrice.Value));
                LoadFoodList();
            });
        }

        private void btnDeleteFood_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                int id;
                if (!TryGetInt(txbFoodID.Text, "ID món", out id)) return;
                if (MessageBox.Show("Xóa món đang chọn?", "Xác nhận", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
                FoodDAO.Instance.DeleteFood(id);
                LoadFoodList();
            });
        }

        private void btnShowCategory_Click(object sender, EventArgs e)
        {
            RunCrud(LoadCategoryList);
        }

        private void btnSearchCategory_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                DataTable data = FoodCategoryDAO.Instance.GetListCategory();
                DataView view = data.DefaultView;
                view.RowFilter = "NAME LIKE '%" + textBox3.Text.Replace("'", "''") + "%'";
                categoryList.DataSource = view.ToTable();
            });
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                if (!HasText(textBox1.Text, "tên danh mục")) return;
                FoodCategoryDAO.Instance.InsertCategory(textBox1.Text.Trim());
                LoadCategoryList();
                LoadFoodList();
            });
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                int id;
                if (!TryGetInt(txbCategoryID.Text, "ID danh mục", out id) || !HasText(textBox1.Text, "tên danh mục")) return;
                FoodCategoryDAO.Instance.UpdateCategory(id, textBox1.Text.Trim());
                LoadCategoryList();
                LoadFoodList();
            });
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                int id;
                if (!TryGetInt(txbCategoryID.Text, "ID danh mục", out id)) return;
                if (MessageBox.Show("Xóa danh mục đang chọn?", "Xác nhận", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
                FoodCategoryDAO.Instance.DeleteCategory(id);
                LoadCategoryList();
                LoadFoodList();
            });
        }

        private void btnShowTable_Click(object sender, EventArgs e)
        {
            RunCrud(LoadTableList);
        }

        private void btnSearchTable_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                DataTable data = TableDAO.Instance.GetListTable();
                DataView view = data.DefaultView;
                view.RowFilter = "name LIKE '%" + textBox2.Text.Replace("'", "''") + "%'";
                tableList.DataSource = view.ToTable();
            });
        }

        private void btnAddTable_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                if (!HasText(txbTableName.Text, "tên bàn")) return;
                string status = string.IsNullOrWhiteSpace(cbTableStatus.Text) ? "Trống" : cbTableStatus.Text.Trim();
                TableDAO.Instance.InsertTable(txbTableName.Text.Trim(), status);
                LoadTableList();
            });
        }

        private void btnEditTable_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                int id;
                if (!TryGetInt(textBox5.Text, "ID bàn", out id) || !HasText(txbTableName.Text, "tên bàn")) return;
                TableDAO.Instance.UpdateTable(id, txbTableName.Text.Trim(), cbTableStatus.Text.Trim());
                LoadTableList();
            });
        }

        private void btnDeleteTable_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                int id;
                if (!TryGetInt(textBox5.Text, "ID bàn", out id)) return;
                if (MessageBox.Show("Xóa bàn đang chọn?", "Xác nhận", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
                TableDAO.Instance.DeleteTable(id);
                LoadTableList();
            });
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                if (!HasText(txbUserName.Text, "tên tài khoản") || !HasText(txbDisplayName.Text, "tên hiển thị")) return;
                int type;
                if (!TryGetInt(cbAccountType.Text, "loại tài khoản", out type)) return;
                AccountDAO.Instance.InsertAccount(txbUserName.Text.Trim(), txbDisplayName.Text.Trim(), type, "1");
                LoadAccountList();
                MessageBox.Show("Đã thêm tài khoản. Mật khẩu mặc định là 1.");
            });
        }

        private void btnShowAccount_Click(object sender, EventArgs e)
        {
            RunCrud(LoadAccountList);
        }

        private void btnEditAccount_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                if (!HasText(txbUserName.Text, "tên tài khoản") || !HasText(txbDisplayName.Text, "tên hiển thị")) return;
                int type;
                if (!TryGetInt(cbAccountType.Text, "loại tài khoản", out type)) return;
                AccountDAO.Instance.UpdateAccount(txbUserName.Text.Trim(), txbDisplayName.Text.Trim(), type);
                LoadAccountList();
            });
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                if (!HasText(txbUserName.Text, "tên tài khoản")) return;
                if (MessageBox.Show("Xóa tài khoản đang chọn?", "Xác nhận", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
                AccountDAO.Instance.DeleteAccount(txbUserName.Text.Trim());
                LoadAccountList();
            });
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            RunCrud(() =>
            {
                if (!HasText(txbUserName.Text, "tên tài khoản")) return;
                AccountDAO.Instance.ResetPassword(txbUserName.Text.Trim());
                MessageBox.Show("Đã đặt lại mật khẩu về 1.");
            });
        }

        private void panel4_Paint(object sender, PaintEventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void panel11_Paint(object sender, PaintEventArgs e) { }
    }
}
