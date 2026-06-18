using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Dashboard : Form
    {
        // public string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True;Connect Timeout=30;";

        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            panelDashboard.Dock = DockStyle.Fill;

            btnTotalPrd.Text = GetCount("SELECT COUNT(*) FROM Products").ToString();
            btnTotalCtg.Text = GetCount("SELECT COUNT(*) FROM Categories").ToString();
            btnLowStock.Text = GetCount("SELECT (SELECT COUNT(*) FROM Products WHERE Quantity <= 2) AS LowStockCount, ProductName, Quantity FROM Products WHERE Quantity <= 2").ToString();
            btnTotalSales.Text = GetCount("SELECT COUNT(*) FROM InvoiceItems").ToString();
        

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
            this.Close();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
            this.Close();
        }

        private void btnCatagory_Click(object sender, EventArgs e)
        {
            CategoryForm categoryForm = new CategoryForm();
            categoryForm.ShowDialog();
            this.Close();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SalesForm salesForm = new SalesForm();  
            salesForm.ShowDialog();
            this.Close();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportForm reportForm = new ReportForm();   
            reportForm.ShowDialog();
            this.Close();

        }

        private int GetCount(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            ProductForm product = new ProductForm();
            product.ShowDialog();
            this.Close();
        }

        private void btnTotalPrd_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
            this.Close();
        }

        private void btnTotalSales_Click(object sender, EventArgs e)
        {
            ReportForm reportForm = new ReportForm();
            reportForm.ShowDialog();
            this.Close();

        }

        private void btnTotalCtg_Click(object sender, EventArgs e)
        {
            CategoryForm categoryForm = new CategoryForm();
            categoryForm.ShowDialog();
            this.Close();
        }
    }
}
