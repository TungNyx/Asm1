using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Asm1
{
    public partial class Category : Form
    {
        SqlConnection conn = new SqlConnection(
@"Data Source=ADMIN-PC\SQLEXPRESS;
Initial Catalog=Sale_Management;
Integrated Security=True;
Encrypt=True;
TrustServerCertificate=True;");
        SqlCommand command = new SqlCommand();
        SqlDataAdapter adapter = new SqlDataAdapter();

        public Category()
        {
            InitializeComponent();
        }
        void loadCategory()
        {
            command = conn.CreateCommand();
            command.CommandText = "SELECT * FROM Categorys";

            SqlDataReader rd = command.ExecuteReader();

            DataTable table = new DataTable();
            table.Load(rd);

            rd.Close();   // Đóng DataReader

            dgv_Category.DataSource = table;
        }

        private void Category_Load(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                loadCategory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối thất bại");
            }
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_Name.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên danh mục");
                    return;
                }

                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText =
                        "INSERT INTO Category(Category_Name) VALUES(@name)";

                    cmd.Parameters.AddWithValue("@name", txt_Name.Text);

                    cmd.ExecuteNonQuery();
                }

                loadCategory();

                txt_Name.Clear();

                MessageBox.Show("Thêm thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        int selectedCategoryID;

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText =
                "DELETE FROM Category WHERE Category_ID = @id";

            cmd.Parameters.AddWithValue("@id", selectedCategoryID);

            cmd.ExecuteNonQuery();

            loadCategory();
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText =
                "UPDATE Categorys " +
                "SET Category_Name = @name " +
                "WHERE Category_ID = @id";

            cmd.Parameters.AddWithValue("@name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@id", selectedCategoryID);

            cmd.ExecuteNonQuery();

            loadCategory();
        }

        private void dgv_Category_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedCategoryID =
                    Convert.ToInt32(dgv_Category.Rows[e.RowIndex].Cells[0].Value);

                txt_Name.Text =
                    dgv_Category.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}
