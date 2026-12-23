namespace TimeTable
{
    partial class MyPlannings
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
            this.tblOwnerTotalDtlBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet115 = new TimeTable.TimeTableAppDataSet115();
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tblOwnerTotalDtlTableAdapter = new TimeTable.TimeTableAppDataSet115TableAdapters.tblOwnerTotalDtlTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerTotalDtlBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet115)).BeginInit();
            this.groupBoxprt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblOwnerTotalDtlBindingSource
            // 
            this.tblOwnerTotalDtlBindingSource.DataMember = "tblOwnerTotalDtl";
            this.tblOwnerTotalDtlBindingSource.DataSource = this.timeTableAppDataSet115;
            // 
            // timeTableAppDataSet115
            // 
            this.timeTableAppDataSet115.DataSetName = "TimeTableAppDataSet115";
            this.timeTableAppDataSet115.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Location = new System.Drawing.Point(12, 6);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(1271, 75);
            this.groupBoxprt.TabIndex = 8;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1154, 11);
            this.btnext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnext.Name = "btnext";
            this.btnext.Size = new System.Drawing.Size(111, 35);
            this.btnext.TabIndex = 132;
            this.btnext.Text = "&Exit";
            this.btnext.UseVisualStyleBackColor = false;
            this.btnext.Click += new System.EventHandler(this.btnext_Click);
            // 
            // btncls
            // 
            this.btncls.BackColor = System.Drawing.Color.IndianRed;
            this.btncls.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncls.Location = new System.Drawing.Point(1031, 11);
            this.btncls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(111, 35);
            this.btncls.TabIndex = 130;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "InstitutionSummaryDataSet";
            reportDataSource1.Value = this.tblOwnerTotalDtlBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.InstitutionSummaryReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 87);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1273, 477);
            this.reportViewer1.TabIndex = 9;
            // 
            // tblOwnerTotalDtlTableAdapter
            // 
            this.tblOwnerTotalDtlTableAdapter.ClearBeforeFill = true;
            // 
            // MyPlannings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1297, 576);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBoxprt);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MyPlannings";
            this.Text = "Print Institution Summary";
            this.Load += new System.EventHandler(this.MyPlannings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerTotalDtlBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet115)).EndInit();
            this.groupBoxprt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet115 timeTableAppDataSet115;
        private BindingSource tblOwnerTotalDtlBindingSource;
        private TimeTableAppDataSet115TableAdapters.tblOwnerTotalDtlTableAdapter tblOwnerTotalDtlTableAdapter;
    }
}