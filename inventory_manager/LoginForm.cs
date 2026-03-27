using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace inventory_manager
{
    public class LoginForm : Form
    {
        public LoginForm()
        {
            this.DoubleBuffered = true;
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.BackColor = Color.FromArgb(52, 152, 219); // solid blue
            this.Text = "Inventory Manager - Login";

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Outer TableLayoutPanel to center the card
            TableLayoutPanel centerTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            centerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            centerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(centerTable);

            // Card panel with rounded corners using Region
            Panel card = new Panel
            {
                BackColor = Color.White,
                Size = new Size(450, 570),
                Anchor = AnchorStyles.None,
                Padding = new Padding(30)
            };
            // Apply rounded corners via Region
            using (GraphicsPath path = new GraphicsPath())
            {
                int radius = 20;
                Rectangle rect = new Rectangle(0, 0, card.Width, card.Height);
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.X + rect.Width - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.X + rect.Width - radius, rect.Y + rect.Height - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Y + rect.Height - radius, radius, radius, 90, 90);
                path.CloseFigure();
                card.Region = new Region(path);
            }
            // Draw border (optional)
            card.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle,
                    Color.FromArgb(200, 200, 200), ButtonBorderStyle.Solid);
            };
            centerTable.Controls.Add(card);

            // Main layout inside the card
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.Transparent
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Title
            Label lblTitle = new Label
            {
                Text = "INVENTORY MANAGER",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Height = 50
            };
            mainLayout.Controls.Add(lblTitle, 0, 1);

            // Subtitle
            Label lblSub = new Label
            {
                Text = "Advanced Inventory System",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 100, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Height = 30
            };
            mainLayout.Controls.Add(lblSub, 0, 2);

            // Container for form fields
            TableLayoutPanel contentPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent
            };
            contentPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            contentPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            contentPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Username group
            FlowLayoutPanel usernameFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 15)
            };
            Label lblUser = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 5)
            };
            TextBox txtUsername = new TextBox
            {
                Width = 280,
                Font = new Font("Segoe UI", 11),
                Text = "admin",
                BackColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle
            };
            usernameFlow.Controls.Add(lblUser);
            usernameFlow.Controls.Add(txtUsername);
            usernameFlow.Anchor = AnchorStyles.None;

            // Password group
            FlowLayoutPanel passwordFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 15)
            };
            Label lblPass = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 5)
            };
            TextBox txtPassword = new TextBox
            {
                Width = 280,
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●',
                Text = "admin",
                BackColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle
            };
            passwordFlow.Controls.Add(lblPass);
            passwordFlow.Controls.Add(txtPassword);
            passwordFlow.Anchor = AnchorStyles.None;

            // Buttons
            FlowLayoutPanel buttonFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false
            };
            Button btnLogin = new Button
            {
                Text = "LOGIN",
                Width = 280,
                Height = 45,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 5, 0, 10),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(33, 136, 56);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(40, 167, 69);

            Button btnRegister = new Button
            {
                Text = "Register New User",
                Width = 280,
                Height = 40,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 123, 255),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 5, 0, 10),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.MouseEnter += (s, e) => btnRegister.BackColor = Color.FromArgb(240, 248, 255);
            btnRegister.MouseLeave += (s, e) => btnRegister.BackColor = Color.White;

            Button btnExit = new Button
            {
                Text = "Exit",
                Width = 280,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 5, 0, 0),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.MouseEnter += (s, e) => btnExit.BackColor = Color.FromArgb(240, 248, 255);
            btnExit.MouseLeave += (s, e) => btnExit.BackColor = Color.White;

            buttonFlow.Controls.Add(btnLogin);
            buttonFlow.Controls.Add(btnRegister);
            buttonFlow.Controls.Add(btnExit);
            buttonFlow.Anchor = AnchorStyles.None;

            contentPanel.Controls.Add(usernameFlow, 0, 0);
            contentPanel.Controls.Add(passwordFlow, 0, 1);
            contentPanel.Controls.Add(buttonFlow, 0, 2);
            contentPanel.Anchor = AnchorStyles.None;

            mainLayout.Controls.Add(contentPanel, 0, 4);
            card.Controls.Add(mainLayout);

            // Event handlers
            btnLogin.Click += (s, e) =>
            {
                var user = DataManager.ValidateLogin(txtUsername.Text.Trim(), txtPassword.Text);
                if (user != null)
                {
                    MessageBox.Show($"Welcome, {user.FullName} ({user.Role})!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    DashboardForm dashboard = new DashboardForm(user);
                    dashboard.Show();
                    dashboard.FormClosed += (sender, args) => this.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnRegister.Click += (s, e) =>
            {
                this.Hide();
                new RegisterForm().ShowDialog();
                this.Show();
            };

            btnExit.Click += (s, e) => Application.Exit();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // LoginForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "LoginForm";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}