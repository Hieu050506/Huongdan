using System.Data;

namespace HuongDan.DAO
{
    public class FoodCategoryDAO
    {
        private static FoodCategoryDAO instance;

        public static FoodCategoryDAO Instance
        {
            get { if (instance == null) instance = new FoodCategoryDAO(); return instance; }
            private set { instance = value; }
        }

        private FoodCategoryDAO() { }

        public DataTable GetListCategory()
        {
            return DataProvide.Instance.ExecuteQuery("SELECT id, NAME FROM dbo.FoodCategory ORDER BY id");
        }

        public bool InsertCategory(string name)
        {
            string query = "INSERT INTO dbo.FoodCategory (NAME) VALUES (@name)";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { name }) > 0;
        }

        public bool UpdateCategory(int id, string name)
        {
            string query = "UPDATE dbo.FoodCategory SET NAME = @name WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { name, id }) > 0;
        }

        public bool DeleteCategory(int id)
        {
            string query = "DELETE dbo.FoodCategory WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { id }) > 0;
        }
    }
}
