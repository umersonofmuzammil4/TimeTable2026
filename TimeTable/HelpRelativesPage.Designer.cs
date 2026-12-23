namespace TimeTable
{
    partial class HelpRelativesPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HelpRelativesPage));
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pibprt = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.SerialNumberDB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DepartmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EducationSystem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProgramOrCourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SemesterOrTerm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AvailableTimesAndDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblClassDnBBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet131 = new TimeTable.TimeTableAppDataSet131();
            this.tblClassDnBBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet93 = new TimeTable.TimeTableAppDataSet93();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tblClassDnBTableAdapter = new TimeTable.TimeTableAppDataSet93TableAdapters.tblClassDnBTableAdapter();
            this.timeTableAppDataSet130 = new TimeTable.TimeTableAppDataSet130();
            this.tblClassDnBBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.tblClassDnBTableAdapter1 = new TimeTable.TimeTableAppDataSet130TableAdapters.tblClassDnBTableAdapter();
            this.tblClassDnBTableAdapter2 = new TimeTable.TimeTableAppDataSet131TableAdapters.tblClassDnBTableAdapter();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet131)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet93)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet130)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource1)).BeginInit();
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
            this.groupBoxprt.Size = new System.Drawing.Size(1858, 75);
            this.groupBoxprt.TabIndex = 5;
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
            this.btncls.Click += new System.EventHandler(this.btncls_Click_1);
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
            this.groupBox1.Location = new System.Drawing.Point(12, 99);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1858, 888);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Class Schedule Information";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DodgerBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SerialNumberDB,
            this.DepartmentName,
            this.EducationSystem,
            this.ProgramOrCourse,
            this.SemesterOrTerm,
            this.AvailableTimesAndDays});
            this.dataGridView1.DataSource = this.tblClassDnBBindingSource2;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1852, 863);
            this.dataGridView1.TabIndex = 0;
            // 
            // SerialNumberDB
            // 
            this.SerialNumberDB.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.SerialNumberDB.DataPropertyName = "SerialNumberDB";
            this.SerialNumberDB.HeaderText = "Serial Number";
            this.SerialNumberDB.MinimumWidth = 6;
            this.SerialNumberDB.Name = "SerialNumberDB";
            this.SerialNumberDB.ReadOnly = true;
            this.SerialNumberDB.Width = 80;
            // 
            // DepartmentName
            // 
            this.DepartmentName.DataPropertyName = "DepartmentName";
            this.DepartmentName.HeaderText = "Department Name";
            this.DepartmentName.MinimumWidth = 6;
            this.DepartmentName.Name = "DepartmentName";
            this.DepartmentName.Width = 200;
            // 
            // EducationSystem
            // 
            this.EducationSystem.DataPropertyName = "EducationSystem";
            this.EducationSystem.HeaderText = "Education System";
            this.EducationSystem.MinimumWidth = 6;
            this.EducationSystem.Name = "EducationSystem";
            this.EducationSystem.Width = 125;
            // 
            // ProgramOrCourse
            // 
            this.ProgramOrCourse.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ProgramOrCourse.DataPropertyName = "ProgramOrCourse";
            this.ProgramOrCourse.HeaderText = "Program / Course";
            this.ProgramOrCourse.MinimumWidth = 6;
            this.ProgramOrCourse.Name = "ProgramOrCourse";
            this.ProgramOrCourse.Width = 200;
            // 
            // SemesterOrTerm
            // 
            this.SemesterOrTerm.DataPropertyName = "SemesterOrTerm";
            this.SemesterOrTerm.HeaderText = "Semester / Term";
            this.SemesterOrTerm.MinimumWidth = 6;
            this.SemesterOrTerm.Name = "SemesterOrTerm";
            this.SemesterOrTerm.Width = 125;
            // 
            // AvailableTimesAndDays
            // 
            this.AvailableTimesAndDays.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.AvailableTimesAndDays.DataPropertyName = "AvailableTimesAndDays";
            this.AvailableTimesAndDays.HeaderText = "Available Times And Days";
            this.AvailableTimesAndDays.MinimumWidth = 6;
            this.AvailableTimesAndDays.Name = "AvailableTimesAndDays";
            // 
            // tblClassDnBBindingSource2
            // 
            this.tblClassDnBBindingSource2.DataMember = "tblClassDnB";
            this.tblClassDnBBindingSource2.DataSource = this.timeTableAppDataSet131;
            // 
            // timeTableAppDataSet131
            // 
            this.timeTableAppDataSet131.DataSetName = "TimeTableAppDataSet131";
            this.timeTableAppDataSet131.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblClassDnBBindingSource
            // 
            this.tblClassDnBBindingSource.DataMember = "tblClassDnB";
            this.tblClassDnBBindingSource.DataSource = this.timeTableAppDataSet93;
            // 
            // timeTableAppDataSet93
            // 
            this.timeTableAppDataSet93.DataSetName = "TimeTableAppDataSet93";
            this.timeTableAppDataSet93.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblClassDnBTableAdapter
            // 
            this.tblClassDnBTableAdapter.ClearBeforeFill = true;
            // 
            // timeTableAppDataSet130
            // 
            this.timeTableAppDataSet130.DataSetName = "TimeTableAppDataSet130";
            this.timeTableAppDataSet130.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblClassDnBBindingSource1
            // 
            this.tblClassDnBBindingSource1.DataMember = "tblClassDnB";
            this.tblClassDnBBindingSource1.DataSource = this.timeTableAppDataSet130;
            // 
            // tblClassDnBTableAdapter1
            // 
            this.tblClassDnBTableAdapter1.ClearBeforeFill = true;
            // 
            // tblClassDnBTableAdapter2
            // 
            this.tblClassDnBTableAdapter2.ClearBeforeFill = true;
            // 
            // HelpRelativesPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1882, 1013);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBoxprt);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "HelpRelativesPage";
            this.Text = "View Course Details";
            this.Load += new System.EventHandler(this.HelpRelativesPage_Load);
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet131)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet93)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet130)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblClassDnBBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pibprt;
        private GroupBox groupBox1;
        private BackgroundWorker backgroundWorker1;
        private TimeTableAppDataSet93 timeTableAppDataSet93;
        private BindingSource tblClassDnBBindingSource;
        private TimeTableAppDataSet93TableAdapters.tblClassDnBTableAdapter tblClassDnBTableAdapter;
        private TimeTableAppDataSet130 timeTableAppDataSet130;
        private BindingSource tblClassDnBBindingSource1;
        private TimeTableAppDataSet130TableAdapters.tblClassDnBTableAdapter tblClassDnBTableAdapter1;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet131 timeTableAppDataSet131;
        private BindingSource tblClassDnBBindingSource2;
        private TimeTableAppDataSet131TableAdapters.tblClassDnBTableAdapter tblClassDnBTableAdapter2;
        private DataGridViewTextBoxColumn SerialNumberDB;
        private DataGridViewTextBoxColumn DepartmentName;
        private DataGridViewTextBoxColumn EducationSystem;
        private DataGridViewTextBoxColumn ProgramOrCourse;
        private DataGridViewTextBoxColumn SemesterOrTerm;
        private DataGridViewTextBoxColumn AvailableTimesAndDays;
    }
}