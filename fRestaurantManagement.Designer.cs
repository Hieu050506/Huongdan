namespace HuongDan
{
    partial class fRestaurantManagement
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.TableLayoutPanel headerLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblBusyTables;
        private System.Windows.Forms.Label lblStockWarning;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabDashboard;
        private System.Windows.Forms.TabPage tabCustomer;
        private System.Windows.Forms.TabPage tabFood;
        private System.Windows.Forms.TabPage tabCategory;
        private System.Windows.Forms.TabPage tabEmployee;
        private System.Windows.Forms.TabPage tabSupplier;
        private System.Windows.Forms.TabPage tabStockReceipt;
        private System.Windows.Forms.TabPage tabInventoryAudit;
        private System.Windows.Forms.TabPage tabStock;
        private System.Windows.Forms.TabPage tabShift;
        private System.Windows.Forms.TabPage tabInvoice;
        private System.Windows.Forms.TabPage tabPayment;
        private System.Windows.Forms.TabPage tabReport;
        private System.Windows.Forms.TableLayoutPanel dashboardLayout;
        private System.Windows.Forms.Panel pnlTables;
        private System.Windows.Forms.Label lblTablesTitle;
        private System.Windows.Forms.FlowLayoutPanel flpTables;
        private System.Windows.Forms.Panel pnlFoods;
        private System.Windows.Forms.Label lblFoodsTitle;
        private System.Windows.Forms.FlowLayoutPanel flpFoods;
        private System.Windows.Forms.Button btnTable01;
        private System.Windows.Forms.Button btnTable02;
        private System.Windows.Forms.Button btnTable03;
        private System.Windows.Forms.Button btnTable04;
        private System.Windows.Forms.Button btnTable05;
        private System.Windows.Forms.Button btnTable06;
        private System.Windows.Forms.Button btnTable07;
        private System.Windows.Forms.Button btnTable08;
        private System.Windows.Forms.Button btnTable09;
        private System.Windows.Forms.Button btnTable10;
        private System.Windows.Forms.Button btnTable11;
        private System.Windows.Forms.Button btnTable12;
        private System.Windows.Forms.Button btnTable13;
        private System.Windows.Forms.Button btnTable14;
        private System.Windows.Forms.Button btnTable15;
        private System.Windows.Forms.Button btnTable16;
        private System.Windows.Forms.Button btnFood01;
        private System.Windows.Forms.Button btnFood02;
        private System.Windows.Forms.Button btnFood03;
        private System.Windows.Forms.Button btnFood04;
        private System.Windows.Forms.Button btnFood05;
        private System.Windows.Forms.Button btnFood06;
        private System.Windows.Forms.Button btnFood07;
        private System.Windows.Forms.Button btnFood08;
        private System.Windows.Forms.Button btnFood09;
        private System.Windows.Forms.Button btnFood10;
        private System.Windows.Forms.Button btnFood11;
        private System.Windows.Forms.Button btnFood12;
        private System.Windows.Forms.Button btnFood13;
        private System.Windows.Forms.Button btnFood14;
        private System.Windows.Forms.Button btnFood15;
        private System.Windows.Forms.Button btnFood16;
        private System.Windows.Forms.Button btnFood17;
        private System.Windows.Forms.Button btnFood18;
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.Label lblOrderTitle;
        private System.Windows.Forms.Label lblSelectedTable;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txbNote;
        private System.Windows.Forms.Button btnAddFood;
        private System.Windows.Forms.DataGridView dgvOrder;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnRemoveFood;
        private System.Windows.Forms.Button btnReserveTable;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.DataGridView dgvFoods;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.DataGridView dgvSuppliers;
        private System.Windows.Forms.DataGridView dgvStockReceipts;
        private System.Windows.Forms.DataGridView dgvInventoryAudits;
        private System.Windows.Forms.DataGridView dgvIngredients;
        private System.Windows.Forms.DataGridView dgvShifts;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.TextBox txbReport;
        private System.Windows.Forms.Button btnAddCustomer;
        private System.Windows.Forms.Button btnDeleteCustomer;
        private System.Windows.Forms.Button btnAddFoodRecord;
        private System.Windows.Forms.Button btnDeleteFoodRecord;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.Button btnDeleteCategory;
        private System.Windows.Forms.Button btnAddEmployee;
        private System.Windows.Forms.Button btnDeleteEmployee;
        private System.Windows.Forms.Button btnAddSupplier;
        private System.Windows.Forms.Button btnDeleteSupplier;
        private System.Windows.Forms.Button btnAddStockReceipt;
        private System.Windows.Forms.Button btnDeleteStockReceipt;
        private System.Windows.Forms.Button btnAddInventoryAudit;
        private System.Windows.Forms.Button btnDeleteInventoryAudit;
        private System.Windows.Forms.Button btnAddIngredient;
        private System.Windows.Forms.Button btnDeleteIngredient;
        private System.Windows.Forms.Button btnAddShift;
        private System.Windows.Forms.Button btnDeleteShift;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.lblBusyTables = new System.Windows.Forms.Label();
            this.lblStockWarning = new System.Windows.Forms.Label();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.dashboardLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTables = new System.Windows.Forms.Panel();
            this.flpTables = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTable01 = new System.Windows.Forms.Button();
            this.btnTable02 = new System.Windows.Forms.Button();
            this.btnTable03 = new System.Windows.Forms.Button();
            this.btnTable04 = new System.Windows.Forms.Button();
            this.btnTable05 = new System.Windows.Forms.Button();
            this.btnTable06 = new System.Windows.Forms.Button();
            this.btnTable07 = new System.Windows.Forms.Button();
            this.btnTable08 = new System.Windows.Forms.Button();
            this.btnTable09 = new System.Windows.Forms.Button();
            this.btnTable10 = new System.Windows.Forms.Button();
            this.btnTable11 = new System.Windows.Forms.Button();
            this.btnTable12 = new System.Windows.Forms.Button();
            this.btnTable13 = new System.Windows.Forms.Button();
            this.btnTable14 = new System.Windows.Forms.Button();
            this.btnTable15 = new System.Windows.Forms.Button();
            this.btnTable16 = new System.Windows.Forms.Button();
            this.lblTablesTitle = new System.Windows.Forms.Label();
            this.pnlFoods = new System.Windows.Forms.Panel();
            this.flpFoods = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFood01 = new System.Windows.Forms.Button();
            this.btnFood02 = new System.Windows.Forms.Button();
            this.btnFood03 = new System.Windows.Forms.Button();
            this.btnFood04 = new System.Windows.Forms.Button();
            this.btnFood05 = new System.Windows.Forms.Button();
            this.btnFood06 = new System.Windows.Forms.Button();
            this.btnFood07 = new System.Windows.Forms.Button();
            this.btnFood08 = new System.Windows.Forms.Button();
            this.btnFood09 = new System.Windows.Forms.Button();
            this.btnFood10 = new System.Windows.Forms.Button();
            this.btnFood11 = new System.Windows.Forms.Button();
            this.btnFood12 = new System.Windows.Forms.Button();
            this.btnFood13 = new System.Windows.Forms.Button();
            this.btnFood14 = new System.Windows.Forms.Button();
            this.btnFood15 = new System.Windows.Forms.Button();
            this.btnFood16 = new System.Windows.Forms.Button();
            this.btnFood17 = new System.Windows.Forms.Button();
            this.btnFood18 = new System.Windows.Forms.Button();
            this.lblFoodsTitle = new System.Windows.Forms.Label();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.btnReserveTable = new System.Windows.Forms.Button();
            this.btnRemoveFood = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dgvOrder = new System.Windows.Forms.DataGridView();
            this.btnAddFood = new System.Windows.Forms.Button();
            this.txbNote = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblSelectedTable = new System.Windows.Forms.Label();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.tabCustomer = new System.Windows.Forms.TabPage();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.btnDeleteCustomer = new System.Windows.Forms.Button();
            this.btnAddCustomer = new System.Windows.Forms.Button();
            this.tabFood = new System.Windows.Forms.TabPage();
            this.dgvFoods = new System.Windows.Forms.DataGridView();
            this.btnDeleteFoodRecord = new System.Windows.Forms.Button();
            this.btnAddFoodRecord = new System.Windows.Forms.Button();
            this.tabCategory = new System.Windows.Forms.TabPage();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.btnDeleteCategory = new System.Windows.Forms.Button();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.tabEmployee = new System.Windows.Forms.TabPage();
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.btnDeleteEmployee = new System.Windows.Forms.Button();
            this.btnAddEmployee = new System.Windows.Forms.Button();
            this.tabSupplier = new System.Windows.Forms.TabPage();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.btnDeleteSupplier = new System.Windows.Forms.Button();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            this.tabStockReceipt = new System.Windows.Forms.TabPage();
            this.dgvStockReceipts = new System.Windows.Forms.DataGridView();
            this.btnDeleteStockReceipt = new System.Windows.Forms.Button();
            this.btnAddStockReceipt = new System.Windows.Forms.Button();
            this.tabInventoryAudit = new System.Windows.Forms.TabPage();
            this.dgvInventoryAudits = new System.Windows.Forms.DataGridView();
            this.btnDeleteInventoryAudit = new System.Windows.Forms.Button();
            this.btnAddInventoryAudit = new System.Windows.Forms.Button();
            this.tabStock = new System.Windows.Forms.TabPage();
            this.dgvIngredients = new System.Windows.Forms.DataGridView();
            this.btnDeleteIngredient = new System.Windows.Forms.Button();
            this.btnAddIngredient = new System.Windows.Forms.Button();
            this.tabShift = new System.Windows.Forms.TabPage();
            this.dgvShifts = new System.Windows.Forms.DataGridView();
            this.btnDeleteShift = new System.Windows.Forms.Button();
            this.btnAddShift = new System.Windows.Forms.Button();
            this.tabInvoice = new System.Windows.Forms.TabPage();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.tabPayment = new System.Windows.Forms.TabPage();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.tabReport = new System.Windows.Forms.TabPage();
            this.txbReport = new System.Windows.Forms.TextBox();
            this.rootLayout.SuspendLayout();
            this.headerLayout.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.dashboardLayout.SuspendLayout();
            this.pnlTables.SuspendLayout();
            this.flpTables.SuspendLayout();
            this.pnlFoods.SuspendLayout();
            this.flpFoods.SuspendLayout();
            this.pnlOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.tabCustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.tabFood.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFoods)).BeginInit();
            this.tabCategory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.tabEmployee.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.tabSupplier.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            this.tabStockReceipt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockReceipts)).BeginInit();
            this.tabInventoryAudit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryAudits)).BeginInit();
            this.tabStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIngredients)).BeginInit();
            this.tabShift.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShifts)).BeginInit();
            this.tabInvoice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
            this.tabPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.tabReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerLayout, 0, 0);
            this.rootLayout.Controls.Add(this.tabMain, 0, 1);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.rootLayout.RowCount = 2;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(1240, 760);
            this.rootLayout.TabIndex = 0;
            // 
            // headerLayout
            // 
            this.headerLayout.ColumnCount = 6;
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.headerLayout.Controls.Add(this.lblTitle, 0, 0);
            this.headerLayout.Controls.Add(this.lblCurrentUser, 0, 1);
            this.headerLayout.Controls.Add(this.lblRevenue, 1, 0);
            this.headerLayout.Controls.Add(this.lblBusyTables, 2, 0);
            this.headerLayout.Controls.Add(this.lblStockWarning, 3, 0);
            this.headerLayout.Controls.Add(this.btnReload, 4, 0);
            this.headerLayout.Controls.Add(this.btnLogout, 5, 0);
            this.headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerLayout.Location = new System.Drawing.Point(13, 9);
            this.headerLayout.Name = "headerLayout";
            this.headerLayout.RowCount = 2;
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.headerLayout.Size = new System.Drawing.Size(1214, 78);
            this.headerLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Showcard Gothic", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(35)))), ((int)(((byte)(68)))));
            this.lblTitle.Location = new System.Drawing.Point(3, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(382, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "MYA RESTAURANT";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(145)))), ((int)(((byte)(78)))), ((int)(((byte)(111)))));
            this.lblCurrentUser.Location = new System.Drawing.Point(3, 46);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(382, 32);
            this.lblCurrentUser.TabIndex = 1;
            this.lblCurrentUser.Text = "Người dùng:";
            // 
            // lblRevenue
            // 
            this.lblRevenue.BackColor = System.Drawing.Color.White;
            this.lblRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRevenue.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.lblRevenue.Location = new System.Drawing.Point(394, 6);
            this.lblRevenue.Margin = new System.Windows.Forms.Padding(6);
            this.lblRevenue.Name = "lblRevenue";
            this.headerLayout.SetRowSpan(this.lblRevenue, 2);
            this.lblRevenue.Size = new System.Drawing.Size(157, 66);
            this.lblRevenue.TabIndex = 2;
            this.lblRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBusyTables
            // 
            this.lblBusyTables.BackColor = System.Drawing.Color.White;
            this.lblBusyTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBusyTables.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblBusyTables.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.lblBusyTables.Location = new System.Drawing.Point(563, 6);
            this.lblBusyTables.Margin = new System.Windows.Forms.Padding(6);
            this.lblBusyTables.Name = "lblBusyTables";
            this.headerLayout.SetRowSpan(this.lblBusyTables, 2);
            this.lblBusyTables.Size = new System.Drawing.Size(157, 66);
            this.lblBusyTables.TabIndex = 3;
            this.lblBusyTables.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStockWarning
            // 
            this.lblStockWarning.BackColor = System.Drawing.Color.White;
            this.lblStockWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStockWarning.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblStockWarning.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(118)))), ((int)(((byte)(22)))));
            this.lblStockWarning.Location = new System.Drawing.Point(732, 6);
            this.lblStockWarning.Margin = new System.Windows.Forms.Padding(6);
            this.lblStockWarning.Name = "lblStockWarning";
            this.headerLayout.SetRowSpan(this.lblStockWarning, 2);
            this.lblStockWarning.Size = new System.Drawing.Size(157, 66);
            this.lblStockWarning.TabIndex = 4;
            this.lblStockWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnReload
            // 
            this.btnReload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnReload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReload.ForeColor = System.Drawing.Color.White;
            this.btnReload.Location = new System.Drawing.Point(901, 18);
            this.btnReload.Margin = new System.Windows.Forms.Padding(6, 18, 6, 18);
            this.btnReload.Name = "btnReload";
            this.headerLayout.SetRowSpan(this.btnReload, 2);
            this.btnReload.Size = new System.Drawing.Size(145, 42);
            this.btnReload.TabIndex = 5;
            this.btnReload.Text = "Nạp lại dữ liệu";
            this.btnReload.UseVisualStyleBackColor = false;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(35)))), ((int)(((byte)(68)))));
            this.btnLogout.Location = new System.Drawing.Point(1058, 18);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(6, 18, 6, 18);
            this.btnLogout.Name = "btnLogout";
            this.headerLayout.SetRowSpan(this.btnLogout, 2);
            this.btnLogout.Size = new System.Drawing.Size(150, 42);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabDashboard);
            this.tabMain.Controls.Add(this.tabCustomer);
            this.tabMain.Controls.Add(this.tabFood);
            this.tabMain.Controls.Add(this.tabCategory);
            this.tabMain.Controls.Add(this.tabEmployee);
            this.tabMain.Controls.Add(this.tabSupplier);
            this.tabMain.Controls.Add(this.tabStockReceipt);
            this.tabMain.Controls.Add(this.tabInventoryAudit);
            this.tabMain.Controls.Add(this.tabStock);
            this.tabMain.Controls.Add(this.tabShift);
            this.tabMain.Controls.Add(this.tabInvoice);
            this.tabMain.Controls.Add(this.tabPayment);
            this.tabMain.Controls.Add(this.tabReport);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.tabMain.Location = new System.Drawing.Point(10, 90);
            this.tabMain.Margin = new System.Windows.Forms.Padding(0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1220, 660);
            this.tabMain.TabIndex = 1;
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabDashboard.Controls.Add(this.dashboardLayout);
            this.tabDashboard.Location = new System.Drawing.Point(4, 32);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Padding = new System.Windows.Forms.Padding(4);
            this.tabDashboard.Size = new System.Drawing.Size(1212, 624);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "Sơ đồ bàn - Gọi món";
            // 
            // dashboardLayout
            // 
            this.dashboardLayout.ColumnCount = 3;
            this.dashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.dashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.dashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.dashboardLayout.Controls.Add(this.pnlTables, 0, 0);
            this.dashboardLayout.Controls.Add(this.pnlFoods, 1, 0);
            this.dashboardLayout.Controls.Add(this.pnlOrder, 2, 0);
            this.dashboardLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dashboardLayout.Location = new System.Drawing.Point(4, 4);
            this.dashboardLayout.Name = "dashboardLayout";
            this.dashboardLayout.RowCount = 1;
            this.dashboardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dashboardLayout.Size = new System.Drawing.Size(1204, 616);
            this.dashboardLayout.TabIndex = 0;
            // 
            // pnlTables
            // 
            this.pnlTables.BackColor = System.Drawing.Color.White;
            this.pnlTables.Controls.Add(this.flpTables);
            this.pnlTables.Controls.Add(this.lblTablesTitle);
            this.pnlTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTables.Location = new System.Drawing.Point(4, 4);
            this.pnlTables.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTables.Name = "pnlTables";
            this.pnlTables.Padding = new System.Windows.Forms.Padding(10);
            this.pnlTables.Size = new System.Drawing.Size(449, 608);
            this.pnlTables.TabIndex = 0;
            // 
            // flpTables
            // 
            this.flpTables.AutoScroll = true;
            this.flpTables.Controls.Add(this.btnTable01);
            this.flpTables.Controls.Add(this.btnTable02);
            this.flpTables.Controls.Add(this.btnTable03);
            this.flpTables.Controls.Add(this.btnTable04);
            this.flpTables.Controls.Add(this.btnTable05);
            this.flpTables.Controls.Add(this.btnTable06);
            this.flpTables.Controls.Add(this.btnTable07);
            this.flpTables.Controls.Add(this.btnTable08);
            this.flpTables.Controls.Add(this.btnTable09);
            this.flpTables.Controls.Add(this.btnTable10);
            this.flpTables.Controls.Add(this.btnTable11);
            this.flpTables.Controls.Add(this.btnTable12);
            this.flpTables.Controls.Add(this.btnTable13);
            this.flpTables.Controls.Add(this.btnTable14);
            this.flpTables.Controls.Add(this.btnTable15);
            this.flpTables.Controls.Add(this.btnTable16);
            this.flpTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpTables.Location = new System.Drawing.Point(10, 44);
            this.flpTables.Name = "flpTables";
            this.flpTables.Size = new System.Drawing.Size(429, 554);
            this.flpTables.TabIndex = 0;
            // 
            // btnTable01
            // 
            this.btnTable01.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable01.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable01.Location = new System.Drawing.Point(8, 8);
            this.btnTable01.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable01.Name = "btnTable01";
            this.btnTable01.Size = new System.Drawing.Size(150, 92);
            this.btnTable01.TabIndex = 0;
            this.btnTable01.Text = "Bàn";
            this.btnTable01.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable02
            // 
            this.btnTable02.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable02.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable02.Location = new System.Drawing.Point(174, 8);
            this.btnTable02.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable02.Name = "btnTable02";
            this.btnTable02.Size = new System.Drawing.Size(150, 92);
            this.btnTable02.TabIndex = 1;
            this.btnTable02.Text = "Bàn";
            this.btnTable02.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable03
            // 
            this.btnTable03.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable03.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable03.Location = new System.Drawing.Point(8, 116);
            this.btnTable03.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable03.Name = "btnTable03";
            this.btnTable03.Size = new System.Drawing.Size(150, 92);
            this.btnTable03.TabIndex = 2;
            this.btnTable03.Text = "Bàn";
            this.btnTable03.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable04
            // 
            this.btnTable04.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable04.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable04.Location = new System.Drawing.Point(174, 116);
            this.btnTable04.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable04.Name = "btnTable04";
            this.btnTable04.Size = new System.Drawing.Size(150, 92);
            this.btnTable04.TabIndex = 3;
            this.btnTable04.Text = "Bàn";
            this.btnTable04.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable05
            // 
            this.btnTable05.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable05.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable05.Location = new System.Drawing.Point(8, 224);
            this.btnTable05.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable05.Name = "btnTable05";
            this.btnTable05.Size = new System.Drawing.Size(150, 92);
            this.btnTable05.TabIndex = 4;
            this.btnTable05.Text = "Bàn";
            this.btnTable05.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable06
            // 
            this.btnTable06.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable06.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable06.Location = new System.Drawing.Point(174, 224);
            this.btnTable06.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable06.Name = "btnTable06";
            this.btnTable06.Size = new System.Drawing.Size(150, 92);
            this.btnTable06.TabIndex = 5;
            this.btnTable06.Text = "Bàn";
            this.btnTable06.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable07
            // 
            this.btnTable07.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable07.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable07.Location = new System.Drawing.Point(8, 332);
            this.btnTable07.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable07.Name = "btnTable07";
            this.btnTable07.Size = new System.Drawing.Size(150, 92);
            this.btnTable07.TabIndex = 6;
            this.btnTable07.Text = "Bàn";
            this.btnTable07.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable08
            // 
            this.btnTable08.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable08.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable08.Location = new System.Drawing.Point(174, 332);
            this.btnTable08.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable08.Name = "btnTable08";
            this.btnTable08.Size = new System.Drawing.Size(150, 92);
            this.btnTable08.TabIndex = 7;
            this.btnTable08.Text = "Bàn";
            this.btnTable08.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable09
            // 
            this.btnTable09.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable09.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable09.Location = new System.Drawing.Point(8, 440);
            this.btnTable09.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable09.Name = "btnTable09";
            this.btnTable09.Size = new System.Drawing.Size(150, 92);
            this.btnTable09.TabIndex = 8;
            this.btnTable09.Text = "Bàn";
            this.btnTable09.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable10
            // 
            this.btnTable10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable10.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable10.Location = new System.Drawing.Point(174, 440);
            this.btnTable10.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable10.Name = "btnTable10";
            this.btnTable10.Size = new System.Drawing.Size(150, 92);
            this.btnTable10.TabIndex = 9;
            this.btnTable10.Text = "Bàn";
            this.btnTable10.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable11
            // 
            this.btnTable11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable11.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable11.Location = new System.Drawing.Point(8, 548);
            this.btnTable11.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable11.Name = "btnTable11";
            this.btnTable11.Size = new System.Drawing.Size(150, 92);
            this.btnTable11.TabIndex = 10;
            this.btnTable11.Text = "Bàn";
            this.btnTable11.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable12
            // 
            this.btnTable12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable12.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable12.Location = new System.Drawing.Point(174, 548);
            this.btnTable12.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable12.Name = "btnTable12";
            this.btnTable12.Size = new System.Drawing.Size(150, 92);
            this.btnTable12.TabIndex = 11;
            this.btnTable12.Text = "Bàn";
            this.btnTable12.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable13
            // 
            this.btnTable13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable13.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable13.Location = new System.Drawing.Point(8, 656);
            this.btnTable13.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable13.Name = "btnTable13";
            this.btnTable13.Size = new System.Drawing.Size(150, 92);
            this.btnTable13.TabIndex = 12;
            this.btnTable13.Text = "Bàn";
            this.btnTable13.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable14
            // 
            this.btnTable14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable14.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable14.Location = new System.Drawing.Point(174, 656);
            this.btnTable14.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable14.Name = "btnTable14";
            this.btnTable14.Size = new System.Drawing.Size(150, 92);
            this.btnTable14.TabIndex = 13;
            this.btnTable14.Text = "Bàn";
            this.btnTable14.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable15
            // 
            this.btnTable15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable15.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable15.Location = new System.Drawing.Point(8, 764);
            this.btnTable15.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable15.Name = "btnTable15";
            this.btnTable15.Size = new System.Drawing.Size(150, 92);
            this.btnTable15.TabIndex = 14;
            this.btnTable15.Text = "Bàn";
            this.btnTable15.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // btnTable16
            // 
            this.btnTable16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable16.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTable16.Location = new System.Drawing.Point(174, 764);
            this.btnTable16.Margin = new System.Windows.Forms.Padding(8);
            this.btnTable16.Name = "btnTable16";
            this.btnTable16.Size = new System.Drawing.Size(150, 92);
            this.btnTable16.TabIndex = 15;
            this.btnTable16.Text = "Bàn";
            this.btnTable16.Click += new System.EventHandler(this.tableButton_Click);
            // 
            // lblTablesTitle
            // 
            this.lblTablesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTablesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTablesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(35)))), ((int)(((byte)(68)))));
            this.lblTablesTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTablesTitle.Name = "lblTablesTitle";
            this.lblTablesTitle.Size = new System.Drawing.Size(429, 34);
            this.lblTablesTitle.TabIndex = 1;
            this.lblTablesTitle.Text = "Sơ đồ bàn";
            // 
            // pnlFoods
            // 
            this.pnlFoods.BackColor = System.Drawing.Color.White;
            this.pnlFoods.Controls.Add(this.flpFoods);
            this.pnlFoods.Controls.Add(this.lblFoodsTitle);
            this.pnlFoods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFoods.Location = new System.Drawing.Point(461, 4);
            this.pnlFoods.Margin = new System.Windows.Forms.Padding(4);
            this.pnlFoods.Name = "pnlFoods";
            this.pnlFoods.Padding = new System.Windows.Forms.Padding(10);
            this.pnlFoods.Size = new System.Drawing.Size(353, 608);
            this.pnlFoods.TabIndex = 1;
            // 
            // flpFoods
            // 
            this.flpFoods.AutoScroll = true;
            this.flpFoods.Controls.Add(this.btnFood01);
            this.flpFoods.Controls.Add(this.btnFood02);
            this.flpFoods.Controls.Add(this.btnFood03);
            this.flpFoods.Controls.Add(this.btnFood04);
            this.flpFoods.Controls.Add(this.btnFood05);
            this.flpFoods.Controls.Add(this.btnFood06);
            this.flpFoods.Controls.Add(this.btnFood07);
            this.flpFoods.Controls.Add(this.btnFood08);
            this.flpFoods.Controls.Add(this.btnFood09);
            this.flpFoods.Controls.Add(this.btnFood10);
            this.flpFoods.Controls.Add(this.btnFood11);
            this.flpFoods.Controls.Add(this.btnFood12);
            this.flpFoods.Controls.Add(this.btnFood13);
            this.flpFoods.Controls.Add(this.btnFood14);
            this.flpFoods.Controls.Add(this.btnFood15);
            this.flpFoods.Controls.Add(this.btnFood16);
            this.flpFoods.Controls.Add(this.btnFood17);
            this.flpFoods.Controls.Add(this.btnFood18);
            this.flpFoods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFoods.Location = new System.Drawing.Point(10, 44);
            this.flpFoods.Name = "flpFoods";
            this.flpFoods.Size = new System.Drawing.Size(333, 554);
            this.flpFoods.TabIndex = 0;
            // 
            // btnFood01
            // 
            this.btnFood01.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood01.Location = new System.Drawing.Point(7, 7);
            this.btnFood01.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood01.Name = "btnFood01";
            this.btnFood01.Size = new System.Drawing.Size(185, 82);
            this.btnFood01.TabIndex = 0;
            this.btnFood01.Text = "Món ăn";
            this.btnFood01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood01.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood02
            // 
            this.btnFood02.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood02.Location = new System.Drawing.Point(7, 103);
            this.btnFood02.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood02.Name = "btnFood02";
            this.btnFood02.Size = new System.Drawing.Size(185, 82);
            this.btnFood02.TabIndex = 1;
            this.btnFood02.Text = "Món ăn";
            this.btnFood02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood02.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood03
            // 
            this.btnFood03.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood03.Location = new System.Drawing.Point(7, 199);
            this.btnFood03.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood03.Name = "btnFood03";
            this.btnFood03.Size = new System.Drawing.Size(185, 82);
            this.btnFood03.TabIndex = 2;
            this.btnFood03.Text = "Món ăn";
            this.btnFood03.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood03.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood04
            // 
            this.btnFood04.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood04.Location = new System.Drawing.Point(7, 295);
            this.btnFood04.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood04.Name = "btnFood04";
            this.btnFood04.Size = new System.Drawing.Size(185, 82);
            this.btnFood04.TabIndex = 3;
            this.btnFood04.Text = "Món ăn";
            this.btnFood04.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood04.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood05
            // 
            this.btnFood05.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood05.Location = new System.Drawing.Point(7, 391);
            this.btnFood05.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood05.Name = "btnFood05";
            this.btnFood05.Size = new System.Drawing.Size(185, 82);
            this.btnFood05.TabIndex = 4;
            this.btnFood05.Text = "Món ăn";
            this.btnFood05.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood05.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood06
            // 
            this.btnFood06.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood06.Location = new System.Drawing.Point(7, 487);
            this.btnFood06.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood06.Name = "btnFood06";
            this.btnFood06.Size = new System.Drawing.Size(185, 82);
            this.btnFood06.TabIndex = 5;
            this.btnFood06.Text = "Món ăn";
            this.btnFood06.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood06.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood07
            // 
            this.btnFood07.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood07.Location = new System.Drawing.Point(7, 583);
            this.btnFood07.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood07.Name = "btnFood07";
            this.btnFood07.Size = new System.Drawing.Size(185, 82);
            this.btnFood07.TabIndex = 6;
            this.btnFood07.Text = "Món ăn";
            this.btnFood07.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood07.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood08
            // 
            this.btnFood08.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood08.Location = new System.Drawing.Point(7, 679);
            this.btnFood08.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood08.Name = "btnFood08";
            this.btnFood08.Size = new System.Drawing.Size(185, 82);
            this.btnFood08.TabIndex = 7;
            this.btnFood08.Text = "Món ăn";
            this.btnFood08.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood08.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood09
            // 
            this.btnFood09.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood09.Location = new System.Drawing.Point(7, 775);
            this.btnFood09.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood09.Name = "btnFood09";
            this.btnFood09.Size = new System.Drawing.Size(185, 82);
            this.btnFood09.TabIndex = 8;
            this.btnFood09.Text = "Món ăn";
            this.btnFood09.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood09.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood10
            // 
            this.btnFood10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood10.Location = new System.Drawing.Point(7, 871);
            this.btnFood10.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood10.Name = "btnFood10";
            this.btnFood10.Size = new System.Drawing.Size(185, 82);
            this.btnFood10.TabIndex = 9;
            this.btnFood10.Text = "Món ăn";
            this.btnFood10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood10.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood11
            // 
            this.btnFood11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood11.Location = new System.Drawing.Point(7, 967);
            this.btnFood11.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood11.Name = "btnFood11";
            this.btnFood11.Size = new System.Drawing.Size(185, 82);
            this.btnFood11.TabIndex = 10;
            this.btnFood11.Text = "Món ăn";
            this.btnFood11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood11.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood12
            // 
            this.btnFood12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood12.Location = new System.Drawing.Point(7, 1063);
            this.btnFood12.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood12.Name = "btnFood12";
            this.btnFood12.Size = new System.Drawing.Size(185, 82);
            this.btnFood12.TabIndex = 11;
            this.btnFood12.Text = "Món ăn";
            this.btnFood12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood12.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood13
            // 
            this.btnFood13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood13.Location = new System.Drawing.Point(7, 1159);
            this.btnFood13.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood13.Name = "btnFood13";
            this.btnFood13.Size = new System.Drawing.Size(185, 82);
            this.btnFood13.TabIndex = 12;
            this.btnFood13.Text = "Món ăn";
            this.btnFood13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood13.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood14
            // 
            this.btnFood14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood14.Location = new System.Drawing.Point(7, 1255);
            this.btnFood14.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood14.Name = "btnFood14";
            this.btnFood14.Size = new System.Drawing.Size(185, 82);
            this.btnFood14.TabIndex = 13;
            this.btnFood14.Text = "Món ăn";
            this.btnFood14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood14.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood15
            // 
            this.btnFood15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood15.Location = new System.Drawing.Point(7, 1351);
            this.btnFood15.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood15.Name = "btnFood15";
            this.btnFood15.Size = new System.Drawing.Size(185, 82);
            this.btnFood15.TabIndex = 14;
            this.btnFood15.Text = "Món ăn";
            this.btnFood15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood15.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood16
            // 
            this.btnFood16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood16.Location = new System.Drawing.Point(7, 1447);
            this.btnFood16.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood16.Name = "btnFood16";
            this.btnFood16.Size = new System.Drawing.Size(185, 82);
            this.btnFood16.TabIndex = 15;
            this.btnFood16.Text = "Món ăn";
            this.btnFood16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood16.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood17
            // 
            this.btnFood17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood17.Location = new System.Drawing.Point(7, 1543);
            this.btnFood17.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood17.Name = "btnFood17";
            this.btnFood17.Size = new System.Drawing.Size(185, 82);
            this.btnFood17.TabIndex = 16;
            this.btnFood17.Text = "Món ăn";
            this.btnFood17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood17.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // btnFood18
            // 
            this.btnFood18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFood18.Location = new System.Drawing.Point(7, 1639);
            this.btnFood18.Margin = new System.Windows.Forms.Padding(7);
            this.btnFood18.Name = "btnFood18";
            this.btnFood18.Size = new System.Drawing.Size(185, 82);
            this.btnFood18.TabIndex = 17;
            this.btnFood18.Text = "Món ăn";
            this.btnFood18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFood18.Click += new System.EventHandler(this.foodButton_Click);
            // 
            // lblFoodsTitle
            // 
            this.lblFoodsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFoodsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFoodsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(35)))), ((int)(((byte)(68)))));
            this.lblFoodsTitle.Location = new System.Drawing.Point(10, 10);
            this.lblFoodsTitle.Name = "lblFoodsTitle";
            this.lblFoodsTitle.Size = new System.Drawing.Size(333, 34);
            this.lblFoodsTitle.TabIndex = 1;
            this.lblFoodsTitle.Text = "Thực đơn";
            // 
            // pnlOrder
            // 
            this.pnlOrder.AutoScroll = true;
            this.pnlOrder.AutoScrollMinSize = new System.Drawing.Size(620, 560);
            this.pnlOrder.BackColor = System.Drawing.Color.White;
            this.pnlOrder.Controls.Add(this.btnReserveTable);
            this.pnlOrder.Controls.Add(this.btnRemoveFood);
            this.pnlOrder.Controls.Add(this.btnCheckout);
            this.pnlOrder.Controls.Add(this.lblTotal);
            this.pnlOrder.Controls.Add(this.dgvOrder);
            this.pnlOrder.Controls.Add(this.btnAddFood);
            this.pnlOrder.Controls.Add(this.txbNote);
            this.pnlOrder.Controls.Add(this.lblNote);
            this.pnlOrder.Controls.Add(this.nudQuantity);
            this.pnlOrder.Controls.Add(this.lblQuantity);
            this.pnlOrder.Controls.Add(this.lblSelectedTable);
            this.pnlOrder.Controls.Add(this.lblOrderTitle);
            this.pnlOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrder.Location = new System.Drawing.Point(822, 4);
            this.pnlOrder.Margin = new System.Windows.Forms.Padding(4);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Padding = new System.Windows.Forms.Padding(12);
            this.pnlOrder.Size = new System.Drawing.Size(378, 608);
            this.pnlOrder.TabIndex = 2;
            // 
            // btnReserveTable
            // 
            this.btnReserveTable.Location = new System.Drawing.Point(220, 478);
            this.btnReserveTable.Name = "btnReserveTable";
            this.btnReserveTable.Size = new System.Drawing.Size(105, 34);
            this.btnReserveTable.TabIndex = 0;
            this.btnReserveTable.Text = "Đặt trước";
            this.btnReserveTable.Click += new System.EventHandler(this.btnReserveTable_Click);
            // 
            // btnRemoveFood
            // 
            this.btnRemoveFood.Location = new System.Drawing.Point(335, 478);
            this.btnRemoveFood.Name = "btnRemoveFood";
            this.btnRemoveFood.Size = new System.Drawing.Size(105, 34);
            this.btnRemoveFood.TabIndex = 1;
            this.btnRemoveFood.Text = "Hủy món";
            this.btnRemoveFood.Click += new System.EventHandler(this.btnRemoveFood_Click);
            // 
            // btnCheckout
            // 
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(450, 478);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(122, 34);
            this.btnCheckout.TabIndex = 2;
            this.btnCheckout.Text = "Thanh toán";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(12, 436);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(560, 32);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvOrder
            // 
            this.dgvOrder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOrder.ColumnHeadersHeight = 29;
            this.dgvOrder.Location = new System.Drawing.Point(12, 206);
            this.dgvOrder.Name = "dgvOrder";
            this.dgvOrder.RowHeadersWidth = 51;
            this.dgvOrder.Size = new System.Drawing.Size(560, 220);
            this.dgvOrder.TabIndex = 8;
            // 
            // btnAddFood
            // 
            this.btnAddFood.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddFood.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFood.ForeColor = System.Drawing.Color.White;
            this.btnAddFood.Location = new System.Drawing.Point(12, 160);
            this.btnAddFood.Name = "btnAddFood";
            this.btnAddFood.Size = new System.Drawing.Size(328, 36);
            this.btnAddFood.TabIndex = 9;
            this.btnAddFood.Text = "Thêm món vào bàn";
            this.btnAddFood.UseVisualStyleBackColor = false;
            this.btnAddFood.Click += new System.EventHandler(this.btnAddFood_Click);
            // 
            // txbNote
            // 
            this.txbNote.Location = new System.Drawing.Point(100, 122);
            this.txbNote.Name = "txbNote";
            this.txbNote.Size = new System.Drawing.Size(240, 30);
            this.txbNote.TabIndex = 10;
            // 
            // lblNote
            // 
            this.lblNote.Location = new System.Drawing.Point(12, 122);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(80, 28);
            this.lblNote.TabIndex = 11;
            this.lblNote.Text = "Ghi chú";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(100, 86);
            this.nudQuantity.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(120, 30);
            this.nudQuantity.TabIndex = 12;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblQuantity
            // 
            this.lblQuantity.Location = new System.Drawing.Point(12, 86);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(80, 28);
            this.lblQuantity.TabIndex = 13;
            this.lblQuantity.Text = "Số lượng";
            // 
            // lblSelectedTable
            // 
            this.lblSelectedTable.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblSelectedTable.Location = new System.Drawing.Point(12, 50);
            this.lblSelectedTable.Name = "lblSelectedTable";
            this.lblSelectedTable.Size = new System.Drawing.Size(330, 30);
            this.lblSelectedTable.TabIndex = 14;
            // 
            // lblOrderTitle
            // 
            this.lblOrderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblOrderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(35)))), ((int)(((byte)(68)))));
            this.lblOrderTitle.Location = new System.Drawing.Point(12, 12);
            this.lblOrderTitle.Name = "lblOrderTitle";
            this.lblOrderTitle.Size = new System.Drawing.Size(330, 32);
            this.lblOrderTitle.TabIndex = 15;
            this.lblOrderTitle.Text = "Phiếu gọi món";
            // 
            // tabCustomer
            // 
            this.tabCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabCustomer.Controls.Add(this.dgvCustomers);
            this.tabCustomer.Controls.Add(this.btnDeleteCustomer);
            this.tabCustomer.Controls.Add(this.btnAddCustomer);
            this.tabCustomer.Location = new System.Drawing.Point(4, 32);
            this.tabCustomer.Name = "tabCustomer";
            this.tabCustomer.Padding = new System.Windows.Forms.Padding(8);
            this.tabCustomer.Size = new System.Drawing.Size(1212, 624);
            this.tabCustomer.TabIndex = 1;
            this.tabCustomer.Text = "Khách hàng";
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.ColumnHeadersHeight = 29;
            this.dgvCustomers.Location = new System.Drawing.Point(8, 52);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.RowHeadersWidth = 51;
            this.dgvCustomers.Size = new System.Drawing.Size(1196, 570);
            this.dgvCustomers.TabIndex = 0;
            // 
            // btnDeleteCustomer
            // 
            this.btnDeleteCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCustomer.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCustomer.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteCustomer.Name = "btnDeleteCustomer";
            this.btnDeleteCustomer.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteCustomer.TabIndex = 1;
            this.btnDeleteCustomer.Text = "Xóa";
            this.btnDeleteCustomer.UseVisualStyleBackColor = false;
            this.btnDeleteCustomer.Click += new System.EventHandler(this.btnDeleteCustomer_Click);
            // 
            // btnAddCustomer
            // 
            this.btnAddCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCustomer.ForeColor = System.Drawing.Color.White;
            this.btnAddCustomer.Location = new System.Drawing.Point(8, 8);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Size = new System.Drawing.Size(90, 34);
            this.btnAddCustomer.TabIndex = 2;
            this.btnAddCustomer.Text = "Thêm";
            this.btnAddCustomer.UseVisualStyleBackColor = false;
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);
            // 
            // tabFood
            // 
            this.tabFood.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabFood.Controls.Add(this.dgvFoods);
            this.tabFood.Controls.Add(this.btnDeleteFoodRecord);
            this.tabFood.Controls.Add(this.btnAddFoodRecord);
            this.tabFood.Location = new System.Drawing.Point(4, 32);
            this.tabFood.Name = "tabFood";
            this.tabFood.Padding = new System.Windows.Forms.Padding(8);
            this.tabFood.Size = new System.Drawing.Size(1212, 624);
            this.tabFood.TabIndex = 2;
            this.tabFood.Text = "Món ăn";
            // 
            // dgvFoods
            // 
            this.dgvFoods.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFoods.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFoods.ColumnHeadersHeight = 29;
            this.dgvFoods.Location = new System.Drawing.Point(8, 52);
            this.dgvFoods.Name = "dgvFoods";
            this.dgvFoods.RowHeadersWidth = 51;
            this.dgvFoods.Size = new System.Drawing.Size(1196, 570);
            this.dgvFoods.TabIndex = 0;
            // 
            // btnDeleteFoodRecord
            // 
            this.btnDeleteFoodRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteFoodRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteFoodRecord.ForeColor = System.Drawing.Color.White;
            this.btnDeleteFoodRecord.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteFoodRecord.Name = "btnDeleteFoodRecord";
            this.btnDeleteFoodRecord.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteFoodRecord.TabIndex = 1;
            this.btnDeleteFoodRecord.Text = "Xóa";
            this.btnDeleteFoodRecord.UseVisualStyleBackColor = false;
            this.btnDeleteFoodRecord.Click += new System.EventHandler(this.btnDeleteFoodRecord_Click);
            // 
            // btnAddFoodRecord
            // 
            this.btnAddFoodRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddFoodRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFoodRecord.ForeColor = System.Drawing.Color.White;
            this.btnAddFoodRecord.Location = new System.Drawing.Point(8, 8);
            this.btnAddFoodRecord.Name = "btnAddFoodRecord";
            this.btnAddFoodRecord.Size = new System.Drawing.Size(90, 34);
            this.btnAddFoodRecord.TabIndex = 2;
            this.btnAddFoodRecord.Text = "Thêm";
            this.btnAddFoodRecord.UseVisualStyleBackColor = false;
            this.btnAddFoodRecord.Click += new System.EventHandler(this.btnAddFoodRecord_Click);
            // 
            // tabCategory
            // 
            this.tabCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabCategory.Controls.Add(this.dgvCategories);
            this.tabCategory.Controls.Add(this.btnDeleteCategory);
            this.tabCategory.Controls.Add(this.btnAddCategory);
            this.tabCategory.Location = new System.Drawing.Point(4, 32);
            this.tabCategory.Name = "tabCategory";
            this.tabCategory.Padding = new System.Windows.Forms.Padding(8);
            this.tabCategory.Size = new System.Drawing.Size(1212, 624);
            this.tabCategory.TabIndex = 3;
            this.tabCategory.Text = "Danh mục";
            // 
            // dgvCategories
            // 
            this.dgvCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.ColumnHeadersHeight = 29;
            this.dgvCategories.Location = new System.Drawing.Point(8, 52);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.RowHeadersWidth = 51;
            this.dgvCategories.Size = new System.Drawing.Size(1196, 570);
            this.dgvCategories.TabIndex = 0;
            // 
            // btnDeleteCategory
            // 
            this.btnDeleteCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCategory.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCategory.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteCategory.Name = "btnDeleteCategory";
            this.btnDeleteCategory.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteCategory.TabIndex = 1;
            this.btnDeleteCategory.Text = "Xóa";
            this.btnDeleteCategory.UseVisualStyleBackColor = false;
            this.btnDeleteCategory.Click += new System.EventHandler(this.btnDeleteCategory_Click);
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCategory.ForeColor = System.Drawing.Color.White;
            this.btnAddCategory.Location = new System.Drawing.Point(8, 8);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(90, 34);
            this.btnAddCategory.TabIndex = 2;
            this.btnAddCategory.Text = "Thêm";
            this.btnAddCategory.UseVisualStyleBackColor = false;
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            // 
            // tabEmployee
            // 
            this.tabEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabEmployee.Controls.Add(this.dgvEmployees);
            this.tabEmployee.Controls.Add(this.btnDeleteEmployee);
            this.tabEmployee.Controls.Add(this.btnAddEmployee);
            this.tabEmployee.Location = new System.Drawing.Point(4, 32);
            this.tabEmployee.Name = "tabEmployee";
            this.tabEmployee.Padding = new System.Windows.Forms.Padding(8);
            this.tabEmployee.Size = new System.Drawing.Size(1212, 624);
            this.tabEmployee.TabIndex = 4;
            this.tabEmployee.Text = "Nhân viên";
            // 
            // dgvEmployees
            // 
            this.dgvEmployees.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEmployees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployees.ColumnHeadersHeight = 29;
            this.dgvEmployees.Location = new System.Drawing.Point(8, 52);
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.RowHeadersWidth = 51;
            this.dgvEmployees.Size = new System.Drawing.Size(1196, 570);
            this.dgvEmployees.TabIndex = 0;
            // 
            // btnDeleteEmployee
            // 
            this.btnDeleteEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteEmployee.ForeColor = System.Drawing.Color.White;
            this.btnDeleteEmployee.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteEmployee.Name = "btnDeleteEmployee";
            this.btnDeleteEmployee.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteEmployee.TabIndex = 1;
            this.btnDeleteEmployee.Text = "Xóa";
            this.btnDeleteEmployee.UseVisualStyleBackColor = false;
            this.btnDeleteEmployee.Click += new System.EventHandler(this.btnDeleteEmployee_Click);
            // 
            // btnAddEmployee
            // 
            this.btnAddEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddEmployee.ForeColor = System.Drawing.Color.White;
            this.btnAddEmployee.Location = new System.Drawing.Point(8, 8);
            this.btnAddEmployee.Name = "btnAddEmployee";
            this.btnAddEmployee.Size = new System.Drawing.Size(90, 34);
            this.btnAddEmployee.TabIndex = 2;
            this.btnAddEmployee.Text = "Thêm";
            this.btnAddEmployee.UseVisualStyleBackColor = false;
            this.btnAddEmployee.Click += new System.EventHandler(this.btnAddEmployee_Click);
            // 
            // tabSupplier
            // 
            this.tabSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabSupplier.Controls.Add(this.dgvSuppliers);
            this.tabSupplier.Controls.Add(this.btnDeleteSupplier);
            this.tabSupplier.Controls.Add(this.btnAddSupplier);
            this.tabSupplier.Location = new System.Drawing.Point(4, 32);
            this.tabSupplier.Name = "tabSupplier";
            this.tabSupplier.Padding = new System.Windows.Forms.Padding(8);
            this.tabSupplier.Size = new System.Drawing.Size(1212, 624);
            this.tabSupplier.TabIndex = 5;
            this.tabSupplier.Text = "Nhà cung cấp";
            // 
            // dgvSuppliers
            // 
            this.dgvSuppliers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSuppliers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuppliers.ColumnHeadersHeight = 29;
            this.dgvSuppliers.Location = new System.Drawing.Point(8, 52);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.RowHeadersWidth = 51;
            this.dgvSuppliers.Size = new System.Drawing.Size(1196, 570);
            this.dgvSuppliers.TabIndex = 0;
            // 
            // btnDeleteSupplier
            // 
            this.btnDeleteSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSupplier.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSupplier.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteSupplier.Name = "btnDeleteSupplier";
            this.btnDeleteSupplier.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteSupplier.TabIndex = 1;
            this.btnDeleteSupplier.Text = "Xóa";
            this.btnDeleteSupplier.UseVisualStyleBackColor = false;
            this.btnDeleteSupplier.Click += new System.EventHandler(this.btnDeleteSupplier_Click);
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSupplier.ForeColor = System.Drawing.Color.White;
            this.btnAddSupplier.Location = new System.Drawing.Point(8, 8);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(90, 34);
            this.btnAddSupplier.TabIndex = 2;
            this.btnAddSupplier.Text = "Thêm";
            this.btnAddSupplier.UseVisualStyleBackColor = false;
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);
            // 
            // tabStockReceipt
            // 
            this.tabStockReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabStockReceipt.Controls.Add(this.dgvStockReceipts);
            this.tabStockReceipt.Controls.Add(this.btnDeleteStockReceipt);
            this.tabStockReceipt.Controls.Add(this.btnAddStockReceipt);
            this.tabStockReceipt.Location = new System.Drawing.Point(4, 32);
            this.tabStockReceipt.Name = "tabStockReceipt";
            this.tabStockReceipt.Padding = new System.Windows.Forms.Padding(8);
            this.tabStockReceipt.Size = new System.Drawing.Size(1212, 624);
            this.tabStockReceipt.TabIndex = 6;
            this.tabStockReceipt.Text = "Nhập kho";
            // 
            // dgvStockReceipts
            // 
            this.dgvStockReceipts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStockReceipts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStockReceipts.ColumnHeadersHeight = 29;
            this.dgvStockReceipts.Location = new System.Drawing.Point(8, 52);
            this.dgvStockReceipts.Name = "dgvStockReceipts";
            this.dgvStockReceipts.RowHeadersWidth = 51;
            this.dgvStockReceipts.Size = new System.Drawing.Size(1196, 570);
            this.dgvStockReceipts.TabIndex = 0;
            // 
            // btnDeleteStockReceipt
            // 
            this.btnDeleteStockReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteStockReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteStockReceipt.ForeColor = System.Drawing.Color.White;
            this.btnDeleteStockReceipt.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteStockReceipt.Name = "btnDeleteStockReceipt";
            this.btnDeleteStockReceipt.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteStockReceipt.TabIndex = 1;
            this.btnDeleteStockReceipt.Text = "Xóa";
            this.btnDeleteStockReceipt.UseVisualStyleBackColor = false;
            this.btnDeleteStockReceipt.Click += new System.EventHandler(this.btnDeleteStockReceipt_Click);
            // 
            // btnAddStockReceipt
            // 
            this.btnAddStockReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddStockReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddStockReceipt.ForeColor = System.Drawing.Color.White;
            this.btnAddStockReceipt.Location = new System.Drawing.Point(8, 8);
            this.btnAddStockReceipt.Name = "btnAddStockReceipt";
            this.btnAddStockReceipt.Size = new System.Drawing.Size(90, 34);
            this.btnAddStockReceipt.TabIndex = 2;
            this.btnAddStockReceipt.Text = "Thêm";
            this.btnAddStockReceipt.UseVisualStyleBackColor = false;
            this.btnAddStockReceipt.Click += new System.EventHandler(this.btnAddStockReceipt_Click);
            // 
            // tabInventoryAudit
            // 
            this.tabInventoryAudit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabInventoryAudit.Controls.Add(this.dgvInventoryAudits);
            this.tabInventoryAudit.Controls.Add(this.btnDeleteInventoryAudit);
            this.tabInventoryAudit.Controls.Add(this.btnAddInventoryAudit);
            this.tabInventoryAudit.Location = new System.Drawing.Point(4, 32);
            this.tabInventoryAudit.Name = "tabInventoryAudit";
            this.tabInventoryAudit.Padding = new System.Windows.Forms.Padding(8);
            this.tabInventoryAudit.Size = new System.Drawing.Size(1212, 624);
            this.tabInventoryAudit.TabIndex = 7;
            this.tabInventoryAudit.Text = "Kiểm kê";
            // 
            // dgvInventoryAudits
            // 
            this.dgvInventoryAudits.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInventoryAudits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventoryAudits.ColumnHeadersHeight = 29;
            this.dgvInventoryAudits.Location = new System.Drawing.Point(8, 52);
            this.dgvInventoryAudits.Name = "dgvInventoryAudits";
            this.dgvInventoryAudits.RowHeadersWidth = 51;
            this.dgvInventoryAudits.Size = new System.Drawing.Size(1196, 570);
            this.dgvInventoryAudits.TabIndex = 0;
            // 
            // btnDeleteInventoryAudit
            // 
            this.btnDeleteInventoryAudit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteInventoryAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteInventoryAudit.ForeColor = System.Drawing.Color.White;
            this.btnDeleteInventoryAudit.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteInventoryAudit.Name = "btnDeleteInventoryAudit";
            this.btnDeleteInventoryAudit.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteInventoryAudit.TabIndex = 1;
            this.btnDeleteInventoryAudit.Text = "Xóa";
            this.btnDeleteInventoryAudit.UseVisualStyleBackColor = false;
            this.btnDeleteInventoryAudit.Click += new System.EventHandler(this.btnDeleteInventoryAudit_Click);
            // 
            // btnAddInventoryAudit
            // 
            this.btnAddInventoryAudit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddInventoryAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddInventoryAudit.ForeColor = System.Drawing.Color.White;
            this.btnAddInventoryAudit.Location = new System.Drawing.Point(8, 8);
            this.btnAddInventoryAudit.Name = "btnAddInventoryAudit";
            this.btnAddInventoryAudit.Size = new System.Drawing.Size(90, 34);
            this.btnAddInventoryAudit.TabIndex = 2;
            this.btnAddInventoryAudit.Text = "Thêm";
            this.btnAddInventoryAudit.UseVisualStyleBackColor = false;
            this.btnAddInventoryAudit.Click += new System.EventHandler(this.btnAddInventoryAudit_Click);
            // 
            // tabStock
            // 
            this.tabStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabStock.Controls.Add(this.dgvIngredients);
            this.tabStock.Controls.Add(this.btnDeleteIngredient);
            this.tabStock.Controls.Add(this.btnAddIngredient);
            this.tabStock.Location = new System.Drawing.Point(4, 32);
            this.tabStock.Name = "tabStock";
            this.tabStock.Padding = new System.Windows.Forms.Padding(8);
            this.tabStock.Size = new System.Drawing.Size(1212, 624);
            this.tabStock.TabIndex = 8;
            this.tabStock.Text = "Kho";
            // 
            // dgvIngredients
            // 
            this.dgvIngredients.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvIngredients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIngredients.ColumnHeadersHeight = 29;
            this.dgvIngredients.Location = new System.Drawing.Point(8, 52);
            this.dgvIngredients.Name = "dgvIngredients";
            this.dgvIngredients.RowHeadersWidth = 51;
            this.dgvIngredients.Size = new System.Drawing.Size(1196, 570);
            this.dgvIngredients.TabIndex = 0;
            // 
            // btnDeleteIngredient
            // 
            this.btnDeleteIngredient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteIngredient.ForeColor = System.Drawing.Color.White;
            this.btnDeleteIngredient.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteIngredient.Name = "btnDeleteIngredient";
            this.btnDeleteIngredient.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteIngredient.TabIndex = 1;
            this.btnDeleteIngredient.Text = "Xóa";
            this.btnDeleteIngredient.UseVisualStyleBackColor = false;
            this.btnDeleteIngredient.Click += new System.EventHandler(this.btnDeleteIngredient_Click);
            // 
            // btnAddIngredient
            // 
            this.btnAddIngredient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddIngredient.ForeColor = System.Drawing.Color.White;
            this.btnAddIngredient.Location = new System.Drawing.Point(8, 8);
            this.btnAddIngredient.Name = "btnAddIngredient";
            this.btnAddIngredient.Size = new System.Drawing.Size(90, 34);
            this.btnAddIngredient.TabIndex = 2;
            this.btnAddIngredient.Text = "Thêm";
            this.btnAddIngredient.UseVisualStyleBackColor = false;
            this.btnAddIngredient.Click += new System.EventHandler(this.btnAddIngredient_Click);
            // 
            // tabShift
            // 
            this.tabShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabShift.Controls.Add(this.dgvShifts);
            this.tabShift.Controls.Add(this.btnDeleteShift);
            this.tabShift.Controls.Add(this.btnAddShift);
            this.tabShift.Location = new System.Drawing.Point(4, 32);
            this.tabShift.Name = "tabShift";
            this.tabShift.Padding = new System.Windows.Forms.Padding(8);
            this.tabShift.Size = new System.Drawing.Size(1212, 624);
            this.tabShift.TabIndex = 9;
            this.tabShift.Text = "Ca làm";
            // 
            // dgvShifts
            // 
            this.dgvShifts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvShifts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvShifts.ColumnHeadersHeight = 29;
            this.dgvShifts.Location = new System.Drawing.Point(8, 52);
            this.dgvShifts.Name = "dgvShifts";
            this.dgvShifts.RowHeadersWidth = 51;
            this.dgvShifts.Size = new System.Drawing.Size(1196, 570);
            this.dgvShifts.TabIndex = 0;
            // 
            // btnDeleteShift
            // 
            this.btnDeleteShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(45)))), ((int)(((byte)(92)))));
            this.btnDeleteShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteShift.ForeColor = System.Drawing.Color.White;
            this.btnDeleteShift.Location = new System.Drawing.Point(108, 8);
            this.btnDeleteShift.Name = "btnDeleteShift";
            this.btnDeleteShift.Size = new System.Drawing.Size(90, 34);
            this.btnDeleteShift.TabIndex = 1;
            this.btnDeleteShift.Text = "Xóa";
            this.btnDeleteShift.UseVisualStyleBackColor = false;
            this.btnDeleteShift.Click += new System.EventHandler(this.btnDeleteShift_Click);
            // 
            // btnAddShift
            // 
            this.btnAddShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(91)))), ((int)(((byte)(143)))));
            this.btnAddShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddShift.ForeColor = System.Drawing.Color.White;
            this.btnAddShift.Location = new System.Drawing.Point(8, 8);
            this.btnAddShift.Name = "btnAddShift";
            this.btnAddShift.Size = new System.Drawing.Size(90, 34);
            this.btnAddShift.TabIndex = 2;
            this.btnAddShift.Text = "Thêm";
            this.btnAddShift.UseVisualStyleBackColor = false;
            this.btnAddShift.Click += new System.EventHandler(this.btnAddShift_Click);
            // 
            // tabInvoice
            // 
            this.tabInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabInvoice.Controls.Add(this.dgvInvoices);
            this.tabInvoice.Location = new System.Drawing.Point(4, 32);
            this.tabInvoice.Name = "tabInvoice";
            this.tabInvoice.Padding = new System.Windows.Forms.Padding(8);
            this.tabInvoice.Size = new System.Drawing.Size(1212, 624);
            this.tabInvoice.TabIndex = 10;
            this.tabInvoice.Text = "Hóa đơn";
            // 
            // dgvInvoices
            // 
            this.dgvInvoices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInvoices.ColumnHeadersHeight = 29;
            this.dgvInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInvoices.Location = new System.Drawing.Point(8, 8);
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.ReadOnly = true;
            this.dgvInvoices.RowHeadersWidth = 51;
            this.dgvInvoices.Size = new System.Drawing.Size(1196, 608);
            this.dgvInvoices.TabIndex = 0;
            // 
            // tabPayment
            // 
            this.tabPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabPayment.Controls.Add(this.dgvPayments);
            this.tabPayment.Location = new System.Drawing.Point(4, 32);
            this.tabPayment.Name = "tabPayment";
            this.tabPayment.Padding = new System.Windows.Forms.Padding(8);
            this.tabPayment.Size = new System.Drawing.Size(1212, 624);
            this.tabPayment.TabIndex = 11;
            this.tabPayment.Text = "Thanh toán";
            // 
            // dgvPayments
            // 
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayments.ColumnHeadersHeight = 29;
            this.dgvPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayments.Location = new System.Drawing.Point(8, 8);
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersWidth = 51;
            this.dgvPayments.Size = new System.Drawing.Size(1196, 608);
            this.dgvPayments.TabIndex = 0;
            // 
            // tabReport
            // 
            this.tabReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(247)))));
            this.tabReport.Controls.Add(this.txbReport);
            this.tabReport.Location = new System.Drawing.Point(4, 32);
            this.tabReport.Name = "tabReport";
            this.tabReport.Padding = new System.Windows.Forms.Padding(8);
            this.tabReport.Size = new System.Drawing.Size(1212, 624);
            this.tabReport.TabIndex = 12;
            this.tabReport.Text = "Báo cáo";
            this.tabReport.Enter += new System.EventHandler(this.tabReport_Enter);
            // 
            // txbReport
            // 
            this.txbReport.BackColor = System.Drawing.Color.White;
            this.txbReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txbReport.Font = new System.Drawing.Font("Consolas", 11F);
            this.txbReport.Location = new System.Drawing.Point(8, 8);
            this.txbReport.Multiline = true;
            this.txbReport.Name = "txbReport";
            this.txbReport.ReadOnly = true;
            this.txbReport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txbReport.Size = new System.Drawing.Size(1196, 608);
            this.txbReport.TabIndex = 0;
            // 
            // fRestaurantManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 760);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1240, 760);
            this.Name = "fRestaurantManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.rootLayout.ResumeLayout(false);
            this.headerLayout.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.dashboardLayout.ResumeLayout(false);
            this.pnlTables.ResumeLayout(false);
            this.flpTables.ResumeLayout(false);
            this.pnlFoods.ResumeLayout(false);
            this.flpFoods.ResumeLayout(false);
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.tabCustomer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.tabFood.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFoods)).EndInit();
            this.tabCategory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.tabEmployee.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.tabSupplier.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            this.tabStockReceipt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockReceipts)).EndInit();
            this.tabInventoryAudit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryAudits)).EndInit();
            this.tabStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIngredients)).EndInit();
            this.tabShift.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvShifts)).EndInit();
            this.tabInvoice.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
            this.tabPayment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.tabReport.ResumeLayout(false);
            this.tabReport.PerformLayout();
            this.ResumeLayout(false);

        }

    }
}
