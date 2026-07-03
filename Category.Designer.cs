namespace Asm1
{
    partial class Category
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
            txt_Name = new TextBox();
            textBox1 = new TextBox();
            btn_Add = new Button();
            btn_Update = new Button();
            dgv_Category = new DataGridView();
            btn_Delete = new Button();
            btn_Back = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_Category).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 88);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 2;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 143);
            label2.Name = "label2";
            label2.Size = new Size(30, 25);
            label2.TabIndex = 3;
            label2.Text = "ID";
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(167, 82);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(172, 31);
            txt_Name.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(167, 137);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(172, 31);
            textBox1.TabIndex = 5;
            // 
            // btn_Add
            // 
            btn_Add.Location = new Point(41, 209);
            btn_Add.Name = "btn_Add";
            btn_Add.Size = new Size(121, 48);
            btn_Add.TabIndex = 6;
            btn_Add.Text = "Add";
            btn_Add.UseVisualStyleBackColor = true;
            btn_Add.Click += btn_Add_Click;
            // 
            // btn_Update
            // 
            btn_Update.Location = new Point(207, 209);
            btn_Update.Name = "btn_Update";
            btn_Update.Size = new Size(121, 48);
            btn_Update.TabIndex = 7;
            btn_Update.Text = "update";
            btn_Update.UseVisualStyleBackColor = true;
            btn_Update.Click += btn_Update_Click;
            // 
            // dgv_Category
            // 
            dgv_Category.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Category.Location = new Point(407, 82);
            dgv_Category.Name = "dgv_Category";
            dgv_Category.RowHeadersWidth = 62;
            dgv_Category.Size = new Size(344, 159);
            dgv_Category.TabIndex = 14;
            dgv_Category.CellContentClick += dgv_Category_CellContentClick;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(41, 277);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(121, 48);
            btn_Delete.TabIndex = 15;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // btn_Back
            // 
            btn_Back.Location = new Point(207, 277);
            btn_Back.Name = "btn_Back";
            btn_Back.Size = new Size(121, 48);
            btn_Back.TabIndex = 16;
            btn_Back.Text = "Back";
            btn_Back.UseVisualStyleBackColor = true;
            btn_Back.Click += btn_Back_Click;
            // 
            // Category
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Back);
            Controls.Add(btn_Delete);
            Controls.Add(dgv_Category);
            Controls.Add(btn_Update);
            Controls.Add(btn_Add);
            Controls.Add(textBox1);
            Controls.Add(txt_Name);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Category";
            Text = "Category";
            Load += Category_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_Category).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txt_Name;
        private TextBox textBox1;
        private Button btn_Add;
        private Button btn_Update;
        private DataGridView dgv_Category;
        private Button btn_Delete;
        private Button btn_Back;
    }
}