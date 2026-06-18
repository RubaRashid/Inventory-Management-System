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
    public partial class CategoryForm : Form
    {
        // public string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True;Connect Timeout=30;";

        public CategoryForm()
        {
            InitializeComponent();
        }

        private void CategoryForm_Load(object sender, EventArgs e)
        {
            panelDashboard.Dock = DockStyle.Fill;
            LoadProducts();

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

        private void LoadProducts()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlDataAdapter dataAdapter = new SqlDataAdapter("SELECT * FROM Categories", con);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dgvCategory.DataSource = dt;
            con.Close();
        }


        private void dgvProductForm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void btnSales_Click(object sender, EventArgs e)
        {
            SalesForm salesForm = new SalesForm();
            salesForm.ShowDialog();
            this.Close();
        }

        private void panelDashboard_Paint(object sender, PaintEventArgs e)
        {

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
            SqlCommand cmd = new SqlCommand("INSERT INTO Categories (CategoryName) VALUES (@Cname)", con);

            cmd.Parameters.AddWithValue("@Cname", txtCatagoryName.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            LoadProducts();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            if (dgvCategory.CurrentRow == null)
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
            string id = dgvCategory.CurrentRow.Cells["CategoryID"].Value.ToString();
            SqlCommand cmd = new SqlCommand("UPDATE Categories SET CategoryName=@Cname WHERE CategoryID=@id", con);
            cmd.Parameters.AddWithValue("@Cname", txtCatagoryName.Text);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            LoadProducts();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            if (dgvCategory.CurrentRow == null)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            int CategoryId = Convert.ToInt32(dgvCategory.CurrentRow.Cells["CategoryID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this Category?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Categories WHERE CategoryID = @id", con);
                cmd.Parameters.AddWithValue("@id", CategoryId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            LoadProducts();

            MessageBox.Show("Category deleted successfully.");
        }

        private bool ValidateInputs()
        {
            bool isValid = true;

            // Product Name
            if (string.IsNullOrWhiteSpace(txtCategoryID.Text))
            {
                errorProvider1.SetError(txtCategoryID, "Category name is required");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtCategoryID, "");
            }

            // Category ID
            if (string.IsNullOrWhiteSpace(txtCatagoryName.Text))
            {
                errorProvider2.SetError(txtCatagoryName, "Category ID is required");
                isValid = false;
            }
            else
            {
                errorProvider2.SetError(txtCatagoryName, "");
            }


            return isValid;
        }

        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategory.Rows[e.RowIndex];

                txtCategoryID.Text = row.Cells["CategoryID"].Value.ToString();
                txtCatagoryName.Text = row.Cells["CategoryName"].Value.ToString();

            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportForm reportForm = new ReportForm();
            reportForm.ShowDialog();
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
            ReportForm repotForm = new ReportForm();
            repotForm.ShowDialog();
            this.Close();
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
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
