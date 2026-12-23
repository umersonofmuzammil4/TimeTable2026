namespace TimeTable
{
    partial class TravelPlanning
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
            this.tblOwnerEventsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet118 = new TimeTable.TimeTableAppDataSet118();
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tblOwnerEventsTableAdapter = new TimeTable.TimeTableAppDataSet118TableAdapters.tblOwnerEventsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerEventsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet118)).BeginInit();
            this.groupBoxprt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblOwnerEventsBindingSource
            // 
            this.tblOwnerEventsBindingSource.DataMember = "tblOwnerEvents";
            this.tblOwnerEventsBindingSource.DataSource = this.timeTableAppDataSet118;
            // 
            // timeTableAppDataSet118
            // 
            this.timeTableAppDataSet118.DataSetName = "TimeTableAppDataSet118";
            this.timeTableAppDataSet118.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Location = new System.Drawing.Point(1, 9);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(777, 75);
            this.groupBoxprt.TabIndex = 8;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(659, 11);
            this.btnext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnext.Name = "btnext";
            this.btnext.Size = new System.Drawing.Size(111, 35);
            this.btnext.TabIndex = 132;
            this.btnext.Text = "&Exit";
            this.btnext.UseVisualStyleBackColor = false;
            this.btnext.Click += new System.EventHandler(this.btnext_Click_1);
            // 
            // btncls
            // 
            this.btncls.BackColor = System.Drawing.Color.IndianRed;
            this.btncls.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncls.Location = new System.Drawing.Point(542, 11);
            this.btncls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(111, 35);
            this.btncls.TabIndex = 130;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click_1);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "NoticesNEventsDataSet";
            reportDataSource1.Value = this.tblOwnerEventsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.NoticeReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 90);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(766, 613);
            this.reportViewer1.TabIndex = 9;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // tblOwnerEventsTableAdapter
            // 
            this.tblOwnerEventsTableAdapter.ClearBeforeFill = true;
            // 
            // TravelPlanning
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(784, 826);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBoxprt);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "TravelPlanning";
            this.Text = "Print Notices & Upcoming Events";
            this.Load += new System.EventHandler(this.TravelPlanning_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerEventsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet118)).EndInit();
            this.groupBoxprt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet118 timeTableAppDataSet118;
        private BindingSource tblOwnerEventsBindingSource;
        private TimeTableAppDataSet118TableAdapters.tblOwnerEventsTableAdapter tblOwnerEventsTableAdapter;
    }
}