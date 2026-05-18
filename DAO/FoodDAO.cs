using System.Data;

namespace HuongDan.DAO
{
    public class FoodDAO
    {
        private static FoodDAO instance;

        public static FoodDAO Instance
        {
            get { if (instance == null) instance = new FoodDAO(); return instance; }
            private set { instance = value; }
        }

        private FoodDAO() { }

        public DataTable GetListFood()
        {
            string query = "SELECT f.id, f.NAME, f.idCategory, c.NAME AS CategoryName, f.price FROM dbo.Food AS f INNER JOIN dbo.FoodCategory AS c ON f.idCategory = c.id ORDER BY f.id";
            return DataProvide.Instance.ExecuteQuery(query);
        }

        public DataTable SearchFoodByName(string name)
        {
            string query = "SELECT f.id, f.NAME, f.idCategory, c.NAME AS CategoryName, f.price FROM dbo.Food AS f INNER JOIN dbo.FoodCategory AS c ON f.idCategory = c.id WHERE f.NAME LIKE @name ORDER BY f.id";
            return DataProvide.Instance.ExecuteQuery(query, new object[] { "%" + name + "%" });
        }

        public bool InsertFood(string name, int categoryID, double price)
        {
            string query = "INSERT INTO dbo.Food (NAME, idCategory, price) VALUES (@name, @categoryID, @price)";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { name, categoryID, price }) > 0;
        }

        public bool UpdateFood(int id, string name, int categoryID, double price)
        {
            string query = "UPDATE dbo.Food SET NAME = @name, idCategory = @categoryID, price = @price WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { name, categoryID, price, id }) > 0;
        }

        public bool DeleteFood(int id)
        {
            string query = "DELETE dbo.Food WHERE id = @id";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { id }) > 0;
        }
    }
}
