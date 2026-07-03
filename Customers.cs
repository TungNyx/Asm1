using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Asm1
{
    public partial class Customers : Form
    {
        SqlConnection conn = new SqlConnection(
@"Server=ADMIN-PC\SQLEXPRESS;
Database=Sale_Management;
Trusted_Connection=True;
Encrypt=True;
TrustServerCertificate=True;");

        public Customers()
        {
            InitializeComponent();
        }

        private void Customers_Load(object sender, EventArgs e)
        {
            LoadCustomer();
            ClearData();
        }

        //================ LOAD =================

        private void LoadCustomer()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = "SELECT * FROM Custome";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgv_Customers.DataSource = dt;

            conn.Close();
        }

        //================ CLEAR =================

        private void ClearData()
        {
            txt_Code.Clear();
            txt_Name.Clear();
            txt_Address.Clear();
            txt_Addressdetail.Clear();

            txt_Code.Tag = null;

            txt_Code.Focus();
        }

        //================ ADD =================

        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = @"
INSERT INTO Custome
(
    Cus_Code,
    Cus_Name,
    Cus_Address,
    Address
)
VALUES
(
    @Code,
    @Name,
    @CusAddress,
    @Address
)";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Code", txt_Code.Text);
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@CusAddress", txt_Address.Text);
            cmd.Parameters.AddWithValue("@Address", txt_Addressdetail.Text);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Added successfully");

            LoadCustomer();

            ClearData();
        }

        //================ CLICK =================

        private void dgv_Customers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgv_Customers.Rows[e.RowIndex];

            txt_Code.Text = row.Cells["Cus_Code"].Value.ToString();
            txt_Name.Text = row.Cells["Cus_Name"].Value.ToString();
            txt_Address.Text = row.Cells["Cus_Address"].Value.ToString();
            txt_Addressdetail.Text = row.Cells["Address"].Value.ToString();

            // Lưu ID để Update/Delete
            txt_Code.Tag = row.Cells["Cus_ID"].Value;
        }

        //================ UPDATE =================

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            if (txt_Code.Tag == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            if (conn.State == ConnectionState.Closed)
                conn.Open();

            string sql = @"
UPDATE Custome
SET
    Cus_Code=@Code,
    Cus_Name=@Name,
    Cus_Address=@CusAddress,
    Address=@Address
WHERE Cus_ID=@ID";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txt_Code.Tag));
            cmd.Parameters.AddWithValue("@Code", txt_Code.Text);
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@CusAddress", txt_Address.Text);
            cmd.Parameters.AddWithValue("@Address", txt_Addressdetail.Text);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Updated successfully");

            LoadCustomer();

            ClearData();
        }

        //================ DELETE =================

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (txt_Code.Tag == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete this customer?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string sql = "DELETE FROM Custome WHERE Cus_ID=@ID";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txt_Code.Tag));

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Deleted successfully");

                LoadCustomer();

                ClearData();
            }
        }

        //================ BACK =================

        private void btn_Back_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}