using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PMS2025;
using System.Xml.Linq;

namespace PMS2025
{
    public partial class MyProfileControl: UserControl
    {

        private DataAccess Da { get; set; }
        private string adminId;

        public MyProfileControl()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void MyProfileControl_Load(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT * FROM LogIn WHERE Role = 'Admin';";
                DataTable dt = this.Da.ExecuteQueryTable(sql);

                if (dt.Rows.Count == 1)
                {
                    DataRow row = dt.Rows[0];
                    adminId = row["UserId"].ToString();
                    lblId.Text = "ID: " + adminId;
                    lblPassword.Text = "Password: " + row["Password"].ToString();
                    lblName.Text = "Name: " + row["UserName"].ToString();
                    lblPhone.Text = "Phone: " + row["Phone"].ToString();
                    lblDOB.Text = Convert.ToDateTime(row["DOB"]).ToString("yyyy-MM-dd");


                    lblId.Font = new Font(lblId.Font.FontFamily, 10, FontStyle.Bold);
                    lblPassword.Font = new Font(lblPassword.Font.FontFamily, 10, FontStyle.Bold);
                    lblName.Font = new Font(lblName.Font.FontFamily, 10, FontStyle.Bold);
                    lblPhone.Font = new Font(lblPhone.Font.FontFamily, 10, FontStyle.Bold);
                    lblDOB.Font = new Font(lblDOB.Font.FontFamily, 10, FontStyle.Bold);
                }
                else
                {
                    MessageBox.Show("Admin not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading admin data: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(dtpDOB.Text))
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                string formattedDOB = Convert.ToDateTime(dtpDOB.Text).ToString("yyyy-MM-dd");

                string sql = $@"UPDATE LogIn 
                                SET Password = '{txtPassword.Text}', 
                                    UserName = '{txtName.Text}', 
                                    Phone = '{txtPhone.Text}', 
                                    DOB = '{formattedDOB}' 
                                WHERE UserId = '{adminId}';";

                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    lblPassword.Text = "Password: " + txtPassword.Text;
                    lblName.Text = "Name: " + txtName.Text;
                    lblPhone.Text = "Phone: " + txtPhone.Text;
                    lblDOB.Text = "DOB: " + formattedDOB;

                    

                    MessageBox.Show("Admin profile updated successfully.");
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Update failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating admin: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtPassword.Clear();
            txtName.Clear();
            txtPhone.Clear();
            dtpDOB.ResetText();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnUploadPhoto_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pbUpload.Image = Image.FromFile(ofd.FileName);
                    pbUpload.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message);
            }
        }
    }
}
//private void btnUpdate_Click(object sender, EventArgs e)
//{
//    if (!string.IsNullOrWhiteSpace(txtPassword.Text) ||
//        !string.IsNullOrWhiteSpace(txtName.Text) ||
//        !string.IsNullOrWhiteSpace(txtPhone.Text) ||
//        !string.IsNullOrWhiteSpace(dtpDOB.Text))
//    {
//        string sql = "UPDATE LogIn SET ";

//        if (!string.IsNullOrWhiteSpace(txtPassword.Text))
//        {
//            sql += $"Password = '{txtPassword.Text}', ";
//            lblPassword.Text = "Password: " + txtPassword.Text;
//        }

//        if (!string.IsNullOrWhiteSpace(txtName.Text))
//        {
//            sql += $"UserName = '{txtName.Text}', ";
//            lblName.Text = "Name: " + txtName.Text;
//        }

//        if (!string.IsNullOrWhiteSpace(txtPhone.Text))
//        {
//            sql += $"Phone = '{txtPhone.Text}', ";
//            lblPhone.Text = "Phone: " + txtPhone.Text;
//        }

//        if (!string.IsNullOrWhiteSpace(dtpDOB.Text))
//        {
//            string formattedDOB = Convert.ToDateTime(dtpDOB.Text).ToString("yyyy-MM-dd");
//            sql += $"DOB = '{formattedDOB}', ";
//            lblDOB.Text = "DOB: " + formattedDOB;
//        }

//        sql = sql.TrimEnd(',', ' ');
//        sql += $" WHERE UserId = '{adminId}';";

//        int count = this.Da.ExecuteDMLQuery(sql);

//        if (count == 1)
//        {
//            MessageBox.Show("Admin profile updated successfully.");
//            ClearInputs();
//        }
//        else
//        {
//            MessageBox.Show("Update failed.");
//        }
//    }
//    else
//    {
//        MessageBox.Show("Please fill at least one field.");
//    }
//}
