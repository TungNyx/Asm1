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
    public partial class Products : Form
    {
        SqlConnection conn = new SqlConnection(
@"Data Source=ADMIN-PC\SQLEXPRESS;
Initial Catalog=Sale_Management;
Integrated Security=True;
Encrypt=True;
TrustServerCertificate=True;");
        SqlCommand command = new SqlCommand();
        SqlDataAdapter adapter = new SqlDataAdapter();
        public Products()
        {
            InitializeComponent();
        }
        void loadCategory()
        {
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Cate_ID, Cate_Name FROM Categorys";

            SqlDataReader rd = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(rd);
            rd.Close();

            cb_Category.DataSource = dt;
            cb_Category.DisplayMember = "Cate_Name";
            cb_Category.ValueMember = "Cate_ID";

            // Thêm 2 dòng này để kiểm tra
            MessageBox.Show("Rows: " + dt.Rows.Count);
            MessageBox.Show("SelectedValue: " + cb_Category.SelectedValue);
        }

        private void loadProduct()
        {
            SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
    SELECT
        p.Product_ID,
        p.Product_Name,
        p.Product_Code,
        p.Quantity,
        p.Inventory,
        p.Price,
        c.Cate_Name
    FROM Producting p
    INNER JOIN Categorys c
    ON p.Category_ID = c.Cate_ID";

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgv_Product.DataSource = dt;
        }
        private void Products_Load(object sender, EventArgs e)
        {
            conn.Open();

            loadCategory();

            loadProduct();
            MessageBox.Show("SelectedValue = " +
        (cb_Category.SelectedValue == null
        ? "NULL"
        : cb_Category.SelectedValue.ToString()));
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
INSERT INTO Producting
(
    Product_Name,
    Product_Code,
    Price,
    Inventory,
    Quantity,
    Category_ID
)
VALUES
(
    @name,
    @code,
    @price,
    @inventory,
    @quantity,
    @category
)";

            cmd.Parameters.AddWithValue("@name", txt_Productname.Text);
            cmd.Parameters.AddWithValue("@code", txt_Productcode.Text);
            cmd.Parameters.AddWithValue("@quantity", int.Parse(txt_Quantity.Text));
            cmd.Parameters.AddWithValue("@inventory", int.Parse(txt_Inventory.Text));
            cmd.Parameters.AddWithValue("@price", decimal.Parse(txt_Price.Text));
            MessageBox.Show(
       "Text: " + cb_Category.Text +
       "\nSelectedValue: " +
       (cb_Category.SelectedValue == null ? "NULL" : cb_Category.SelectedValue.ToString()) +
       "\nType: " +
       (cb_Category.SelectedValue == null ? "NULL" : cb_Category.SelectedValue.GetType().ToString())
   );

            cmd.Parameters.Add("@category", SqlDbType.Int).Value =
                Convert.ToInt32(cb_Category.SelectedValue);

            cmd.ExecuteNonQuery();

            loadProduct();

            MessageBox.Show("Product added successfully.");
        }
        int selectedProductID;

        private void dgv_Product_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProductID =
                    Convert.ToInt32(
                    dgv_Product.Rows[e.RowIndex].Cells[0].Value);

                txt_Productname.Text = dgv_Product.Rows[e.RowIndex].Cells[1].Value.ToString();

                txt_Productcode.Text = dgv_Product.Rows[e.RowIndex].Cells[2].Value.ToString();

                txt_Quantity.Text = dgv_Product.Rows[e.RowIndex].Cells[3].Value.ToString();

                txt_Inventory.Text = dgv_Product.Rows[e.RowIndex].Cells[4].Value.ToString();
                txt_Price.Text = dgv_Product.Rows[e.RowIndex].Cells[5].Value.ToString();

                cb_Category.Text = dgv_Product.Rows[e.RowIndex].Cells[6].Value.ToString();
            }
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
    UPDATE Producting
    SET
        Product_Name=@name,
        Product_Code=@code,
        Quantity=@quantity,
        Price=@price,
        Category_ID=@category
    WHERE Product_ID=@id";

            cmd.Parameters.AddWithValue("@id", selectedProductID);
            cmd.Parameters.AddWithValue("@name", txt_Productname.Text);
            cmd.Parameters.AddWithValue("@code", txt_Productcode.Text);
            cmd.Parameters.AddWithValue("@quantity", int.Parse(txt_Quantity.Text));
            cmd.Parameters.AddWithValue("@price", decimal.Parse(txt_Price.Text));
            cmd.Parameters.AddWithValue("@category", cb_Category.SelectedValue);

            cmd.ExecuteNonQuery();

            loadProduct();

            MessageBox.Show("Product updated successfully.");
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
        "Delete this product?",
        "Confirm",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question) == DialogResult.Yes)
            {
                MessageBox.Show(
    "Text = " + cb_Category.Text +
    "\nSelectedIndex = " + cb_Category.SelectedIndex +
    "\nSelectedValue = " +
    (cb_Category.SelectedValue == null ? "NULL" : cb_Category.SelectedValue.ToString())
);
                SqlCommand cmd = conn.CreateCommand();

                cmd.CommandText =
                    "DELETE FROM Producting WHERE Product_ID=@id";

                cmd.Parameters.AddWithValue("@id", selectedProductID);
                MessageBox.Show(
    "SelectedValue = " +
    (cb_Category.SelectedValue == null
        ? "NULL"
        : cb_Category.SelectedValue.ToString()));
                cmd.ExecuteNonQuery();

                loadProduct();

                MessageBox.Show("Product deleted successfully.");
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
