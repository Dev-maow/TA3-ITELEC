using System;
using System.Drawing;
using System.Windows.Forms;

namespace inventory_manager
{
    public class RegisterForm : Form
    {
        public RegisterForm()
        {
            this.Text = "Register New User";
            this.Size = new Size(420, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.White;
            this.MaximizeBox = false;

            int y = 30;
            int left = 50;

            Label lblTitle = new Label { Text = "Create Account", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(0, 123, 255), Location = new Point(100, y), AutoSize = true };
            y += 60;

            Label lblFullName = new Label { Text = "Full Name", Location = new Point(left, y), AutoSize = true };
            TextBox txtFullName = new TextBox { Location = new Point(left, y + 25), Width = 300 };
            y += 70;

            Label lblUsername = new Label { Text = "Username", Location = new Point(left, y), AutoSize = true };
            TextBox txtUsername = new TextBox { Location = new Point(left, y + 25), Width = 300 };
            y += 70;

            Label lblPassword = new Label { Text = "Password", Location = new Point(left, y), AutoSize = true };
            TextBox txtPassword = new TextBox { Location = new Point(left, y + 25), Width = 300, PasswordChar = '●' };
            y += 70;

            Label lblConfirm = new Label { Text = "Confirm Password", Location = new Point(left, y), AutoSize = true };
            TextBox txtConfirm = new TextBox { Location = new Point(left, y + 25), Width = 300, PasswordChar = '●' };
            y += 70;

            Button btnRegister = new Button { Text = "Register", Location = new Point(left, y), Width = 140, Height = 40, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White };
            Button btnCancel = new Button { Text = "Cancel", Location = new Point(left + 160, y), Width = 140, Height = 40 };

            this.Controls.AddRange(new Control[] { lblTitle, lblFullName, txtFullName, lblUsername, txtUsername, lblPassword, txtPassword, lblConfirm, txtConfirm, btnRegister, btnCancel });

            btnRegister.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtPassword.Text != txtConfirm.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                bool success = DataManager.RegisterUser(txtUsername.Text.Trim(), txtPassword.Text, txtFullName.Text.Trim(), "Staff");
                if (success)
                {
                    MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Username already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCancel.Click += (s, e) => this.Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // RegisterForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "RegisterForm";
            this.Load += new System.EventHandler(this.RegisterForm_Load);
            this.ResumeLayout(false);

        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}