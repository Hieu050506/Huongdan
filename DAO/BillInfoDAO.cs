using HuongDan.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HuongDan.DAO
{
    public class BillInfoDAO
    {
        private static BillInfoDAO instance;
        public static BillInfoDAO Instance
        {
            get { if (instance == null) instance = new BillInfoDAO(); return BillInfoDAO.instance; }
            private set { BillInfoDAO.instance = value; }
        }
        private BillInfoDAO() { }
        public List<BillInfo> GetListBillInfo(int id)
        {
            List<BillInfo> listBillInfo = new List<BillInfo>();
            DataTable data = DataProvide.Instance.ExecuteQuery("SELECT * FROM dbo.BillInfo WHERE idBill = @id", new object[] { id });
            foreach (DataRow item in data.Rows)
            {
                BillInfo info = new BillInfo(item);
                listBillInfo.Add(info);
            }
            return listBillInfo;
        }

        public bool InsertBillInfo(int billID, int foodID, int count)
        {
            string query = "IF EXISTS (SELECT 1 FROM dbo.BillInfo WHERE idBill = @billID AND idFood = @foodID) " +
                           "BEGIN " +
                           "    UPDATE dbo.BillInfo SET COUNT = COUNT + @count WHERE idBill = @billID AND idFood = @foodID " +
                           "    DELETE dbo.BillInfo WHERE idBill = @billID AND idFood = @foodID AND COUNT <= 0 " +
                           "END " +
                           "ELSE IF (@count > 0) " +
                           "BEGIN " +
                           "    INSERT INTO dbo.BillInfo (idBill, idFood, COUNT) VALUES (@billID, @foodID, @count) " +
                           "END";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { billID, foodID, count }) > 0;
        }

        public bool DeleteBillInfo(int id)
        {
            string query = "DELETE dbo.BillInfo WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { id }) > 0;
        }
    }
}
