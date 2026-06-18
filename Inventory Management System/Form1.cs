using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Login : Form
    {
        //  public string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True;Connect Timeout=30;";


        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                MessageBox.Show("Please fill all fields correctly.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SqlConnection con = new SqlConnection(connectionString);
            string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@u", txtBUser.Text);
            cmd.Parameters.AddWithValue("@p", txtBPassword.Text);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                MessageBox.Show("Login Successful!");
                Dashboard dash = new Dashboard();
                dash.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!");
            }
            con.Close();
            
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private bool ValidateInputs()
        {
            bool isValid = true;

            // Product Name
            if (string.IsNullOrWhiteSpace(txtBUser.Text))
            {
                errorProvider1.SetError(txtBUser, "User name is required");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtBUser, "");
            }

            // Category ID
            if (string.IsNullOrWhiteSpace(txtBPassword.Text))
            {
                errorProvider2.SetError(txtBPassword, "Password is required");
                isValid = false;
            }
            else
            {
                errorProvider2.SetError(txtBPassword, "");
            }


            return isValid;
        }
    }
}
