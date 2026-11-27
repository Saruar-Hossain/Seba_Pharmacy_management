using PMS20225;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS2025
{
    public partial class login: Form
    {
        public DataAccess da { get; set; }

        public login()
        {
            InitializeComponent();
            da = new DataAccess();
        }

       
       

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string userId = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter ID and password.");
                return;
            }

            try
            {
                string query = $"SELECT * FROM LogIn WHERE UserId = '{userId}' AND Password = '{password}'";

               
                DataTable dt = da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    string role = dt.Rows[0]["Role"].ToString();

                    if (role == "Admin")
                    {
                        this.Hide();
                        Admin af = new Admin(this); 
                        af.Show();
                    }
                    else if (role == "Employee")
                    {
                       PMS20225. pnlEmp ef = new PMS20225.pnlEmp(this);
                        ef.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid ID or password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            
            txtusername.Text = "";   
            txtpassword.Text = "";   
            txtusername.Focus();     
        

        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {

        }


        bool isPasswordVisible = false;

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtpassword.UseSystemPasswordChar = !isPasswordVisible;
        }
    }
}
