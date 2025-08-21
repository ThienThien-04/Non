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
    public partial class SalesForm : Form
    {
        string connectionString = @"Data Source=DESKTOP-4G9JVJV\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";
        private int employeeID; // Get from login
        private decimal totalAmount = 0;

        public SalesForm(int empID)
        {
            InitializeComponent();
            this.employeeID = empID;
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadProducts();
            LoadPaymentMethods();

            dgvCart.Columns.Add("ProductID", "ProductID");
            dgvCart.Columns.Add("ProductName", "Product Name");
            dgvCart.Columns.Add("Quantity", "Quantity");
            dgvCart.Columns.Add("UnitPrice", "Unit Price");
            dgvCart.Columns.Add("Subtotal", "Subtotal");
        }

        private void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT CustomerID, CustomerName FROM Customer", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbCustomer.DataSource = dt;
                cbCustomer.DisplayMember = "CustomerName";
                cbCustomer.ValueMember = "CustomerID";
            }
        }

        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT ProductID, ProductName, Price, Quantity FROM Product", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbProduct.DataSource = dt;
                cbProduct.DisplayMember = "ProductName";
                cbProduct.ValueMember = "ProductID";
            }
        }

        private void LoadPaymentMethods()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT PaymentMethodID, MethodName FROM PaymentMethod", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbPayment.DataSource = dt;
                cbPayment.DisplayMember = "MethodName";
                cbPayment.ValueMember = "PaymentMethodID";
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cbProduct.SelectedItem == null || string.IsNullOrEmpty(txtQuantity.Text)) return;

            DataRowView drv = cbProduct.SelectedItem as DataRowView;
            int productID = Convert.ToInt32(drv["ProductID"]);
            string productName = drv["ProductName"].ToString();
            decimal price = Convert.ToDecimal(drv["Price"]);
            int stock = Convert.ToInt32(drv["Quantity"]);
            int qty = Convert.ToInt32(txtQuantity.Text);

            if (qty > stock)
            {
                MessageBox.Show("Not enough stock!");
                return;
            }

            decimal subtotal = qty * price;
            dgvCart.Rows.Add(productID, productName, qty, price, subtotal);

            totalAmount += subtotal;
            lblTotal.Text = "Total: " + totalAmount.ToString("C");
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            int customerID = Convert.ToInt32(cbCustomer.SelectedValue);
            int paymentMethodID = Convert.ToInt32(cbPayment.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // Insert Order
                    string sqlOrder = @"INSERT INTO [Order](OrderDate, CustomerID, EmployeeID, PaymentMethodID, TotalAmount)
                                        OUTPUT INSERTED.OrderID
                                        VALUES (@date, @cus, @emp, @pay, @total)";
                    SqlCommand cmdOrder = new SqlCommand(sqlOrder, conn, tran);
                    cmdOrder.Parameters.AddWithValue("@date", DateTime.Now.Date);
                    cmdOrder.Parameters.AddWithValue("@cus", customerID);
                    cmdOrder.Parameters.AddWithValue("@emp", employeeID);
                    cmdOrder.Parameters.AddWithValue("@pay", paymentMethodID);
                    cmdOrder.Parameters.AddWithValue("@total", totalAmount);
                    int orderID = (int)cmdOrder.ExecuteScalar();

                    // Insert OrderDetails
                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        if (row.IsNewRow) continue;
                        int productID = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal unitPrice = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
                        decimal subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value);

                        string sqlDetail = @"INSERT INTO OrderDetail(OrderID, ProductID, Quantity, UnitPrice, Subtotal)
                                             VALUES (@oid, @pid, @qty, @price, @sub)";
                        SqlCommand cmdDetail = new SqlCommand(sqlDetail, conn, tran);
                        cmdDetail.Parameters.AddWithValue("@oid", orderID);
                        cmdDetail.Parameters.AddWithValue("@pid", productID);
                        cmdDetail.Parameters.AddWithValue("@qty", qty);
                        cmdDetail.Parameters.AddWithValue("@price", unitPrice);
                        cmdDetail.Parameters.AddWithValue("@sub", subtotal);
                        cmdDetail.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Order saved successfully!");
                    dgvCart.Rows.Clear();
                    totalAmount = 0;
                    lblTotal.Text = "Total: $0.00";
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
