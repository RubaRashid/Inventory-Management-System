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
    public partial class ReportForm : Form
    {
       // public string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True;Connect Timeout=30;";
        public ReportForm()
        {
            InitializeComponent();
        }

      
        private void ReportForm_Load(object sender, EventArgs e)
        {
            LoadInvoices();
            btnTotalPrd.Text = GetCount("SELECT COUNT(*) FROM Products").ToString();
            btnTotalCtg.Text = GetCount("SELECT COUNT(*) FROM Categories").ToString();
            btnLowStock.Text = GetCount("SELECT (SELECT COUNT(*) FROM Products WHERE Quantity <= 2) AS LowStockCount, ProductName, Quantity FROM Products WHERE Quantity <= 2").ToString();
            btnTotalSales.Text = GetCount("SELECT COUNT(*) FROM InvoiceItems").ToString();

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

        private void LoadInvoices()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT InvoiceID, InvoiceNo, CustomerName, CustomerPhone, InvoiceDate, GrandTotal FROM Invoices ORDER BY InvoiceID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvInvoices.DataSource = dt;
            }
        }

        private void dgvInvoices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int invoiceID = Convert.ToInt32(dgvInvoices.Rows[e.RowIndex].Cells["InvoiceID"].Value);
                LoadInvoiceItems(invoiceID);
            }
        }

        private void LoadInvoiceItems(int invoiceID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT ProductName, Price, Quantity, LineTotal FROM InvoiceItems WHERE InvoiceID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", invoiceID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvInvoiceItems.DataSource = dt;
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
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

        private void btnTotalPrd_Click(object sender, EventArgs e)
        {
            ProductForm productform = new ProductForm();
            productform.ShowDialog();
            this.Close();
        }

        private void btnTotalSales_Click(object sender, EventArgs e)
        {
            ReportForm reportform = new ReportForm();
            reportform.ShowDialog();
            this.Close();
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            ProductForm productForm1 = new ProductForm();
            productForm1.ShowDialog();
            this.Close();
        }

        private void btnTotalCtg_Click(object sender, EventArgs e)
        {
            CategoryForm categoryForm1 = new CategoryForm();
            categoryForm1.ShowDialog();
            this.Close();

        }
    }
}
