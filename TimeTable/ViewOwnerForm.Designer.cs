namespace TimeTable
{
    partial class ViewOwnerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewOwnerForm));
            this.groupBoxtbl = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.institutionNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacherNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacherDetailsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.workerNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.workerDetailsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.notesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblOwnerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet122 = new TimeTable.TimeTableAppDataSet122();
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pibprt = new System.Windows.Forms.PictureBox();
            this.tblOwnerTableAdapter = new TimeTable.TimeTableAppDataSet122TableAdapters.tblOwnerTableAdapter();
            this.groupBoxtbl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet122)).BeginInit();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxtbl
            // 
            this.groupBoxtbl.Controls.Add(this.dataGridView1);
            this.groupBoxtbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxtbl.Location = new System.Drawing.Point(17, 94);
            this.groupBoxtbl.Name = "groupBoxtbl";
            this.groupBoxtbl.Size = new System.Drawing.Size(1851, 891);
            this.groupBoxtbl.TabIndex = 7;
            this.groupBoxtbl.TabStop = false;
            this.groupBoxtbl.Text = "Institution Records";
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
            this.teacherNameDataGridViewTextBoxColumn,
            this.teacherDetailsDataGridViewTextBoxColumn,
            this.studentNameDataGridViewTextBoxColumn,
            this.workerNameDataGridViewTextBoxColumn,
            this.workerDetailsDataGridViewTextBoxColumn,
            this.notesDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblOwnerBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1845, 866);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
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
            // teacherNameDataGridViewTextBoxColumn
            // 
            this.teacherNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.teacherNameDataGridViewTextBoxColumn.DataPropertyName = "TeacherName";
            this.teacherNameDataGridViewTextBoxColumn.HeaderText = "Teacher Name";
            this.teacherNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.teacherNameDataGridViewTextBoxColumn.Name = "teacherNameDataGridViewTextBoxColumn";
            this.teacherNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // teacherDetailsDataGridViewTextBoxColumn
            // 
            this.teacherDetailsDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.teacherDetailsDataGridViewTextBoxColumn.DataPropertyName = "TeacherDetails";
            this.teacherDetailsDataGridViewTextBoxColumn.HeaderText = "Teacher Details";
            this.teacherDetailsDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.teacherDetailsDataGridViewTextBoxColumn.Name = "teacherDetailsDataGridViewTextBoxColumn";
            this.teacherDetailsDataGridViewTextBoxColumn.Width = 200;
            // 
            // studentNameDataGridViewTextBoxColumn
            // 
            this.studentNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.studentNameDataGridViewTextBoxColumn.DataPropertyName = "StudentName";
            this.studentNameDataGridViewTextBoxColumn.HeaderText = "Student Name";
            this.studentNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.studentNameDataGridViewTextBoxColumn.Name = "studentNameDataGridViewTextBoxColumn";
            this.studentNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // workerNameDataGridViewTextBoxColumn
            // 
            this.workerNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.workerNameDataGridViewTextBoxColumn.DataPropertyName = "WorkerName";
            this.workerNameDataGridViewTextBoxColumn.HeaderText = "Worker Name";
            this.workerNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.workerNameDataGridViewTextBoxColumn.Name = "workerNameDataGridViewTextBoxColumn";
            this.workerNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // workerDetailsDataGridViewTextBoxColumn
            // 
            this.workerDetailsDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.workerDetailsDataGridViewTextBoxColumn.DataPropertyName = "WorkerDetails";
            this.workerDetailsDataGridViewTextBoxColumn.HeaderText = "Worker Details";
            this.workerDetailsDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.workerDetailsDataGridViewTextBoxColumn.Name = "workerDetailsDataGridViewTextBoxColumn";
            this.workerDetailsDataGridViewTextBoxColumn.Width = 200;
            // 
            // notesDataGridViewTextBoxColumn
            // 
            this.notesDataGridViewTextBoxColumn.DataPropertyName = "Notes";
            this.notesDataGridViewTextBoxColumn.HeaderText = "Notes";
            this.notesDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.notesDataGridViewTextBoxColumn.Name = "notesDataGridViewTextBoxColumn";
            // 
            // tblOwnerBindingSource
            // 
            this.tblOwnerBindingSource.DataMember = "tblOwner";
            this.tblOwnerBindingSource.DataSource = this.timeTableAppDataSet122;
            // 
            // timeTableAppDataSet122
            // 
            this.timeTableAppDataSet122.DataSetName = "TimeTableAppDataSet122";
            this.timeTableAppDataSet122.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Controls.Add(this.pibprt);
            this.groupBoxprt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(1862, 75);
            this.groupBoxprt.TabIndex = 6;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1740, 6);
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
            this.btncls.Location = new System.Drawing.Point(1600, 6);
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
            this.pibprt.Location = new System.Drawing.Point(11, 9);
            this.pibprt.Name = "pibprt";
            this.pibprt.Size = new System.Drawing.Size(72, 62);
            this.pibprt.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pibprt.TabIndex = 0;
            this.pibprt.TabStop = false;
            this.pibprt.Click += new System.EventHandler(this.pibprt_Click);
            // 
            // tblOwnerTableAdapter
            // 
            this.tblOwnerTableAdapter.ClearBeforeFill = true;
            // 
            // ViewOwnerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1882, 1013);
            this.Controls.Add(this.groupBoxtbl);
            this.Controls.Add(this.groupBoxprt);
            this.Name = "ViewOwnerForm";
            this.Text = "View Institution Records";
            this.Load += new System.EventHandler(this.ViewOwnerForm_Load);
            this.groupBoxtbl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblOwnerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet122)).EndInit();
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxtbl;
        private DataGridView dataGridView1;
        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pibprt;
        private TimeTableAppDataSet122 timeTableAppDataSet122;
        private BindingSource tblOwnerBindingSource;
        private TimeTableAppDataSet122TableAdapters.tblOwnerTableAdapter tblOwnerTableAdapter;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn institutionNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn teacherNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn teacherDetailsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn studentNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn workerNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn workerDetailsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn notesDataGridViewTextBoxColumn;
    }
}