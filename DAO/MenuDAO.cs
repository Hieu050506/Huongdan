using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HuongDan.DAO
{
    public class MenuDAO
    {
        private static MenuDAO instance;
        public static MenuDAO Instance
        {
            get { if (instance == null) instance = new MenuDAO(); return MenuDAO.instance; }
            private set { MenuDAO.instance = value; }
        }
        public class Menu
        {
            // Constructor nhận vào một DataRow để tự gán giá trị
            public Menu(DataRow row)
            {
                this.FoodName = row["name"].ToString();
                this.Count = (int)row["count"];
                this.Price = (float)Convert.ToDouble(row["price"].ToString());
                this.TotalPrice = (float)Convert.ToDouble(row["totalPrice"].ToString());
            }

            // Các thuộc tính (Properties)
            private string foodName;
            public string FoodName { get => foodName; set => foodName = value; }

            private int count;
            public int Count { get => count; set => count = value; }

            private float price;
            public float Price { get => price; set => price = value; }

            private float totalWeight; // Hoặc totalPrice tùy bạn đặt tên
            public float TotalPrice { get => totalWeight; set => totalWeight = value; }
        }
        private MenuDAO() { }
        public List<Menu> GetListMenuByTable(int id)
        {
            List<Menu> listMenu = new List<Menu>();
            string query = "SELECT f.name, SUM(bi.count) AS count, f.price, f.price * SUM(bi.count) AS totalPrice " +
                               "FROM dbo.BillInfo AS bi, dbo.Bill AS b, dbo.Food AS f " +
                               "WHERE bi.idBill = b.id AND bi.idFood = f.id AND b.status = 0 AND b.idTable = @id " +
                               "GROUP BY f.name, f.price"; // Nhóm theo tên và giá món ăn
            DataTable data = DataProvide.Instance.ExecuteQuery(query, new object[] { id });
            foreach (DataRow item in data.Rows)
            {
                Menu menu = new Menu(item);
                listMenu.Add(menu);
            }
            return listMenu;
        }

        public DataTable GetMenuTableByTable(int tableID)
        {
            string query = "SELECT bi.id AS BillInfoID, f.id AS FoodID, f.NAME AS FoodName, bi.COUNT AS Quantity, f.price AS UnitPrice, f.price * bi.COUNT AS TotalPrice " +
                           "FROM dbo.BillInfo AS bi " +
                           "INNER JOIN dbo.Bill AS b ON bi.idBill = b.id " +
                           "INNER JOIN dbo.Food AS f ON bi.idFood = f.id " +
                           "WHERE b.status = 0 AND b.idTable = @tableID " +
                           "ORDER BY bi.id";
            return DataProvide.Instance.ExecuteQuery(query, new object[] { tableID });
        }
    }
}
