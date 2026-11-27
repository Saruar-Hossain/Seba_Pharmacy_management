namespace PMS2025
{
    partial class HomeControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeControl));
            this.pnlHome = new System.Windows.Forms.Panel();
            this.chartSales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartPrice = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblHighestSellMedcineName = new System.Windows.Forms.Label();
            this.lblTotalSalePrice = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSales = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dgbDetails = new System.Windows.Forms.DataGridView();
            this.btnSale = new System.Windows.Forms.Button();
            this.Sales_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalesQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalesPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoldMedi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalesDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgbDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHome
            // 
            this.pnlHome.BackColor = System.Drawing.Color.White;
            this.pnlHome.Controls.Add(this.btnSale);
            this.pnlHome.Controls.Add(this.pictureBox1);
            this.pnlHome.Controls.Add(this.label2);
            this.pnlHome.Controls.Add(this.label1);
            this.pnlHome.Controls.Add(this.lblSales);
            this.pnlHome.Controls.Add(this.lblPrice);
            this.pnlHome.Controls.Add(this.lblTotalSalePrice);
            this.pnlHome.Controls.Add(this.lblHighestSellMedcineName);
            this.pnlHome.Controls.Add(this.chartPrice);
            this.pnlHome.Controls.Add(this.chartSales);
            this.pnlHome.Location = new System.Drawing.Point(3, 0);
            this.pnlHome.Name = "pnlHome";
            this.pnlHome.Size = new System.Drawing.Size(830, 395);
            this.pnlHome.TabIndex = 0;
            // 
            // chartSales
            // 
            chartArea5.Name = "ChartArea1";
            this.chartSales.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            this.chartSales.Legends.Add(legend5);
            this.chartSales.Location = new System.Drawing.Point(425, 113);
            this.chartSales.Name = "chartSales";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Sales";
            this.chartSales.Series.Add(series5);
            this.chartSales.Size = new System.Drawing.Size(402, 236);
            this.chartSales.TabIndex = 0;
            this.chartSales.Text = "chart1";
            this.chartSales.Click += new System.EventHandler(this.chart1_Click);
            // 
            // chartPrice
            // 
            chartArea6.Name = "ChartArea1";
            this.chartPrice.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.chartPrice.Legends.Add(legend6);
            this.chartPrice.Location = new System.Drawing.Point(0, 113);
            this.chartPrice.Name = "chartPrice";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Price";
            this.chartPrice.Series.Add(series6);
            this.chartPrice.Size = new System.Drawing.Size(419, 239);
            this.chartPrice.TabIndex = 1;
            this.chartPrice.Text = "chart1";
            // 
            // lblHighestSellMedcineName
            // 
            this.lblHighestSellMedcineName.AutoSize = true;
            this.lblHighestSellMedcineName.BackColor = System.Drawing.Color.White;
            this.lblHighestSellMedcineName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighestSellMedcineName.Location = new System.Drawing.Point(421, 88);
            this.lblHighestSellMedcineName.Name = "lblHighestSellMedcineName";
            this.lblHighestSellMedcineName.Size = new System.Drawing.Size(224, 22);
            this.lblHighestSellMedcineName.TabIndex = 2;
            this.lblHighestSellMedcineName.Text = "Highest Sell Medicine Is";
            // 
            // lblTotalSalePrice
            // 
            this.lblTotalSalePrice.AutoSize = true;
            this.lblTotalSalePrice.BackColor = System.Drawing.Color.White;
            this.lblTotalSalePrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSalePrice.Location = new System.Drawing.Point(4, 88);
            this.lblTotalSalePrice.Name = "lblTotalSalePrice";
            this.lblTotalSalePrice.Size = new System.Drawing.Size(249, 22);
            this.lblTotalSalePrice.TabIndex = 3;
            this.lblTotalSalePrice.Text = "Todays   Total   Sale Is     ";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.BackColor = System.Drawing.Color.White;
            this.lblPrice.Location = new System.Drawing.Point(90, 361);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(117, 16);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "TotalSale Vs Date";
            // 
            // lblSales
            // 
            this.lblSales.AutoSize = true;
            this.lblSales.BackColor = System.Drawing.Color.White;
            this.lblSales.Location = new System.Drawing.Point(528, 361);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(159, 16);
            this.lblSales.TabIndex = 5;
            this.lblSales.Text = "Medicine Vs Sell-Quantity";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(253, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(239, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(458, 39);
            this.label2.TabIndex = 7;
            this.label2.Text = "Sheba Pharmacy DashBoard";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(144, 16);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(89, 46);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // dgbDetails
            // 
            this.dgbDetails.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgbDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgbDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Sales_Id,
            this.SalesQuantity,
            this.SalesPrice,
            this.SoldMedi,
            this.SalesDate});
            this.dgbDetails.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgbDetails.Location = new System.Drawing.Point(0, 392);
            this.dgbDetails.Name = "dgbDetails";
            this.dgbDetails.RowHeadersWidth = 51;
            this.dgbDetails.RowTemplate.Height = 24;
            this.dgbDetails.Size = new System.Drawing.Size(833, 208);
            this.dgbDetails.TabIndex = 1;
            // 
            // btnSale
            // 
            this.btnSale.BackColor = System.Drawing.Color.DarkGray;
            this.btnSale.Location = new System.Drawing.Point(325, 352);
            this.btnSale.Name = "btnSale";
            this.btnSale.Size = new System.Drawing.Size(128, 34);
            this.btnSale.TabIndex = 9;
            this.btnSale.Text = "Sales Details";
            this.btnSale.UseVisualStyleBackColor = false;
            this.btnSale.Click += new System.EventHandler(this.btnSale_Click);
            // 
            // Sales_Id
            // 
            this.Sales_Id.DataPropertyName = "Sales_Id";
            this.Sales_Id.HeaderText = "Sales Id";
            this.Sales_Id.MinimumWidth = 6;
            this.Sales_Id.Name = "Sales_Id";
            this.Sales_Id.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Sales_Id.Width = 110;
            // 
            // SalesQuantity
            // 
            this.SalesQuantity.DataPropertyName = "SalesQuantity";
            this.SalesQuantity.HeaderText = "Sales Quantity";
            this.SalesQuantity.MinimumWidth = 6;
            this.SalesQuantity.Name = "SalesQuantity";
            this.SalesQuantity.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.SalesQuantity.Width = 110;
            // 
            // SalesPrice
            // 
            this.SalesPrice.DataPropertyName = "SalesPrice";
            this.SalesPrice.HeaderText = "Sales Price";
            this.SalesPrice.MinimumWidth = 6;
            this.SalesPrice.Name = "SalesPrice";
            this.SalesPrice.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.SalesPrice.Width = 110;
            // 
            // SoldMedi
            // 
            this.SoldMedi.DataPropertyName = "SoldMedi";
            this.SoldMedi.HeaderText = "Medicine Name";
            this.SoldMedi.MinimumWidth = 6;
            this.SoldMedi.Name = "SoldMedi";
            this.SoldMedi.Width = 140;
            // 
            // SalesDate
            // 
            this.SalesDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SalesDate.DataPropertyName = "SalesDate";
            this.SalesDate.HeaderText = "Sales Date";
            this.SalesDate.MinimumWidth = 6;
            this.SalesDate.Name = "SalesDate";
            // 
            // HomeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Controls.Add(this.dgbDetails);
            this.Controls.Add(this.pnlHome);
            this.Name = "HomeControl";
            this.Size = new System.Drawing.Size(833, 600);
            this.Load += new System.EventHandler(this.HomeControl_Load);
            this.pnlHome.ResumeLayout(false);
            this.pnlHome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgbDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSales;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPrice;
        private System.Windows.Forms.Label lblSales;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblTotalSalePrice;
        private System.Windows.Forms.Label lblHighestSellMedcineName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSale;
        private System.Windows.Forms.DataGridView dgbDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sales_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalesQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalesPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoldMedi;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalesDate;
    }
}
