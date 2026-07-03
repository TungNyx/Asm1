using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Asm1
{
    public partial class Employee : Form
    {
        SqlConnection conn = new SqlConnection(
            @"Server=ADMIN-PC\SQLEXPRESS;
            Database=Sale_Management;
            Trusted_Connection=True;
            Encrypt=True;
            TrustServerCertificate=True;");

        public Employee()
        {
            InitializeComponent();
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            cb_Role.Items.Clear();
            cb_Role.Items.Add("Admin");
            cb_Role.Items.Add("Sale");
            cb_Role.Items.Add("Warehouse");

            LoadEmployee();
            ClearData();
        }

        private void ClearData()
        {
            txt_ID.Clear();
            txt_Name.Clear();
            txt_Position.Clear();
            cb_Role.SelectedIndex = -1;
            txt_Username.Clear();
            txt_Password.Clear();

            txt_ID.Focus();
        }

        private void LoadEmployee()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = "SELECT * FROM Employees";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgv_Employees.DataSource = dt;

            if (conn.State == ConnectionState.Open)
                conn.Close();
        }

        //====================== ADD ======================

        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = @"INSERT INTO Employees
                  (Emp_Code,Emp_Name,Position,Role,Username,Password)
                  VALUES
                  (@Code,@Name,@Position,@Role,@Username,@Password)";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Code", txt_ID.Text);
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@Position", txt_Position.Text);
            cmd.Parameters.AddWithValue("@Role", cb_Role.Text);
            cmd.Parameters.AddWithValue("@Username", txt_Username.Text);
            cmd.Parameters.AddWithValue("@Password", txt_Password.Text);

            cmd.ExecuteNonQuery();

            conn.Close();          // <<< BẮT BUỘC

            MessageBox.Show("Added successfully");

            LoadEmployee();

            ClearData();
        }

        //====================== CLICK ======================

        private void dgv_Employees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv_Employees.Rows[e.RowIndex];

            txt_ID.Text = row.Cells["Emp_Code"].Value.ToString();
            txt_Name.Text = row.Cells["Emp_Name"].Value.ToString();
            txt_Position.Text = row.Cells["Position"].Value.ToString();
            cb_Role.Text = row.Cells["Role"].Value.ToString();
            txt_Username.Text = row.Cells["Username"].Value.ToString();
            txt_Password.Text = row.Cells["Password"].Value.ToString();

            // Lưu Emp_ID vào Tag để Update/Delete
            txt_ID.Tag = row.Cells["Emp_ID"].Value;
        }

        //====================== UPDATE ======================

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            if (txt_ID.Tag == null)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = @"UPDATE Employees
                           SET Emp_Code=@Code,
                               Emp_Name=@Name,
                               Position=@Position,
                               Role=@Role,
                               Username=@Username,
                               Password=@Password
                           WHERE Emp_ID=@ID";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txt_ID.Tag));
            cmd.Parameters.AddWithValue("@Code", txt_ID.Text);
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@Position", txt_Position.Text);
            cmd.Parameters.AddWithValue("@Role", cb_Role.Text);
            cmd.Parameters.AddWithValue("@Username", txt_Username.Text);
            cmd.Parameters.AddWithValue("@Password", txt_Password.Text);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Updated successfully");

            LoadEmployee();
            ClearData();
        }

        //====================== DELETE ======================

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (txt_ID.Tag == null)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string sql = "DELETE FROM Employees WHERE Emp_ID=@ID";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txt_ID.Tag));

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Deleted successfully");

                LoadEmployee();
                ClearData();
            }
        }

        //====================== BACK ======================

        private void btn_Back_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}