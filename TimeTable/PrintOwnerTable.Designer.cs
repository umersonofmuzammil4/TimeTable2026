namespace TimeTable
{
    partial class PrintOwnerTable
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
            this.tblOwnerBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet138 = new TimeTable.TimeTableAppDataSet138();
            this.tblOwnerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet124 = new TimeTable.TimeTableAppDataSet124();
            this.groupBoxtbt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tblOwnerTableAdapter = new TimeTable.TimeTableAppDataSet124TableAdapters.tblOwnerTableAdapter();
            this.tblOwnerTableAdapter1 = new TimeTable.TimeTableAppDataSet138TableAdapters.tblOwnerTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet138)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet124)).BeginInit();
            this.groupBoxtbt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblOwnerBindingSource1
            // 
            this.tblOwnerBindingSource1.DataMember = "tblOwner";
            this.tblOwnerBindingSource1.DataSource = this.timeTableAppDataSet138;
            // 
            // timeTableAppDataSet138
            // 
            this.timeTableAppDataSet138.DataSetName = "TimeTableAppDataSet138";
            this.timeTableAppDataSet138.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblOwnerBindingSource
            // 
            this.tblOwnerBindingSource.DataMember = "tblOwner";
            this.tblOwnerBindingSource.DataSource = this.timeTableAppDataSet124;
            // 
            // timeTableAppDataSet124
            // 
            this.timeTableAppDataSet124.DataSetName = "TimeTableAppDataSet124";
            this.timeTableAppDataSet124.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxtbt
            // 
            this.groupBoxtbt.BackColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxtbt.Controls.Add(this.btnext);
            this.groupBoxtbt.Controls.Add(this.btncls);
            this.groupBoxtbt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxtbt.Name = "groupBoxtbt";
            this.groupBoxtbt.Size = new System.Drawing.Size(1862, 75);
            this.groupBoxtbt.TabIndex = 174;
            this.groupBoxtbt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1747, 37);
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
            this.btncls.Location = new System.Drawing.Point(1626, 37);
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
            reportDataSource1.Name = "OwnerDataSet";
            reportDataSource1.Value = this.tblOwnerBindingSource1;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.OwnerInfoRPT.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 86);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1862, 675);
            this.reportViewer1.TabIndex = 175;
            // 
            // tblOwnerTableAdapter
            // 
            this.tblOwnerTableAdapter.ClearBeforeFill = true;
            // 
            // tblOwnerTableAdapter1
            // 
            this.tblOwnerTableAdapter1.ClearBeforeFill = true;
            // 
            // PrintOwnerTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1882, 1013);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBoxtbt);
            this.Name = "PrintOwnerTable";
            this.Text = "Print Institution Record";
            this.Load += new System.EventHandler(this.PrintOwnerTable_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet138)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet124)).EndInit();
            this.groupBoxtbt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxtbt;
        private Button btnext;
        private Button btncls;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet124 timeTableAppDataSet124;
        private BindingSource tblOwnerBindingSource;
        private TimeTableAppDataSet124TableAdapters.tblOwnerTableAdapter tblOwnerTableAdapter;
        private TimeTableAppDataSet138 timeTableAppDataSet138;
        private BindingSource tblOwnerBindingSource1;
        private TimeTableAppDataSet138TableAdapters.tblOwnerTableAdapter tblOwnerTableAdapter1;
    }
}