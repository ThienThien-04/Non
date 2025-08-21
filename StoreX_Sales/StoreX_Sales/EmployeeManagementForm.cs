using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreX_Sales
{
    public partial class EmployeeManagementForm : Form
    {
        string connectionString = @"Data Source=DESKTOP-4G9JVJV\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";
        public EmployeeManagementForm()
        {
            InitializeComponent();
        }

        private void EmployeeManagementForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            cbRole.Items.Add("1 - Admin");
            cbRole.Items.Add("2 - Sales");
            cbRole.Items.Add("3 - Warehouse");
        }

        private void LoadEmployees()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT EmployeeID, EmployeeName, Position, AuthorityLevel, Username FROM Employee", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmployee.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Employee(EmployeeName, Position, AuthorityLevel, Username, Password) VALUES(@name, @pos, @role, @user, @pass)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtEmployeeName.Text);
                cmd.Parameters.AddWithValue("@pos", txtPosition.Text);
                cmd.Parameters.AddWithValue("@role", cbRole.SelectedIndex + 1);
                cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Employee added successfully!");
                LoadEmployees();
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvEmployee.CurrentRow.Cells["EmployeeID"].Value);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Employee SET EmployeeName=@name, Position=@pos, AuthorityLevel=@role, Username=@user, Password=@pass WHERE EmployeeID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtEmployeeName.Text);
                cmd.Parameters.AddWithValue("@pos", txtPosition.Text);
                cmd.Parameters.AddWithValue("@role", cbRole.SelectedIndex + 1);
                cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Employee updated successfully!");
                LoadEmployees();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvEmployee.CurrentRow.Cells["EmployeeID"].Value);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Employee WHERE EmployeeID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Employee deleted successfully!");
                LoadEmployees();
            }
        }

        private void dgvEmployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmployee.CurrentRow != null)
            {
                txtEmployeeName.Text = dgvEmployee.CurrentRow.Cells["EmployeeName"].Value.ToString();
                txtPosition.Text = dgvEmployee.CurrentRow.Cells["Position"].Value.ToString();
                cbRole.SelectedIndex = Convert.ToInt32(dgvEmployee.CurrentRow.Cells["AuthorityLevel"].Value) - 1;
                txtUsername.Text = dgvEmployee.CurrentRow.Cells["Username"].Value.ToString();
                txtPassword.Text = ""; //Load password
            }
        }
    }
}
