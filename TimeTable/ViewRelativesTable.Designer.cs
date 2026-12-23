namespace TimeTable
{
    partial class ViewRelativesTable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewRelativesTable));
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pibprt = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.schoolNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.classDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.periodDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mondayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tuesdayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wednesdayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.thursdayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fridayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.saturdayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sundayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblStudentsBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet88 = new TimeTable.TimeTableAppDataSet88();
            this.tblStudentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet87 = new TimeTable.TimeTableAppDataSet87();
            this.tblRelativesAndInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet42 = new TimeTable.TimeTableAppDataSet42();
            this.tblRelativesAndInfoTableAdapter = new TimeTable.TimeTableAppDataSet42TableAdapters.tblRelativesAndInfoTableAdapter();
            this.tblStudentsTableAdapter = new TimeTable.TimeTableAppDataSet87TableAdapters.tblStudentsTableAdapter();
            this.tblStudentsTableAdapter1 = new TimeTable.TimeTableAppDataSet88TableAdapters.tblStudentsTableAdapter();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet88)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet87)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblRelativesAndInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet42)).BeginInit();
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
            this.groupBoxprt.Size = new System.Drawing.Size(1862, 75);
            this.groupBoxprt.TabIndex = 4;
            this.groupBoxprt.TabStop = false;
            this.groupBoxprt.Enter += new System.EventHandler(this.groupBoxprt_Enter);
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
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(17, 94);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1851, 586);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Class Time Table";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DodgerBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.serialNumberDataGridViewTextBoxColumn,
            this.schoolNameDataGridViewTextBoxColumn,
            this.classDataGridViewTextBoxColumn,
            this.periodDataGridViewTextBoxColumn,
            this.mondayDataGridViewTextBoxColumn,
            this.tuesdayDataGridViewTextBoxColumn,
            this.wednesdayDataGridViewTextBoxColumn,
            this.thursdayDataGridViewTextBoxColumn,
            this.fridayDataGridViewTextBoxColumn,
            this.saturdayDataGridViewTextBoxColumn,
            this.sundayDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblStudentsBindingSource1;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1845, 561);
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
            // schoolNameDataGridViewTextBoxColumn
            // 
            this.schoolNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.schoolNameDataGridViewTextBoxColumn.DataPropertyName = "SchoolName";
            this.schoolNameDataGridViewTextBoxColumn.HeaderText = "School Name";
            this.schoolNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.schoolNameDataGridViewTextBoxColumn.Name = "schoolNameDataGridViewTextBoxColumn";
            this.schoolNameDataGridViewTextBoxColumn.Width = 200;
            // 
            // classDataGridViewTextBoxColumn
            // 
            this.classDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.classDataGridViewTextBoxColumn.DataPropertyName = "Class";
            this.classDataGridViewTextBoxColumn.HeaderText = "Class";
            this.classDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.classDataGridViewTextBoxColumn.Name = "classDataGridViewTextBoxColumn";
            this.classDataGridViewTextBoxColumn.Width = 90;
            // 
            // periodDataGridViewTextBoxColumn
            // 
            this.periodDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.periodDataGridViewTextBoxColumn.DataPropertyName = "Period";
            this.periodDataGridViewTextBoxColumn.HeaderText = "Period";
            this.periodDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.periodDataGridViewTextBoxColumn.Name = "periodDataGridViewTextBoxColumn";
            this.periodDataGridViewTextBoxColumn.Width = 125;
            // 
            // mondayDataGridViewTextBoxColumn
            // 
            this.mondayDataGridViewTextBoxColumn.DataPropertyName = "Monday";
            this.mondayDataGridViewTextBoxColumn.HeaderText = "Monday";
            this.mondayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.mondayDataGridViewTextBoxColumn.Name = "mondayDataGridViewTextBoxColumn";
            // 
            // tuesdayDataGridViewTextBoxColumn
            // 
            this.tuesdayDataGridViewTextBoxColumn.DataPropertyName = "Tuesday";
            this.tuesdayDataGridViewTextBoxColumn.HeaderText = "Tuesday";
            this.tuesdayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tuesdayDataGridViewTextBoxColumn.Name = "tuesdayDataGridViewTextBoxColumn";
            // 
            // wednesdayDataGridViewTextBoxColumn
            // 
            this.wednesdayDataGridViewTextBoxColumn.DataPropertyName = "Wednesday";
            this.wednesdayDataGridViewTextBoxColumn.HeaderText = "Wednesday";
            this.wednesdayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.wednesdayDataGridViewTextBoxColumn.Name = "wednesdayDataGridViewTextBoxColumn";
            // 
            // thursdayDataGridViewTextBoxColumn
            // 
            this.thursdayDataGridViewTextBoxColumn.DataPropertyName = "Thursday";
            this.thursdayDataGridViewTextBoxColumn.HeaderText = "Thursday";
            this.thursdayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.thursdayDataGridViewTextBoxColumn.Name = "thursdayDataGridViewTextBoxColumn";
            // 
            // fridayDataGridViewTextBoxColumn
            // 
            this.fridayDataGridViewTextBoxColumn.DataPropertyName = "Friday";
            this.fridayDataGridViewTextBoxColumn.HeaderText = "Friday";
            this.fridayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.fridayDataGridViewTextBoxColumn.Name = "fridayDataGridViewTextBoxColumn";
            // 
            // saturdayDataGridViewTextBoxColumn
            // 
            this.saturdayDataGridViewTextBoxColumn.DataPropertyName = "Saturday";
            this.saturdayDataGridViewTextBoxColumn.HeaderText = "Saturday";
            this.saturdayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.saturdayDataGridViewTextBoxColumn.Name = "saturdayDataGridViewTextBoxColumn";
            // 
            // sundayDataGridViewTextBoxColumn
            // 
            this.sundayDataGridViewTextBoxColumn.DataPropertyName = "Sunday";
            this.sundayDataGridViewTextBoxColumn.HeaderText = "Sunday";
            this.sundayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sundayDataGridViewTextBoxColumn.Name = "sundayDataGridViewTextBoxColumn";
            // 
            // tblStudentsBindingSource1
            // 
            this.tblStudentsBindingSource1.DataMember = "tblStudents";
            this.tblStudentsBindingSource1.DataSource = this.timeTableAppDataSet88;
            // 
            // timeTableAppDataSet88
            // 
            this.timeTableAppDataSet88.DataSetName = "TimeTableAppDataSet88";
            this.timeTableAppDataSet88.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblStudentsBindingSource
            // 
            this.tblStudentsBindingSource.DataMember = "tblStudents";
            this.tblStudentsBindingSource.DataSource = this.timeTableAppDataSet87;
            // 
            // timeTableAppDataSet87
            // 
            this.timeTableAppDataSet87.DataSetName = "TimeTableAppDataSet87";
            this.timeTableAppDataSet87.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblRelativesAndInfoBindingSource
            // 
            this.tblRelativesAndInfoBindingSource.DataMember = "tblRelativesAndInfo";
            this.tblRelativesAndInfoBindingSource.DataSource = this.timeTableAppDataSet42;
            // 
            // timeTableAppDataSet42
            // 
            this.timeTableAppDataSet42.DataSetName = "TimeTableAppDataSet42";
            this.timeTableAppDataSet42.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblRelativesAndInfoTableAdapter
            // 
            this.tblRelativesAndInfoTableAdapter.ClearBeforeFill = true;
            // 
            // tblStudentsTableAdapter
            // 
            this.tblStudentsTableAdapter.ClearBeforeFill = true;
            // 
            // tblStudentsTableAdapter1
            // 
            this.tblStudentsTableAdapter1.ClearBeforeFill = true;
            // 
            // ViewRelativesTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1882, 1013);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBoxprt);
            this.Name = "ViewRelativesTable";
            this.Text = "View Class Table";
            this.Load += new System.EventHandler(this.ViewRelativesTable_Load);
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet88)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet87)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblRelativesAndInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet42)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pibprt;
        private GroupBox groupBox1;
        private TimeTableAppDataSet42 timeTableAppDataSet42;
        private BindingSource tblRelativesAndInfoBindingSource;
        private TimeTableAppDataSet42TableAdapters.tblRelativesAndInfoTableAdapter tblRelativesAndInfoTableAdapter;
        private TimeTableAppDataSet87 timeTableAppDataSet87;
        private BindingSource tblStudentsBindingSource;
        private TimeTableAppDataSet87TableAdapters.tblStudentsTableAdapter tblStudentsTableAdapter;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet88 timeTableAppDataSet88;
        private BindingSource tblStudentsBindingSource1;
        private TimeTableAppDataSet88TableAdapters.tblStudentsTableAdapter tblStudentsTableAdapter1;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn schoolNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn classDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn periodDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mondayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tuesdayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn wednesdayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn thursdayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fridayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn saturdayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sundayDataGridViewTextBoxColumn;
    }
}