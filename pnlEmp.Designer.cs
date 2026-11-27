namespace PMS20225
{
    partial class pnlEmp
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblPharmacyEmployeePanel = new System.Windows.Forms.Label();
            this.lblSMedicine = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblMedicineInfo = new System.Windows.Forms.Label();
            this.lblSalePanel = new System.Windows.Forms.Label();
            this.lblSelected = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.btnAddToSale = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtMediName = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblCart = new System.Windows.Forms.Label();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.Sales_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoldMedi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalesQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalesPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Salesdate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnGenerateToken = new System.Windows.Forms.Button();
            this.btnViewSales = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.dgbMedicine = new System.Windows.Forms.DataGridView();
            this.MediId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExpDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.cmbSortBy = new System.Windows.Forms.ComboBox();
            this.lblSort = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnTotal = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtStockQuantity = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMediId = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgbMedicine)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblPharmacyEmployeePanel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(982, 63);
            this.panel1.TabIndex = 0;
            // 
            // lblPharmacyEmployeePanel
            // 
            this.lblPharmacyEmployeePanel.AutoSize = true;
            this.lblPharmacyEmployeePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPharmacyEmployeePanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPharmacyEmployeePanel.Location = new System.Drawing.Point(293, 9);
            this.lblPharmacyEmployeePanel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPharmacyEmployeePanel.Name = "lblPharmacyEmployeePanel";
            this.lblPharmacyEmployeePanel.Size = new System.Drawing.Size(454, 34);
            this.lblPharmacyEmployeePanel.TabIndex = 0;
            this.lblPharmacyEmployeePanel.Text = "💊 Pharmacy   Employee   Panel";
            // 
            // lblSMedicine
            // 
            this.lblSMedicine.AutoSize = true;
            this.lblSMedicine.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSMedicine.Location = new System.Drawing.Point(15, 76);
            this.lblSMedicine.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSMedicine.Name = "lblSMedicine";
            this.lblSMedicine.Size = new System.Drawing.Size(184, 24);
            this.lblSMedicine.TabIndex = 1;
            this.lblSMedicine.Text = "🔍 Search Medicine:";
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(661, 76);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 28);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(207, 75);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(441, 26);
            this.txtSearch.TabIndex = 3;
            // 
            // lblMedicineInfo
            // 
            this.lblMedicineInfo.AutoSize = true;
            this.lblMedicineInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicineInfo.Location = new System.Drawing.Point(28, 112);
            this.lblMedicineInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMedicineInfo.Name = "lblMedicineInfo";
            this.lblMedicineInfo.Size = new System.Drawing.Size(128, 24);
            this.lblMedicineInfo.TabIndex = 4;
            this.lblMedicineInfo.Text = "Medicine Info:";
            // 
            // lblSalePanel
            // 
            this.lblSalePanel.AutoSize = true;
            this.lblSalePanel.Location = new System.Drawing.Point(378, 275);
            this.lblSalePanel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSalePanel.Name = "lblSalePanel";
            this.lblSalePanel.Size = new System.Drawing.Size(101, 16);
            this.lblSalePanel.TabIndex = 6;
            this.lblSalePanel.Text = "➕ Sales Panel: ";
            // 
            // lblSelected
            // 
            this.lblSelected.AutoSize = true;
            this.lblSelected.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelected.Location = new System.Drawing.Point(20, 324);
            this.lblSelected.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(73, 16);
            this.lblSelected.TabIndex = 7;
            this.lblSelected.Text = "Selected:";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.Location = new System.Drawing.Point(20, 356);
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(63, 16);
            this.lblQuantity.TabIndex = 8;
            this.lblQuantity.Text = "Quantity";
            // 
            // btnAddToSale
            // 
            this.btnAddToSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToSale.Location = new System.Drawing.Point(13, 383);
            this.btnAddToSale.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddToSale.Name = "btnAddToSale";
            this.btnAddToSale.Size = new System.Drawing.Size(100, 28);
            this.btnAddToSale.TabIndex = 10;
            this.btnAddToSale.Text = "Sale";
            this.btnAddToSale.UseVisualStyleBackColor = true;
            this.btnAddToSale.Click += new System.EventHandler(this.btnAddToSale_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(406, 401);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 28);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtMediName
            // 
            this.txtMediName.Location = new System.Drawing.Point(104, 320);
            this.txtMediName.Margin = new System.Windows.Forms.Padding(4);
            this.txtMediName.Name = "txtMediName";
            this.txtMediName.Size = new System.Drawing.Size(189, 22);
            this.txtMediName.TabIndex = 12;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(104, 353);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(189, 22);
            this.txtQuantity.TabIndex = 13;
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(756, 386);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(189, 22);
            this.txtTotal.TabIndex = 14;
            // 
            // lblCart
            // 
            this.lblCart.AutoSize = true;
            this.lblCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCart.Location = new System.Drawing.Point(21, 415);
            this.lblCart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCart.Name = "lblCart";
            this.lblCart.Size = new System.Drawing.Size(45, 18);
            this.lblCart.TabIndex = 15;
            this.lblCart.Text = "Cart:";
            // 
            // dgvCart
            // 
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Sales_Id,
            this.SoldMedi,
            this.SalesQuantity,
            this.SalesPrice,
            this.Salesdate});
            this.dgvCart.Location = new System.Drawing.Point(0, 437);
            this.dgvCart.Margin = new System.Windows.Forms.Padding(4);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.Size = new System.Drawing.Size(982, 105);
            this.dgvCart.StandardTab = true;
            this.dgvCart.TabIndex = 16;
            // 
            // Sales_Id
            // 
            this.Sales_Id.DataPropertyName = "Sales_Id";
            this.Sales_Id.HeaderText = "    Sales  Id";
            this.Sales_Id.MinimumWidth = 6;
            this.Sales_Id.Name = "Sales_Id";
            this.Sales_Id.ReadOnly = true;
            this.Sales_Id.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Sales_Id.Width = 135;
            // 
            // SoldMedi
            // 
            this.SoldMedi.DataPropertyName = "SoldMedi";
            this.SoldMedi.HeaderText = "  Sold Medicine";
            this.SoldMedi.MinimumWidth = 6;
            this.SoldMedi.Name = "SoldMedi";
            this.SoldMedi.ReadOnly = true;
            this.SoldMedi.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.SoldMedi.Width = 170;
            // 
            // SalesQuantity
            // 
            this.SalesQuantity.DataPropertyName = "SalesQuantity";
            this.SalesQuantity.HeaderText = "   Sales Quantity";
            this.SalesQuantity.MinimumWidth = 6;
            this.SalesQuantity.Name = "SalesQuantity";
            this.SalesQuantity.ReadOnly = true;
            this.SalesQuantity.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.SalesQuantity.Width = 150;
            // 
            // SalesPrice
            // 
            this.SalesPrice.DataPropertyName = "SalesPrice";
            this.SalesPrice.HeaderText = "   SalesPrice";
            this.SalesPrice.MinimumWidth = 6;
            this.SalesPrice.Name = "SalesPrice";
            this.SalesPrice.ReadOnly = true;
            this.SalesPrice.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.SalesPrice.Width = 155;
            // 
            // Salesdate
            // 
            this.Salesdate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Salesdate.DataPropertyName = "SalesDate";
            this.Salesdate.HeaderText = "Sales date";
            this.Salesdate.MinimumWidth = 6;
            this.Salesdate.Name = "Salesdate";
            this.Salesdate.ReadOnly = true;
            this.Salesdate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // btnGenerateToken
            // 
            this.btnGenerateToken.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateToken.Location = new System.Drawing.Point(-3, 552);
            this.btnGenerateToken.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerateToken.Name = "btnGenerateToken";
            this.btnGenerateToken.Size = new System.Drawing.Size(207, 28);
            this.btnGenerateToken.TabIndex = 17;
            this.btnGenerateToken.Text = "Genarate Token";
            this.btnGenerateToken.UseVisualStyleBackColor = true;
            this.btnGenerateToken.Click += new System.EventHandler(this.btnGenerateToken_Click);
            // 
            // btnViewSales
            // 
            this.btnViewSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewSales.Location = new System.Drawing.Point(365, 552);
            this.btnViewSales.Margin = new System.Windows.Forms.Padding(4);
            this.btnViewSales.Name = "btnViewSales";
            this.btnViewSales.Size = new System.Drawing.Size(207, 28);
            this.btnViewSales.TabIndex = 18;
            this.btnViewSales.Text = "View My Sales";
            this.btnViewSales.UseVisualStyleBackColor = true;
            this.btnViewSales.Click += new System.EventHandler(this.btnViewSales_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(762, 552);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(207, 28);
            this.btnLogout.TabIndex = 19;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // dgbMedicine
            // 
            this.dgbMedicine.AllowUserToAddRows = false;
            this.dgbMedicine.AllowUserToDeleteRows = false;
            this.dgbMedicine.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgbMedicine.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MediId,
            this.colName,
            this.Quantity,
            this.Price,
            this.ExpDate});
            this.dgbMedicine.Location = new System.Drawing.Point(0, 144);
            this.dgbMedicine.Margin = new System.Windows.Forms.Padding(4);
            this.dgbMedicine.Name = "dgbMedicine";
            this.dgbMedicine.ReadOnly = true;
            this.dgbMedicine.RowHeadersWidth = 51;
            this.dgbMedicine.Size = new System.Drawing.Size(982, 127);
            this.dgbMedicine.TabIndex = 20;
            this.dgbMedicine.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgbMedicine_CellMouseDoubleClick);
            // 
            // MediId
            // 
            this.MediId.DataPropertyName = "MediId";
            this.MediId.HeaderText = "     Medi_Id";
            this.MediId.MinimumWidth = 6;
            this.MediId.Name = "MediId";
            this.MediId.ReadOnly = true;
            this.MediId.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.MediId.Width = 120;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "   Medi_Name";
            this.colName.MinimumWidth = 6;
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colName.Width = 170;
            // 
            // Quantity
            // 
            this.Quantity.DataPropertyName = "Quantity";
            this.Quantity.HeaderText = "  Stock_Quantity";
            this.Quantity.MinimumWidth = 6;
            this.Quantity.Name = "Quantity";
            this.Quantity.ReadOnly = true;
            this.Quantity.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Quantity.Width = 140;
            // 
            // Price
            // 
            this.Price.DataPropertyName = "Price";
            this.Price.HeaderText = "  Price";
            this.Price.MinimumWidth = 6;
            this.Price.Name = "Price";
            this.Price.ReadOnly = true;
            this.Price.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Price.Width = 135;
            // 
            // ExpDate
            // 
            this.ExpDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ExpDate.DataPropertyName = "ExpDate";
            this.ExpDate.HeaderText = "     Expired  Date";
            this.ExpDate.MinimumWidth = 6;
            this.ExpDate.Name = "ExpDate";
            this.ExpDate.ReadOnly = true;
            this.ExpDate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // cmbSortBy
            // 
            this.cmbSortBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortBy.FormattingEnabled = true;
            this.cmbSortBy.Items.AddRange(new object[] {
            "Default",
            "Quantity",
            "ExpDate"});
            this.cmbSortBy.Location = new System.Drawing.Point(830, 112);
            this.cmbSortBy.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSortBy.Name = "cmbSortBy";
            this.cmbSortBy.Size = new System.Drawing.Size(139, 24);
            this.cmbSortBy.TabIndex = 25;
            this.cmbSortBy.SelectedIndexChanged += new System.EventHandler(this.cmbSortBy_SelectedIndexChanged);
            // 
            // lblSort
            // 
            this.lblSort.AutoSize = true;
            this.lblSort.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSort.Location = new System.Drawing.Point(752, 112);
            this.lblSort.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(70, 20);
            this.lblSort.TabIndex = 26;
            this.lblSort.Text = "Sort By:";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(578, 304);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.ReadOnly = true;
            this.txtPrice.Size = new System.Drawing.Size(147, 22);
            this.txtPrice.TabIndex = 27;
            // 
            // btnTotal
            // 
            this.btnTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTotal.Location = new System.Drawing.Point(804, 352);
            this.btnTotal.Name = "btnTotal";
            this.btnTotal.Size = new System.Drawing.Size(75, 23);
            this.btnTotal.TabIndex = 29;
            this.btnTotal.Text = "Total";
            this.btnTotal.UseVisualStyleBackColor = true;
            this.btnTotal.Click += new System.EventHandler(this.btnTotal_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(463, 307);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 16);
            this.label2.TabIndex = 30;
            this.label2.Text = "Price";
            // 
            // txtStockQuantity
            // 
            this.txtStockQuantity.Location = new System.Drawing.Point(578, 345);
            this.txtStockQuantity.Name = "txtStockQuantity";
            this.txtStockQuantity.Size = new System.Drawing.Size(147, 22);
            this.txtStockQuantity.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(448, 351);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 16);
            this.label1.TabIndex = 32;
            this.label1.Text = "Stock Quantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(21, 291);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 16);
            this.label3.TabIndex = 33;
            this.label3.Text = "Medi-Id";
            // 
            // txtMediId
            // 
            this.txtMediId.Location = new System.Drawing.Point(104, 288);
            this.txtMediId.Name = "txtMediId";
            this.txtMediId.Size = new System.Drawing.Size(189, 22);
            this.txtMediId.TabIndex = 34;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(782, 275);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 16);
            this.label4.TabIndex = 35;
            this.label4.Text = "Double Click a Row For Select";
            // 
            // pnlEmp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(982, 593);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMediId);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtStockQuantity);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnTotal);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblSort);
            this.Controls.Add(this.cmbSortBy);
            this.Controls.Add(this.dgbMedicine);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnViewSales);
            this.Controls.Add(this.btnGenerateToken);
            this.Controls.Add(this.dgvCart);
            this.Controls.Add(this.lblCart);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.txtMediName);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAddToSale);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblSelected);
            this.Controls.Add(this.lblSalePanel);
            this.Controls.Add(this.lblMedicineInfo);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblSMedicine);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1000, 640);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "pnlEmp";
            this.Text = "EmployeePanel";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.EmployeePanel_FormClosed);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgbMedicine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblPharmacyEmployeePanel;
        private System.Windows.Forms.Label lblSMedicine;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblMedicineInfo;
        private System.Windows.Forms.Label lblSalePanel;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Button btnAddToSale;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtMediName;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblCart;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Button btnGenerateToken;
        private System.Windows.Forms.Button btnViewSales;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.DataGridView dgbMedicine;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ComboBox cmbSortBy;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnTotal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtStockQuantity;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn MediId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExpDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMediId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sales_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoldMedi;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalesQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalesPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn Salesdate;
        private System.Windows.Forms.Label label4;
    }
}