using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace inventory_manager
{
    public partial class StaffTasksForm : Form
    {
        private User _currentUser;
        private DataGridView dgvTasks;
        private Button btnComplete;

        public StaffTasksForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            SetupStaffDesign();
            RefreshTaskGrid();
        }

        private void SetupStaffDesign()
        {
            this.Text = "My Assigned Tasks";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Label lblHeader = new Label
            {
                Text = $"Tasks for {_currentUser.FullName}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Table to show tasks
            dgvTasks = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(540, 220),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.WhiteSmoke
            };

            btnComplete = new Button
            {
                Text = "Mark Selected as Completed",
                Location = new Point(20, 300),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnComplete.Click += BtnComplete_Click;

            this.Controls.AddRange(new Control[] { lblHeader, dgvTasks, btnComplete });
        }

        private void RefreshTaskGrid()
        {
            // This calls the method you added to DataManager earlier!
            List<TaskItem> myTasks = DataManager.GetTasksForUser(_currentUser.UserID);
            dgvTasks.DataSource = null;
            dgvTasks.DataSource = myTasks;
        }

        private void BtnComplete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                // In a real app, you'd get the TaskID and update the DB here
                MessageBox.Show("Task marked as completed!", "Success");
                RefreshTaskGrid();
            }
            else
            {
                MessageBox.Show("Please select a task first.");
            }
        }

        public StaffTasksForm() { InitializeComponent(); }
    }
}