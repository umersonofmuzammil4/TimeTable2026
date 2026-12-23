namespace TimeTable
{
    partial class PrintTravelNotes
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
            this.tblTravelNtsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet35 = new TimeTable.TimeTableAppDataSet35();
            this.groupBoxtbt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tblTravelNtsTableAdapter = new TimeTable.TimeTableAppDataSet35TableAdapters.tblTravelNtsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblTravelNtsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet35)).BeginInit();
            this.groupBoxtbt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblTravelNtsBindingSource
            // 
            this.tblTravelNtsBindingSource.DataMember = "tblTravelNts";
            this.tblTravelNtsBindingSource.DataSource = this.timeTableAppDataSet35;
            // 
            // timeTableAppDataSet35
            // 
            this.timeTableAppDataSet35.DataSetName = "TimeTableAppDataSet35";
            this.timeTableAppDataSet35.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxtbt
            // 
            this.groupBoxtbt.BackColor = System.Drawing.Color.Plum;
            this.groupBoxtbt.Controls.Add(this.btnext);
            this.groupBoxtbt.Controls.Add(this.btncls);
            this.groupBoxtbt.Location = new System.Drawing.Point(10, 18);
            this.groupBoxtbt.Name = "groupBoxtbt";
            this.groupBoxtbt.Size = new System.Drawing.Size(735, 75);
            this.groupBoxtbt.TabIndex = 174;
            this.groupBoxtbt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(618, 12);
            this.btnext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnext.Name = "btnext";
            this.btnext.Size = new System.Drawing.Size(111, 35);
            this.btnext.TabIndex = 182;
            this.btnext.Text = "&Exit";
            this.btnext.UseVisualStyleBackColor = false;
            this.btnext.Click += new System.EventHandler(this.btnext_Click);
            // 
            // btncls
            // 
            this.btncls.BackColor = System.Drawing.Color.IndianRed;
            this.btncls.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncls.Location = new System.Drawing.Point(483, 12);
            this.btncls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(116, 35);
            this.btncls.TabIndex = 181;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "TravelNotesDS";
            reportDataSource1.Value = this.tblTravelNtsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.TravelNotesRPT.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(10, 110);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(735, 830);
            this.reportViewer1.TabIndex = 176;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // tblTravelNtsTableAdapter
            // 
            this.tblTravelNtsTableAdapter.ClearBeforeFill = true;
            // 
            // PrintTravelNotes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(761, 1013);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBoxtbt);
            this.Name = "PrintTravelNotes";
            this.Text = "Print Travel Notes";
            this.Load += new System.EventHandler(this.PrintTravelNotes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblTravelNtsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet35)).EndInit();
            this.groupBoxtbt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxtbt;
        private Button btnext;
        private Button btncls;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet35 timeTableAppDataSet35;
        private BindingSource tblTravelNtsBindingSource;
        private TimeTableAppDataSet35TableAdapters.tblTravelNtsTableAdapter tblTravelNtsTableAdapter;
    }
}