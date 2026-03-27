using System;
using System.Drawing;
using System.Windows.Forms;

namespace inventory_manager
{
    public partial class AddEditProductForm : Form
    {
        private Product _product;
        private TextBox txtName, txtCategory, txtPrice, txtStock, txtReorder, txtSupplier;

        private void AddEditProductForm_Load(object sender, EventArgs e)
        {

        }

        public AddEditProductForm(Product existing = null)
        {
            _product = existing ?? new Product { ProductID = 0 };
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = _product.ProductID == 0 ? "Add New Product" : "Edit Product";
            this.Size = new Size(520, 615);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            int y = 20;
            int left = 50;

            void AddLabel(string text, int yPos)
            {
                this.Controls.Add(new Label { Text = text, Location = new Point(left, yPos), Font = new Font("Segoe UI", 10), AutoSize = true });
            }

            AddLabel("Product Name:", y);
            txtName = new TextBox { Location = new Point(left, y + 25), Width = 400, Font = new Font("Segoe UI", 11), Text = _product.Name };
            this.Controls.Add(txtName); y += 70;

            AddLabel("Category:", y);
            txtCategory = new TextBox { Location = new Point(left, y + 25), Width = 400, Font = new Font("Segoe UI", 11), Text = _product.Category };
            this.Controls.Add(txtCategory); y += 70;

            AddLabel("Unit Price (₱):", y);
            txtPrice = new TextBox { Location = new Point(left, y + 25), Width = 400, Font = new Font("Segoe UI", 11), Text = _product.UnitPrice.ToString() };
            this.Controls.Add(txtPrice); y += 70;

            AddLabel("Current Stock:", y);
            txtStock = new TextBox { Location = new Point(left, y + 25), Width = 400, Font = new Font("Segoe UI", 11), Text = _product.CurrentStock.ToString() };
            this.Controls.Add(txtStock); y += 70;

            AddLabel("Reorder Level:", y);
            txtReorder = new TextBox { Location = new Point(left, y + 25), Width = 400, Font = new Font("Segoe UI", 11), Text = _product.ReorderLevel.ToString() };
            this.Controls.Add(txtReorder); y += 70;

            AddLabel("Supplier:", y);
            txtSupplier = new TextBox { Location = new Point(left, y + 25), Width = 400, Font = new Font("Segoe UI", 11), Text = _product.Supplier };
            this.Controls.Add(txtSupplier); y += 70;

            Button btnSave = new Button
            {
                Text = "Save",
                Location = new Point(left, y + 20),
                Width = 190,
                Height = 45,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(left + 210, y + 20),
                Width = 190,
                Height = 45,
                FlatStyle = FlatStyle.Flat
            };
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            btnSave.Click += (s, e) =>
            {
                _product.Name = txtName.Text.Trim();
                _product.Category = txtCategory.Text.Trim();
                _product.UnitPrice = decimal.TryParse(txtPrice.Text, out decimal price) ? price : 0;
                _product.CurrentStock = int.TryParse(txtStock.Text, out int stock) ? stock : 0;
                _product.ReorderLevel = int.TryParse(txtReorder.Text, out int reorder) ? reorder : 0;
                _product.Supplier = txtSupplier.Text.Trim();

                if (_product.ProductID == 0)
                    DataManager.AddProduct(_product);
                else
                    DataManager.UpdateProduct(_product);

                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            btnCancel.Click += (s, e) => this.Close();
        }

        private void InitializeComponent() {            this.SuspendLayout();
            // 
            // AddEditProductForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "AddEditProductForm";
            this.Load += new System.EventHandler(this.AddEditProductForm_Load);
            this.ResumeLayout(false);

}
    }
}