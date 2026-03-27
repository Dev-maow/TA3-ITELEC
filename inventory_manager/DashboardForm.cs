using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace inventory_manager
{
    public class DashboardForm : Form
    {
        private User currentUser;
        private Label totalProductsLabel, totalValueLabel, lowStockLabel, activeSuppliersLabel;
        private Panel whiteCard;
        private FlowLayoutPanel taskList;

        public DashboardForm(User user)
        {
            currentUser = user;
            this.DoubleBuffered = true;
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.BackColor = Color.FromArgb(52, 152, 219);
            this.Text = $"Inventory Manager - Dashboard ({currentUser.Role})";

            InitializeComponents();
            RefreshDashboard();
            RefreshTaskPanel();

            // Subscribe to stock updates to keep the dashboard numbers fresh
            StockUpdateForm.StockUpdated += OnStockUpdated;

            this.Shown += (s, e) => RefreshTaskPanel();
        }

        private void InitializeComponents()
        {
            // Main layout: sidebar (260px) + content (remaining space)
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Sidebar setup
            Panel sidebar = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(44, 62, 80) };
            Label appTitle = new Label { Text = "INVENTORY", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 30), AutoSize = true };
            sidebar.Controls.Add(appTitle);

            Button btnProducts = CreateSidebarButton("Products", 0);
            Button btnStockSide = CreateSidebarButton("Update Stock", 1);
            Button btnTasks = CreateSidebarButton(currentUser.Role == "Admin" ? "Tasks" : "My Tasks", 2);
            Button btnLogout = CreateSidebarButton("Logout", 3);
            sidebar.Controls.AddRange(new Control[] { btnProducts, btnStockSide, btnTasks, btnLogout });
            mainLayout.Controls.Add(sidebar, 0, 0);

            // Content container with padding
            Panel contentContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(20)
            };
            mainLayout.Controls.Add(contentContainer, 1, 0);

            // White card for the main UI area
            whiteCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            whiteCard.Resize += (s, e) => SetRoundedRegion(whiteCard, 20);
            whiteCard.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, whiteCard.ClientRectangle,
                Color.FromArgb(200, 200, 200), ButtonBorderStyle.Solid);
            contentContainer.Controls.Add(whiteCard);

            TableLayoutPanel cardLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.Transparent
            };
            cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Header
            cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Metrics
            cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Task Panel
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Spacer
            cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Action Buttons

            // Welcome Header
            Label lblHeader = new Label
            {
                Text = $"Welcome, {currentUser.FullName}",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            cardLayout.Controls.Add(lblHeader, 0, 0);

            // Metrics Cards Row
            FlowLayoutPanel metricsPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(0, 20, 0, 20)
            };
            totalProductsLabel = new Label { Text = "0", AutoSize = true };
            totalValueLabel = new Label { Text = "₱0", AutoSize = true };
            lowStockLabel = new Label { Text = "0", AutoSize = true };
            activeSuppliersLabel = new Label { Text = "0", AutoSize = true };

            metricsPanel.Controls.Add(CreateMetricCard("📦 Total Products", totalProductsLabel, Color.FromArgb(52, 152, 219)));
            metricsPanel.Controls.Add(CreateMetricCard("💰 Inventory Value", totalValueLabel, Color.FromArgb(46, 204, 113)));
            metricsPanel.Controls.Add(CreateMetricCard("⚠️ Low Stock Items", lowStockLabel, Color.FromArgb(231, 76, 60)));
            metricsPanel.Controls.Add(CreateMetricCard("🏭 Active Suppliers", activeSuppliersLabel, Color.FromArgb(155, 89, 182)));
            cardLayout.Controls.Add(metricsPanel, 0, 1);

            // Task Notifications Panel
            Panel taskPanel = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(15),
                Margin = new Padding(0, 10, 0, 10),
                BackColor = Color.FromArgb(250, 250, 250)
            };
            Label taskLabel = new Label
            {
                Text = "📋 Recent Tasks",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };
            taskPanel.Controls.Add(taskLabel);

            taskList = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Location = new Point(10, 45),
                Width = 600,
                Margin = new Padding(0)
            };
            taskPanel.Controls.Add(taskList);
            cardLayout.Controls.Add(taskPanel, 0, 2);

            // Primary Action Buttons
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 0)
            };
            if (currentUser.Role == "Admin")
            {
                Button btnManage = new Button
                {
                    Text = "Manage Products",
                    Size = new Size(180, 50),
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    Margin = new Padding(0, 0, 20, 0)
                };
                btnManage.Click += (s, e) => OpenProductForm();
                buttonPanel.Controls.Add(btnManage);
            }
            Button btnStock = new Button
            {
                Text = "Update Stock",
                Size = new Size(180, 50),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnStock.Click += (s, e) => OpenStockUpdateForm();
            buttonPanel.Controls.Add(btnStock);
            cardLayout.Controls.Add(buttonPanel, 0, 4);

            whiteCard.Controls.Add(cardLayout);
            this.Controls.Add(mainLayout);
        }

        private void SetRoundedRegion(Control control, int radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                Rectangle rect = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.X + rect.Width - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.X + rect.Width - radius, rect.Y + rect.Height - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Y + rect.Height - radius, radius, radius, 90, 90);
                path.CloseFigure();
                control.Region = new Region(path);
            }
        }

        private Panel CreateMetricCard(string title, Label valueLabel, Color accentColor)
        {
            Panel card = new Panel { BackColor = Color.White, Padding = new Padding(15), Margin = new Padding(10), Size = new Size(240, 120) };
            card.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(230, 230, 230), 1))
                {
                    var rect = card.ClientRectangle;
                    rect.Width -= 1; rect.Height -= 1;
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 11), ForeColor = Color.Gray, Location = new Point(15, 15), AutoSize = true };
            valueLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            valueLabel.ForeColor = accentColor;
            valueLabel.Location = new Point(15, 50);
            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);
            return card;
        }

        private Button CreateSidebarButton(string text, int index)
        {
            Button btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Size = new Size(260, 55),
                Location = new Point(0, 120 + index * 60),
                FlatAppearance = { BorderSize = 0 }
            };
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 73, 94);

            if (text == "Products") btn.Click += (s, e) => OpenProductForm();
            else if (text == "Update Stock") btn.Click += (s, e) => OpenStockUpdateForm();
            else if (text == "Tasks" || text == "My Tasks") btn.Click += (s, e) => OpenTasksForm();
            else if (text == "Logout") btn.Click += (s, e) => this.Close();

            return btn;
        }

        private void OpenProductForm()
        {
            if (currentUser.Role == "Admin")
            {
                ProductForm pf = new ProductForm();
                pf.ShowDialog();
            }
            else
            {
                ProductViewForm pv = new ProductViewForm();
                pv.ShowDialog();
            }
            RefreshDashboard();
        }

        private void OpenStockUpdateForm()
        {
            StockUpdateForm su = new StockUpdateForm();
            su.ShowDialog();
            RefreshDashboard();
        }

        private void OpenTasksForm()
        {
            if (currentUser.Role == "Admin")
            {
                TaskForm tf = new TaskForm(currentUser.UserID);
                tf.ShowDialog();
            }
            else
            {
                StaffTasksForm stf = new StaffTasksForm(currentUser);
                stf.ShowDialog();
            }
            RefreshTaskPanel();
        }

        private void RefreshDashboard()
        {
            var products = DataManager.GetAllProducts();
            totalProductsLabel.Text = products.Count.ToString();
            decimal totalValue = products.Sum(p => p.UnitPrice * p.CurrentStock);
            totalValueLabel.Text = $"₱{totalValue:N0}";
            int lowStock = products.Count(p => p.CurrentStock <= p.ReorderLevel);
            lowStockLabel.Text = lowStock.ToString();
            int suppliers = products.Select(p => p.Supplier).Where(s => !string.IsNullOrEmpty(s)).Distinct().Count();
            activeSuppliersLabel.Text = suppliers.ToString();
        }

        private void RefreshTaskPanel()
        {
            if (taskList == null) return;
            taskList.Controls.Clear();

            if (currentUser.Role == "Admin")
            {
                var tasks = DataManager.GetAllTasks();
                var pendingTasks = tasks.Where(t => t.Status != "Completed").OrderBy(t => t.DueDate).Take(5).ToList();

                foreach (var t in pendingTasks)
                {
                    Label lbl = new Label
                    {
                        Text = $"• {t.Title} → {t.AssignedToName} (Due: {t.DueDate?.ToShortDateString() ?? "N/A"})",
                        AutoSize = true,
                        ForeColor = Color.FromArgb(44, 62, 80),
                        Margin = new Padding(0, 5, 0, 5),
                        Font = new Font("Segoe UI", 10)
                    };
                    taskList.Controls.Add(lbl);
                }

                if (!pendingTasks.Any())
                    taskList.Controls.Add(new Label { Text = "No pending tasks for staff.", ForeColor = Color.Gray, AutoSize = true });

                Button manageBtn = new Button { Text = "Manage Tasks", Size = new Size(130, 30), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 10, 0, 0) };
                manageBtn.Click += (s, e) => OpenTasksForm();
                taskList.Controls.Add(manageBtn);
            }
            else
            {
                var myTasks = DataManager.GetTasksForUser(currentUser.UserID).Where(t => t.Status != "Completed").Take(5).ToList();
                foreach (var t in myTasks)
                {
                    Label lbl = new Label { Text = $"• {t.Title} (Due: {t.DueDate?.ToShortDateString() ?? "N/A"})", AutoSize = true, ForeColor = Color.FromArgb(44, 62, 80), Margin = new Padding(0, 5, 0, 5), Font = new Font("Segoe UI", 10) };
                    taskList.Controls.Add(lbl);
                }

                if (!myTasks.Any())
                    taskList.Controls.Add(new Label { Text = "You have no pending tasks. Good job!", ForeColor = Color.Gray, AutoSize = true });
            }
        }

        private void OnStockUpdated() { RefreshDashboard(); RefreshTaskPanel(); }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StockUpdateForm.StockUpdated -= OnStockUpdated;
            base.OnFormClosing(e);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "DashboardForm";
            this.ResumeLayout(false);
        }
    }
}