using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace HuongDan.DAO
{
    public class RestaurantDataDAO
    {
        private static RestaurantDataDAO instance;

        public static RestaurantDataDAO Instance
        {
            get { if (instance == null) instance = new RestaurantDataDAO(); return instance; }
            private set { instance = value; }
        }

        private readonly Dictionary<string, TableMeta> tables = new Dictionary<string, TableMeta>
        {
            { "KhachHang", new TableMeta("KhachHang", "MaKH", "TenKH") },
            { "NhanVien", new TableMeta("NhanVien", "MaNV", "TenNV") },
            { "ChucVu", new TableMeta("ChucVu", "MaChucVu", "TenChucVu") },
            { "TheLoaiMon", new TableMeta("TheLoaiMon", "MaLoaiMon", "TenTheLoai") },
            { "MonAn", new TableMeta("MonAn", "MaMon", "TenMon") },
            { "GiaMonAn", new TableMeta("GiaMonAn", "MaGia", null) },
            { "DacTrungMon", new TableMeta("DacTrungMon", "MaDT", "TenDT") },
            { "ChiTietMon", new TableMeta("ChiTietMon", "MaCTM", null) },
            { "NguyenLieu", new TableMeta("NguyenLieu", "MaNL", "TenNL") },
            { "NhaCungCap", new TableMeta("NhaCungCap", "MaNCC", "TenNCC") },
            { "LoNhanNL", new TableMeta("LoNhanNL", "MaLoNL", null) },
            { "HoaDonNhap", new TableMeta("HoaDonNhap", "MaHDN", null) },
            { "ChiTietHDN", new TableMeta("ChiTietHDN", "MaCTHDN", null) },
            { "HoaDonBan", new TableMeta("HoaDonBan", "MaHDB", null) },
            { "ChiTietHDB", new TableMeta("ChiTietHDB", "MaCTHDB", null) },
            { "CongThucMon", new TableMeta("CongThucMon", "MaCongThuc", null) },
            { "PhieuTruKho", new TableMeta("PhieuTruKho", "MaPhieuTru", null) },
            { "ChiTietTruKho", new TableMeta("ChiTietTruKho", "MaCTTru", null) },
            { "CaLamViec", new TableMeta("CaLamViec", "MaCa", "TenCa") },
            { "BangLuongNhanVien", new TableMeta("BangLuongNhanVien", "MaLuong", null) }
        };

        private RestaurantDataDAO() { }

        public DataTable GetTable(string tableName)
        {
            TableMeta meta = GetMeta(tableName);
            return DataProvide.Instance.ExecuteQuery("SELECT * FROM dbo." + meta.Name + " ORDER BY " + meta.KeyColumn);
        }

        public DataTable GetFoodForSale()
        {
            string query = "SELECT m.MaMon, m.TenMon, tl.TenTheLoai, m.TrangThai, ISNULL(g.GiaMon, 0) AS GiaMon " +
                           "FROM dbo.MonAn AS m " +
                           "INNER JOIN dbo.TheLoaiMon AS tl ON m.MaLoaiMon = tl.MaLoaiMon " +
                           "OUTER APPLY (SELECT TOP 1 GiaMon FROM dbo.GiaMonAn WHERE MaMon = m.MaMon ORDER BY NgayCapNhat DESC, MaGia DESC) AS g " +
                           "ORDER BY m.MaMon";
            return DataProvide.Instance.ExecuteQuery(query);
        }

        public DataTable GetOpenOrderByTable(int tableID)
        {
            string query = "SELECT ct.MaCTHDB, ct.MaHDB, ct.MaMon, m.TenMon, ct.SoLuong, ct.DonGia, ct.SoLuong * ct.DonGia AS ThanhTien " +
                           "FROM dbo.ChiTietHDB AS ct " +
                           "INNER JOIN dbo.HoaDonBan AS h ON ct.MaHDB = h.MaHDB " +
                           "INNER JOIN dbo.MonAn AS m ON ct.MaMon = m.MaMon " +
                           "WHERE h.TrangThai = N'ChÆ°a thanh toÃ¡n' AND h.MaBan = @tableID " +
                           "ORDER BY ct.MaCTHDB";
            return DataProvide.Instance.ExecuteQuery(query, new object[] { tableID });
        }

        public DataTable GetRecipeView()
        {
            string query = "SELECT ct.MaCongThuc, ct.MaMon, m.TenMon, ct.MaNL, nl.TenNL, ct.DinhLuong, ct.DonViTinh, ct.GhiChu " +
                           "FROM dbo.CongThucMon AS ct " +
                           "INNER JOIN dbo.MonAn AS m ON ct.MaMon = m.MaMon " +
                           "INNER JOIN dbo.NguyenLieu AS nl ON ct.MaNL = nl.MaNL " +
                           "ORDER BY m.TenMon, nl.TenNL";
            return DataProvide.Instance.ExecuteQuery(query);
        }

        public DataTable GetRecipeByFood(int foodID, int count)
        {
            string query = "SELECT ct.MaNL, nl.TenNL, ct.DinhLuong, ct.DonViTinh, @count AS SoMon, ct.DinhLuong * @count AS TongCanDung " +
                           "FROM dbo.CongThucMon AS ct " +
                           "INNER JOIN dbo.NguyenLieu AS nl ON ct.MaNL = nl.MaNL " +
                           "WHERE ct.MaMon = @foodID " +
                           "ORDER BY nl.TenNL";
            return DataProvide.Instance.ExecuteQuery(query, new object[] { count, foodID });
        }

        public void InsertRecipe(int foodID, int ingredientID, double quantity, string unit, string note)
        {
            string query = "INSERT INTO dbo.CongThucMon (MaMon, MaNL, DinhLuong, DonViTinh, GhiChu) VALUES (@foodID, @ingredientID, @quantity, @unit, @note)";
            DataProvide.Instance.ExecuteNonQuery(query, new object[] { foodID, ingredientID, quantity, unit, note });
        }

        public void DeleteRecipe(int recipeID)
        {
            DataProvide.Instance.ExecuteNonQuery("DELETE dbo.CongThucMon WHERE MaCongThuc = @recipeID", new object[] { recipeID });
        }

        public int GetOpenBillIDByTable(int tableID)
        {
            object value = DataProvide.Instance.ExecuteScalar(
                "SELECT TOP 1 MaHDB FROM dbo.HoaDonBan WHERE MaBan = @tableID AND TrangThai = N'ChÆ°a thanh toÃ¡n' ORDER BY MaHDB DESC",
                new object[] { tableID });
            return value == null || value == DBNull.Value ? -1 : Convert.ToInt32(value);
        }

        public int CreateSaleBill(int employeeID, int tableID)
        {
            DataProvide.Instance.ExecuteNonQuery(
                "INSERT INTO dbo.HoaDonBan (MaNV, MaKH, MaBan, GiamGia, NgayBan, TrangThai) VALUES (@employeeID, NULL, @tableID, 0, GETDATE(), N'ChÆ°a thanh toÃ¡n')",
                new object[] { employeeID, tableID });
            return Convert.ToInt32(DataProvide.Instance.ExecuteScalar("SELECT MAX(MaHDB) FROM dbo.HoaDonBan"));
        }

        public void AddOrderLine(int billID, int foodID, int count)
        {
            double price = GetCurrentFoodPrice(foodID);
            string query = "IF EXISTS (SELECT 1 FROM dbo.ChiTietHDB WHERE MaHDB = @billID AND MaMon = @foodID) " +
                           "BEGIN UPDATE dbo.ChiTietHDB SET SoLuong = SoLuong + @count WHERE MaHDB = @billID AND MaMon = @foodID END " +
                           "ELSE BEGIN INSERT INTO dbo.ChiTietHDB (MaHDB, MaMon, SoLuong, DonGia) VALUES (@billID, @foodID, @count, @price) END";
            DataProvide.Instance.ExecuteNonQuery(query, new object[] { billID, foodID, count, price });
        }

        public void DeductIngredientsForFood(int foodID, int count, string reason)
        {
            DataProvide.Instance.ExecuteTransaction(context =>
            {
                DeductIngredientsForFood(foodID, count, reason, context);
            });
        }

        private void DeductIngredientsForFood(int foodID, int count, string reason, TransactionContext context)
        {
            DataTable recipe = DataProvide.Instance.ExecuteQuery(
                "SELECT MaNL, DinhLuong FROM dbo.CongThucMon WHERE MaMon = @foodID",
                new object[] { foodID },
                context);

            foreach (DataRow item in recipe.Rows)
            {
                int ingredientID = Convert.ToInt32(item["MaNL"]);
                double required = Convert.ToDouble(item["DinhLuong"]) * count;
                DeductIngredientStock(ingredientID, required, context);
            }
        }

        public void DeductIngredientStock(int ingredientID, double quantity)
        {
            DataProvide.Instance.ExecuteTransaction(context =>
            {
                DeductIngredientStock(ingredientID, quantity, context);
            });
        }

        private void DeductIngredientStock(int ingredientID, double quantity, TransactionContext context)
        {
            if (quantity <= 0) return;

            double remaining = quantity;
            DataTable lots = DataProvide.Instance.ExecuteQuery(
                "SELECT MaLoNL, SoLuong FROM dbo.LoNhanNL WHERE MaNL = @ingredientID AND SoLuong > 0 ORDER BY ISNULL(HSD, '99991231'), MaLoNL",
                new object[] { ingredientID },
                context);

            double available = lots.AsEnumerable().Sum(row => Convert.ToDouble(row["SoLuong"]));
            if (available < quantity)
            {
                throw new InvalidOperationException("KhÃ´ng Ä‘á»§ nguyÃªn liá»‡u trong kho. Cáº§n " + quantity + ", hiá»‡n cÃ²n " + available + ".");
            }

            foreach (DataRow lot in lots.Rows)
            {
                if (remaining <= 0) break;

                int lotID = Convert.ToInt32(lot["MaLoNL"]);
                double lotQuantity = Convert.ToDouble(lot["SoLuong"]);
                double used = Math.Min(lotQuantity, remaining);

                DataProvide.Instance.ExecuteNonQuery(
                    "UPDATE dbo.LoNhanNL SET SoLuong = SoLuong - @used WHERE MaLoNL = @lotID",
                    new object[] { used, lotID },
                    context);
                remaining -= used;
            }
        }

        public void DeleteOrderLine(int lineID)
        {
            DataProvide.Instance.ExecuteNonQuery("DELETE dbo.ChiTietHDB WHERE MaCTHDB = @lineID", new object[] { lineID });
        }

        public void CheckoutSaleBill(int billID)
        {
            DataProvide.Instance.ExecuteTransaction(context =>
            {
                DataTable missingRecipes = DataProvide.Instance.ExecuteQuery(
                    "SELECT m.TenMon FROM dbo.ChiTietHDB AS ct " +
                    "INNER JOIN dbo.MonAn AS m ON ct.MaMon = m.MaMon " +
                    "WHERE ct.MaHDB = @billID AND NOT EXISTS (SELECT 1 FROM dbo.CongThucMon AS c WHERE c.MaMon = ct.MaMon)",
                    new object[] { billID },
                    context);
                if (missingRecipes.Rows.Count > 0)
                {
                    string foods = string.Join(", ", missingRecipes.AsEnumerable().Select(row => row["TenMon"].ToString()));
                    throw new InvalidOperationException("Cac mon sau chua co cong thuc nen chua the tru kho: " + foods);
                }

                DataTable lines = DataProvide.Instance.ExecuteQuery(
                    "SELECT MaMon, SoLuong FROM dbo.ChiTietHDB WHERE MaHDB = @billID",
                    new object[] { billID },
                    context);

                foreach (DataRow line in lines.Rows)
                {
                    DeductIngredientsForFood(
                        Convert.ToInt32(line["MaMon"]),
                        Convert.ToInt32(line["SoLuong"]),
                        "Checkout bill " + billID,
                        context);
                }

                DataProvide.Instance.ExecuteNonQuery(
                    "UPDATE dbo.HoaDonBan SET TrangThai = N'Đã thanh toán' WHERE MaHDB = @billID",
                    new object[] { billID },
                    context);
            });
        }

        public int CreateStockDeduction(int employeeID, string reason, string note)
        {
            DataProvide.Instance.ExecuteNonQuery(
                "INSERT INTO dbo.PhieuTruKho (MaNV, NgayTru, LyDo, GhiChu) VALUES (@employeeID, GETDATE(), @reason, @note)",
                new object[] { employeeID, reason, note });
            return Convert.ToInt32(DataProvide.Instance.ExecuteScalar("SELECT MAX(MaPhieuTru) FROM dbo.PhieuTruKho"));
        }

        public void AddStockDeductionLine(int deductionID, int ingredientID, double quantity)
        {
            DataProvide.Instance.ExecuteTransaction(context =>
            {
                object unit = DataProvide.Instance.ExecuteScalar("SELECT DonViTinh FROM dbo.NguyenLieu WHERE MaNL = @ingredientID", new object[] { ingredientID }, context);
                DataProvide.Instance.ExecuteNonQuery(
                    "INSERT INTO dbo.ChiTietTruKho (MaPhieuTru, MaNL, SoLuong, DonViTinh, DaApDung) VALUES (@deductionID, @ingredientID, @quantity, @unit, 1)",
                    new object[] { deductionID, ingredientID, quantity, unit ?? DBNull.Value },
                    context);
                DeductIngredientStock(ingredientID, quantity, context);
            });
        }

        public void ApplyExistingStockDeductionLine(int lineID)
        {
            DataProvide.Instance.ExecuteTransaction(context =>
            {
                DataTable line = DataProvide.Instance.ExecuteQuery(
                    "SELECT MaNL, SoLuong, ISNULL(DaApDung, 0) AS DaApDung FROM dbo.ChiTietTruKho WHERE MaCTTru = @lineID",
                    new object[] { lineID },
                    context);
                if (line.Rows.Count == 0) return;
                if (Convert.ToBoolean(line.Rows[0]["DaApDung"]))
                {
                    throw new InvalidOperationException("Dong tru kho nay da duoc ap dung truoc do.");
                }

                DeductIngredientStock(Convert.ToInt32(line.Rows[0]["MaNL"]), Convert.ToDouble(line.Rows[0]["SoLuong"]), context);
                DataProvide.Instance.ExecuteNonQuery(
                    "UPDATE dbo.ChiTietTruKho SET DaApDung = 1 WHERE MaCTTru = @lineID",
                    new object[] { lineID },
                    context);
            });
        }

        public void CloseShiftAndCalculatePayroll(int shiftID)
        {
            DataProvide.Instance.ExecuteTransaction(context =>
            {
                DateTime endTime = DateTime.Now;
                DataProvide.Instance.ExecuteNonQuery(
                    "UPDATE dbo.CaLamViec SET GioKetThuc = @endTime, TrangThai = N'Da dong' WHERE MaCa = @shiftID",
                    new object[] { endTime, shiftID },
                    context);

                DataTable rows = DataProvide.Instance.ExecuteQuery(
                    "SELECT bl.MaLuong, bl.GioBatDau, ISNULL(bl.GioKetThuc, @endTime) AS GioKetThuc, ISNULL(nv.LuongTheoGio, 0) AS LuongTheoGio, ISNULL(nv.LuongCoDinh, 0) AS LuongCoDinh, ISNULL(bl.Thuong, ISNULL(nv.ThuongMacDinh, 0)) AS Thuong " +
                    "FROM dbo.BangLuongNhanVien AS bl INNER JOIN dbo.NhanVien AS nv ON bl.MaNV = nv.MaNV WHERE bl.MaCa = @shiftID",
                    new object[] { endTime, shiftID },
                    context);

                foreach (DataRow row in rows.Rows)
                {
                    int payrollID = Convert.ToInt32(row["MaLuong"]);
                    DateTime start = Convert.ToDateTime(row["GioBatDau"]);
                    DateTime end = Convert.ToDateTime(row["GioKetThuc"]);
                    double hours = Math.Max(0, (end - start).TotalHours);
                    double hourly = Convert.ToDouble(row["LuongTheoGio"]);
                    double fixedSalary = Convert.ToDouble(row["LuongCoDinh"]);
                    double bonus = Convert.ToDouble(row["Thuong"]);
                    double total = fixedSalary + hourly * hours + bonus;

                    DataProvide.Instance.ExecuteNonQuery(
                        "UPDATE dbo.BangLuongNhanVien SET GioKetThuc = @end, SoGio = @hours, LuongTheoGio = @hourly, LuongCoDinh = @fixedSalary, Thuong = @bonus, TongLuong = @total WHERE MaLuong = @payrollID",
                        new object[] { end, hours, hourly, fixedSalary, bonus, total, payrollID },
                        context);
                }
            });
        }

        public string BuildInvoiceText(int billID)
        {
            DataTable header = DataProvide.Instance.ExecuteQuery(
                "SELECT h.MaHDB, h.NgayBan, h.GiamGia, h.TrangThai, ISNULL(kh.TenKH, N'KhÃ¡ch láº»') AS TenKH, nv.TenNV, h.MaBan " +
                "FROM dbo.HoaDonBan AS h INNER JOIN dbo.NhanVien AS nv ON h.MaNV = nv.MaNV LEFT JOIN dbo.KhachHang AS kh ON h.MaKH = kh.MaKH WHERE h.MaHDB = @billID",
                new object[] { billID });
            DataTable lines = DataProvide.Instance.ExecuteQuery(
                "SELECT m.TenMon, ct.SoLuong, ct.DonGia, ct.SoLuong * ct.DonGia AS ThanhTien " +
                "FROM dbo.ChiTietHDB AS ct INNER JOIN dbo.MonAn AS m ON ct.MaMon = m.MaMon WHERE ct.MaHDB = @billID",
                new object[] { billID });

            if (header.Rows.Count == 0) return string.Empty;

            DataRow h = header.Rows[0];
            double subtotal = lines.AsEnumerable().Sum(row => Convert.ToDouble(row["ThanhTien"]));
            double discount = Convert.ToDouble(h["GiamGia"]);
            string text = "MYA RESTAURANT" + Environment.NewLine;
            text += "HOA DON BAN HANG #" + h["MaHDB"] + Environment.NewLine;
            text += "Ngay: " + Convert.ToDateTime(h["NgayBan"]).ToString("dd/MM/yyyy HH:mm") + Environment.NewLine;
            text += "Ban: " + h["MaBan"] + " | Khach: " + h["TenKH"] + Environment.NewLine;
            text += "Nhan vien: " + h["TenNV"] + Environment.NewLine;
            text += new string('-', 42) + Environment.NewLine;

            foreach (DataRow line in lines.Rows)
            {
                text += line["TenMon"] + Environment.NewLine;
                text += "  " + line["SoLuong"] + " x " + Convert.ToDouble(line["DonGia"]).ToString("N0") + " = " + Convert.ToDouble(line["ThanhTien"]).ToString("N0") + Environment.NewLine;
            }

            text += new string('-', 42) + Environment.NewLine;
            text += "Tam tinh: " + subtotal.ToString("N0") + Environment.NewLine;
            text += "Giam gia: " + discount.ToString("N0") + Environment.NewLine;
            text += "Tong tien: " + Math.Max(0, subtotal - discount).ToString("N0") + Environment.NewLine;
            text += "Cam on quy khach!";
            return text;
        }

        public double GetSaleRevenue()
        {
            object value = DataProvide.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(TongMon - GiamGia), 0) FROM " +
                "(SELECT h.MaHDB, ISNULL(SUM(ct.SoLuong * ct.DonGia), 0) AS TongMon, ISNULL(h.GiamGia, 0) AS GiamGia " +
                "FROM dbo.HoaDonBan AS h LEFT JOIN dbo.ChiTietHDB AS ct ON h.MaHDB = ct.MaHDB " +
                "WHERE h.TrangThai IN (N'Da thanh toan', N'Đã thanh toán', N'ÄÃ£ thanh toÃ¡n') " +
                "GROUP BY h.MaHDB, h.GiamGia) AS paidBills");
            return Convert.ToDouble(value);
        }

        public double GetCurrentFoodPrice(int foodID)
        {
            return GetCurrentFoodPrice(foodID, null);
        }

        private double GetCurrentFoodPrice(int foodID, TransactionContext context)
        {
            object value = context == null
                ? DataProvide.Instance.ExecuteScalar(
                    "SELECT TOP 1 GiaMon FROM dbo.GiaMonAn WHERE MaMon = @foodID ORDER BY NgayCapNhat DESC, MaGia DESC",
                    new object[] { foodID })
                : DataProvide.Instance.ExecuteScalar(
                    "SELECT TOP 1 GiaMon FROM dbo.GiaMonAn WHERE MaMon = @foodID ORDER BY NgayCapNhat DESC, MaGia DESC",
                    new object[] { foodID },
                    context);
            return value == null || value == DBNull.Value ? 0 : Convert.ToDouble(value);
        }

        public void InsertDefault(string tableName)
        {
            switch (tableName)
            {
                case "KhachHang":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.KhachHang (TenKH, SDT, DiaChi, GioiTinh, DiemThuong) VALUES (N'KhÃ¡ch hÃ ng má»›i', N'', N'', N'', 0)");
                    break;
                case "NhanVien":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.NhanVien (MaChucVu, TenNV, NgaySinh, GioiTinh, SDT, Email, TenTK, MatKhau) VALUES (1, N'NhÃ¢n viÃªn má»›i', GETDATE(), N'', N'', N'', @user, N'1')", new object[] { "nv" + DateTime.Now.ToString("HHmmss") });
                    break;
                case "ChucVu":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.ChucVu (TenChucVu, MoTa) VALUES (N'Chá»©c vá»¥ má»›i', N'')");
                    break;
                case "TheLoaiMon":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.TheLoaiMon (TenTheLoai, MoTa) VALUES (N'Danh má»¥c má»›i', N'')");
                    break;
                case "MonAn":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.MonAn (TenMon, MaLoaiMon, MoTa, TrangThai) VALUES (N'MÃ³n má»›i', (SELECT TOP 1 MaLoaiMon FROM dbo.TheLoaiMon ORDER BY MaLoaiMon), N'', N'Äang bÃ¡n')");
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.GiaMonAn (MaMon, GiaMon, NgayCapNhat) VALUES ((SELECT MAX(MaMon) FROM dbo.MonAn), 0, GETDATE())");
                    break;
                case "GiaMonAn":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.GiaMonAn (MaMon, GiaMon, NgayCapNhat) VALUES ((SELECT TOP 1 MaMon FROM dbo.MonAn ORDER BY MaMon), 0, GETDATE())");
                    break;
                case "DacTrungMon":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.DacTrungMon (TenDT, MoTa) VALUES (N'Äáº·c trÆ°ng má»›i', N'')");
                    break;
                case "ChiTietMon":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.ChiTietMon (MaMon, MaDT, GhiChu) VALUES ((SELECT TOP 1 MaMon FROM dbo.MonAn ORDER BY MaMon), (SELECT TOP 1 MaDT FROM dbo.DacTrungMon ORDER BY MaDT), N'')");
                    break;
                case "NguyenLieu":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.NguyenLieu (TenNL, DonViTinh, MoTa) VALUES (N'NguyÃªn liá»‡u má»›i', N'kg', N'')");
                    break;
                case "NhaCungCap":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.NhaCungCap (TenNCC, SDT, DiaChi, Email) VALUES (N'NhÃ  cung cáº¥p má»›i', N'', N'', N'')");
                    break;
                case "LoNhanNL":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.LoNhanNL (MaNL, MaHDN, SoLuong, ViTri, HSD) VALUES ((SELECT TOP 1 MaNL FROM dbo.NguyenLieu ORDER BY MaNL), NULL, 0, N'', GETDATE())");
                    break;
                case "HoaDonNhap":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.HoaDonNhap (MaNV, MaNCC, NgayNhap) VALUES ((SELECT TOP 1 MaNV FROM dbo.NhanVien ORDER BY MaNV), (SELECT TOP 1 MaNCC FROM dbo.NhaCungCap ORDER BY MaNCC), GETDATE())");
                    break;
                case "ChiTietHDN":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.ChiTietHDN (MaHDN, MaLoNL, SoLuong, DonGia) VALUES ((SELECT TOP 1 MaHDN FROM dbo.HoaDonNhap ORDER BY MaHDN), (SELECT TOP 1 MaLoNL FROM dbo.LoNhanNL ORDER BY MaLoNL), 0, 0)");
                    break;
                case "CongThucMon":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.CongThucMon (MaMon, MaNL, DinhLuong, DonViTinh, GhiChu) VALUES ((SELECT TOP 1 MaMon FROM dbo.MonAn ORDER BY MaMon), (SELECT TOP 1 MaNL FROM dbo.NguyenLieu ORDER BY MaNL), 0, N'', N'')");
                    break;
                case "PhieuTruKho":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.PhieuTruKho (MaNV, NgayTru, LyDo, GhiChu) VALUES ((SELECT TOP 1 MaNV FROM dbo.NhanVien ORDER BY MaNV), GETDATE(), N'Há»ng mÃ³n', N'')");
                    break;
                case "ChiTietTruKho":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.ChiTietTruKho (MaPhieuTru, MaNL, SoLuong, DonViTinh) VALUES ((SELECT TOP 1 MaPhieuTru FROM dbo.PhieuTruKho ORDER BY MaPhieuTru), (SELECT TOP 1 MaNL FROM dbo.NguyenLieu ORDER BY MaNL), 0, N'')");
                    break;
                case "CaLamViec":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.CaLamViec (TenCa, GioBatDau, GioKetThuc, TrangThai, GhiChu) VALUES (N'Ca má»›i', GETDATE(), NULL, N'Äang má»Ÿ', N'')");
                    break;
                case "BangLuongNhanVien":
                    DataProvide.Instance.ExecuteNonQuery("INSERT INTO dbo.BangLuongNhanVien (MaCa, MaNV, GioBatDau, GioKetThuc, SoGio, LuongTheoGio, LuongCoDinh, Thuong, TongLuong, GhiChu) VALUES ((SELECT TOP 1 MaCa FROM dbo.CaLamViec ORDER BY MaCa DESC), (SELECT TOP 1 MaNV FROM dbo.NhanVien ORDER BY MaNV), GETDATE(), NULL, 0, 0, 0, 0, 0, N'')");
                    break;
            }
        }

        public void DeleteByKey(string tableName, int id)
        {
            TableMeta meta = GetMeta(tableName);
            DataProvide.Instance.ExecuteNonQuery("DELETE dbo." + meta.Name + " WHERE " + meta.KeyColumn + " = @id", new object[] { id });
        }

        public void UpdateCell(string tableName, string columnName, object value, int id)
        {
            TableMeta meta = GetMeta(tableName);
            DataTable columns = DataProvide.Instance.ExecuteQuery(
                "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName",
                new object[] { meta.Name });
            bool validColumn = columns.AsEnumerable().Any(row => string.Equals(row["COLUMN_NAME"].ToString(), columnName, StringComparison.OrdinalIgnoreCase));
            if (!validColumn || string.Equals(columnName, meta.KeyColumn, StringComparison.OrdinalIgnoreCase)) return;

            DataProvide.Instance.ExecuteNonQuery(
                "UPDATE dbo." + meta.Name + " SET " + columnName + " = @value WHERE " + meta.KeyColumn + " = @id",
                new object[] { value ?? DBNull.Value, id });
        }

        private TableMeta GetMeta(string tableName)
        {
            if (!tables.ContainsKey(tableName))
            {
                throw new ArgumentException("Bang khong duoc ho tro: " + tableName);
            }

            return tables[tableName];
        }

        private class TableMeta
        {
            public TableMeta(string name, string keyColumn, string displayColumn)
            {
                Name = name;
                KeyColumn = keyColumn;
                DisplayColumn = displayColumn;
            }

            public string Name { get; private set; }
            public string KeyColumn { get; private set; }
            public string DisplayColumn { get; private set; }
        }
    }
}

