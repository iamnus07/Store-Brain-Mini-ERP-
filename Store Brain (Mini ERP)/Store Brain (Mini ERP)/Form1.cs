using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Store_Brain__Mini_ERP_
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=Shuvo;Initial Catalog=StoreBrainDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // USER CAN TYPE USERNAME
            txt_user.ReadOnly = false;

            // PASSWORD MASK
            txt_pass.UseSystemPasswordChar = true;

            // MESSAGE BOX SETTINGS
            textBox1.ReadOnly = true;
            textBox1.Text = "";
            textBox1.Multiline = true;
        }

        // LOGIN BUTTON
        private void btn_login_Click(object sender, EventArgs e)
        {
            string username = txt_user.Text.Trim();
            string password = txt_pass.Text.Trim();

            if (username == "" || password == "")
            {
                textBox1.Text = "Please enter username and password!";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT COUNT(*) 
                                     FROM Users 
                                     WHERE Username = @username 
                                     AND PasswordHash = @password";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    con.Open();
                    int result = (int)cmd.ExecuteScalar();

                    if (result == 1)
                    {
                        textBox1.Text = "Login Successful!!";

                        // NEXT STEP (later)
                        // MainForm mf = new MainForm();
                        // mf.Show();
                        // this.Hide();
                    }
                    else
                    {
                        textBox1.Text =
                            "Cannot match with your account.\r\n" +
                            "Please give the correct information\r\n" +
                            "or Signup for free!!";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        // SIGNUP BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            Form2 signupForm = new Form2();
            signupForm.Show();
            this.Hide();
        }

        // EXIT BUTTON
        private void btn_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txt_user_TextChanged(object sender, EventArgs e)
        {
        }

    }
}