using PMS2025;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS20225
{
    public partial class pnlEmp : Form
    {
        private Form loginForm;
        
        private DataAccess Da { get; set; }
        public pnlEmp(Form login)
        {
            InitializeComponent();
            this.loginForm = login;
            this.Da = new DataAccess();

            this.dgbMedicine.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgbMedicine.MultiSelect = false;
            this.dgbMedicine.AutoGenerateColumns = false;

            this.PopulateGridView();

        }
        private void PopulateGridView(string sql = "SELECT MediId, Name, Quantity, Price, ExpDate FROM Medicine;")
        {
            try
            {
                var ds = this.Da.ExecuteQuery(sql);
                this.dgbMedicine.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            loginForm.Show();
        }

        private void EmployeePanel_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string key = this.txtSearch.Text.Trim();
                var sql = $"SELECT MediId, Name, Quantity, Price, ExpDate " +
                          $"FROM Medicine WHERE MediId = '{key}' OR Name LIKE '%{key}%';";

                var ds = this.Da.ExecuteQuery(sql);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    this.dgbMedicine.DataSource = ds.Tables[0];
                }
                else
                {
                    this.dgbMedicine.DataSource = null;
                    MessageBox.Show("No medicine found with that ID or Name.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching medicine: " + ex.Message);
            }

        }

        private void cmbSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sortOption = cmbSortBy.SelectedItem.ToString();
                string sql = "";

                if (sortOption == "Exp Date")
                {
                    sql = "SELECT MediId, Name, Quantity, Price, ExpDate " +
                          "FROM Medicine ORDER BY ExpDate ASC;";
                }
                else if (sortOption == "Quantity")
                {
                    sql = "SELECT MediId, Name, Quantity, Price, ExpDate " +
                          "FROM Medicine ORDER BY Quantity ASC;s";
                }
                else
                {
                    sql = "SELECT MediId, Name, Quantity, Price, ExpDate FROM Medicine;";
                }

                this.PopulateGridView(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sorting data: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtMediName.Clear();
                this.txtPrice.Clear();
                this.txtStockQuantity.Clear();
                this.txtMediId.Clear();
                this.txtTotal.Clear();
                
                this.txtQuantity.Clear();
                this.txtSearch.Clear();
                this.cmbSortBy.SelectedIndex = -1;

                this.dgbMedicine.ClearSelection();
                this.PopulateGridView();
                this.dgvCart.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing fields: " + ex.Message);
            }


        }

        private void dgbMedicine_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dgbMedicine.Rows[e.RowIndex];

                    this.txtMediName.Text = row.Cells["colName"].Value.ToString();
                    this.txtPrice.Text = row.Cells["Price"].Value.ToString();
                    this.txtStockQuantity.Text = row.Cells["Quantity"].Value.ToString();
                    this.txtMediId.Text = row.Cells["MediId"].Value.ToString();
                   

                    this.txtQuantity.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading selected row: " + ex.Message);
            }
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(this.txtQuantity.Text) ||
                    string.IsNullOrWhiteSpace(this.txtStockQuantity.Text) ||
                    string.IsNullOrWhiteSpace(this.txtPrice.Text) ||
                    string.IsNullOrWhiteSpace(this.txtMediId.Text))
                {
                    MessageBox.Show("Please fill in all required fields (Medicine ID, Quantity, Stock Quantity, Price).");
                    return;
                }

                int quantityRequested = Convert.ToInt32(this.txtQuantity.Text);
                int currentStock = Convert.ToInt32(this.txtStockQuantity.Text);
                decimal price = Convert.ToDecimal(this.txtPrice.Text);

                if (quantityRequested > currentStock)
                {
                    MessageBox.Show("Stock not available or out of stock.");
                    return;
                }

                decimal total = quantityRequested * price;
                this.txtTotal.Text = total.ToString();

                string mediId = this.txtMediId.Text.Trim();
                int updatedStock = currentStock - quantityRequested;

               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in processing: " + ex.Message);
            }
        }

        private void btnAddToSale_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                    string.IsNullOrWhiteSpace(txtTotal.Text) ||
                    string.IsNullOrWhiteSpace(txtMediName.Text) ||
                    string.IsNullOrWhiteSpace(txtMediId.Text) ||
                    string.IsNullOrWhiteSpace(txtStockQuantity.Text))
                {
                    MessageBox.Show("Please fill all required fields (Medicine ID, Name, Quantity, Total, Stock).");
                    return;
                }

                int quantity = Convert.ToInt32(txtQuantity.Text);
                decimal total = Convert.ToDecimal(txtTotal.Text);
                string mediName = txtMediName.Text.Trim();
                string mediId = txtMediId.Text.Trim();
                int currentStock = Convert.ToInt32(txtStockQuantity.Text);

                if (quantity > currentStock)
                {
                    MessageBox.Show("Stock not available or out of stock.");
                    return;
                }

                var confirmResult = MessageBox.Show("Sure to sell?", "Confirm Sale", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.No)
                {
                    return;
                }

                string insertSql = $"INSERT INTO Sales (SalesQuantity, SalesPrice, SoldMedi, SalesDate) " +
                                   $"VALUES ({quantity}, {total}, '{mediName}', GETDATE());";
                int rowsInserted = Da.ExecuteDMLQuery(insertSql);

                int updatedStock = currentStock - quantity;
                string updateSql = $"UPDATE Medicine SET Quantity = {updatedStock} WHERE MediId = '{mediId}';";
                int rowsUpdated = Da.ExecuteDMLQuery(updateSql);

                if (rowsInserted == 1 && rowsUpdated == 1)
                {
                    MessageBox.Show("Sale completed and stock updated successfully.");
                    this.PopulateGridView();
                    this.txtStockQuantity.Text = updatedStock.ToString();
                }
                else
                {
                    MessageBox.Show("Sale or stock update failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during sale: " + ex.Message);
            }
        }

        private void btnViewSales_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT * FROM Sales ORDER BY SalesDate DESC;";
                DataTable dt = Da.ExecuteQueryTable(sql);

                if (dt.Rows.Count > 0)
                {
                    dgvCart.DataSource = dt;
                }
                else
                {
                    dgvCart.DataSource = null;
                    MessageBox.Show("No sales records found.");
                }
                this.dgvCart.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales records: " + ex.Message);
            }
        }

        private void btnGenerateToken_Click(object sender, EventArgs e)
        {
           
            string mediName = txtMediName.Text.Trim();
            string quantity = txtQuantity.Text.Trim();
            string total = txtTotal.Text.Trim();
            string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            if (string.IsNullOrEmpty(mediName) || string.IsNullOrEmpty(quantity) || string.IsNullOrEmpty(total))
            {
                MessageBox.Show("Please fill all required fields (Medicine Name, Quantity, Total).");
                return;
            }

            string tokenText = $"Medicine Name: {mediName}\nQuantity: {quantity}\nTotal: {total}\nDate & Time: {dateTime}";

            MessageBox.Show(tokenText, "Generated Token");
        

    }

       
    }
}
