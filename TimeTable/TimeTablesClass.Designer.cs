namespace TimeTable
{
    partial class TimeTablesClass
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.tblPrincipleBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet141 = new TimeTable.TimeTableAppDataSet141();
            this.tblPrincipleBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet140 = new TimeTable.TimeTableAppDataSet140();
            this.tblPrincipleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet84 = new TimeTable.TimeTableAppDataSet84();
            this.groupBoxtbt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tblPrincipleTableAdapter = new TimeTable.TimeTableAppDataSet84TableAdapters.tblPrincipleTableAdapter();
            this.tblPrincipleTableAdapter1 = new TimeTable.TimeTableAppDataSet140TableAdapters.tblPrincipleTableAdapter();
            this.tblPrincipleTableAdapter2 = new TimeTable.TimeTableAppDataSet141TableAdapters.tblPrincipleTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrincipleBindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet141)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrincipleBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet140)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrincipleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet84)).BeginInit();
            this.groupBoxtbt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblPrincipleBindingSource2
            // 
            this.tblPrincipleBindingSource2.DataMember = "tblPrinciple";
            this.tblPrincipleBindingSource2.DataSource = this.timeTableAppDataSet141;
            // 
            // timeTableAppDataSet141
            // 
            this.timeTableAppDataSet141.DataSetName = "TimeTableAppDataSet141";
            this.timeTableAppDataSet141.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblPrincipleBindingSource1
            // 
            this.tblPrincipleBindingSource1.DataMember = "tblPrinciple";
            this.tblPrincipleBindingSource1.DataSource = this.timeTableAppDataSet140;
            // 
            // timeTableAppDataSet140
            // 
            this.timeTableAppDataSet140.DataSetName = "TimeTableAppDataSet140";
            this.timeTableAppDataSet140.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblPrincipleBindingSource
            // 
            this.tblPrincipleBindingSource.DataMember = "tblPrinciple";
            this.tblPrincipleBindingSource.DataSource = this.timeTableAppDataSet84;
            // 
            // timeTableAppDataSet84
            // 
            this.timeTableAppDataSet84.DataSetName = "TimeTableAppDataSet84";
            this.timeTableAppDataSet84.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxtbt
            // 
            this.groupBoxtbt.BackColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxtbt.Controls.Add(this.btnext);
            this.groupBoxtbt.Controls.Add(this.btncls);
            this.groupBoxtbt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxtbt.Name = "groupBoxtbt";
            this.groupBoxtbt.Size = new System.Drawing.Size(1862, 75);
            this.groupBoxtbt.TabIndex = 175;
            this.groupBoxtbt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1735, 11);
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
            this.btncls.Location = new System.Drawing.Point(1595, 11);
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
            reportDataSource1.Name = "PrincipleDataSet";
            reportDataSource1.Value = this.tblPrincipleBindingSource2;
            reportDataSource2.Name = "PrincipleVCDS";
            reportDataSource2.Value = this.tblPrincipleBindingSource1;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.PrincipleTableRPT.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(15, 90);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1855, 608);
            this.reportViewer1.TabIndex = 176;
            // 
            // tblPrincipleTableAdapter
            // 
            this.tblPrincipleTableAdapter.ClearBeforeFill = true;
            // 
            // tblPrincipleTableAdapter1
            // 
            this.tblPrincipleTableAdapter1.ClearBeforeFill = true;
            // 
            // tblPrincipleTableAdapter2
            // 
            this.tblPrincipleTableAdapter2.ClearBeforeFill = true;
            // 
            // TimeTablesClass
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1882, 1013);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBoxtbt);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "TimeTablesClass";
            this.Text = "Print Class Schedule";
            this.Load += new System.EventHandler(this.TimeTablesClass_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblPrincipleBindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet141)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrincipleBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet140)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrincipleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet84)).EndInit();
            this.groupBoxtbt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxtbt;
        private Button btnext;
        private Button btncls;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet84 timeTableAppDataSet84;
        private BindingSource tblPrincipleBindingSource;
        private TimeTableAppDataSet84TableAdapters.tblPrincipleTableAdapter tblPrincipleTableAdapter;
        private TimeTableAppDataSet140 timeTableAppDataSet140;
        private BindingSource tblPrincipleBindingSource1;
        private TimeTableAppDataSet140TableAdapters.tblPrincipleTableAdapter tblPrincipleTableAdapter1;
        private TimeTableAppDataSet141 timeTableAppDataSet141;
        private BindingSource tblPrincipleBindingSource2;
        private TimeTableAppDataSet141TableAdapters.tblPrincipleTableAdapter tblPrincipleTableAdapter2;
    }
}