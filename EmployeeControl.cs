using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS2025
{
    public partial class EmployeeControl: UserControl
    {
        private DataAccess Da { get; set; }
        private bool isRowDoubleClicked = false;

        public EmployeeControl()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.dgb.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgb.MultiSelect = false;
            this.PopulateGridView();
            this.AutoIdGenerate();
        }

        private void PopulateGridView(string sql = "SELECT UserId, Password, UserName, Phone, DOB FROM LogIn WHERE Role != 'Admin';")
        {
            try
            {
                var ds = this.Da.ExecuteQuery(sql);
                this.dgb.AutoGenerateColumns = false;
                this.dgb.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void AutoIdGenerate()
        {
            try
            {
                var sql = "SELECT MAX(CAST(SUBSTRING(UserId, 5, LEN(UserId) - 4) AS INT)) FROM LogIn WHERE UserId LIKE 'Emp-%';";
                DataTable dt = this.Da.ExecuteQueryTable(sql);

                if (dt.Rows[0][0] == DBNull.Value)
                {
                    this.txtId.Text = "Emp-201";
                }
                else
                {
                    int num = Convert.ToInt32(dt.Rows[0][0]);
                    string newId = "Emp-" + (++num).ToString();
                    this.txtId.Text = newId;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating ID: " + ex.Message);
            }
        }


        private bool IsValidToSave()
        {
            return !string.IsNullOrEmpty(this.txtId.Text) &&
                   !string.IsNullOrEmpty(this.txtPassword.Text) &&
                   !string.IsNullOrEmpty(this.txtPhone.Text) &&
                   !string.IsNullOrEmpty(this.txtName.Text) &&
                   !string.IsNullOrEmpty(this.dtpDOB.Text);
        }

        private void ClearAll()
        {
            this.txtPassword.Clear();
            this.txtPhone.Clear();
            this.txtName.Clear();
            this.dtpDOB.Text = "";
            this.txtSearch.Clear();
            this.dgb.ClearSelection();
            this.AutoIdGenerate();
            this.isRowDoubleClicked = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields.");
                    return;
                }

                var query = $"SELECT * FROM LogIn WHERE UserId = '{this.txtId.Text}';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count == 0)
                {
                    var sql = $"INSERT INTO LogIn (UserId, Password, UserName, Phone, DOB, Role) VALUES ('{this.txtId.Text}', '{this.txtPassword.Text}', '{this.txtName.Text}', '{this.txtPhone.Text}', '{this.dtpDOB.Text}', 'Employee');";
                    int count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show("Employee added successfully.");
                    else
                        MessageBox.Show("Failed to add employee."); 

                    this.PopulateGridView();
                    this.ClearAll();
                }
                else
                {
                    MessageBox.Show("This User ID already exists.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding employee: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.isRowDoubleClicked)
                {
                    MessageBox.Show("Please double click a row before updating.");
                    return;
                }

                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the fields before updating.");
                    return;
                }

                var sql = $"UPDATE LogIn SET Password = '{this.txtPassword.Text}', UserName = '{this.txtName.Text}', Phone = '{this.txtPhone.Text}', DOB = '{this.dtpDOB.Text}' WHERE UserId = '{this.txtId.Text}';";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Employee updated successfully.");
                else
                    MessageBox.Show("Update failed.");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating employee: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.isRowDoubleClicked)
                {
                    MessageBox.Show("Please double click a row before deleting.");
                    return;
                }

                var id = this.txtId.Text;

               

                var result = MessageBox.Show("Are you sure you want to delete this employee?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No) return;

                var sql = $"DELETE FROM LogIn WHERE UserId = '{id}';";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Employee deleted successfully.");
                else
                    MessageBox.Show("Delete failed.");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting employee: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                this.ClearAll();
                this.PopulateGridView();
                this.dgb.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing fields: " + ex.Message);
            }
        }

        private void dgb_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dgb.Rows[e.RowIndex];
                    this.txtId.Text = row.Cells["UserId"].Value.ToString();
                    this.txtPassword.Text = row.Cells["Password"].Value.ToString();
                    this.txtName.Text = row.Cells["UserName"].Value.ToString();
                    this.txtPhone.Text = row.Cells["Phone"].Value.ToString();
                    this.dtpDOB.Text = row.Cells["DOB"].Value.ToString();
                    this.isRowDoubleClicked = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading selected row: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string key = this.txtSearch.Text;
                var sql = $"SELECT UserId, Password, UserName, Phone, DOB FROM LogIn WHERE (UserId = '{key}' OR UserName = '{key}') AND Role != 'Admin';";
                var ds = this.Da.ExecuteQuery(sql);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    this.txtId.Text = row["UserId"].ToString();
                    this.txtPassword.Text = row["Password"].ToString();
                    this.txtName.Text = row["UserName"].ToString();
                    this.txtPhone.Text = row["Phone"].ToString();
                    this.dtpDOB.Text = row["DOB"].ToString();
                    this.isRowDoubleClicked = true;
                    this.dgb.DataSource = ds.Tables[0];
                }

                else
                {
                    this.dgb.DataSource = false;
                    MessageBox.Show("No User Found With that Id/Name.Clear and Search Again");
                    


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching employee: " + ex.Message);
            }
        }

        private void EmployeeControl_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(txtSearch, "Seach By Id Or Name");
            toolTip1.SetToolTip(btnUpdate, "First Select a Row by Double click");
            toolTip1.SetToolTip(btnDelete, "First Select a Row by Double click");
            toolTip1.SetToolTip(txtPassword, "Set a secure password");
            toolTip1.SetToolTip(txtPhone, "Set a Phone Number Of 11 digits");
            toolTip1.SetToolTip(btnAdd, "Fill up all the tetBoxes");
            toolTip1.SetToolTip(btnClear, "Empty Texxtboxes and Refresh All");
        }

        
    }
}
