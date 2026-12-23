namespace TimeTable
{
    partial class PrintChildren_sTable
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
            this.tblChildrensBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet49 = new TimeTable.TimeTableAppDataSet49();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.groupBoxtbt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.tblChildrensTableAdapter = new TimeTable.TimeTableAppDataSet49TableAdapters.tblChildrensTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblChildrensBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet49)).BeginInit();
            this.groupBoxtbt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblChildrensBindingSource
            // 
            this.tblChildrensBindingSource.DataMember = "tblChildrens";
            this.tblChildrensBindingSource.DataSource = this.timeTableAppDataSet49;
            // 
            // timeTableAppDataSet49
            // 
            this.timeTableAppDataSet49.DataSetName = "TimeTableAppDataSet49";
            this.timeTableAppDataSet49.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.tblChildrensBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.Childrens Table Report.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 92);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1858, 830);
            this.reportViewer1.TabIndex = 0;
            // 
            // groupBoxtbt
            // 
            this.groupBoxtbt.BackColor = System.Drawing.Color.GreenYellow;
            this.groupBoxtbt.Controls.Add(this.btnext);
            this.groupBoxtbt.Controls.Add(this.btncls);
            this.groupBoxtbt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxtbt.Name = "groupBoxtbt";
            this.groupBoxtbt.Size = new System.Drawing.Size(1862, 75);
            this.groupBoxtbt.TabIndex = 173;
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
            // tblChildrensTableAdapter
            // 
            this.tblChildrensTableAdapter.ClearBeforeFill = true;
            // 
            // PrintChildren_sTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1882, 1013);
            this.Controls.Add(this.groupBoxtbt);
            this.Controls.Add(this.reportViewer1);
            this.Name = "PrintChildren_sTable";
            this.Text = "Print Children\'s Table";
            this.Load += new System.EventHandler(this.PrintChildren_sTable_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblChildrensBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet49)).EndInit();
            this.groupBoxtbt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private GroupBox groupBoxtbt;
        private Button btnext;
        private Button btncls;
        private TimeTableAppDataSet49 timeTableAppDataSet49;
        private BindingSource tblChildrensBindingSource;
        private TimeTableAppDataSet49TableAdapters.tblChildrensTableAdapter tblChildrensTableAdapter;
    }
}