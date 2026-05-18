using HuongDan.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HuongDan.DAO
{
    public class BillDAO
    {
        private static BillDAO instance;
        public static BillDAO Instance
        {
            get { if (instance == null) instance = new BillDAO(); return BillDAO.instance; }
            private set { BillDAO.instance = value; }
        }
        private BillDAO()
        {
            //Thành công: bill ID
            //Thất bại: -1 
        }
        public int GetUncheckBillIDByTableID(int id)
        {
            DataTable data = DataProvide.Instance.ExecuteQuery("SELECT * FROM dbo.Bill WHERE idTable = @id AND status = 0", new object[] { id });

            if (data.Rows.Count > 0)
            {
                Bill bill = new Bill(data.Rows[0]);
                return bill.ID;
            }
            return -1;
        }

        public DataTable GetBillListByDate(DateTime fromDate, DateTime toDate)
        {
            string query = "SELECT b.id, b.DateCheckIn, b.DateCheckOut, b.idTable, t.name AS TableName, b.status, SUM(f.price * bi.COUNT) AS TotalPrice " +
                           "FROM dbo.Bill AS b " +
                           "INNER JOIN dbo.TableFood AS t ON b.idTable = t.id " +
                           "LEFT JOIN dbo.BillInfo AS bi ON b.id = bi.idBill " +
                           "LEFT JOIN dbo.Food AS f ON bi.idFood = f.id " +
                           "WHERE b.DateCheckIn >= @fromDate AND b.DateCheckIn < DATEADD(day, 1, @toDate) " +
                           "GROUP BY b.id, b.DateCheckIn, b.DateCheckOut, b.idTable, t.name, b.status " +
                           "ORDER BY b.DateCheckIn DESC, b.id DESC";
            return DataProvide.Instance.ExecuteQuery(query, new object[] { fromDate.Date, toDate.Date });
        }

        public void InsertBill(int tableID)
        {
            string query = "INSERT INTO dbo.Bill (DateCheckIn, DateCheckOut, idTable, status) VALUES (GETDATE(), NULL, @tableID, 0)";
            DataProvide.Instance.ExecuteNonQuery(query, new object[] { tableID });
        }

        public int GetMaxBillID()
        {
            object result = DataProvide.Instance.ExecuteScalar("SELECT MAX(id) FROM dbo.Bill");
            return result == DBNull.Value || result == null ? 1 : Convert.ToInt32(result);
        }

        public bool CheckOut(int id)
        {
            string query = "UPDATE dbo.Bill SET DateCheckOut = GETDATE(), status = 1 WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { id }) > 0;
        }
    }
}
