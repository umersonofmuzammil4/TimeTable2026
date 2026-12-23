namespace TimeTable
{
    partial class LifeOfChildren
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LifeOfChildren));
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pibprt = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.institutionNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.locationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalTeachersDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalStudntsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalWorkersDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalDepartmentsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalClassDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalCoursesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalRevenueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblOwnerTotalDtlBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet113 = new TimeTable.TimeTableAppDataSet113();
            this.tblOwnerTotalDtlTableAdapter = new TimeTable.TimeTableAppDataSet113TableAdapters.tblOwnerTotalDtlTableAdapter();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerTotalDtlBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet113)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Controls.Add(this.pibprt);
            this.groupBoxprt.Location = new System.Drawing.Point(11, 12);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(1509, 75);
            this.groupBoxprt.TabIndex = 7;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1391, 10);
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
            this.btncls.Location = new System.Drawing.Point(1269, 10);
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
            this.groupBox1.Location = new System.Drawing.Point(16, 97);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1504, 586);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Institution Summary";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DodgerBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.serialNumberDataGridViewTextBoxColumn,
            this.institutionNameDataGridViewTextBoxColumn,
            this.locationDataGridViewTextBoxColumn,
            this.totalTeachersDataGridViewTextBoxColumn,
            this.totalStudntsDataGridViewTextBoxColumn,
            this.totalWorkersDataGridViewTextBoxColumn,
            this.totalDepartmentsDataGridViewTextBoxColumn,
            this.totalClassDataGridViewTextBoxColumn,
            this.totalCoursesDataGridViewTextBoxColumn,
            this.totalRevenueDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblOwnerTotalDtlBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1498, 561);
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
            // institutionNameDataGridViewTextBoxColumn
            // 
            this.institutionNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.institutionNameDataGridViewTextBoxColumn.DataPropertyName = "InstitutionName";
            this.institutionNameDataGridViewTextBoxColumn.HeaderText = "Institution Name";
            this.institutionNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.institutionNameDataGridViewTextBoxColumn.Name = "institutionNameDataGridViewTextBoxColumn";
            this.institutionNameDataGridViewTextBoxColumn.Width = 200;
            // 
            // locationDataGridViewTextBoxColumn
            // 
            this.locationDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.locationDataGridViewTextBoxColumn.DataPropertyName = "Location";
            this.locationDataGridViewTextBoxColumn.HeaderText = "Location";
            this.locationDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.locationDataGridViewTextBoxColumn.Name = "locationDataGridViewTextBoxColumn";
            this.locationDataGridViewTextBoxColumn.Width = 200;
            // 
            // totalTeachersDataGridViewTextBoxColumn
            // 
            this.totalTeachersDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.totalTeachersDataGridViewTextBoxColumn.DataPropertyName = "TotalTeachers";
            this.totalTeachersDataGridViewTextBoxColumn.HeaderText = "Total Teachers";
            this.totalTeachersDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalTeachersDataGridViewTextBoxColumn.Name = "totalTeachersDataGridViewTextBoxColumn";
            this.totalTeachersDataGridViewTextBoxColumn.Width = 125;
            // 
            // totalStudntsDataGridViewTextBoxColumn
            // 
            this.totalStudntsDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.totalStudntsDataGridViewTextBoxColumn.DataPropertyName = "TotalStudnts";
            this.totalStudntsDataGridViewTextBoxColumn.HeaderText = "Total Students";
            this.totalStudntsDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalStudntsDataGridViewTextBoxColumn.Name = "totalStudntsDataGridViewTextBoxColumn";
            this.totalStudntsDataGridViewTextBoxColumn.Width = 125;
            // 
            // totalWorkersDataGridViewTextBoxColumn
            // 
            this.totalWorkersDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.totalWorkersDataGridViewTextBoxColumn.DataPropertyName = "TotalWorkers";
            this.totalWorkersDataGridViewTextBoxColumn.HeaderText = "Total Workers";
            this.totalWorkersDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalWorkersDataGridViewTextBoxColumn.Name = "totalWorkersDataGridViewTextBoxColumn";
            this.totalWorkersDataGridViewTextBoxColumn.Width = 125;
            // 
            // totalDepartmentsDataGridViewTextBoxColumn
            // 
            this.totalDepartmentsDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.totalDepartmentsDataGridViewTextBoxColumn.DataPropertyName = "TotalDepartments";
            this.totalDepartmentsDataGridViewTextBoxColumn.HeaderText = "Total Departments";
            this.totalDepartmentsDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalDepartmentsDataGridViewTextBoxColumn.Name = "totalDepartmentsDataGridViewTextBoxColumn";
            this.totalDepartmentsDataGridViewTextBoxColumn.Width = 120;
            // 
            // totalClassDataGridViewTextBoxColumn
            // 
            this.totalClassDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.totalClassDataGridViewTextBoxColumn.DataPropertyName = "TotalClass";
            this.totalClassDataGridViewTextBoxColumn.HeaderText = "Total Classes";
            this.totalClassDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalClassDataGridViewTextBoxColumn.Name = "totalClassDataGridViewTextBoxColumn";
            this.totalClassDataGridViewTextBoxColumn.Width = 125;
            // 
            // totalCoursesDataGridViewTextBoxColumn
            // 
            this.totalCoursesDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.totalCoursesDataGridViewTextBoxColumn.DataPropertyName = "TotalCourses";
            this.totalCoursesDataGridViewTextBoxColumn.HeaderText = "Total Courses";
            this.totalCoursesDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalCoursesDataGridViewTextBoxColumn.Name = "totalCoursesDataGridViewTextBoxColumn";
            this.totalCoursesDataGridViewTextBoxColumn.Width = 125;
            // 
            // totalRevenueDataGridViewTextBoxColumn
            // 
            this.totalRevenueDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.totalRevenueDataGridViewTextBoxColumn.DataPropertyName = "TotalRevenue";
            this.totalRevenueDataGridViewTextBoxColumn.HeaderText = "Total Revenue";
            this.totalRevenueDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalRevenueDataGridViewTextBoxColumn.Name = "totalRevenueDataGridViewTextBoxColumn";
            // 
            // tblOwnerTotalDtlBindingSource
            // 
            this.tblOwnerTotalDtlBindingSource.DataMember = "tblOwnerTotalDtl";
            this.tblOwnerTotalDtlBindingSource.DataSource = this.timeTableAppDataSet113;
            // 
            // timeTableAppDataSet113
            // 
            this.timeTableAppDataSet113.DataSetName = "TimeTableAppDataSet113";
            this.timeTableAppDataSet113.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblOwnerTotalDtlTableAdapter
            // 
            this.tblOwnerTotalDtlTableAdapter.ClearBeforeFill = true;
            // 
            // LifeOfChildren
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1532, 711);
            this.Controls.Add(this.groupBoxprt);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "LifeOfChildren";
            this.Text = "View Institution Summary";
            this.Load += new System.EventHandler(this.LifeOfChildren_Load);
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerTotalDtlBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet113)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pibprt;
        private GroupBox groupBox1;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet113 timeTableAppDataSet113;
        private BindingSource tblOwnerTotalDtlBindingSource;
        private TimeTableAppDataSet113TableAdapters.tblOwnerTotalDtlTableAdapter tblOwnerTotalDtlTableAdapter;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn institutionNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn locationDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalTeachersDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalStudntsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalWorkersDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalDepartmentsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalClassDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalCoursesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalRevenueDataGridViewTextBoxColumn;
    }
}