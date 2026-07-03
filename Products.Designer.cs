namespace Asm1
{
    partial class Products
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txt_Productname = new TextBox();
            txt_Productcode = new TextBox();
            btn_Add = new Button();
            Btn_Update = new Button();
            btn_Delete = new Button();
            label3 = new Label();
            txt_Quantity = new TextBox();
            label4 = new Label();
            txt_Price = new TextBox();
            dgv_Product = new DataGridView();
            label5 = new Label();
            cb_Category = new ComboBox();
            label6 = new Label();
            txt_Inventory = new TextBox();
            btn_Back = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_Product).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 31);
            label1.Name = "label1";
            label1.Size = new Size(126, 25);
            label1.TabIndex = 1;
            label1.Text = "Product Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 71);
            label2.Name = "label2";
            label2.Size = new Size(121, 25);
            label2.TabIndex = 2;
            label2.Text = "Product Code";
            // 
            // txt_Productname
            // 
            txt_Productname.Location = new Point(173, 31);
            txt_Productname.Name = "txt_Productname";
            txt_Productname.Size = new Size(185, 31);
            txt_Productname.TabIndex = 3;
            // 
            // txt_Productcode
            // 
            txt_Productcode.Location = new Point(173, 68);
            txt_Productcode.Name = "txt_Productcode";
            txt_Productcode.Size = new Size(185, 31);
            txt_Productcode.TabIndex = 4;
            // 
            // btn_Add
            // 
            btn_Add.Location = new Point(23, 288);
            btn_Add.Name = "btn_Add";
            btn_Add.Size = new Size(121, 48);
            btn_Add.TabIndex = 5;
            btn_Add.Text = "Add";
            btn_Add.UseVisualStyleBackColor = true;
            btn_Add.Click += btn_Add_Click;
            // 
            // Btn_Update
            // 
            Btn_Update.Location = new Point(200, 288);
            Btn_Update.Name = "Btn_Update";
            Btn_Update.Size = new Size(121, 48);
            Btn_Update.TabIndex = 6;
            Btn_Update.Text = "Update";
            Btn_Update.UseVisualStyleBackColor = true;
            Btn_Update.Click += Btn_Update_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(28, 369);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(121, 48);
            btn_Delete.TabIndex = 8;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 105);
            label3.Name = "label3";
            label3.Size = new Size(80, 25);
            label3.TabIndex = 9;
            label3.Text = "Quantity";
            // 
            // txt_Quantity
            // 
            txt_Quantity.Location = new Point(173, 105);
            txt_Quantity.Name = "txt_Quantity";
            txt_Quantity.Size = new Size(185, 31);
            txt_Quantity.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 142);
            label4.Name = "label4";
            label4.Size = new Size(49, 25);
            label4.TabIndex = 11;
            label4.Text = "Price";
            // 
            // txt_Price
            // 
            txt_Price.Location = new Point(173, 142);
            txt_Price.Name = "txt_Price";
            txt_Price.Size = new Size(185, 31);
            txt_Price.TabIndex = 12;
            // 
            // dgv_Product
            // 
            dgv_Product.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Product.Location = new Point(433, 60);
            dgv_Product.Name = "dgv_Product";
            dgv_Product.RowHeadersWidth = 62;
            dgv_Product.Size = new Size(344, 159);
            dgv_Product.TabIndex = 13;
            dgv_Product.CellContentClick += dgv_Product_CellContentClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 219);
            label5.Name = "label5";
            label5.Size = new Size(84, 25);
            label5.TabIndex = 14;
            label5.Text = "Category";
            // 
            // cb_Category
            // 
            cb_Category.FormattingEnabled = true;
            cb_Category.Location = new Point(173, 216);
            cb_Category.Name = "cb_Category";
            cb_Category.Size = new Size(182, 33);
            cb_Category.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 179);
            label6.Name = "label6";
            label6.Size = new Size(87, 25);
            label6.TabIndex = 16;
            label6.Text = "Inventory";
            // 
            // txt_Inventory
            // 
            txt_Inventory.Location = new Point(173, 179);
            txt_Inventory.Name = "txt_Inventory";
            txt_Inventory.Size = new Size(185, 31);
            txt_Inventory.TabIndex = 17;
            // 
            // btn_Back
            // 
            btn_Back.Location = new Point(200, 369);
            btn_Back.Name = "btn_Back";
            btn_Back.Size = new Size(121, 48);
            btn_Back.TabIndex = 18;
            btn_Back.Text = "Back";
            btn_Back.UseVisualStyleBackColor = true;
            btn_Back.Click += btn_Back_Click;
            // 
            // Products
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Back);
            Controls.Add(txt_Inventory);
            Controls.Add(label6);
            Controls.Add(cb_Category);
            Controls.Add(label5);
            Controls.Add(dgv_Product);
            Controls.Add(txt_Price);
            Controls.Add(label4);
            Controls.Add(txt_Quantity);
            Controls.Add(label3);
            Controls.Add(btn_Delete);
            Controls.Add(Btn_Update);
            Controls.Add(btn_Add);
            Controls.Add(txt_Productcode);
            Controls.Add(txt_Productname);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Products";
            Text = "Products";
            Load += Products_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_Product).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txt_Productname;
        private TextBox txt_Productcode;
        private Button btn_Add;
        private Button Btn_Update;
        private Button btn_Delete;
        private Label label3;
        private TextBox txt_Quantity;
        private Label label4;
        private TextBox txt_Price;
        private DataGridView dgv_Product;
        private Label label5;
        private ComboBox cb_Category;
        private Label label6;
        private TextBox txt_Inventory;
        private Button btn_Back;
    }
}