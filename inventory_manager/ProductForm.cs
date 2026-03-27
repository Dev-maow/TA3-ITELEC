using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace inventory_manager
{
    public class ProductForm : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private Button btnAdd, btnEdit, btnDelete, btnSearch, btnClose;

        public ProductForm()
        {
            InitializeComponents();
            LoadProducts();

            // Full screen
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(800, 600);
        }

        private void InitializeComponents()
        {
            this.Text = "Product Management (Admin)";
            this.BackColor = Color.FromArgb(240, 248, 255);

            // Use a DockPanel approach for simplicity
            // Top panel: fixed height
            Panel topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.Transparent,
                Padding = new Padding(20, 10, 20, 10)
            };

            // Title label
            Label lblTitle = new Label
            {
                Text = "Product Inventory",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                AutoSize = true,
                Location = new Point(20, 10)
            };
            topPanel.Controls.Add(lblTitle);

            // Search row (below title)
            FlowLayoutPanel searchPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Location = new Point(20, 70)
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
            topPanel.Controls.Add(searchPanel);

            // Buttons row (right‑aligned)
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Location = new Point(this.Width - 420, 70),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnAdd = new Button
            {
                Text = "➕ Add New",
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(5)
            };
            btnEdit = new Button
            {
                Text = "✏️ Edit",
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(5)
            };
            btnDelete = new Button
            {
                Text = "🗑️ Delete",
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(5)
            };
            btnClose = new Button
            {
                Text = "Close",
                Width = 100,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(5)
            };
            buttonPanel.Controls.Add(btnClose);
            buttonPanel.Controls.Add(btnDelete);
            buttonPanel.Controls.Add(btnEdit);
            buttonPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(buttonPanel);

            // DataGridView: fills the rest
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            dgv.CellFormatting += (s, e) => { if (e.RowIndex % 2 == 0) e.CellStyle.BackColor = Color.FromArgb(245, 245, 245); };
            dgv.DoubleClick += (s, e) => EditProduct();

            this.Controls.Add(dgv);
            this.Controls.Add(topPanel);

            // Button events
            btnAdd.Click += (s, e) => AddProduct();
            btnEdit.Click += (s, e) => EditProduct();
            btnDelete.Click += (s, e) => DeleteProduct();
            btnClose.Click += (s, e) => this.Close();

            // Resize event to keep button panel anchored correctly
            this.Resize += (s, e) =>
            {
                buttonPanel.Location = new Point(this.ClientSize.Width - buttonPanel.Width - 20, 70);
            };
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

        private void ProductForm_Load(object sender, EventArgs e)
        {

        }

        private void AddProduct()
        {
            using (var form = new AddEditProductForm())
                if (form.ShowDialog() == DialogResult.OK)
                    LoadProducts();
        }

        private void EditProduct()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["ProductID"].Value);
            var product = DataManager.GetAllProducts().FirstOrDefault(p => p.ProductID == id);
            if (product != null)
                using (var form = new AddEditProductForm(product))
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadProducts();
        }

        private void DeleteProduct()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Delete this product permanently?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgv.CurrentRow.Cells["ProductID"].Value);
                DataManager.DeleteProduct(id);
                LoadProducts();
            }
        }

        private void InitializeComponent() {            this.SuspendLayout();
            // 
            // ProductForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "ProductForm";
            this.Load += new System.EventHandler(this.ProductForm_Load);
            this.ResumeLayout(false);

}
    }
}