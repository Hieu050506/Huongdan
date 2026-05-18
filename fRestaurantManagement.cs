using HuongDan.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HuongDan
{
    public partial class fRestaurantManagement : Form
    {
        private readonly UserAccount currentUser;
        private readonly CultureInfo viCulture = CultureInfo.GetCultureInfo("vi-VN");
        private readonly Dictionary<DataGridView, string> gridTables = new Dictionary<DataGridView, string>();
        private readonly Dictionary<DataGridView, Button> addButtons = new Dictionary<DataGridView, Button>();
        private readonly Dictionary<DataGridView, Button> deleteButtons = new Dictionary<DataGridView, Button>();
        private DataTable tables = new DataTable();
        private DataTable foods = new DataTable();
        private int selectedTableID = -1;
        private int selectedFoodID = -1;
        private Button btnPrintInvoice;
        private Button btnApplyDeduction;
        private Button btnCloseShift;
        private string invoicePrintText = string.Empty;
        private DataGridView dgvRecipe;
        private ComboBox cbRecipeFood;
        private ComboBox cbRecipeIngredient;
        private NumericUpDown nmRecipeQuantity;
        private TextBox txbRecipeUnit;
        private TextBox txbRecipeNote;

        public fRestaurantManagement()
            : this(new UserAccount { UserName = "guest", DisplayName = "Nhan vien", EmployeeID = 1, Role = UserRole.Staff })
        {
        }

        public fRestaurantManagement(UserAccount user)
        {
            currentUser = user;
            InitializeComponent();
            ConfigureUi();
            ApplyRole();
            RefreshAll();
        }

        private void ConfigureUi()
        {
            tabMain.Multiline = true;
            tabMain.SizeMode = TabSizeMode.FillToRight;

            tabCustomer.Text = "Khach hang";
            tabFood.Text = "Mon an";
            tabCategory.Text = "The loai";
            tabEmployee.Text = "Nhan vien";
            tabSupplier.Text = "Nha cung cap";
            tabStockReceipt.Text = "Hoa don nhap";
            tabInventoryAudit.Text = "Chi tiet HDN";
            tabStock.Text = "Nguyen lieu";
            tabShift.Text = "Ca lam viec";
            tabInvoice.Text = "Hoa don ban";
            tabPayment.Text = "Chi tiet HDB";
            tabReport.Text = "Bao cao";

            RegisterCrudGrid(dgvCustomers, "KhachHang", btnAddCustomer, btnDeleteCustomer);
            RegisterCrudGrid(dgvFoods, "MonAn", btnAddFoodRecord, btnDeleteFoodRecord);
            RegisterCrudGrid(dgvCategories, "TheLoaiMon", btnAddCategory, btnDeleteCategory);
            RegisterCrudGrid(dgvEmployees, "NhanVien", btnAddEmployee, btnDeleteEmployee);
            RegisterCrudGrid(dgvSuppliers, "NhaCungCap", btnAddSupplier, btnDeleteSupplier);
            RegisterCrudGrid(dgvStockReceipts, "HoaDonNhap", btnAddStockReceipt, btnDeleteStockReceipt);
            RegisterCrudGrid(dgvInventoryAudits, "ChiTietHDN", btnAddInventoryAudit, btnDeleteInventoryAudit);
            RegisterCrudGrid(dgvIngredients, "NguyenLieu", btnAddIngredient, btnDeleteIngredient);
            RegisterCrudGrid(dgvShifts, "CaLamViec", btnAddShift, btnDeleteShift);
            RegisterCrudGrid(dgvInvoices, "HoaDonBan", null, null);
            RegisterCrudGrid(dgvPayments, "ChiTietHDB", null, null);

            AddWorkflowButtons();
            tabShift.Controls.Add(btnCloseShift);
            AddRecipeTab();
            AddExtraCrudTab("Gia mon", "GiaMonAn");
            AddExtraCrudTab("Dac trung mon", "DacTrungMon");
            AddExtraCrudTab("Chi tiet mon", "ChiTietMon");
            AddExtraCrudTab("Chuc vu", "ChucVu");
            AddExtraCrudTab("Lo nhan NL", "LoNhanNL");
            AddExtraCrudTab("Phieu tru kho", "PhieuTruKho");
            AddExtraCrudTab("Chi tiet tru kho", "ChiTietTruKho");
            AddExtraCrudTab("Bang luong", "BangLuongNhanVien");

            btnReserveTable.Text = "Doi trang thai";
            btnReload.Text = "Tai lai";
            btnLogout.Text = "Dang xuat";
            lblTitle.Text = "MYA RESTAURANT";
            nudQuantity.Minimum = 1;
            nudQuantity.Maximum = 100;
        }

        private void AddWorkflowButtons()
        {
            btnPrintInvoice = CreateCommandButton("In hoa don", Color.FromArgb(106, 35, 68), new Point(178, 566));
            btnPrintInvoice.Size = new Size(126, 34);
            btnPrintInvoice.Click += btnPrintInvoice_Click;
            pnlOrder.Controls.Add(btnPrintInvoice);

            btnApplyDeduction = CreateCommandButton("Ap dung tru kho", Color.FromArgb(106, 35, 68), new Point(208, 8));
            btnApplyDeduction.Size = new Size(140, 34);
            btnApplyDeduction.Click += btnApplyDeduction_Click;

            btnCloseShift = CreateCommandButton("Chot ca tinh luong", Color.FromArgb(106, 35, 68), new Point(208, 8));
            btnCloseShift.Size = new Size(160, 34);
            btnCloseShift.Click += btnCloseShift_Click;
        }

        private void AddRecipeTab()
        {
            TabPage page = new TabPage("Cong thuc mon");
            page.BackColor = Color.FromArgb(255, 241, 247);
            page.Padding = new Padding(8);

            Label lblFood = CreateSmallLabel("Mon", new Point(12, 13));
            cbRecipeFood = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(58, 10), Size = new Size(220, 28) };

            Label lblIngredient = CreateSmallLabel("Nguyen lieu", new Point(290, 13));
            cbRecipeIngredient = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(390, 10), Size = new Size(210, 28) };

            Label lblQuantity = CreateSmallLabel("Dinh luong", new Point(615, 13));
            nmRecipeQuantity = new NumericUpDown { DecimalPlaces = 3, Maximum = 100000, Location = new Point(710, 10), Size = new Size(100, 28) };

            Label lblUnit = CreateSmallLabel("DVT", new Point(823, 13));
            txbRecipeUnit = new TextBox { Location = new Point(862, 10), Size = new Size(72, 28), Text = "kg" };

            txbRecipeNote = new TextBox { Location = new Point(946, 10), Size = new Size(150, 28), Text = "Cong thuc" };

            Button btnAddRecipe = CreateCommandButton("Them", Color.FromArgb(219, 91, 143), new Point(1106, 8));
            Button btnDeleteRecipe = CreateCommandButton("Xoa", Color.FromArgb(196, 45, 92), new Point(1106, 48));
            btnAddRecipe.Click += btnAddRecipe_Click;
            btnDeleteRecipe.Click += btnDeleteRecipe_Click;

            dgvRecipe = new DataGridView
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(8, 86),
                Size = new Size(1196, 536),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            page.Controls.Add(lblFood);
            page.Controls.Add(cbRecipeFood);
            page.Controls.Add(lblIngredient);
            page.Controls.Add(cbRecipeIngredient);
            page.Controls.Add(lblQuantity);
            page.Controls.Add(nmRecipeQuantity);
            page.Controls.Add(lblUnit);
            page.Controls.Add(txbRecipeUnit);
            page.Controls.Add(txbRecipeNote);
            page.Controls.Add(btnAddRecipe);
            page.Controls.Add(btnDeleteRecipe);
            page.Controls.Add(dgvRecipe);
            tabMain.TabPages.Insert(Math.Min(3, tabMain.TabPages.Count), page);
        }

        private Label CreateSmallLabel(string text, Point location)
        {
            return new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(106, 35, 68),
                Location = location,
                Text = text
            };
        }

        private void RegisterCrudGrid(DataGridView grid, string tableName, Button addButton, Button deleteButton)
        {
            ConfigureGrid(grid, addButton == null);
            gridTables[grid] = tableName;
            grid.CellEndEdit += crudGrid_CellEndEdit;

            if (addButton != null)
            {
                addButtons[grid] = addButton;
                addButton.Tag = grid;
                addButton.Click += crudAddButton_Click;
            }

            if (deleteButton != null)
            {
                deleteButtons[grid] = deleteButton;
                deleteButton.Tag = grid;
                deleteButton.Click += crudDeleteButton_Click;
            }
        }

        private void AddExtraCrudTab(string title, string tableName)
        {
            TabPage page = new TabPage(title);
            page.BackColor = Color.FromArgb(255, 241, 247);
            page.Padding = new Padding(8);

            Button addButton = CreateCommandButton("Them", Color.FromArgb(219, 91, 143), new Point(8, 8));
            Button deleteButton = CreateCommandButton("Xoa", Color.FromArgb(196, 45, 92), new Point(108, 8));
            DataGridView grid = new DataGridView
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(8, 52),
                Size = new Size(1196, 570),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            page.Controls.Add(grid);
            page.Controls.Add(addButton);
            page.Controls.Add(deleteButton);
            if (tableName == "ChiTietTruKho" && btnApplyDeduction != null)
            {
                page.Controls.Add(btnApplyDeduction);
            }
            if (tableName == "CaLamViec" && btnCloseShift != null)
            {
                page.Controls.Add(btnCloseShift);
            }
            int insertIndex = Math.Max(tabMain.TabPages.Count - 1, 0);
            if (tableName == "BangLuongNhanVien")
            {
                int shiftIndex = tabMain.TabPages.IndexOf(tabShift);
                if (shiftIndex >= 0)
                {
                    insertIndex = Math.Min(shiftIndex + 1, tabMain.TabPages.Count);
                }
            }

            tabMain.TabPages.Insert(insertIndex, page);
            RegisterCrudGrid(grid, tableName, addButton, deleteButton);
        }

        private Button CreateCommandButton(string text, Color color, Point location)
        {
            return new Button
            {
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Location = location,
                Size = new Size(90, 34),
                Text = text,
                UseVisualStyleBackColor = false
            };
        }

        private static void ConfigureGrid(DataGridView grid, bool readOnly)
        {
            grid.AutoGenerateColumns = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ReadOnly = readOnly;
        }

        private void ApplyRole()
        {
            lblCurrentUser.Text = "Nguoi dung: " + currentUser.DisplayName + " | Vai tro: " + RoleText(currentUser.Role);
            // For the assignment UI, keep all tabs visible so each feature can be demonstrated.
        }

        private void HideTabsExcept(params TabPage[] visibleTabs)
        {
            HashSet<TabPage> keep = new HashSet<TabPage>(visibleTabs);
            foreach (TabPage tab in tabMain.TabPages.Cast<TabPage>().ToList())
            {
                if (!keep.Contains(tab))
                {
                    tabMain.TabPages.Remove(tab);
                }
            }
        }

        private void RefreshAll()
        {
            tables = TableDAO.Instance.GetListTable();
            foods = RestaurantDataDAO.Instance.GetFoodForSale();

            if (selectedTableID < 0 && tables.Rows.Count > 0)
            {
                selectedTableID = Convert.ToInt32(tables.Rows[0]["id"]);
            }

            if (selectedFoodID < 0 && foods.Rows.Count > 0)
            {
                selectedFoodID = Convert.ToInt32(foods.Rows[0]["MaMon"]);
            }

            RefreshTables();
            RefreshMenu();
            RefreshOrder();
            RefreshStats();
            BindCrudGrids();
            BindRecipeTab();
        }

        private void BindRecipeTab()
        {
            if (dgvRecipe == null) return;

            cbRecipeFood.DataSource = RestaurantDataDAO.Instance.GetTable("MonAn");
            cbRecipeFood.DisplayMember = "TenMon";
            cbRecipeFood.ValueMember = "MaMon";

            cbRecipeIngredient.DataSource = RestaurantDataDAO.Instance.GetTable("NguyenLieu");
            cbRecipeIngredient.DisplayMember = "TenNL";
            cbRecipeIngredient.ValueMember = "MaNL";

            dgvRecipe.DataSource = RestaurantDataDAO.Instance.GetRecipeView();
            LocalizeGridHeaders(dgvRecipe);
        }

        private void BindCrudGrids()
        {
            foreach (KeyValuePair<DataGridView, string> entry in gridTables)
            {
                entry.Key.DataSource = RestaurantDataDAO.Instance.GetTable(entry.Value);
                LocalizeGridHeaders(entry.Key);
            }
        }

        private void RefreshTables()
        {
            flpTables.Controls.Clear();
            foreach (DataRow row in tables.Rows)
            {
                int id = Convert.ToInt32(row["id"]);
                string name = row["name"].ToString();
                string status = row["status"].ToString();
                Button button = CreateTileButton(name + Environment.NewLine + status, 150, 92);
                button.Tag = id;
                button.BackColor = TableColor(status);
                button.FlatAppearance.BorderColor = selectedTableID == id ? Color.FromArgb(219, 91, 143) : Color.FromArgb(244, 196, 217);
                button.FlatAppearance.BorderSize = selectedTableID == id ? 3 : 1;
                button.Click += tableButton_Click;
                flpTables.Controls.Add(button);
            }
        }

        private void RefreshMenu()
        {
            flpFoods.Controls.Clear();
            foreach (DataRow row in foods.Rows)
            {
                int id = Convert.ToInt32(row["MaMon"]);
                string name = row["TenMon"].ToString();
                string category = row["TenTheLoai"].ToString();
                string status = row["TrangThai"].ToString();
                double price = Convert.ToDouble(row["GiaMon"]);
                Button button = CreateTileButton(name + Environment.NewLine + category + " | " + price.ToString("c0", viCulture), 185, 82);
                button.Tag = id;
                button.Enabled = status != "Het mon";
                button.BackColor = selectedFoodID == id ? Color.FromArgb(255, 229, 241) : Color.White;
                button.FlatAppearance.BorderColor = selectedFoodID == id ? Color.FromArgb(219, 91, 143) : Color.FromArgb(244, 196, 217);
                button.Click += foodButton_Click;
                flpFoods.Controls.Add(button);
            }
        }

        private Button CreateTileButton(string text, int width, int height)
        {
            return new Button
            {
                Width = width,
                Height = height,
                Margin = new Padding(7),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(106, 35, 68),
                Text = text
            };
        }

        private void RefreshOrder()
        {
            if (selectedTableID < 0)
            {
                dgvOrder.DataSource = null;
                lblSelectedTable.Text = "Chua co ban";
                lblTotal.Text = "Tam tinh: 0 d";
                return;
            }

            DataRow table = tables.AsEnumerable().FirstOrDefault(row => Convert.ToInt32(row["id"]) == selectedTableID);
            lblSelectedTable.Text = table == null ? "Ban dang chon" : table["name"] + " - " + table["status"];

            DataTable order = RestaurantDataDAO.Instance.GetOpenOrderByTable(selectedTableID);
            dgvOrder.DataSource = order;
            LocalizeGridHeaders(dgvOrder);

            double total = order.AsEnumerable().Sum(row => Convert.ToDouble(row["ThanhTien"]));
            lblTotal.Text = "Tam tinh: " + total.ToString("c0", viCulture);
        }

        private void RefreshStats()
        {
            double revenue = RestaurantDataDAO.Instance.GetSaleRevenue();
            int busyTables = tables.AsEnumerable().Count(row => row["status"].ToString() != "Trống");
            lblRevenue.Text = "Doanh thu" + Environment.NewLine + revenue.ToString("c0", viCulture);
            lblBusyTables.Text = "Ban co khach" + Environment.NewLine + busyTables + "/" + tables.Rows.Count;
            lblStockWarning.Text = "Ton kho" + Environment.NewLine + RestaurantDataDAO.Instance.GetTable("LoNhanNL").Rows.Count + " lo";
        }

        private void tableButton_Click(object sender, EventArgs e)
        {
            selectedTableID = Convert.ToInt32(((Button)sender).Tag);
            RefreshTables();
            RefreshOrder();
        }

        private void foodButton_Click(object sender, EventArgs e)
        {
            selectedFoodID = Convert.ToInt32(((Button)sender).Tag);
            RefreshMenu();
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                if (selectedTableID < 0 || selectedFoodID < 0) return;

                int billID = RestaurantDataDAO.Instance.GetOpenBillIDByTable(selectedTableID);
                if (billID == -1)
                {
                    billID = RestaurantDataDAO.Instance.CreateSaleBill(GetCurrentEmployeeID(), selectedTableID);
                }

                RestaurantDataDAO.Instance.AddOrderLine(billID, selectedFoodID, (int)nudQuantity.Value);
                TableDAO.Instance.UpdateTableStatus(selectedTableID, "Có người");
                RefreshAll();
            });
        }

        private void btnRemoveFood_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                if (dgvOrder.CurrentRow == null) return;
                int lineID = Convert.ToInt32(dgvOrder.CurrentRow.Cells["MaCTHDB"].Value);
                RestaurantDataDAO.Instance.DeleteOrderLine(lineID);
                if (RestaurantDataDAO.Instance.GetOpenOrderByTable(selectedTableID).Rows.Count == 0)
                {
                    TableDAO.Instance.UpdateTableStatus(selectedTableID, "Trống");
                }
                RefreshAll();
            });
        }

        private void btnReserveTable_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                DataRow table = tables.AsEnumerable().FirstOrDefault(row => Convert.ToInt32(row["id"]) == selectedTableID);
                if (table == null) return;
                string nextStatus = table["status"].ToString() == "Trống" ? "Đặt trước" : "Trống";
                TableDAO.Instance.UpdateTableStatus(selectedTableID, nextStatus);
                RefreshAll();
            });
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                int billID = RestaurantDataDAO.Instance.GetOpenBillIDByTable(selectedTableID);
                if (billID == -1)
                {
                    MessageBox.Show("Ban nay chua co mon de thanh toan.");
                    return;
                }

                RestaurantDataDAO.Instance.CheckoutSaleBill(billID);
                TableDAO.Instance.UpdateTableStatus(selectedTableID, "Trống");
                RefreshAll();
                MessageBox.Show("Thanh toan thanh cong.");
            });
        }

        private int GetCurrentEmployeeID()
        {
            if (currentUser.EmployeeID > 0) return currentUser.EmployeeID;
            DataTable employees = RestaurantDataDAO.Instance.GetTable("NhanVien");
            return employees.Rows.Count == 0 ? 1 : Convert.ToInt32(employees.Rows[0]["MaNV"]);
        }

        private void crudAddButton_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                DataGridView grid = (DataGridView)((Button)sender).Tag;
                RestaurantDataDAO.Instance.InsertDefault(gridTables[grid]);
                RefreshAll();
            });
        }

        private void crudDeleteButton_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                DataGridView grid = (DataGridView)((Button)sender).Tag;
                if (grid.CurrentRow == null || !ConfirmDelete()) return;

                string tableName = gridTables[grid];
                string keyColumn = grid.CurrentRow.Cells[0].OwningColumn.Name;
                int id = Convert.ToInt32(grid.CurrentRow.Cells[keyColumn].Value);
                RestaurantDataDAO.Instance.DeleteByKey(tableName, id);
                RefreshAll();
            });
        }

        private void btnApplyDeduction_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                DataGridView grid = GetGridByTable("ChiTietTruKho");
                if (grid == null || grid.CurrentRow == null)
                {
                    MessageBox.Show("Hay chon dong chi tiet tru kho.");
                    return;
                }

                int lineID = Convert.ToInt32(grid.CurrentRow.Cells["MaCTTru"].Value);
                RestaurantDataDAO.Instance.ApplyExistingStockDeductionLine(lineID);
                RefreshAll();
                MessageBox.Show("Da tru kho theo dong ngoai le.");
            });
        }

        private void btnAddRecipe_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                if (cbRecipeFood.SelectedValue == null || cbRecipeIngredient.SelectedValue == null)
                {
                    MessageBox.Show("Hay chon mon va nguyen lieu.");
                    return;
                }

                RestaurantDataDAO.Instance.InsertRecipe(
                    Convert.ToInt32(cbRecipeFood.SelectedValue),
                    Convert.ToInt32(cbRecipeIngredient.SelectedValue),
                    Convert.ToDouble(nmRecipeQuantity.Value),
                    txbRecipeUnit.Text.Trim(),
                    txbRecipeNote.Text.Trim());
                RefreshAll();
            });
        }

        private void btnDeleteRecipe_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                if (dgvRecipe.CurrentRow == null || !ConfirmDelete()) return;

                int recipeID = Convert.ToInt32(dgvRecipe.CurrentRow.Cells["MaCongThuc"].Value);
                RestaurantDataDAO.Instance.DeleteRecipe(recipeID);
                RefreshAll();
            });
        }

        private void btnCloseShift_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                DataGridView grid = GetGridByTable("CaLamViec");
                if (grid == null || grid.CurrentRow == null)
                {
                    MessageBox.Show("Hay chon ca can chot.");
                    return;
                }

                int shiftID = Convert.ToInt32(grid.CurrentRow.Cells["MaCa"].Value);
                RestaurantDataDAO.Instance.CloseShiftAndCalculatePayroll(shiftID);
                RefreshAll();
                MessageBox.Show("Da chot ca va tinh luong cho nhan vien trong ca.");
            });
        }

        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            RunDbAction(() =>
            {
                int billID = RestaurantDataDAO.Instance.GetOpenBillIDByTable(selectedTableID);
                if (billID == -1 && dgvInvoices.CurrentRow != null && dgvInvoices.Columns.Contains("MaHDB"))
                {
                    billID = Convert.ToInt32(dgvInvoices.CurrentRow.Cells["MaHDB"].Value);
                }

                if (billID == -1)
                {
                    MessageBox.Show("Chua co hoa don de in.");
                    return;
                }

                invoicePrintText = RestaurantDataDAO.Instance.BuildInvoiceText(billID);
                if (string.IsNullOrWhiteSpace(invoicePrintText))
                {
                    MessageBox.Show("Khong tim thay hoa don.");
                    return;
                }

                string invoiceFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MyaInvoices");
                Directory.CreateDirectory(invoiceFolder);
                string invoicePath = Path.Combine(invoiceFolder, "HoaDon_" + billID + ".txt");
                File.WriteAllText(invoicePath, invoicePrintText);

                using (PrintDocument document = new PrintDocument())
                {
                    document.DocumentName = "HoaDon_" + billID;
                    document.PrintPage += invoiceDocument_PrintPage;
                    using (PrintPreviewDialog preview = new PrintPreviewDialog())
                    {
                        preview.Document = document;
                        preview.Width = 900;
                        preview.Height = 700;
                        preview.ShowDialog(this);
                    }
                }

                MessageBox.Show("Da xuat hoa don: " + invoicePath);
            });
        }

        private void invoiceDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString(invoicePrintText, new Font("Consolas", 11F), Brushes.Black, new RectangleF(40, 40, e.MarginBounds.Width, e.MarginBounds.Height));
        }

        private void crudGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            RunDbAction(() =>
            {
                DataGridView grid = (DataGridView)sender;
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                string tableName = gridTables[grid];
                string keyColumn = grid.Columns[0].Name;
                string columnName = grid.Columns[e.ColumnIndex].Name;
                int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells[keyColumn].Value);
                object value = grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                RestaurantDataDAO.Instance.UpdateCell(tableName, columnName, value, id);
                RefreshAll();
            });
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            RunDbAction(RefreshAll);
        }

        private DataGridView GetGridByTable(string tableName)
        {
            return gridTables.FirstOrDefault(item => item.Value == tableName).Key;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tabReport_Enter(object sender, EventArgs e)
        {
            txbReport.Text = BuildReport();
        }

        private string BuildReport()
        {
            return "BAO CAO TONG HOP NHA HANG MYA" + Environment.NewLine +
                   "Ngay lap: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + Environment.NewLine +
                   "Nguoi xem: " + currentUser.DisplayName + Environment.NewLine +
                   "Doanh thu da thanh toan: " + RestaurantDataDAO.Instance.GetSaleRevenue().ToString("c0", viCulture) + Environment.NewLine +
                   "So ban: " + tables.Rows.Count + Environment.NewLine +
                   "So mon: " + RestaurantDataDAO.Instance.GetTable("MonAn").Rows.Count + Environment.NewLine +
                   "So khach hang: " + RestaurantDataDAO.Instance.GetTable("KhachHang").Rows.Count + Environment.NewLine +
                   "So lo nguyen lieu: " + RestaurantDataDAO.Instance.GetTable("LoNhanNL").Rows.Count + Environment.NewLine;
        }

        private void RunDbAction(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi du lieu: " + ex.Message);
            }
        }

        private static bool ConfirmDelete()
        {
            return MessageBox.Show("Xoa dong dang chon?", "Xac nhan", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK;
        }

        private static void LocalizeGridHeaders(DataGridView grid)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.HeaderText = HeaderText(column.Name);
            }
        }

        private static string HeaderText(string propertyName)
        {
            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "MaKH", "Ma KH" }, { "TenKH", "Ten khach" }, { "SDT", "SDT" }, { "DiaChi", "Dia chi" }, { "GioiTinh", "Gioi tinh" }, { "DiemThuong", "Diem" },
                { "MaNV", "Ma NV" }, { "TenNV", "Ten NV" }, { "NgaySinh", "Ngay sinh" }, { "Email", "Email" }, { "TenTK", "Tai khoan" }, { "MatKhau", "Mat khau" },
                { "MaChucVu", "Ma chuc vu" }, { "TenChucVu", "Chuc vu" },
                { "MaLoaiMon", "Ma loai" }, { "TenTheLoai", "The loai" },
                { "MaMon", "Ma mon" }, { "TenMon", "Ten mon" }, { "MoTa", "Mo ta" }, { "TrangThai", "Trang thai" },
                { "MaGia", "Ma gia" }, { "GiaMon", "Gia" }, { "NgayCapNhat", "Ngay cap nhat" },
                { "MaDT", "Ma DT" }, { "TenDT", "Dac trung" }, { "MaCTM", "Ma CT mon" }, { "GhiChu", "Ghi chu" },
                { "MaNL", "Ma NL" }, { "TenNL", "Nguyen lieu" }, { "DonViTinh", "DVT" },
                { "MaNCC", "Ma NCC" }, { "TenNCC", "Nha cung cap" },
                { "MaLoNL", "Ma lo" }, { "SoLuong", "So luong" }, { "ViTri", "Vi tri" }, { "HSD", "HSD" },
                { "MaHDN", "Ma HDN" }, { "NgayNhap", "Ngay nhap" }, { "MaCTHDN", "Ma CT HDN" }, { "DonGia", "Don gia" },
                { "MaHDB", "Ma HDB" }, { "MaBan", "Ma ban" }, { "GiamGia", "Giam gia" }, { "NgayBan", "Ngay ban" }, { "MaCTHDB", "Ma CT HDB" },
                { "ThanhTien", "Thanh tien" },
                { "MaCongThuc", "Ma cong thuc" }, { "DinhLuong", "Dinh luong" },
                { "MaPhieuTru", "Ma phieu tru" }, { "NgayTru", "Ngay tru" }, { "LyDo", "Ly do" }, { "MaCTTru", "Ma CT tru" },
                { "MaCa", "Ma ca" }, { "TenCa", "Ten ca" }, { "GioBatDau", "Gio bat dau" }, { "GioKetThuc", "Gio ket thuc" },
                { "MaLuong", "Ma luong" }, { "SoGio", "So gio" }, { "LuongTheoGio", "Luong/gio" }, { "LuongCoDinh", "Luong co dinh" }, { "Thuong", "Thuong" }, { "TongLuong", "Tong luong" }, { "ThuongMacDinh", "Thuong mac dinh" }
            };

            return headers.ContainsKey(propertyName) ? headers[propertyName] : propertyName;
        }

        private static Color TableColor(string status)
        {
            if (status == "Trống") return Color.FromArgb(255, 237, 245);
            if (status == "Đặt trước") return Color.FromArgb(255, 244, 214);
            return Color.FromArgb(255, 207, 223);
        }

        private static string RoleText(UserRole role)
        {
            if (role == UserRole.Admin) return "Quan ly";
            if (role == UserRole.Stock) return "Nhan vien kho";
            return "Nhan vien";
        }

        private void btnAddCustomer_Click(object sender, EventArgs e) { }
        private void btnDeleteCustomer_Click(object sender, EventArgs e) { }
        private void btnAddFoodRecord_Click(object sender, EventArgs e) { }
        private void btnDeleteFoodRecord_Click(object sender, EventArgs e) { }
        private void btnAddCategory_Click(object sender, EventArgs e) { }
        private void btnDeleteCategory_Click(object sender, EventArgs e) { }
        private void btnAddEmployee_Click(object sender, EventArgs e) { }
        private void btnDeleteEmployee_Click(object sender, EventArgs e) { }
        private void btnAddSupplier_Click(object sender, EventArgs e) { }
        private void btnDeleteSupplier_Click(object sender, EventArgs e) { }
        private void btnAddStockReceipt_Click(object sender, EventArgs e) { }
        private void btnDeleteStockReceipt_Click(object sender, EventArgs e) { }
        private void btnAddInventoryAudit_Click(object sender, EventArgs e) { }
        private void btnDeleteInventoryAudit_Click(object sender, EventArgs e) { }
        private void btnAddIngredient_Click(object sender, EventArgs e) { }
        private void btnDeleteIngredient_Click(object sender, EventArgs e) { }
        private void btnAddShift_Click(object sender, EventArgs e) { }
        private void btnDeleteShift_Click(object sender, EventArgs e) { }
    }

    public enum UserRole { Admin, Staff, Stock }

    public class UserAccount
    {
        public int EmployeeID { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public UserRole Role { get; set; }
    }
}
