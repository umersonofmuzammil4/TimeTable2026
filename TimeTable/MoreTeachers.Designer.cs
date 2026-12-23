namespace TimeTable
{
    partial class MoreTeachers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MoreTeachers));
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pibprt = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.departmentNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.academicLevelDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalClassesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalTeachersDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.upcomingEventDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noticeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblPrincipleBInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet102 = new TimeTable.TimeTableAppDataSet102();
            this.tblPrincipleBInfoTableAdapter = new TimeTable.TimeTableAppDataSet102TableAdapters.tblPrincipleBInfoTableAdapter();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrincipleBInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet102)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Controls.Add(this.pibprt);
            this.groupBoxprt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(1863, 75);
            this.groupBoxprt.TabIndex = 6;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1735, 11);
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
            this.btncls.Location = new System.Drawing.Point(1595, 11);
            this.btncls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(111, 35);
            this.btncls.TabIndex = 130;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click);
            // 
            // pibprt
            // 
            this.pibprt.Image = ((System.Drawing.Image)(resources.GetObject("pibprt.Image")));
            this.pibprt.Location = new System.Drawing.Point(11, 11);
            this.pibprt.Name = "pibprt";
            this.pibprt.Size = new System.Drawing.Size(87, 58);
            this.pibprt.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pibprt.TabIndex = 0;
            this.pibprt.TabStop = false;
            this.pibprt.Click += new System.EventHandler(this.pibprt_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 90);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1858, 586);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Department Overview & Notices";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DodgerBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.serialNumberDataGridViewTextBoxColumn,
            this.departmentNameDataGridViewTextBoxColumn,
            this.academicLevelDataGridViewTextBoxColumn,
            this.totalClassesDataGridViewTextBoxColumn,
            this.totalTeachersDataGridViewTextBoxColumn,
            this.upcomingEventDataGridViewTextBoxColumn,
            this.noticeDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblPrincipleBInfoBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1852, 561);
            this.dataGridView1.TabIndex = 0;
            // 
            // serialNumberDataGridViewTextBoxColumn
            // 
            this.serialNumberDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.serialNumberDataGridViewTextBoxColumn.DataPropertyName = "SerialNumber";
            this.serialNumberDataGridViewTextBoxColumn.HeaderText = "Serial Number";
            this.serialNumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.serialNumberDataGridViewTextBoxColumn.Name = "serialNumberDataGridViewTextBoxColumn";
            this.serialNumberDataGridViewTextBoxColumn.ReadOnly = true;
            this.serialNumberDataGridViewTextBoxColumn.Width = 80;
            // 
            // departmentNameDataGridViewTextBoxColumn
            // 
            this.departmentNameDataGridViewTextBoxColumn.DataPropertyName = "DepartmentName";
            this.departmentNameDataGridViewTextBoxColumn.HeaderText = "Department Name";
            this.departmentNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.departmentNameDataGridViewTextBoxColumn.Name = "departmentNameDataGridViewTextBoxColumn";
            // 
            // academicLevelDataGridViewTextBoxColumn
            // 
            this.academicLevelDataGridViewTextBoxColumn.DataPropertyName = "AcademicLevel";
            this.academicLevelDataGridViewTextBoxColumn.HeaderText = "Academic Level";
            this.academicLevelDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.academicLevelDataGridViewTextBoxColumn.Name = "academicLevelDataGridViewTextBoxColumn";
            // 
            // totalClassesDataGridViewTextBoxColumn
            // 
            this.totalClassesDataGridViewTextBoxColumn.DataPropertyName = "TotalClasses";
            this.totalClassesDataGridViewTextBoxColumn.HeaderText = "Total Classes";
            this.totalClassesDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalClassesDataGridViewTextBoxColumn.Name = "totalClassesDataGridViewTextBoxColumn";
            // 
            // totalTeachersDataGridViewTextBoxColumn
            // 
            this.totalTeachersDataGridViewTextBoxColumn.DataPropertyName = "TotalTeachers";
            this.totalTeachersDataGridViewTextBoxColumn.HeaderText = "Total Teachers";
            this.totalTeachersDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalTeachersDataGridViewTextBoxColumn.Name = "totalTeachersDataGridViewTextBoxColumn";
            // 
            // upcomingEventDataGridViewTextBoxColumn
            // 
            this.upcomingEventDataGridViewTextBoxColumn.DataPropertyName = "UpcomingEvent";
            this.upcomingEventDataGridViewTextBoxColumn.HeaderText = "Upcoming Event";
            this.upcomingEventDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.upcomingEventDataGridViewTextBoxColumn.Name = "upcomingEventDataGridViewTextBoxColumn";
            // 
            // noticeDataGridViewTextBoxColumn
            // 
            this.noticeDataGridViewTextBoxColumn.DataPropertyName = "Notice";
            this.noticeDataGridViewTextBoxColumn.HeaderText = "Notice";
            this.noticeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.noticeDataGridViewTextBoxColumn.Name = "noticeDataGridViewTextBoxColumn";
            // 
            // tblPrincipleBInfoBindingSource
            // 
            this.tblPrincipleBInfoBindingSource.DataMember = "tblPrincipleBInfo";
            this.tblPrincipleBInfoBindingSource.DataSource = this.timeTableAppDataSet102;
            // 
            // timeTableAppDataSet102
            // 
            this.timeTableAppDataSet102.DataSetName = "TimeTableAppDataSet102";
            this.timeTableAppDataSet102.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblPrincipleBInfoTableAdapter
            // 
            this.tblPrincipleBInfoTableAdapter.ClearBeforeFill = true;
            // 
            // MoreTeachers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1882, 1013);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBoxprt);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MoreTeachers";
            this.Text = "View Department Overview & Notices ";
            this.Load += new System.EventHandler(this.MoreTeachers_Load);
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrincipleBInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet102)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pibprt;
        private GroupBox groupBox1;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet102 timeTableAppDataSet102;
        private BindingSource tblPrincipleBInfoBindingSource;
        private TimeTableAppDataSet102TableAdapters.tblPrincipleBInfoTableAdapter tblPrincipleBInfoTableAdapter;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn departmentNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn academicLevelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalClassesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalTeachersDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn upcomingEventDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn noticeDataGridViewTextBoxColumn;
    }
}