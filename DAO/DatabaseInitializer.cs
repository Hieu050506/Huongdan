namespace HuongDan.DAO
{
    public static class DatabaseInitializer
    {
        public static void EnsureCreated()
        {
            EnsurePayrollColumns();
            EnsureRecipeTables();
            EnsureStockDeductionTables();
            EnsureShiftPayrollTables();
        }

        private static void EnsurePayrollColumns()
        {
            DataProvide.Instance.ExecuteNonQuery("IF COL_LENGTH('dbo.NhanVien', 'LuongTheoGio') IS NULL ALTER TABLE dbo.NhanVien ADD LuongTheoGio FLOAT NOT NULL CONSTRAINT DF_NhanVien_LuongTheoGio DEFAULT 0");
            DataProvide.Instance.ExecuteNonQuery("IF COL_LENGTH('dbo.NhanVien', 'LuongCoDinh') IS NULL ALTER TABLE dbo.NhanVien ADD LuongCoDinh FLOAT NOT NULL CONSTRAINT DF_NhanVien_LuongCoDinh DEFAULT 0");
            DataProvide.Instance.ExecuteNonQuery("IF COL_LENGTH('dbo.NhanVien', 'ThuongMacDinh') IS NULL ALTER TABLE dbo.NhanVien ADD ThuongMacDinh FLOAT NOT NULL CONSTRAINT DF_NhanVien_ThuongMacDinh DEFAULT 0");
        }

        private static void EnsureRecipeTables()
        {
            DataProvide.Instance.ExecuteNonQuery(
                "IF OBJECT_ID('dbo.CongThucMon', 'U') IS NULL " +
                "CREATE TABLE dbo.CongThucMon (" +
                "MaCongThuc INT IDENTITY(1,1) PRIMARY KEY, " +
                "MaMon INT NOT NULL, " +
                "MaNL INT NOT NULL, " +
                "DinhLuong FLOAT NOT NULL DEFAULT 0, " +
                "DonViTinh NVARCHAR(50) NULL, " +
                "GhiChu NVARCHAR(255) NULL)");
        }

        private static void EnsureStockDeductionTables()
        {
            DataProvide.Instance.ExecuteNonQuery(
                "IF OBJECT_ID('dbo.PhieuTruKho', 'U') IS NULL " +
                "CREATE TABLE dbo.PhieuTruKho (" +
                "MaPhieuTru INT IDENTITY(1,1) PRIMARY KEY, " +
                "MaNV INT NULL, " +
                "NgayTru DATETIME NOT NULL DEFAULT GETDATE(), " +
                "LyDo NVARCHAR(255) NULL, " +
                "GhiChu NVARCHAR(255) NULL)");

            DataProvide.Instance.ExecuteNonQuery(
                "IF OBJECT_ID('dbo.ChiTietTruKho', 'U') IS NULL " +
                "CREATE TABLE dbo.ChiTietTruKho (" +
                "MaCTTru INT IDENTITY(1,1) PRIMARY KEY, " +
                "MaPhieuTru INT NOT NULL, " +
                "MaNL INT NOT NULL, " +
                "SoLuong FLOAT NOT NULL DEFAULT 0, " +
                "DonViTinh NVARCHAR(50) NULL, " +
                "DaApDung BIT NOT NULL DEFAULT 0)");
            DataProvide.Instance.ExecuteNonQuery("IF COL_LENGTH('dbo.ChiTietTruKho', 'DaApDung') IS NULL ALTER TABLE dbo.ChiTietTruKho ADD DaApDung BIT NOT NULL CONSTRAINT DF_ChiTietTruKho_DaApDung DEFAULT 0");
        }

        private static void EnsureShiftPayrollTables()
        {
            DataProvide.Instance.ExecuteNonQuery(
                "IF OBJECT_ID('dbo.CaLamViec', 'U') IS NULL " +
                "CREATE TABLE dbo.CaLamViec (" +
                "MaCa INT IDENTITY(1,1) PRIMARY KEY, " +
                "TenCa NVARCHAR(100) NULL, " +
                "GioBatDau DATETIME NOT NULL DEFAULT GETDATE(), " +
                "GioKetThuc DATETIME NULL, " +
                "TrangThai NVARCHAR(50) NULL, " +
                "GhiChu NVARCHAR(255) NULL)");

            DataProvide.Instance.ExecuteNonQuery(
                "IF OBJECT_ID('dbo.BangLuongNhanVien', 'U') IS NULL " +
                "CREATE TABLE dbo.BangLuongNhanVien (" +
                "MaLuong INT IDENTITY(1,1) PRIMARY KEY, " +
                "MaCa INT NOT NULL, " +
                "MaNV INT NOT NULL, " +
                "GioBatDau DATETIME NOT NULL DEFAULT GETDATE(), " +
                "GioKetThuc DATETIME NULL, " +
                "SoGio FLOAT NOT NULL DEFAULT 0, " +
                "LuongTheoGio FLOAT NOT NULL DEFAULT 0, " +
                "LuongCoDinh FLOAT NOT NULL DEFAULT 0, " +
                "Thuong FLOAT NOT NULL DEFAULT 0, " +
                "TongLuong FLOAT NOT NULL DEFAULT 0, " +
                "GhiChu NVARCHAR(255) NULL)");
        }
    }
}
