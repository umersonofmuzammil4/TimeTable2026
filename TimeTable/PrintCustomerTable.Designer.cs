namespace TimeTable
{
    partial class PrintCustomerTable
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
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.tblCustomersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet59 = new TimeTable.TimeTableAppDataSet59();
            this.groupBoxtbt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tblCustomersTableAdapter = new TimeTable.TimeTableAppDataSet59TableAdapters.tblCustomersTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblCustomersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet59)).BeginInit();
            this.groupBoxtbt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblCustomersBindingSource
            // 
            this.tblCustomersBindingSource.DataMember = "tblCustomers";
            this.tblCustomersBindingSource.DataSource = this.timeTableAppDataSet59;
            // 
            // timeTableAppDataSet59
            // 
            this.timeTableAppDataSet59.DataSetName = "TimeTableAppDataSet59";
            this.timeTableAppDataSet59.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxtbt
            // 
            this.groupBoxtbt.BackColor = System.Drawing.Color.Orange;
            this.groupBoxtbt.Controls.Add(this.btnext);
            this.groupBoxtbt.Controls.Add(this.btncls);
            this.groupBoxtbt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxtbt.Name = "groupBoxtbt";
            this.groupBoxtbt.Size = new System.Drawing.Size(885, 75);
            this.groupBoxtbt.TabIndex = 174;
            this.groupBoxtbt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(768, 12);
            this.btnext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnext.Name = "btnext";
            this.btnext.Size = new System.Drawing.Size(111, 35);
            this.btnext.TabIndex = 173;
            this.btnext.Text = "&Exit";
            this.btnext.UseVisualStyleBackColor = false;
            this.btnext.Click += new System.EventHandler(this.btnext_Click);
            // 
            // btncls
            // 
            this.btncls.BackColor = System.Drawing.Color.IndianRed;
            this.btncls.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncls.Location = new System.Drawing.Point(640, 12);
            this.btncls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(116, 35);
            this.btncls.TabIndex = 172;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "CustomersDataSet";
            reportDataSource1.Value = this.tblCustomersBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.CustomersTableRPT.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 90);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(885, 870);
            this.reportViewer1.TabIndex = 174;
            // 
            // tblCustomersTableAdapter
            // 
            this.tblCustomersTableAdapter.ClearBeforeFill = true;
            // 
            // PrintCustomerTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(913, 1013);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBoxtbt);
            this.Name = "PrintCustomerTable";
            this.Text = "Print Customer Table";
            this.Load += new System.EventHandler(this.PrintCustomerTable_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblCustomersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet59)).EndInit();
            this.groupBoxtbt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxtbt;
        private Button btnext;
        private Button btncls;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet59 timeTableAppDataSet59;
        private BindingSource tblCustomersBindingSource;
        private TimeTableAppDataSet59TableAdapters.tblCustomersTableAdapter tblCustomersTableAdapter;
    }
}