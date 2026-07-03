namespace Asm1
{
    partial class Employee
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
            txt_ID = new TextBox();
            label2 = new Label();
            txt_Name = new TextBox();
            txt_Position = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cb_Role = new ComboBox();
            txt_Username = new TextBox();
            txt_Password = new TextBox();
            btn_Add = new Button();
            Btn_Update = new Button();
            btn_Delete = new Button();
            btn_Back = new Button();
            dgv_Employees = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv_Employees).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 25);
            label1.Name = "label1";
            label1.Size = new Size(54, 25);
            label1.TabIndex = 0;
            label1.Text = "Code";
            // 
            // txt_ID
            // 
            txt_ID.Location = new Point(115, 19);
            txt_ID.Name = "txt_ID";
            txt_ID.Size = new Size(150, 31);
            txt_ID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 71);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 2;
            label2.Text = "Name";
            // 
            // txt_Name
            // 
            txt_Name.Location = new Point(115, 65);
            txt_Name.Name = "txt_Name";
            txt_Name.Size = new Size(150, 31);
            txt_Name.TabIndex = 3;
            // 
            // txt_Position
            // 
            txt_Position.Location = new Point(115, 114);
            txt_Position.Name = "txt_Position";
            txt_Position.Size = new Size(150, 31);
            txt_Position.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 120);
            label3.Name = "label3";
            label3.Size = new Size(75, 25);
            label3.TabIndex = 5;
            label3.Text = "Position";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 169);
            label4.Name = "label4";
            label4.Size = new Size(46, 25);
            label4.TabIndex = 6;
            label4.Text = "Role";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 211);
            label5.Name = "label5";
            label5.Size = new Size(91, 25);
            label5.TabIndex = 7;
            label5.Text = "Username";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 261);
            label6.Name = "label6";
            label6.Size = new Size(87, 25);
            label6.TabIndex = 8;
            label6.Text = "Password";
            // 
            // cb_Role
            // 
            cb_Role.FormattingEnabled = true;
            cb_Role.Location = new Point(115, 161);
            cb_Role.Name = "cb_Role";
            cb_Role.Size = new Size(159, 33);
            cb_Role.TabIndex = 9;
            // 
            // txt_Username
            // 
            txt_Username.Location = new Point(115, 205);
            txt_Username.Name = "txt_Username";
            txt_Username.Size = new Size(150, 31);
            txt_Username.TabIndex = 10;
            // 
            // txt_Password
            // 
            txt_Password.Location = new Point(115, 255);
            txt_Password.Name = "txt_Password";
            txt_Password.Size = new Size(150, 31);
            txt_Password.TabIndex = 11;
            // 
            // btn_Add
            // 
            btn_Add.Location = new Point(23, 330);
            btn_Add.Name = "btn_Add";
            btn_Add.Size = new Size(85, 33);
            btn_Add.TabIndex = 12;
            btn_Add.Text = "Add";
            btn_Add.UseVisualStyleBackColor = true;
            btn_Add.Click += btn_Add_Click;
            // 
            // Btn_Update
            // 
            Btn_Update.Location = new Point(142, 330);
            Btn_Update.Name = "Btn_Update";
            Btn_Update.Size = new Size(85, 33);
            Btn_Update.TabIndex = 13;
            Btn_Update.Text = "Update";
            Btn_Update.UseVisualStyleBackColor = true;
            Btn_Update.Click += Btn_Update_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(23, 405);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(85, 33);
            btn_Delete.TabIndex = 14;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // btn_Back
            // 
            btn_Back.Location = new Point(142, 405);
            btn_Back.Name = "btn_Back";
            btn_Back.Size = new Size(85, 33);
            btn_Back.TabIndex = 15;
            btn_Back.Text = "Back";
            btn_Back.UseVisualStyleBackColor = true;
            btn_Back.Click += btn_Back_Click;
            // 
            // dgv_Employees
            // 
            dgv_Employees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Employees.Location = new Point(295, 22);
            dgv_Employees.Name = "dgv_Employees";
            dgv_Employees.RowHeadersWidth = 62;
            dgv_Employees.Size = new Size(482, 264);
            dgv_Employees.TabIndex = 16;
            dgv_Employees.CellClick += dgv_Employees_CellClick;
            // 
            // Employee
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgv_Employees);
            Controls.Add(btn_Back);
            Controls.Add(btn_Delete);
            Controls.Add(Btn_Update);
            Controls.Add(btn_Add);
            Controls.Add(txt_Password);
            Controls.Add(txt_Username);
            Controls.Add(cb_Role);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txt_Position);
            Controls.Add(txt_Name);
            Controls.Add(label2);
            Controls.Add(txt_ID);
            Controls.Add(label1);
            Name = "Employee";
            Text = "Employee";
            Load += Employee_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_Employees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_ID;
        private Label label2;
        private TextBox txt_Name;
        private TextBox txt_Position;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cb_Role;
        private TextBox txt_Username;
        private TextBox txt_Password;
        private Button btn_Add;
        private Button Btn_Update;
        private Button btn_Delete;
        private Button btn_Back;
        private DataGridView dgv_Employees;
    }
}