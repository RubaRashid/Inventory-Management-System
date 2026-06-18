using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{   

    public partial class ProductForm : Form
    {

        //  public string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True;Connect Timeout=30;";

        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            panelDashboard.Dock = DockStyle.Fill;
            LoadProducts();

            btnTotalPrd.Text = GetCount("SELECT COUNT(*) FROM Products").ToString();
            btnTotalCtg.Text = GetCount("SELECT COUNT(*) FROM Categories").ToString();
            btnLowStock.Text = GetCount("SELECT (SELECT COUNT(*) FROM Products WHERE Quantity <= 2) AS LowStockCount, ProductName, Quantity FROM Products WHERE Quantity <= 2").ToString();
            btnTotalSales.Text = GetCount("SELECT COUNT(*) FROM InvoiceItems").ToString();

            HighlightLowStockRows();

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

        private void HighlightLowStockRows()
        {
            foreach (DataGridViewRow row in dgvProduct.Rows)
            {
                if (row.Cells["Quantity"].Value != DBNull.Value)
                {
                    int qty = Convert.ToInt32(row.Cells["Quantity"].Value);

                    if (qty <= 2)
                    {
                        row.DefaultCellStyle.BackColor = Color.Red;
                        row.DefaultCellStyle.ForeColor = Color.White;
                     
                    }
                }
            }
        }



        private void LoadProducts()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlDataAdapter dataAdapter = new SqlDataAdapter("SELECT * FROM Products", con);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dgvProduct.DataSource = dt;
            con.Close();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
            this.Close();

        }

        private void btnProducts_Click(object sender, EventArgs e)
        {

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

        private void Addbtn_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                MessageBox.Show("Please fill all fields correctly.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("INSERT INTO Products (ProductName, CategoryID, PurchasePrice, SalePrice, Quantity, Supplier) VALUES (@pname, @CategoryID, @pprice, @sprice, @qty, @cat)", con);
            cmd.Parameters.AddWithValue("@pname", txtProductName.Text);
            cmd.Parameters.AddWithValue("@CategoryID", txtCatagoryId.Text);
            cmd.Parameters.AddWithValue("@pprice", txtPurchasePrice.Text);
            cmd.Parameters.AddWithValue("@sprice", txtSalesPrice.Text);
            cmd.Parameters.AddWithValue("@qty", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@cat", txtSupplier.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            LoadProducts();

        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null)
            {
                MessageBox.Show("Please select a record to Update.");
                return;
            }
            if (!ValidateInputs())
            {
                MessageBox.Show("Please fill all fields correctly.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SqlConnection con = new SqlConnection(connectionString);
            string id = dgvProduct.CurrentRow.Cells["ProductID"].Value.ToString();
            SqlCommand cmd = new SqlCommand("UPDATE Products SET ProductName=@pname, CategoryID=@CategoryID, PurchasePrice=@pprice, SalePrice=@sprice, Quantity=@qty, Supplier=@cat WHERE ProductID=@id", con);
            cmd.Parameters.AddWithValue("@pname", txtProductName.Text);
            cmd.Parameters.AddWithValue("@CategoryID", txtCatagoryId.Text);
            cmd.Parameters.AddWithValue("@pprice", txtPurchasePrice.Text);
            cmd.Parameters.AddWithValue("@sprice", txtSalesPrice.Text);
            cmd.Parameters.AddWithValue("@qty", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@cat", txtSupplier.Text);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            LoadProducts();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
 
            if (dgvProduct.CurrentRow == null)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            int productId = Convert.ToInt32(dgvProduct.CurrentRow.Cells["ProductID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Products WHERE ProductID = @id", con);
                cmd.Parameters.AddWithValue("@id", productId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            LoadProducts();

            MessageBox.Show("Product deleted successfully.");

        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProduct.Rows[e.RowIndex];

                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                txtCatagoryId.Text = row.Cells["CategoryID"].Value.ToString();
                txtPurchasePrice.Text = row.Cells["PurchasePrice"].Value.ToString();
                txtSalesPrice.Text = row.Cells["SalePrice"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
            }
        }

        private bool ValidateInputs()
        {
            bool isValid = true;

            // Product Name
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Product name is required");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtProductName, "");
            }

            // Category ID
            if (string.IsNullOrWhiteSpace(txtCatagoryId.Text))
            {
                errorProvider1.SetError(txtCatagoryId, "Category ID is required");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtCatagoryId, "");
            }

            // Purchase Price
            if (string.IsNullOrWhiteSpace(txtPurchasePrice.Text))
            {
                errorProvider1.SetError(txtPurchasePrice, "Purchase price required");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtPurchasePrice, "");
            }

            // Sale Price
            if (string.IsNullOrWhiteSpace(txtSalesPrice.Text))
            {
                errorProvider1.SetError(txtSalesPrice, "Sale price required");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtSalesPrice, "");
            }

            // Quantity
            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                errorProvider1.SetError(txtQuantity, "Quantity required");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtQuantity, "");
            }

            return isValid;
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

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            ProductForm productform = new ProductForm();
            productform.ShowDialog();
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
