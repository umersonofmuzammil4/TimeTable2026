namespace TimeTable
{
    partial class PrintTarget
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.tblMyTargetsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet19 = new TimeTable.TimeTableAppDataSet19();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tblMyTargetsTableAdapter = new TimeTable.TimeTableAppDataSet19TableAdapters.tblMyTargetsTableAdapter();
            this.groupBoxtbt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tblMyTargetsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet19)).BeginInit();
            this.groupBoxtbt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblMyTargetsBindingSource
            // 
            this.tblMyTargetsBindingSource.DataMember = "tblMyTargets";
            this.tblMyTargetsBindingSource.DataSource = this.timeTableAppDataSet19;
            // 
            // timeTableAppDataSet19
            // 
            this.timeTableAppDataSet19.DataSetName = "TimeTableAppDataSet19";
            this.timeTableAppDataSet19.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource3.Name = "TargetDataSet";
            reportDataSource3.Value = this.tblMyTargetsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.MyTargetsRPT.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 89);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1271, 669);
            this.reportViewer1.TabIndex = 149;
            // 
            // tblMyTargetsTableAdapter
            // 
            this.tblMyTargetsTableAdapter.ClearBeforeFill = true;
            // 
            // groupBoxtbt
            // 
            this.groupBoxtbt.BackColor = System.Drawing.Color.White;
            this.groupBoxtbt.Controls.Add(this.btnext);
            this.groupBoxtbt.Controls.Add(this.btncls);
            this.groupBoxtbt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxtbt.Name = "groupBoxtbt";
            this.groupBoxtbt.Size = new System.Drawing.Size(1271, 75);
            this.groupBoxtbt.TabIndex = 173;
            this.groupBoxtbt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1154, 11);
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
            this.btncls.Location = new System.Drawing.Point(1033, 11);
            this.btncls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(116, 35);
            this.btncls.TabIndex = 170;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click_1);
            // 
            // PrintTarget
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1295, 772);
            this.Controls.Add(this.groupBoxtbt);
            this.Controls.Add(this.reportViewer1);
            this.Name = "PrintTarget";
            this.Text = "Print Targets";
            this.Load += new System.EventHandler(this.PrintTarget_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblMyTargetsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet19)).EndInit();
            this.groupBoxtbt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet19 timeTableAppDataSet19;
        private BindingSource tblMyTargetsBindingSource;
        private TimeTableAppDataSet19TableAdapters.tblMyTargetsTableAdapter tblMyTargetsTableAdapter;
        private GroupBox groupBoxtbt;
        private Button btnext;
        private Button btncls;
    }
}