namespace TimeTable
{
    partial class ChildrenTimeTable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChildrenTimeTable));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.childrenNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goalOrPurposeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mondayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tuesdayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wednesdayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.thursdayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fridayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.saturdayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sundayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblChildrensBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet46 = new TimeTable.TimeTableAppDataSet46();
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pibprt = new System.Windows.Forms.PictureBox();
            this.tblChildrensTableAdapter = new TimeTable.TimeTableAppDataSet46TableAdapters.tblChildrensTableAdapter();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblChildrensBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet46)).BeginInit();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(17, 94);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1851, 586);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Children\'s Table";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.GreenYellow;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.serialNumberDataGridViewTextBoxColumn,
            this.childrenNameDataGridViewTextBoxColumn,
            this.goalOrPurposeDataGridViewTextBoxColumn,
            this.timeDataGridViewTextBoxColumn,
            this.mondayDataGridViewTextBoxColumn,
            this.tuesdayDataGridViewTextBoxColumn,
            this.wednesdayDataGridViewTextBoxColumn,
            this.thursdayDataGridViewTextBoxColumn,
            this.fridayDataGridViewTextBoxColumn,
            this.saturdayDataGridViewTextBoxColumn,
            this.sundayDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblChildrensBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1845, 561);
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
            // childrenNameDataGridViewTextBoxColumn
            // 
            this.childrenNameDataGridViewTextBoxColumn.DataPropertyName = "ChildrenName";
            this.childrenNameDataGridViewTextBoxColumn.HeaderText = "Children Name";
            this.childrenNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.childrenNameDataGridViewTextBoxColumn.Name = "childrenNameDataGridViewTextBoxColumn";
            // 
            // goalOrPurposeDataGridViewTextBoxColumn
            // 
            this.goalOrPurposeDataGridViewTextBoxColumn.DataPropertyName = "GoalOrPurpose";
            this.goalOrPurposeDataGridViewTextBoxColumn.HeaderText = "Goal / Purpose";
            this.goalOrPurposeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.goalOrPurposeDataGridViewTextBoxColumn.Name = "goalOrPurposeDataGridViewTextBoxColumn";
            // 
            // timeDataGridViewTextBoxColumn
            // 
            this.timeDataGridViewTextBoxColumn.DataPropertyName = "Time";
            this.timeDataGridViewTextBoxColumn.HeaderText = "Time";
            this.timeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.timeDataGridViewTextBoxColumn.Name = "timeDataGridViewTextBoxColumn";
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
            // tblChildrensBindingSource
            // 
            this.tblChildrensBindingSource.DataMember = "tblChildrens";
            this.tblChildrensBindingSource.DataSource = this.timeTableAppDataSet46;
            // 
            // timeTableAppDataSet46
            // 
            this.timeTableAppDataSet46.DataSetName = "TimeTableAppDataSet46";
            this.timeTableAppDataSet46.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.GreenYellow;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Controls.Add(this.pibprt);
            this.groupBoxprt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(1862, 75);
            this.groupBoxprt.TabIndex = 5;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1740, 11);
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
            this.btncls.Location = new System.Drawing.Point(1600, 11);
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
            // tblChildrensTableAdapter
            // 
            this.tblChildrensTableAdapter.ClearBeforeFill = true;
            // 
            // ChildrenTimeTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1902, 826);
            this.Controls.Add(this.groupBoxprt);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ChildrenTimeTable";
            this.Text = "View Children\'s Time Table";
            this.Load += new System.EventHandler(this.ChildrenTimeTable_Load_1);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblChildrensBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet46)).EndInit();
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pibprt;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet46 timeTableAppDataSet46;
        private BindingSource tblChildrensBindingSource;
        private TimeTableAppDataSet46TableAdapters.tblChildrensTableAdapter tblChildrensTableAdapter;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn childrenNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn goalOrPurposeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn timeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mondayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tuesdayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn wednesdayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn thursdayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fridayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn saturdayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sundayDataGridViewTextBoxColumn;
    }
}