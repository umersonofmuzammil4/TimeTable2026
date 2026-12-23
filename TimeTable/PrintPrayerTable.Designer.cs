namespace TimeTable
{
    partial class PrintPrayerTable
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
            this.tblPrayerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet26 = new TimeTable.TimeTableAppDataSet26();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.timeTableAppDataSet24 = new TimeTable.TimeTableAppDataSet24();
            this.timeTableAppDataSet25 = new TimeTable.TimeTableAppDataSet25();
            this.tblPrayerTableAdapter = new TimeTable.TimeTableAppDataSet26TableAdapters.tblPrayerTableAdapter();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.groupBoxtbt = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrayerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet26)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet24)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet25)).BeginInit();
            this.groupBoxtbt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblPrayerBindingSource
            // 
            this.tblPrayerBindingSource.DataMember = "tblPrayer";
            this.tblPrayerBindingSource.DataSource = this.timeTableAppDataSet26;
            // 
            // timeTableAppDataSet26
            // 
            this.timeTableAppDataSet26.DataSetName = "TimeTableAppDataSet26";
            this.timeTableAppDataSet26.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.tblPrayerBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.PrayerRPT.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 89);
            this.reportViewer1.Margin = new System.Windows.Forms.Padding(2);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(900, 669);
            this.reportViewer1.TabIndex = 160;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // timeTableAppDataSet24
            // 
            this.timeTableAppDataSet24.DataSetName = "TimeTableAppDataSet24";
            this.timeTableAppDataSet24.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // timeTableAppDataSet25
            // 
            this.timeTableAppDataSet25.DataSetName = "TimeTableAppDataSet25";
            this.timeTableAppDataSet25.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblPrayerTableAdapter
            // 
            this.tblPrayerTableAdapter.ClearBeforeFill = true;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(777, 11);
            this.btnext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnext.Name = "btnext";
            this.btnext.Size = new System.Drawing.Size(111, 35);
            this.btnext.TabIndex = 171;
            this.btnext.Text = "&Exit";
            this.btnext.UseVisualStyleBackColor = false;
            this.btnext.Click += new System.EventHandler(this.btnext_Click_1);
            // 
            // btncls
            // 
            this.btncls.BackColor = System.Drawing.Color.IndianRed;
            this.btncls.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncls.Location = new System.Drawing.Point(656, 11);
            this.btncls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(116, 35);
            this.btncls.TabIndex = 170;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click_1);
            // 
            // groupBoxtbt
            // 
            this.groupBoxtbt.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.groupBoxtbt.Controls.Add(this.btnext);
            this.groupBoxtbt.Controls.Add(this.btncls);
            this.groupBoxtbt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxtbt.Name = "groupBoxtbt";
            this.groupBoxtbt.Size = new System.Drawing.Size(900, 75);
            this.groupBoxtbt.TabIndex = 172;
            this.groupBoxtbt.TabStop = false;
            this.groupBoxtbt.Enter += new System.EventHandler(this.groupBoxtbt_Enter);
            // 
            // PrintPrayerTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(921, 772);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBoxtbt);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.Name = "PrintPrayerTable";
            this.Text = "Print Prayer Table";
            this.Load += new System.EventHandler(this.PrintPrayerTable_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblPrayerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet26)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet24)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet25)).EndInit();
            this.groupBoxtbt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet24 timeTableAppDataSet24;
        private TimeTableAppDataSet25 timeTableAppDataSet25;
        private TimeTableAppDataSet26 timeTableAppDataSet26;
        private BindingSource tblPrayerBindingSource;
        private TimeTableAppDataSet26TableAdapters.tblPrayerTableAdapter tblPrayerTableAdapter;
        private Button btnext;
        private Button btncls;
        private GroupBox groupBoxtbt;
    }
}