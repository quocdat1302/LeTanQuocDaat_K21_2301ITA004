namespace LeTanQuocDaat_K21_2301ITA004
{
    partial class Frm_LeTanQuocDaat_TimKiem
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtnProductName = new System.Windows.Forms.RadioButton();
            this.rbtnByDate = new System.Windows.Forms.RadioButton();
            this.rbtnByCustomer = new System.Windows.Forms.RadioButton();
            this.rbtnByMonth = new System.Windows.Forms.RadioButton();
            this.pnlProductSearch = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.btnSearchProduct = new System.Windows.Forms.Button();
            this.pnlDateSearch = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.dtFromDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtToDate = new System.Windows.Forms.DateTimePicker();
            this.btnSearchDate = new System.Windows.Forms.Button();
            this.pnlCustomerSearch = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.btnSearchCustomer = new System.Windows.Forms.Button();
            this.pnlMonthSearch = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.numMonth = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.btnSearchMonth = new System.Windows.Forms.Button();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.btnExit = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlProductSearch.SuspendLayout();
            this.pnlDateSearch.SuspendLayout();
            this.pnlCustomerSearch.SuspendLayout();
            this.pnlMonthSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.pnlProductSearch);
            this.panel1.Controls.Add(this.pnlDateSearch);
            this.panel1.Controls.Add(this.pnlCustomerSearch);
            this.panel1.Controls.Add(this.pnlMonthSearch);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(180, 480);
            this.panel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtnProductName);
            this.groupBox1.Controls.Add(this.rbtnByDate);
            this.groupBox1.Controls.Add(this.rbtnByCustomer);
            this.groupBox1.Controls.Add(this.rbtnByMonth);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(170, 140);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chọn mục tìm kiếm";
            // 
            // rbtnProductName
            // 
            this.rbtnProductName.AutoSize = true;
            this.rbtnProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.rbtnProductName.Location = new System.Drawing.Point(10, 20);
            this.rbtnProductName.Name = "rbtnProductName";
            this.rbtnProductName.Size = new System.Drawing.Size(158, 19);
            this.rbtnProductName.TabIndex = 0;
            this.rbtnProductName.Text = "Tìm kiếm Tên sản phẩm";
            this.rbtnProductName.CheckedChanged += new System.EventHandler(this.rbtnProductName_CheckedChanged);
            // 
            // rbtnByDate
            // 
            this.rbtnByDate.AutoSize = true;
            this.rbtnByDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.rbtnByDate.Location = new System.Drawing.Point(10, 40);
            this.rbtnByDate.Name = "rbtnByDate";
            this.rbtnByDate.Size = new System.Drawing.Size(155, 19);
            this.rbtnByDate.TabIndex = 1;
            this.rbtnByDate.Text = "Tìm kiếm  theo ngày lập";
            this.rbtnByDate.CheckedChanged += new System.EventHandler(this.rbtnByDate_CheckedChanged);
            // 
            // rbtnByCustomer
            // 
            this.rbtnByCustomer.AutoSize = true;
            this.rbtnByCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.rbtnByCustomer.Location = new System.Drawing.Point(10, 60);
            this.rbtnByCustomer.Name = "rbtnByCustomer";
            this.rbtnByCustomer.Size = new System.Drawing.Size(167, 19);
            this.rbtnByCustomer.TabIndex = 2;
            this.rbtnByCustomer.Text = "Tìm kiếm Tên khách hàng";
            this.rbtnByCustomer.CheckedChanged += new System.EventHandler(this.rbtnByCustomer_CheckedChanged);
            // 
            // rbtnByMonth
            // 
            this.rbtnByMonth.AutoSize = true;
            this.rbtnByMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.rbtnByMonth.Location = new System.Drawing.Point(10, 80);
            this.rbtnByMonth.Name = "rbtnByMonth";
            this.rbtnByMonth.Size = new System.Drawing.Size(162, 19);
            this.rbtnByMonth.TabIndex = 3;
            this.rbtnByMonth.Text = "Thống kê hoá năm/tháng";
            this.rbtnByMonth.CheckedChanged += new System.EventHandler(this.rbtnByMonth_CheckedChanged);
            // 
            // pnlProductSearch
            // 
            this.pnlProductSearch.Controls.Add(this.label1);
            this.pnlProductSearch.Controls.Add(this.txtProductName);
            this.pnlProductSearch.Controls.Add(this.btnSearchProduct);
            this.pnlProductSearch.Location = new System.Drawing.Point(5, 150);
            this.pnlProductSearch.Name = "pnlProductSearch";
            this.pnlProductSearch.Size = new System.Drawing.Size(170, 100);
            this.pnlProductSearch.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.label1.Location = new System.Drawing.Point(5, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên sản phẩm:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtProductName
            // 
            this.txtProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.txtProductName.Location = new System.Drawing.Point(5, 22);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(160, 20);
            this.txtProductName.TabIndex = 1;
            // 
            // btnSearchProduct
            // 
            this.btnSearchProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSearchProduct.Location = new System.Drawing.Point(5, 50);
            this.btnSearchProduct.Name = "btnSearchProduct";
            this.btnSearchProduct.Size = new System.Drawing.Size(160, 25);
            this.btnSearchProduct.TabIndex = 2;
            this.btnSearchProduct.Text = "Tìm kiếm";
            this.btnSearchProduct.Click += new System.EventHandler(this.btnSearchProduct_Click);
            // 
            // pnlDateSearch
            // 
            this.pnlDateSearch.Controls.Add(this.label2);
            this.pnlDateSearch.Controls.Add(this.dtFromDate);
            this.pnlDateSearch.Controls.Add(this.label3);
            this.pnlDateSearch.Controls.Add(this.dtToDate);
            this.pnlDateSearch.Controls.Add(this.btnSearchDate);
            this.pnlDateSearch.Location = new System.Drawing.Point(5, 150);
            this.pnlDateSearch.Name = "pnlDateSearch";
            this.pnlDateSearch.Size = new System.Drawing.Size(170, 120);
            this.pnlDateSearch.TabIndex = 2;
            this.pnlDateSearch.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.label2.Location = new System.Drawing.Point(5, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "T? ngày:";
            // 
            // dtFromDate
            // 
            this.dtFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFromDate.Location = new System.Drawing.Point(5, 22);
            this.dtFromDate.Name = "dtFromDate";
            this.dtFromDate.Size = new System.Drawing.Size(160, 20);
            this.dtFromDate.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.label3.Location = new System.Drawing.Point(5, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "??n ngày:";
            // 
            // dtToDate
            // 
            this.dtToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtToDate.Location = new System.Drawing.Point(5, 62);
            this.dtToDate.Name = "dtToDate";
            this.dtToDate.Size = new System.Drawing.Size(160, 20);
            this.dtToDate.TabIndex = 3;
            // 
            // btnSearchDate
            // 
            this.btnSearchDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSearchDate.Location = new System.Drawing.Point(5, 90);
            this.btnSearchDate.Name = "btnSearchDate";
            this.btnSearchDate.Size = new System.Drawing.Size(160, 25);
            this.btnSearchDate.TabIndex = 4;
            this.btnSearchDate.Text = "Tìm ki?m";
            this.btnSearchDate.Click += new System.EventHandler(this.btnSearchDate_Click);
            // 
            // pnlCustomerSearch
            // 
            this.pnlCustomerSearch.Controls.Add(this.label4);
            this.pnlCustomerSearch.Controls.Add(this.txtCustomerName);
            this.pnlCustomerSearch.Controls.Add(this.btnSearchCustomer);
            this.pnlCustomerSearch.Location = new System.Drawing.Point(5, 150);
            this.pnlCustomerSearch.Name = "pnlCustomerSearch";
            this.pnlCustomerSearch.Size = new System.Drawing.Size(170, 100);
            this.pnlCustomerSearch.TabIndex = 3;
            this.pnlCustomerSearch.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.label4.Location = new System.Drawing.Point(5, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "Tên khách hàng:";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.txtCustomerName.Location = new System.Drawing.Point(5, 22);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(160, 20);
            this.txtCustomerName.TabIndex = 1;
            // 
            // btnSearchCustomer
            // 
            this.btnSearchCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSearchCustomer.Location = new System.Drawing.Point(5, 50);
            this.btnSearchCustomer.Name = "btnSearchCustomer";
            this.btnSearchCustomer.Size = new System.Drawing.Size(160, 25);
            this.btnSearchCustomer.TabIndex = 2;
            this.btnSearchCustomer.Text = "Tìm ki?m";
            this.btnSearchCustomer.Click += new System.EventHandler(this.btnSearchCustomer_Click);
            // 
            // pnlMonthSearch
            // 
            this.pnlMonthSearch.Controls.Add(this.label5);
            this.pnlMonthSearch.Controls.Add(this.numMonth);
            this.pnlMonthSearch.Controls.Add(this.label6);
            this.pnlMonthSearch.Controls.Add(this.numYear);
            this.pnlMonthSearch.Controls.Add(this.btnSearchMonth);
            this.pnlMonthSearch.Location = new System.Drawing.Point(5, 150);
            this.pnlMonthSearch.Name = "pnlMonthSearch";
            this.pnlMonthSearch.Size = new System.Drawing.Size(170, 120);
            this.pnlMonthSearch.TabIndex = 4;
            this.pnlMonthSearch.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.label5.Location = new System.Drawing.Point(5, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "Tháng:";
            // 
            // numMonth
            // 
            this.numMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.numMonth.Location = new System.Drawing.Point(5, 22);
            this.numMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMonth.Name = "numMonth";
            this.numMonth.Size = new System.Drawing.Size(75, 20);
            this.numMonth.TabIndex = 1;
            this.numMonth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.label6.Location = new System.Drawing.Point(85, 5);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 15);
            this.label6.TabIndex = 2;
            this.label6.Text = "N?m:";
            // 
            // numYear
            // 
            this.numYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.numYear.Location = new System.Drawing.Point(85, 22);
            this.numYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numYear.Minimum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numYear.Name = "numYear";
            this.numYear.Size = new System.Drawing.Size(80, 20);
            this.numYear.TabIndex = 3;
            this.numYear.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // btnSearchMonth
            // 
            this.btnSearchMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSearchMonth.Location = new System.Drawing.Point(5, 50);
            this.btnSearchMonth.Name = "btnSearchMonth";
            this.btnSearchMonth.Size = new System.Drawing.Size(160, 25);
            this.btnSearchMonth.TabIndex = 4;
            this.btnSearchMonth.Text = "Th?ng kê";
            this.btnSearchMonth.Click += new System.EventHandler(this.btnSearchMonth_Click);
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.AllowUserToOrderColumns = true;
            this.dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Location = new System.Drawing.Point(210, 12);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.Size = new System.Drawing.Size(600, 480);
            this.dgvResults.TabIndex = 1;
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExit.Location = new System.Drawing.Point(12, 500);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(80, 30);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Thoát";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Frm_LeTanQuocDaat_TimKiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 550);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.btnExit);
            this.Name = "Frm_LeTanQuocDaat_TimKiem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tìm kiếm và Thống kê - Lê Tấn quốc Đạt";
            this.Load += new System.EventHandler(this.Frm_LeTanQuocDaat_TimKiem_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlProductSearch.ResumeLayout(false);
            this.pnlProductSearch.PerformLayout();
            this.pnlDateSearch.ResumeLayout(false);
            this.pnlDateSearch.PerformLayout();
            this.pnlCustomerSearch.ResumeLayout(false);
            this.pnlCustomerSearch.PerformLayout();
            this.pnlMonthSearch.ResumeLayout(false);
            this.pnlMonthSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbtnProductName;
        private System.Windows.Forms.RadioButton rbtnByDate;
        private System.Windows.Forms.RadioButton rbtnByCustomer;
        private System.Windows.Forms.RadioButton rbtnByMonth;
        
        private System.Windows.Forms.Panel pnlProductSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Button btnSearchProduct;
        
        private System.Windows.Forms.Panel pnlDateSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtFromDate;
        private System.Windows.Forms.DateTimePicker dtToDate;
        private System.Windows.Forms.Button btnSearchDate;
        
        private System.Windows.Forms.Panel pnlCustomerSearch;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Button btnSearchCustomer;
        
        private System.Windows.Forms.Panel pnlMonthSearch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numMonth;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Button btnSearchMonth;
        
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Button btnExit;
    }
}
