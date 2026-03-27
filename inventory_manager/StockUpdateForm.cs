using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace inventory_manager
{
    public class StockUpdateForm : Form
    {
        // Event to notify the dashboard that stock changed
        public static event Action StockUpdated;

        private ComboBox cmbProduct;
        private Label lblCurrentStock, lblStatus;
        private TextBox txtQuantity;
        private Button btnAdd, btnSubtract, btnCancel;
        private Product selectedProduct;

        public StockUpdateForm()
        {
            InitializeComponents();
            LoadProducts();
        }

        private void InitializeComponents()
        {
            this.Text = "Update Stock";
            this.Size = new Size(450, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.White;
            this.MaximizeBox = false;

            // Product selection
            Label lblProduct = new Label { Text = "Select Product:", Location = new Point(30, 30), AutoSize = true };
            cmbProduct = new ComboBox
            {
                Location = new Point(150, 27),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProduct.SelectedIndexChanged += (s, e) => UpdateSelectedProduct();

            // Current stock
            Label lblCurrent = new Label { Text = "Current Stock:", Location = new Point(30, 80), AutoSize = true };
            lblCurrentStock = new Label
            {
                Text = "0",
                Location = new Point(150, 80),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            // Quantity input
            Label lblQty = new Label { Text = "Quantity:", Location = new Point(30, 130), AutoSize = true };
            txtQuantity = new TextBox
            {
                Location = new Point(150, 127),
                Width = 100,
                Font = new Font("Segoe UI", 11)
            };

            // Buttons for add/subtract
            btnAdd = new Button
            {
                Text = "+ Add",
                Location = new Point(150, 180),
                Width = 100,
                Height = 40,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSubtract = new Button
            {
                Text = "- Decrease",
                Location = new Point(270, 180),
                Width = 100,
                Height = 40,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(150, 250),
                Width = 220,
                Height = 35,
                FlatStyle = FlatStyle.Flat
            };

            // Status label for messages
            lblStatus = new Label
            {
                Text = "",
                Location = new Point(150, 300),
                AutoSize = true,
                ForeColor = Color.Red
            };

            this.Controls.AddRange(new Control[] {
                lblProduct, cmbProduct,
                lblCurrent, lblCurrentStock,
                lblQty, txtQuantity,
                btnAdd, btnSubtract, btnCancel,
                lblStatus
            });

            btnAdd.Click += (s, e) => UpdateStock(true);
            btnSubtract.Click += (s, e) => UpdateStock(false);
            btnCancel.Click += (s, e) => this.Close();
        }

        private void LoadProducts()
        {
            var products = DataManager.GetAllProducts();
            cmbProduct.DataSource = products;
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "ProductID";
            if (cmbProduct.Items.Count > 0)
                cmbProduct.SelectedIndex = 0;
        }

        private void StockUpdateForm_Load(object sender, EventArgs e)
        {

        }

        private void UpdateSelectedProduct()
        {
            selectedProduct = (Product)cmbProduct.SelectedItem;
            if (selectedProduct != null)
                lblCurrentStock.Text = selectedProduct.CurrentStock.ToString();
        }

        private void UpdateStock(bool isAddition)
        {
            if (selectedProduct == null)
            {
                lblStatus.Text = "Please select a product.";
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                lblStatus.Text = "Enter a positive number for quantity.";
                return;
            }

            int newStock = selectedProduct.CurrentStock + (isAddition ? qty : -qty);
            if (newStock < 0)
            {
                lblStatus.Text = "Stock cannot be negative.";
                return;
            }

            DataManager.UpdateStock(selectedProduct.ProductID, newStock);
            MessageBox.Show($"Stock updated to {newStock}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Raise event to notify dashboard
            StockUpdated?.Invoke();

            this.Close();
        }

        private void InitializeComponent() {            this.SuspendLayout();
            // 
            // StockUpdateForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "StockUpdateForm";
            this.Load += new System.EventHandler(this.StockUpdateForm_Load);
            this.ResumeLayout(false);

} // not used
    }
}