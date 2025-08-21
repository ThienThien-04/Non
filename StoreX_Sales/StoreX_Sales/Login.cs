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
    public partial class Login : Form
    {
        string connectionString = @"Data Source=DESKTOP-4G9JVJV\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
                
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your full username and password!");
                return;
            }


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT EmployeeID, EmployeeName, AuthorityLevel FROM Employee WHERE Username=@u AND Password=@p";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int role = Convert.ToInt32(reader["AuthorityLevel"]);
                    string empName = reader["EmployeeName"].ToString();

                    MessageBox.Show($"Xin chào {empName}!", "Login successful");

                    MainForm main = new MainForm(role, empName);
                    this.Hide();
                    main.Show();
                }
                else
                {
                    MessageBox.Show("Incorrect username or password!", "Login error");
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {   
            // Confirm
            DialogResult result = MessageBox.Show(
                "Do you want to exit the system?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
