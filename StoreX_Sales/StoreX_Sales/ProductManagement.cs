using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreX_Sales
{
    
    public partial class ProductManagement : Form
    {
        string connectionString = @"Data Source=DESKTOP-4G9JVJV\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";
        public ProductManagement()
        {
            InitializeComponent();
        }

        private void frmProductManagement_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadSuppliers();
            LoadProducts();
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM Category", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbCategory.DataSource = dt;
                cbCategory.DisplayMember = "CategoryName";
                cbCategory.ValueMember = "CategoryID";
            }
        }

        private void LoadSuppliers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT SupplierID, SupplierName FROM Supplier", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbSupplier.DataSource = dt;
                cbSupplier.DisplayMember = "SupplierName";
                cbSupplier.ValueMember = "SupplierID";
            }
        }

        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT p.ProductID, p.ProductName, p.Price, p.Quantity, p.Image,
                                        c.CategoryName, s.SupplierName
                                 FROM Product p
                                 JOIN Category c ON p.CategoryID = c.CategoryID
                                 JOIN Supplier s ON p.SupplierID = s.SupplierID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProducts.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Product (ProductName, Price, Quantity, Image, CategoryID, SupplierID)
                                 VALUES (@name, @price, @qty, @img, @cat, @sup)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@img", txtImage.Text);
                cmd.Parameters.AddWithValue("@cat", cbCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@sup", cbSupplier.SelectedValue);
                cmd.ExecuteNonQuery();
            }
            LoadProducts();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Product
                                 SET ProductName=@name, Price=@price, Quantity=@qty, Image=@img, CategoryID=@cat, SupplierID=@sup
                                 WHERE ProductID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@img", txtImage.Text);
                cmd.Parameters.AddWithValue("@cat", cbCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@sup", cbSupplier.SelectedValue);
                cmd.ExecuteNonQuery();
            }
            LoadProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Product WHERE ProductID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            LoadProducts();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT p.ProductID, p.ProductName, p.Price, p.Quantity, p.Image,
                                        c.CategoryName, s.SupplierName
                                 FROM Product p
                                 JOIN Category c ON p.CategoryID = c.CategoryID
                                 JOIN Supplier s ON p.SupplierID = s.SupplierID
                                 WHERE p.ProductName LIKE @name";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@name", "%" + txtProductName.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProducts.DataSource = dt;
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtProductName.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
                txtPrice.Text = dgvProducts.Rows[e.RowIndex].Cells["Price"].Value.ToString();
                txtQuantity.Text = dgvProducts.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
                txtImage.Text = dgvProducts.Rows[e.RowIndex].Cells["Image"].Value.ToString();
                cbCategory.Text = dgvProducts.Rows[e.RowIndex].Cells["CategoryName"].Value.ToString();
                cbSupplier.Text = dgvProducts.Rows[e.RowIndex].Cells["SupplierName"].Value.ToString();
            }
        }
    }
}
