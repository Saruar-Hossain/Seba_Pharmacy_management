using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PMS2025
{
    public partial class HomeControl: UserControl
    {

        private DataAccess da;
        public HomeControl()
        {
            InitializeComponent();
            this.da = new DataAccess();
            dgbDetails.AutoGenerateColumns = false;
           // PopulateGridView();
        }
        private void PopulateGridView()
        {
            try
            {
                string query = "SELECT Sales_Id, SalesDate, SalesQuantity, SalesPrice, SoldMedi FROM Sales";
                DataTable dt = da.ExecuteQueryTable(query);
                dgbDetails.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load sales data: " + ex.Message);
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void HomeControl_Load(object sender, EventArgs e)
        {
            string salesQuery = $"SELECT SoldMedi, SUM(SalesQuantity) AS TotalQty " +
                       "FROM Sales " +
                       "GROUP BY SoldMedi " +
                       "ORDER BY SUM(SalesQuantity) DESC";

            LoadChartData(chartSales, "Sales", salesQuery, "SoldMedi", "TotalQty");

            string priceQuery = $"SELECT CAST(SalesDate AS date) AS SalesDate, SUM(SalesPrice) AS TotalPrice " +
                                "FROM Sales " +
                                "WHERE SalesDate >= CAST(GETDATE() - 5 AS date) " +
                                "GROUP BY CAST(SalesDate AS date) " +
                                "ORDER BY SalesDate";

            LoadChartData(chartPrice, "Price", priceQuery, "SalesDate", "TotalPrice");


            double todaysTotalPrice = 0;

            foreach (var point in chartPrice.Series["Price"].Points)
            {
                if (Convert.ToDateTime(point.AxisLabel).Date == DateTime.Today)
                {
                    todaysTotalPrice = point.YValues[0];
                    break;
                }
            }
            lblTotalSalePrice.Text += $" :  {todaysTotalPrice} Taka";

            string highestMedicine = "";
            double maxQty = 0;

            foreach (var point in chartSales.Series["Sales"].Points)
            {
                if (point.YValues[0] > maxQty)
                {
                    maxQty = point.YValues[0];
                    highestMedicine = point.AxisLabel;
                }
            }
            lblHighestSellMedcineName.Text += $" : {highestMedicine} ({maxQty} sold)";

        }


        private void LoadChartData(Chart chartControl, string seriesName, string query, string xValueColumn, string yValueColumn)
        {
            try
            {
                DataTable dt = da.ExecuteQueryTable(query);

                bool seriesExists = false;
                foreach (var s in chartControl.Series)
                {
                    if (s.Name == seriesName)
                    {
                        seriesExists = true;
                        break;
                    }
                }

                if (!seriesExists)
                {
                    chartControl.Series.Add(seriesName);
                    chartControl.Series[seriesName].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
                }

                chartControl.Series[seriesName].Points.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    string xValue = row[xValueColumn].ToString();
                    double yValue = Convert.ToDouble(row[yValueColumn]);
                    chartControl.Series[seriesName].Points.AddXY(xValue, yValue);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading chart '" + seriesName + "': " + ex.Message);
            }
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
          
            if (!dgbDetails.Visible)
            {
                
                PopulateGridView();
                dgbDetails.Visible = true;
            }
            else
            {
               
                dgbDetails.Visible = false;
            }
        }

    }
}

