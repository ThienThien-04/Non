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
using System.Windows.Forms.DataVisualization.Charting;

namespace StoreX_Sales
{
    public partial class StatisticsForm : Form
    {
        string connectionString = @"Data Source=DESKTOP-4G9JVJV\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";

        public StatisticsForm()
        {
            InitializeComponent();
        }

        private void Statistics_Load(object sender, EventArgs e)
        {
            cbStatisticsType.Items.Add("Revenue by Day");
            cbStatisticsType.Items.Add("Revenue by Month");
            cbStatisticsType.Items.Add("Top 5 Best-Selling Products");
            cbStatisticsType.SelectedIndex = 0;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            string query = "";
            string chartTitle = "";

            if (cbStatisticsType.SelectedIndex == 0) // Revenue by Day
            {
                query = "SELECT OrderDate, SUM(TotalAmount) AS Revenue FROM [Order] GROUP BY OrderDate ORDER BY OrderDate";
                chartTitle = "Daily Revenue";
            }
            else if (cbStatisticsType.SelectedIndex == 1) // Revenue by Month
            {
                query = "SELECT YEAR(OrderDate) AS [Year], MONTH(OrderDate) AS [Month], SUM(TotalAmount) AS Revenue FROM [Order] GROUP BY YEAR(OrderDate), MONTH(OrderDate) ORDER BY [Year], [Month]";
                chartTitle = "Monthly Revenue";
            }
            else if (cbStatisticsType.SelectedIndex == 2) // Top Products
            {
                query = "SELECT TOP 5 p.ProductName, SUM(od.Quantity) AS TotalSold FROM OrderDetail od INNER JOIN Product p ON od.ProductID = p.ProductID GROUP BY p.ProductName ORDER BY TotalSold DESC";
                chartTitle = "Top 5 Best-Selling Products";
            }

            LoadStatistics(query, chartTitle);
        }

        private void LoadStatistics(string query, string chartTitle)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStatistics.DataSource = dt;

                //Chart
                chartStatistics.Series.Clear();
                Series series = new Series
                {
                    Name = chartTitle,
                    ChartType = SeriesChartType.Column,
                    XValueMember = dt.Columns[0].ColumnName,
                    YValueMembers = dt.Columns[dt.Columns.Count - 1].ColumnName,
                    IsValueShownAsLabel = true
                };
                chartStatistics.DataSource = dt;
                chartStatistics.Series.Add(series);
                chartStatistics.Titles.Clear();
                chartStatistics.Titles.Add(chartTitle);
                chartStatistics.DataBind();
            }
        }
    }
}
