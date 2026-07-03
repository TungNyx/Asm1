namespace Asm1
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txt_Username = new TextBox();
            txt_Password = new TextBox();
            btn_Login = new Button();
            btn_Exits = new Button();
            label3 = new Label();
            cb_Roles = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(208, 94);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(208, 155);
            label2.Name = "label2";
            label2.Size = new Size(87, 25);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // txt_Username
            // 
            txt_Username.Location = new Point(346, 94);
            txt_Username.Name = "txt_Username";
            txt_Username.Size = new Size(185, 31);
            txt_Username.TabIndex = 2;
            // 
            // txt_Password
            // 
            txt_Password.Location = new Point(346, 149);
            txt_Password.Name = "txt_Password";
            txt_Password.Size = new Size(185, 31);
            txt_Password.TabIndex = 3;
            // 
            // btn_Login
            // 
            btn_Login.Location = new Point(208, 262);
            btn_Login.Name = "btn_Login";
            btn_Login.Size = new Size(121, 48);
            btn_Login.TabIndex = 4;
            btn_Login.Text = "Login";
            btn_Login.UseVisualStyleBackColor = true;
            btn_Login.Click += btn_Login_Click;
            // 
            // btn_Exits
            // 
            btn_Exits.Location = new Point(446, 262);
            btn_Exits.Name = "btn_Exits";
            btn_Exits.Size = new Size(121, 48);
            btn_Exits.TabIndex = 5;
            btn_Exits.Text = "Exits";
            btn_Exits.UseVisualStyleBackColor = true;
            btn_Exits.Click += btn_Exits_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(212, 201);
            label3.Name = "label3";
            label3.Size = new Size(54, 25);
            label3.TabIndex = 6;
            label3.Text = "Roles";
            // 
            // cb_Roles
            // 
            cb_Roles.FormattingEnabled = true;
            cb_Roles.Location = new Point(348, 197);
            cb_Roles.Name = "cb_Roles";
            cb_Roles.Size = new Size(186, 33);
            cb_Roles.TabIndex = 7;
            // 
            // Login
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(816, 450);
            Controls.Add(cb_Roles);
            Controls.Add(label3);
            Controls.Add(btn_Exits);
            Controls.Add(btn_Login);
            Controls.Add(txt_Password);
            Controls.Add(txt_Username);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Login";
            Text = "Login";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txt_Username;
        private TextBox txt_Password;
        private Button btn_Login;
        private Button btn_Exits;
        private Label label3;
        private ComboBox cb_Roles;
    }
}
