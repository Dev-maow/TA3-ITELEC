using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace inventory_manager
{
    public class ProductViewForm : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private Button btnSearch, btnClose;

        public ProductViewForm()
        {
            InitializeComponents();
            LoadProducts();

            // Full screen
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
        }

        private void InitializeComponents()
        {
            this.Text = "Product Inventory (Staff View)";
            this.BackColor = Color.FromArgb(240, 248, 255);

            TableLayoutPanel mainTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(20)
            };
            mainTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Title
            Label lblTitle = new Label
            {
                Text = "Product Inventory",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 20)
            };
            mainTable.Controls.Add(lblTitle, 0, 0);

            // Search panel
            FlowLayoutPanel searchPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 20)
            };
            txtSearch = new TextBox { Width = 300, Font = new Font("Segoe UI", 11) };
            btnSearch = new Button
            {
                Text = "Search",
                Width = 80,
                Height = 30,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.Click += (s, e) => LoadProducts(txtSearch.Text);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            mainTable.Controls.Add(searchPanel, 0, 1);

            // DataGridView
            dgv = new DataGridView
            {
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill
            };
            dgv.CellFormatting += (s, e) => { if (e.RowIndex % 2 == 0) e.CellStyle.BackColor = Color.FromArgb(245, 245, 245); };
            mainTable.Controls.Add(dgv, 0, 2);

            // Close button panel (bottom right)
            FlowLayoutPanel bottomPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(0, 0, 20, 10)
            };
            btnClose = new Button
            {
                Text = "Close",
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat
            };
            btnClose.Click += (s, e) => this.Close();
            bottomPanel.Controls.Add(btnClose);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(mainTable);
        }

        private void LoadProducts(string filter = "")
        {
            var all = DataManager.GetAllProducts();
            var list = string.IsNullOrEmpty(filter)
                ? all
                : all.Where(p => p.Name.ToLower().Contains(filter.ToLower()) || p.Category.ToLower().Contains(filter.ToLower())).ToList();

            dgv.DataSource = list.Select(p => new
            {
                p.ProductID,
                p.Name,
                p.Category,
                UnitPrice = $"₱{p.UnitPrice:N0}",
                p.CurrentStock,
                p.ReorderLevel,
                p.Supplier,
                Status = p.IsLowStock ? "LOW STOCK" : "OK"
            }).ToList();

            foreach (DataGridViewRow row in dgv.Rows)
                if (row.Cells["Status"]?.Value?.ToString() == "LOW STOCK")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
        }

        private void ProductViewForm_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent() {            this.SuspendLayout();
            // 
            // ProductViewForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "ProductViewForm";
            this.Load += new System.EventHandler(this.ProductViewForm_Load);
            this.ResumeLayout(false);

}
    }
}