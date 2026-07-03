namespace Asm1
{
    partial class Customers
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
            label3 = new Label();
            label4 = new Label();
            txt_Code = new TextBox();
            txt_Name = new TextBox();
            txt_Address = new TextBox();
            txt_Addressdetail = new TextBox();
            btn_Add = new Button();
            Btn_Update = new Button();
            btn_Delete = new Button();
            btn_Back = new Button();
            dgv_Customers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv_Customers).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 40);
            label1.Name = "label1";
            label1.Size = new Size(136, 25);
            label1.TabIndex = 1;
            label1.Text = "Customer Code";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 95);
            label2.Name = "label2";
            label2.Size = new Size(141, 25);
            label2.TabIndex = 2;
            label2.Text = "Customer Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 145);
            label3.Name = "label3";
            label3.Size = new Size(77, 25);
            label3.TabIndex = 3;
            label3.Text = "Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 188);
            label4.Name = "label4";
            label4.Size = new Size(125, 25);
            label4.TabIndex = 4;
            label4.Text = "Address detail";
            // 
            // txt_Code
            // 
            txt_Code.Location = new Point(185, 37);
            txt_Code.Name = "txt_Code";
            txt_Code.Size = new Size(150, 31);
            txt_Code.TabIndex = 5;
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(185, 89);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(150, 31);
            txt_Name.TabIndex = 6;
            // 
            // txt_Address
            // 
            txt_Address.Location = new Point(185, 145);
            txt_Address.Name = "txt_Address";
            txt_Address.Size = new Size(150, 31);
            txt_Address.TabIndex = 7;
            // 
            // txt_Addressdetail
            // 
            txt_Addressdetail.Location = new Point(185, 188);
            txt_Addressdetail.Name = "txt_Addressdetail";
            txt_Addressdetail.Size = new Size(150, 31);
            txt_Addressdetail.TabIndex = 8;
            // 
            // btn_Add
            // 
            btn_Add.Location = new Point(34, 253);
            btn_Add.Name = "btn_Add";
            btn_Add.Size = new Size(85, 33);
            btn_Add.TabIndex = 13;
            btn_Add.Text = "Add";
            btn_Add.UseVisualStyleBackColor = true;
            btn_Add.Click += btn_Add_Click;
            // 
            // Btn_Update
            // 
            Btn_Update.Location = new Point(160, 253);
            Btn_Update.Name = "Btn_Update";
            Btn_Update.Size = new Size(85, 33);
            Btn_Update.TabIndex = 14;
            Btn_Update.Text = "Update";
            Btn_Update.UseVisualStyleBackColor = true;
            Btn_Update.Click += Btn_Update_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(34, 315);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(85, 33);
            btn_Delete.TabIndex = 15;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // btn_Back
            // 
            btn_Back.Location = new Point(160, 315);
            btn_Back.Name = "btn_Back";
            btn_Back.Size = new Size(85, 33);
            btn_Back.TabIndex = 16;
            btn_Back.Text = "Back";
            btn_Back.UseVisualStyleBackColor = true;
            btn_Back.Click += btn_Back_Click;
            // 
            // dgv_Customers
            // 
            dgv_Customers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Customers.Location = new Point(341, 22);
            dgv_Customers.Name = "dgv_Customers";
            dgv_Customers.RowHeadersWidth = 62;
            dgv_Customers.Size = new Size(482, 264);
            dgv_Customers.TabIndex = 17;
            dgv_Customers.CellClick += dgv_Customers_CellClick;
            // 
            // Customers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(841, 450);
            Controls.Add(dgv_Customers);
            Controls.Add(btn_Back);
            Controls.Add(btn_Delete);
            Controls.Add(Btn_Update);
            Controls.Add(btn_Add);
            Controls.Add(txt_Addressdetail);
            Controls.Add(txt_Address);
            Controls.Add(txt_Name);
            Controls.Add(txt_Code);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Customers";
            Text = "Customers";
            Load += Customers_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_Customers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txt_Code;
        private TextBox txt_Name;
        private TextBox txt_Address;
        private TextBox txt_Addressdetail;
        private Button btn_Add;
        private Button Btn_Update;
        private Button btn_Delete;
        private Button btn_Back;
        private DataGridView dgv_Customers;
    }
}