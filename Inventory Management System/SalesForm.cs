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
    public partial class SalesForm : Form
    {
        //public string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True;Connect Timeout=30;";

        public SalesForm()
        {
            InitializeComponent();

            dvgCart.CellContentClick += dvgCart_CellContentClick;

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

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
            this.Close();
        }

        private void LoadProducts()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "SELECT ProductID, ProductName FROM Products";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            sda.Fill(dt);

            comboBoxProduct.DataSource = dt;
            comboBoxProduct.DisplayMember = "ProductName";
            comboBoxProduct.ValueMember = "ProductID";

            if (dvgCart.Columns.Count == 0)
            {
                dvgCart.Columns.Add("ProductName", "Product Name");
                dvgCart.Columns.Add("Price", "Price");
                dvgCart.Columns.Add("Qty", "Quantity");
                dvgCart.Columns.Add("LineTotal", "Total");

                if (dvgCart.Columns["btnDelete"] == null)
                {
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                    btn.HeaderText = "Delete";
                    btn.Text = "❌";
                    btn.Name = "btnDelete";
                    btn.UseColumnTextForButtonValue = true;
                    dvgCart.Columns.Add(btn);
                }
            }
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {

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

        private void comboBoxProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            


        }


        private void LoadProductsCart(int id)
        {
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("SELECT ProductName, SalePrice FROM Products WHERE ProductID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string name = dr["ProductName"].ToString();
                decimal price = Convert.ToDecimal(dr["SalePrice"]);
                decimal qty = 1;
                if (!string.IsNullOrWhiteSpace(txtQuantity.Text))
                {
                    decimal.TryParse(txtQuantity.Text, out qty);
                    if (qty <= 0) qty = 1;
                }

                decimal total = price * qty;

                dvgCart.Rows.Add(name, price, qty, total);
            }

            con.Close();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (comboBoxProduct.SelectedValue == null) return;

            int id;
            if (!int.TryParse(comboBoxProduct.SelectedValue.ToString(), out id))
                return;

            LoadProductsCart(id);

            CalculateGrandTotal();
        }

        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "" || txtPhone.Text == "" || txtInvoiceNo.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (dvgCart.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    // Insert Invoice
                    string query1 = @"
                        INSERT INTO Invoices (InvoiceNo, CustomerName, CustomerPhone, InvoiceDate, GrandTotal)
                        OUTPUT INSERTED.InvoiceID
                        VALUES (@InvoiceNo, @Name, @Phone, @Date, @Total)
                    ";

                    SqlCommand cmd1 = new SqlCommand(query1, con, transaction);
                    cmd1.Parameters.AddWithValue("@InvoiceNo", txtInvoiceNo.Text);
                    cmd1.Parameters.AddWithValue("@Name", txtCustomerName.Text);
                    cmd1.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd1.Parameters.AddWithValue("@Date", DateTime.Now);
                    cmd1.Parameters.AddWithValue("@Total", Convert.ToDecimal(LabelGrandTotal.Text));

                    int invoiceID = (int)cmd1.ExecuteScalar();

                    // Insert InvoiceItems
                    foreach (DataGridViewRow row in dvgCart.Rows)
                    {
                        if (row.IsNewRow) continue;

                        SqlCommand cmd2 = new SqlCommand(@"
                            INSERT INTO InvoiceItems (InvoiceID, ProductName, Price, Quantity, LineTotal)
                            VALUES (@InvoiceID, @PName, @Price, @Qty, @Total)
                        ", con, transaction);

                        cmd2.Parameters.AddWithValue("@InvoiceID", invoiceID);
                        cmd2.Parameters.AddWithValue("@PName", row.Cells["ProductName"].Value);
                        cmd2.Parameters.AddWithValue("@Price", Convert.ToDecimal(row.Cells["Price"].Value));
                        cmd2.Parameters.AddWithValue("@Qty", Convert.ToDecimal(row.Cells["Qty"].Value));
                        cmd2.Parameters.AddWithValue("@Total", Convert.ToDecimal(row.Cells["LineTotal"].Value));

                        cmd2.ExecuteNonQuery();

                        // STOCK MINUS CODE
                        SqlCommand updateStock = new SqlCommand(
                            "UPDATE Products SET Quantity = Quantity - @qty WHERE ProductID = @id",
                            con, transaction);

                        updateStock.Parameters.AddWithValue("@qty", Convert.ToDecimal(row.Cells["Qty"].Value));
                        updateStock.Parameters.AddWithValue("@id", Convert.ToInt32(comboBoxProduct.SelectedValue));

                        updateStock.ExecuteNonQuery();
                    }

                   


                    transaction.Commit();
                    MessageBox.Show("Invoice saved!");

                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();

                    dvgCart.Rows.Clear();
                    txtCustomerName.Text = "";
                    txtPhone.Text = "";
                    txtInvoiceNo.Text = "";
                    LabelGrandTotal.Text = "0";
                    LabelSubtotal.Text = "0";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }



        private void CalculateGrandTotal()
        {
            decimal sum = 0;

            foreach (DataGridViewRow row in dvgCart.Rows)
            {
                if (row.Cells["LineTotal"].Value != null)
                {
                    sum += Convert.ToDecimal(row.Cells["LineTotal"].Value);
                }
            }
            LabelGrandTotal.Text = sum.ToString();
            LabelSubtotal.Text = sum.ToString();
        }

        private void btnClearInvoice_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = string.Empty;
            txtCustomerName.Text = string.Empty;    
            txtDate.Text = string.Empty;
            txtInvoiceNo.Text = string.Empty;   
            txtPhone.Text = string.Empty;
            LoadProducts();
        }

        private void dvgCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dvgCart.Columns["btnDelete"] == null) return;

            if (e.ColumnIndex == dvgCart.Columns["btnDelete"].Index && e.RowIndex >= 0)
            {
                if (dvgCart.Rows[e.RowIndex].IsNewRow)
                    return;

                dvgCart.Rows.RemoveAt(e.RowIndex);
                CalculateGrandTotal();
            }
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
