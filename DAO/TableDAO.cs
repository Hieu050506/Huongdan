using HuongDan.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HuongDan.DAO
{
    public class TableDAO
    {
        private static TableDAO instance;
        public static TableDAO Instance
        {
            get { if (instance == null) instance = new TableDAO(); return TableDAO.instance; }
            private set { TableDAO.instance = value; }
        }
        public static int TableWidth = 90;
        public static int TableHeight = 90;
        private TableDAO() { }
        public List<Table> LoadTableList()
        {
            List<Table> tableList = new List<Table>();
            DataTable data = DataProvide.Instance.ExecuteQuery("SELECT id, name, status FROM dbo.TableFood ORDER BY id");
            foreach (DataRow item in data.Rows)
            {
                Table table = new Table(item);
                tableList.Add(table);
            }
            return tableList;
        }

        public DataTable GetListTable()
        {
            return DataProvide.Instance.ExecuteQuery("SELECT id, name, status FROM dbo.TableFood ORDER BY id");
        }

        public bool InsertTable(string name, string status)
        {
            string query = "INSERT INTO dbo.TableFood (name, status) VALUES (@name, @status)";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { name, status }) > 0;
        }

        public bool UpdateTable(int id, string name, string status)
        {
            string query = "UPDATE dbo.TableFood SET name = @name, status = @status WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { name, status, id }) > 0;
        }

        public bool UpdateTableStatus(int id, string status)
        {
            string query = "UPDATE dbo.TableFood SET status = @status WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { status, id }) > 0;
        }

        public bool DeleteTable(int id)
        {
            string query = "DELETE dbo.TableFood WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { id }) > 0;
        }
    }
}
