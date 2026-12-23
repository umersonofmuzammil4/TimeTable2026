namespace TimeTable
{
    partial class HelpTravelNotes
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
            this.tblClassDnBBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet132 = new TimeTable.TimeTableAppDataSet132();
            this.tblClassDnBBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet95 = new TimeTable.TimeTableAppDataSet95();
            this.groupBoxtbt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tblClassDnBTableAdapter = new TimeTable.TimeTableAppDataSet95TableAdapters.tblClassDnBTableAdapter();
            this.tblClassDnBTableAdapter1 = new TimeTable.TimeTableAppDataSet132TableAdapters.tblClassDnBTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet132)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet95)).BeginInit();
            this.groupBoxtbt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblClassDnBBindingSource1
            // 
            this.tblClassDnBBindingSource1.DataMember = "tblClassDnB";
            this.tblClassDnBBindingSource1.DataSource = this.timeTableAppDataSet132;
            // 
            // timeTableAppDataSet132
            // 
            this.timeTableAppDataSet132.DataSetName = "TimeTableAppDataSet132";
            this.timeTableAppDataSet132.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblClassDnBBindingSource
            // 
            this.tblClassDnBBindingSource.DataMember = "tblClassDnB";
            this.tblClassDnBBindingSource.DataSource = this.timeTableAppDataSet95;
            // 
            // timeTableAppDataSet95
            // 
            this.timeTableAppDataSet95.DataSetName = "TimeTableAppDataSet95";
            this.timeTableAppDataSet95.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxtbt
            // 
            this.groupBoxtbt.BackColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxtbt.Controls.Add(this.btnext);
            this.groupBoxtbt.Controls.Add(this.btncls);
            this.groupBoxtbt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxtbt.Name = "groupBoxtbt";
            this.groupBoxtbt.Size = new System.Drawing.Size(1000, 75);
            this.groupBoxtbt.TabIndex = 174;
            this.groupBoxtbt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(877, 35);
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
            this.btncls.Location = new System.Drawing.Point(756, 35);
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
            reportDataSource1.Name = "ClassInfoDataSet";
            reportDataSource1.Value = this.tblClassDnBBindingSource1;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TimeTable.ClassInfoTableRPT.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 90);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1000, 899);
            this.reportViewer1.TabIndex = 175;
            // 
            // tblClassDnBTableAdapter
            // 
            this.tblClassDnBTableAdapter.ClearBeforeFill = true;
            // 
            // tblClassDnBTableAdapter1
            // 
            this.tblClassDnBTableAdapter1.ClearBeforeFill = true;
            // 
            // HelpTravelNotes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1020, 1013);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBoxtbt);
            this.Name = "HelpTravelNotes";
            this.Text = "Print Course Details ";
            this.Load += new System.EventHandler(this.HelpTravelNotes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet132)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet95)).EndInit();
            this.groupBoxtbt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxtbt;
        private Button btnext;
        private Button btncls;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TimeTableAppDataSet95 timeTableAppDataSet95;
        private BindingSource tblClassDnBBindingSource;
        private TimeTableAppDataSet95TableAdapters.tblClassDnBTableAdapter tblClassDnBTableAdapter;
        private TimeTableAppDataSet132 timeTableAppDataSet132;
        private BindingSource tblClassDnBBindingSource1;
        private TimeTableAppDataSet132TableAdapters.tblClassDnBTableAdapter tblClassDnBTableAdapter1;
    }
}