using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreX_Sales
{
    public partial class MainForm : Form
    {
        private int role;
        private string empName;
        public MainForm()
        {
            InitializeComponent();
        }
        public MainForm(int role, string empName)
        {
            InitializeComponent();
            this.role = role;
            this.empName = empName;
            lblWelcome.Text = $"Welcome {empName}";
            ApplyRole();
        }

        private void ApplyRole()
        {
            // 1 = Admin, 2 = Sales, 3 = Warehouse
            if (role == 2) // Sales
            {
                btnEmployeeManagement.Enabled = false;
                btnStatistics.Enabled = false;
            }
            else if (role == 3) // Warehouse
            {
                btnEmployeeManagement.Enabled = false;
                btnStatistics.Enabled = false;
                btnCustomerManagement.Enabled = false;
                btnSales.Enabled = false;
            }
            // Admin = full rights, no need to hide button
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnProductManagement_Click(object sender, EventArgs e)
        {
            ProductManagement pmForm = new ProductManagement();
            pmForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Confirm before exiting
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Back to login form
                this.Hide();
                Login loginForm = new Login();
                loginForm.Show();
            }
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SalesForm sf = new SalesForm(2);
            sf.ShowDialog();
        }

        private void btnEmployeeManagement_Click(object sender, EventArgs e)
        {
            EmployeeManagementForm empForm = new EmployeeManagementForm();
            empForm.ShowDialog();
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            StatisticsForm statsForm = new StatisticsForm();
            statsForm.ShowDialog();
        }

        private void btnCustomerManagement_Click(object sender, EventArgs e)
        {
            CustomerManagementForm customerForm = new CustomerManagementForm();
            customerForm.ShowDialog();
        }
    }
}
