using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Asm1

{
    public partial class Login : Form
    {
        SqlConnection conn = new SqlConnection(
@"Data Source=ADMIN-PC\SQLEXPRESS;
Initial Catalog=Sale_Management;
Integrated Security=True;
Encrypt=True;
TrustServerCertificate=True;");
        SqlCommand command = new SqlCommand();
        SqlDataAdapter adapter = new SqlDataAdapter();
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cb_Roles.Items.Add("Admin");
            cb_Roles.Items.Add("Sale");
            cb_Roles.Items.Add("Warehouse");

            cb_Roles.SelectedIndex = 0;
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string username = txt_Username.Text.Trim();
            string password = txt_Password.Text.Trim();
            string role = cb_Roles.Text;
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter username");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter password");
                return;
            }


            string connectionString =
                @"Server=ADMIN-PC\SQLEXPRESS;
          Database=Sale_Management;
          Trusted_Connection=True;
          Encrypt=True;
          TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
SELECT COUNT(*)
FROM Employees
WHERE Username = @Username
AND Password = @Password
AND Role = @Role"; 
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Role", role);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Login successful");

                        if (role == "Admin")
                        {
                            Employee frm = new Employee();   // đổi thành đúng tên Form của bạn
                            frm.Show();
                        }
                        else if (role == "Sale")
                        {
                            Products frm = new Products();
                            frm.Show();

                            Category cate = new Category();
                            cate.Show();
                        }
                        else if (role == "Warehouse")
                        {
                            Customers frm = new Customers();       // hoặc Customer nếu Form của bạn tên Customer
                            frm.Show();
                        }

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username, password or role");
                    }
                }
            }
        }
        private void btn_Exits_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
