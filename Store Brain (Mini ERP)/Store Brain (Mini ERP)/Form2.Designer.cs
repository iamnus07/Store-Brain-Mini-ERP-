namespace Store_Brain__Mini_ERP_
{
    partial class Form2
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
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lbl_signup_username = new System.Windows.Forms.Label();
            this.lbl_signup_password = new System.Windows.Forms.Label();
            this.lbl_signup_role = new System.Windows.Forms.Label();
            this.txt_signup_user = new System.Windows.Forms.TextBox();
            this.txt_signup_password = new System.Windows.Forms.TextBox();
            this.signup_combo = new System.Windows.Forms.ComboBox();
            this.btn_exit_signup = new System.Windows.Forms.Button();
            this.btn_signup = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Store_Brain__Mini_ERP_.Properties.Resources.Artistic_Brain___SVG;
            this.pictureBox2.Location = new System.Drawing.Point(244, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(134, 111);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // lbl_signup_username
            // 
            this.lbl_signup_username.AutoSize = true;
            this.lbl_signup_username.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_signup_username.Location = new System.Drawing.Point(152, 176);
            this.lbl_signup_username.Name = "lbl_signup_username";
            this.lbl_signup_username.Size = new System.Drawing.Size(117, 25);
            this.lbl_signup_username.TabIndex = 1;
            this.lbl_signup_username.Text = "Username:";
            // 
            // lbl_signup_password
            // 
            this.lbl_signup_password.AutoSize = true;
            this.lbl_signup_password.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_signup_password.Location = new System.Drawing.Point(156, 220);
            this.lbl_signup_password.Name = "lbl_signup_password";
            this.lbl_signup_password.Size = new System.Drawing.Size(113, 25);
            this.lbl_signup_password.TabIndex = 2;
            this.lbl_signup_password.Text = "Password:";
            // 
            // lbl_signup_role
            // 
            this.lbl_signup_role.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_signup_role.Location = new System.Drawing.Point(206, 261);
            this.lbl_signup_role.Name = "lbl_signup_role";
            this.lbl_signup_role.Size = new System.Drawing.Size(63, 26);
            this.lbl_signup_role.TabIndex = 3;
            this.lbl_signup_role.Text = "Role:";
            // 
            // txt_signup_user
            // 
            this.txt_signup_user.Location = new System.Drawing.Point(286, 179);
            this.txt_signup_user.Name = "txt_signup_user";
            this.txt_signup_user.Size = new System.Drawing.Size(158, 22);
            this.txt_signup_user.TabIndex = 4;
            // 
            // txt_signup_password
            // 
            this.txt_signup_password.Location = new System.Drawing.Point(286, 220);
            this.txt_signup_password.Name = "txt_signup_password";
            this.txt_signup_password.Size = new System.Drawing.Size(158, 22);
            this.txt_signup_password.TabIndex = 5;
            // 
            // signup_combo
            // 
            this.signup_combo.FormattingEnabled = true;
            this.signup_combo.Items.AddRange(new object[] {
            "1.admin",
            "2.sales"});
            this.signup_combo.Location = new System.Drawing.Point(286, 265);
            this.signup_combo.Name = "signup_combo";
            this.signup_combo.Size = new System.Drawing.Size(158, 24);
            this.signup_combo.TabIndex = 6;
            // 
            // btn_exit_signup
            // 
            this.btn_exit_signup.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_exit_signup.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_exit_signup.Location = new System.Drawing.Point(12, 354);
            this.btn_exit_signup.Name = "btn_exit_signup";
            this.btn_exit_signup.Size = new System.Drawing.Size(75, 38);
            this.btn_exit_signup.TabIndex = 7;
            this.btn_exit_signup.Text = "Exit";
            this.btn_exit_signup.UseVisualStyleBackColor = false;
            this.btn_exit_signup.Click += new System.EventHandler(this.button2_Click);
            // 
            // btn_signup
            // 
            this.btn_signup.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_signup.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_signup.Location = new System.Drawing.Point(286, 320);
            this.btn_signup.Name = "btn_signup";
            this.btn_signup.Size = new System.Drawing.Size(104, 35);
            this.btn_signup.TabIndex = 8;
            this.btn_signup.Text = "Signup";
            this.btn_signup.UseVisualStyleBackColor = false;
            // 
            // Form2
            // 
            this.ClientSize = new System.Drawing.Size(629, 404);
            this.Controls.Add(this.btn_signup);
            this.Controls.Add(this.btn_exit_signup);
            this.Controls.Add(this.signup_combo);
            this.Controls.Add(this.txt_signup_password);
            this.Controls.Add(this.txt_signup_user);
            this.Controls.Add(this.lbl_signup_role);
            this.Controls.Add(this.lbl_signup_password);
            this.Controls.Add(this.lbl_signup_username);
            this.Controls.Add(this.pictureBox2);
            this.Name = "Form2";
            this.Text = "Brain store signup";
            this.Load += new System.EventHandler(this.Form2_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label lbl_username_signup;
        private System.Windows.Forms.Label lbl_password_signup;
        private System.Windows.Forms.Label lbl_role_Signup;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbl_signup_username;
        private System.Windows.Forms.Label lbl_signup_password;
        private System.Windows.Forms.Label lbl_signup_role;
        private System.Windows.Forms.TextBox txt_signup_user;
        private System.Windows.Forms.TextBox txt_signup_password;
        private System.Windows.Forms.ComboBox signup_combo;
        private System.Windows.Forms.Button btn_exit_signup;
        private System.Windows.Forms.Button btn_signup;
    }
}