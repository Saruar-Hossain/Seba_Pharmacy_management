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
    public partial class Admin: Form
    {

        public login LoginRef { get; set; }
        public Admin(login log )
        {
            InitializeComponent();
            this.LoginRef = log;
        }

        private void LoadUserControl(UserControl uc)
        {
            pnlRight.Controls.Clear();      
            uc.Dock = DockStyle.Fill;       
            pnlRight.Controls.Add(uc);      
        }


        private void btnHome_Click(object sender, EventArgs e)
        {
            HomeControl emp = new HomeControl();
            LoadUserControl(emp);
        }


       

        private void btnMedicines_Click(object sender, EventArgs e)
        {
            MedicinesControl emp = new MedicinesControl();
            LoadUserControl(emp);
        }

        private void btnMyProfile_Click(object sender, EventArgs e)
        {
            MyProfileControl emp = new MyProfileControl();
            LoadUserControl(emp);

        }

        //private void btnLogout_Click(object sender, EventArgs e)
        //{
        //    EmployeeControl emp = new EmployeeControl();
        //    LoadUserControl(emp);
        //}



        private void btnEmployees_Click(object sender, EventArgs e)
        {
            EmployeeControl sc = new EmployeeControl();
            LoadUserControl(sc);
        }

       

        private void Admin_Load(object sender, EventArgs e)
        {
            LoadUserControl(new HomeControl());
            btnHome.Select();
        }

       
        private void Admin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.LoginRef.Show(); 
            this.Hide();         

        }
    }
}
