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
    public partial class MedicinesControl: UserControl
    {

        private DataAccess Da { get; set; }

        public MedicinesControl()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.dgb.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgb.MultiSelect = false;
            this.PopulateGridView();
            this.AutoIdGenerate();
           

            
        }

        private void PopulateGridView(string sql = "SELECT * FROM Medicine;")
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
                var sql = "SELECT MAX(CAST(SUBSTRING(MediId, 5, LEN(MediId) - 4) AS INT)) FROM Medicine WHERE MediId LIKE 'Med-%';";
                DataTable dt = this.Da.ExecuteQueryTable(sql);

                if (dt.Rows[0][0] == DBNull.Value)
                    this.txtId.Text = "Med-1001";
                else
                {
                    int num = Convert.ToInt32(dt.Rows[0][0]);
                    this.txtId.Text = "Med-" + (++num);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating ID: " + ex.Message);
            }
        }

        private bool IsValidToSave()
        {
            if (string.IsNullOrWhiteSpace(this.txtId.Text) ||
                string.IsNullOrWhiteSpace(this.txtName.Text) ||
                string.IsNullOrWhiteSpace(this.txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(this.txtPrice.Text) ||
                cmbCategory.SelectedIndex < 0)
            {
                return false;
            }

            if (!int.TryParse(this.txtQuantity.Text, out _) || !decimal.TryParse(this.txtPrice.Text, out _))
            {
                return false;
            }

            return true;
        }

        private void ClearAll()
        {
            this.txtName.Clear();
            this.txtQuantity.Clear();
            this.txtPrice.Clear();
            this.cmbCategory.SelectedIndex = -1;
            this.dtpMfgDate.Value = DateTime.Now;
            this.dtpExpDate.Value = DateTime.Now;
            this.txtSearch.Clear();
            this.dgb.ClearSelection();
            this.AutoIdGenerate();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all fields correctly. Quantity must be integer and Price must be decimal.");
                    return;
                }

                var query = $"SELECT * FROM Medicine WHERE MediId = '{this.txtId.Text}';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count == 0)
                {
                    var sql = $"INSERT INTO Medicine (MediId, Name, Category, Quantity, Price, MfgDate, ExpDate) " +
                              $"VALUES ('{this.txtId.Text}', '{this.txtName.Text}', '{this.cmbCategory.SelectedItem}', {this.txtQuantity.Text}, {this.txtPrice.Text}, '{this.dtpMfgDate.Value.Date}', '{this.dtpExpDate.Value.Date}');";

                    int count = this.Da.ExecuteDMLQuery(sql);

                    MessageBox.Show(count == 1 ? "Medicine added successfully." : "Failed to add medicine.");
                    this.PopulateGridView();
                    this.ClearAll();
                }
                else
                {
                    MessageBox.Show("This Medicine ID already exists.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding medicine: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgb.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a row first.");
                    return;
                }

                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all fields correctly. Quantity must be integer and Price must be decimal.");
                    return;
                }

                var sql = $"UPDATE Medicine SET Name = '{this.txtName.Text}', Category = '{this.cmbCategory.SelectedItem}', " +
                          $"Quantity = {this.txtQuantity.Text}, Price = {this.txtPrice.Text}, " +
                          $"MfgDate = '{this.dtpMfgDate.Value.Date}', ExpDate = '{this.dtpExpDate.Value.Date}' " +
                          $"WHERE MediId = '{this.txtId.Text}';";

                int count = this.Da.ExecuteDMLQuery(sql);
                MessageBox.Show(count == 1 ? "Medicine updated successfully." : "Update failed.");
                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating medicine: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgb.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a row first.");
                    return;
                }

                var id = this.txtId.Text;

                var result = MessageBox.Show("Are you sure you want to delete this medicine?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No) return;

                var sql = $"DELETE FROM Medicine WHERE MediId = '{id}';";
                int count = this.Da.ExecuteDMLQuery(sql);
                MessageBox.Show(count == 1 ? "Medicine deleted successfully." : "Delete failed.");
                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting medicine: " + ex.Message);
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

        

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string key = this.txtSearch.Text.Trim();
                var sql = $"SELECT * FROM Medicine WHERE MediId = '{key}' OR Name LIKE '%{key}%';";
                var ds = this.Da.ExecuteQuery(sql);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    this.txtId.Text = row["MediId"].ToString();
                    this.txtName.Text = row["Name"].ToString();
                    this.cmbCategory.SelectedItem = row["Category"].ToString();
                    this.txtQuantity.Text = row["Quantity"].ToString();
                    this.txtPrice.Text = row["Price"].ToString();
                    this.dtpMfgDate.Value = Convert.ToDateTime(row["MfgDate"]);
                    this.dtpExpDate.Value = Convert.ToDateTime(row["ExpDate"]);
                    this.dgb.DataSource = ds.Tables[0];
                }
                else
                {
                    this.dgb.DataSource = null;
                    MessageBox.Show("No Medicine Found With that ID or Name.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching medicine: " + ex.Message);
            }
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sortOption = cmbSort.SelectedItem.ToString();

            if (sortOption == "Default")
            {
                PopulateGridView();
            }
            else if (sortOption == "Exp Date")
            {
                string sql = "SELECT * FROM Medicine WHERE ExpDate < GETDATE() ORDER BY ExpDate ASC;";
                PopulateGridView(sql);
            }
            else if (sortOption == "Quantity")
            {
                string sql = "SELECT * FROM Medicine ORDER BY Quantity ASC;";
                PopulateGridView(sql);
            }
        }

        private void dgb_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dgb.Rows[e.RowIndex];
                    this.txtId.Text = row.Cells["MediId"].Value.ToString();
                    this.txtName.Text = row.Cells["Name"].Value.ToString();
                    this.cmbCategory.SelectedItem = row.Cells["Category"].Value.ToString();
                    this.txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                    this.txtPrice.Text = row.Cells["Price"].Value.ToString();
                    this.dtpMfgDate.Value = Convert.ToDateTime(row.Cells["MfgDate"].Value);
                    this.dtpExpDate.Value = Convert.ToDateTime(row.Cells["ExpDate"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading selected row: " + ex.Message);
            }
        }
    }
}
