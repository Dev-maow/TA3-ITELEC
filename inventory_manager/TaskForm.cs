using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace inventory_manager
{
    public partial class TaskForm : Form
    {
        private int _adminId;
        private TextBox txtTitle;
        private ComboBox cmbStaff;
        private DateTimePicker dtpDue;
        private Button btnSave;

        public TaskForm(int adminId)
        {
            InitializeComponent();
            _adminId = adminId;
            SetupCustomDesign();
            LoadStaffList();
        }

        private void SetupCustomDesign()
        {
            this.Text = "Assign New Task";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Label lblHeader = new Label { Text = "Create New Task", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            Label lblTitle = new Label { Text = "Task Description:", Location = new Point(20, 70), AutoSize = true };
            txtTitle = new TextBox { Location = new Point(20, 95), Width = 340 };

            Label lblStaff = new Label { Text = "Assign To:", Location = new Point(20, 140), AutoSize = true };
            cmbStaff = new ComboBox
            {
                Location = new Point(20, 165),
                Width = 340,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblDate = new Label { Text = "Due Date:", Location = new Point(20, 210), AutoSize = true };
            dtpDue = new DateTimePicker { Location = new Point(20, 235), Width = 340 };

            btnSave = new Button
            {
                Text = "Save Task",
                Location = new Point(20, 300),
                Width = 340,
                Height = 45,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;

            this.Controls.AddRange(new Control[] { lblHeader, lblTitle, txtTitle, lblStaff, cmbStaff, lblDate, dtpDue, btnSave });
        }

        private void LoadStaffList()
        {
            try
            {
                cmbStaff.Items.Clear();
                // Set the display property first
                cmbStaff.DisplayMember = "FullName";

                // Add placeholder as an object
                cmbStaff.Items.Add(new User { UserID = -1, FullName = "Select Staff Member..." });

                // Call DataManager to get Brian and others
                List<User> users = DataManager.GetAllUsers();
                foreach (var user in users)
                {
                    cmbStaff.Items.Add(user);
                }

                cmbStaff.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("UI Error: " + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbStaff.SelectedItem is User selectedUser && selectedUser.UserID != -1)
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Please enter a task description.");
                    return;
                }

                DataManager.CreateTask(txtTitle.Text, selectedUser.UserID, dtpDue.Value);
                MessageBox.Show("Task assigned to " + selectedUser.FullName);
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a staff member.");
            }
        }

        private void InitializeComponent() { this.Name = "TaskForm"; }
    }
}