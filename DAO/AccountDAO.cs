using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HuongDan.DAO
{
    public class AccountDAO
    {
        private static AccountDAO instance;

        public static AccountDAO Instance
        {
            get { if (instance == null) instance = new AccountDAO(); return instance; }
            set { instance = value; }
        }
        private AccountDAO() { }
        public bool Login(string username, string password)
        {
            string query = "SELECT TenTK FROM dbo.NhanVien WHERE TenTK = @username AND MatKhau = @password";
            DataTable result = DataProvide.Instance.ExecuteQuery(query, new object[] { username, password });
            if (result.Rows.Count > 0) return true;

            query = "SELECT UseName FROM dbo.Account WHERE UseName = @username AND PassWord = @password";
            result = DataProvide.Instance.ExecuteQuery(query, new object[] { username, password });
            return result.Rows.Count > 0;
        }

        public DataTable GetListAccount()
        {
            string query = "SELECT nv.MaNV, nv.TenTK AS UseName, nv.TenNV AS DisplayName, " +
                           "CASE WHEN cv.TenChucVu LIKE N'%Quản%' THEN 1 ELSE 0 END AS Type, cv.TenChucVu " +
                           "FROM dbo.NhanVien AS nv INNER JOIN dbo.ChucVu AS cv ON nv.MaChucVu = cv.MaChucVu ORDER BY nv.MaNV";
            return DataProvide.Instance.ExecuteQuery(query);
        }

        public DataRow GetAccountByUserName(string userName)
        {
            string query = "SELECT nv.MaNV, nv.TenTK AS UseName, nv.TenNV AS DisplayName, " +
                           "CASE WHEN cv.TenChucVu LIKE N'%Quản%' THEN 1 ELSE 0 END AS Type, cv.TenChucVu " +
                           "FROM dbo.NhanVien AS nv INNER JOIN dbo.ChucVu AS cv ON nv.MaChucVu = cv.MaChucVu WHERE nv.TenTK = @userName";
            DataTable data = DataProvide.Instance.ExecuteQuery(query, new object[] { userName });
            if (data.Rows.Count > 0) return data.Rows[0];

            data = DataProvide.Instance.ExecuteQuery("SELECT 0 AS MaNV, UseName, DisplayName, Type, N'' AS TenChucVu FROM dbo.Account WHERE UseName = @userName", new object[] { userName });
            return data.Rows.Count == 0 ? null : data.Rows[0];
        }

        public bool InsertAccount(string userName, string displayName, int type, string password)
        {
            string roleName = type == 1 ? "Quản lý" : "Thu ngân";
            string query = "INSERT INTO dbo.NhanVien (MaChucVu, TenNV, NgaySinh, GioiTinh, SDT, Email, TenTK, MatKhau) " +
                           "VALUES ((SELECT TOP 1 MaChucVu FROM dbo.ChucVu WHERE TenChucVu = @roleName), @displayName, GETDATE(), N'', N'', N'', @userName, @password)";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { roleName, displayName, userName, password }) > 0;
        }

        public bool UpdateAccount(string userName, string displayName, int type)
        {
            string roleName = type == 1 ? "Quản lý" : "Thu ngân";
            string query = "UPDATE dbo.NhanVien SET TenNV = @displayName, MaChucVu = (SELECT TOP 1 MaChucVu FROM dbo.ChucVu WHERE TenChucVu = @roleName) WHERE TenTK = @userName";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { displayName, roleName, userName }) > 0;
        }

        public bool DeleteAccount(string userName)
        {
            string query = "DELETE dbo.NhanVien WHERE TenTK = @userName";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { userName }) > 0;
        }

        public bool ResetPassword(string userName)
        {
            string query = "UPDATE dbo.NhanVien SET MatKhau = N'1' WHERE TenTK = @userName";
            return DataProvide.Instance.ExecuteNonQuery(query, new object[] { userName }) > 0;
        }
    }
}
