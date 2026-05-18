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
using HuongDan.DTO;
using System.Globalization;
namespace HuongDan
{
    public partial class fTableManager : Form
    {
        public fTableManager()
        {
            InitializeComponent();
            LoadTable();
        }

        #region Method
        void LoadTable()
        {
            List<Table> tableList = TableDAO.Instance.LoadTableList();
            List<Button> tableButtons = flpTable.Controls.OfType<Button>().ToList();

            foreach (Button button in tableButtons)
            {
                button.Visible = false;
                button.Tag = null;
            }

            for (int index = 0; index < tableList.Count && index < tableButtons.Count; index++)
            {
                Table item = tableList[index];
                Button btn = tableButtons[index];
                btn.Text = item.Name + Environment.NewLine + item.Status;
                btn.Tag = item;
                btn.Visible = true;
                switch (item.Status)
                {
                    case "Trống":
                        btn.BackColor = Color.MistyRose;
                        break;
                    default:
                        btn.BackColor = Color.Salmon;
                        break;
                }
            }
        }
        void ShowBill(int id)
        {
            lsvBill.Items.Clear();

            // Sử dụng var để C# tự ép kiểu đúng từ hàm GetListMenuByTable trả về
            var listMenu = MenuDAO.Instance.GetListMenuByTable(id);
            float totalPrice = 0;

            foreach (var item in listMenu)
            {
                ListViewItem lsvItem = new ListViewItem(item.FoodName.ToString());
                lsvItem.SubItems.Add(item.Count.ToString());
                lsvItem.SubItems.Add(item.Price.ToString());
                lsvItem.SubItems.Add(item.TotalPrice.ToString());
                totalPrice += item.TotalPrice;
                lsvBill.Items.Add(lsvItem);
            }
            CultureInfo culture = new CultureInfo("vi-VN");
            //Thread.CurrentThread.CurrenCulture = culture;
            txbTotalPrice.Text = totalPrice.ToString("c", culture);
        }
        #endregion
        #region Events

        void btn_Click(object sender, EventArgs e)
        {
            Table table = (sender as Button).Tag as Table;
            if (table == null)
            {
                return;
            }

            int tableID = table.ID;
            ShowBill(tableID);
        }


        private void bvBill_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void thôngTinCáNhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fAccountProfile f = new fAccountProfile();
            f.ShowDialog();
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fAdmin f = new fAdmin();
            f.ShowDialog();
        }
        #endregion
        private void fTableManager_Load(object sender, EventArgs e)
        {

        }
    }
}
