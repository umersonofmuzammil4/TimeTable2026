namespace TimeTable
{
    partial class ViewPrayerTable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewPrayerTable));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prayerTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeToGoForPrayerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameOfThePrayerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameOfTheDayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameOfTheMonthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.notesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblPrayerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet47 = new TimeTable.TimeTableAppDataSet47();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.myTableDataSet1 = new TimeTable.MyTableDataSet();
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pibprt = new System.Windows.Forms.PictureBox();
            this.tblPrayerTableAdapter = new TimeTable.TimeTableAppDataSet47TableAdapters.tblPrayerTableAdapter();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrayerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet47)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.myTableDataSet1)).BeginInit();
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
            this.groupBox1.Size = new System.Drawing.Size(1119, 586);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Prayer Time Table";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DeepSkyBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.serialNumberDataGridViewTextBoxColumn,
            this.timeDataGridViewTextBoxColumn,
            this.prayerTimeDataGridViewTextBoxColumn,
            this.timeToGoForPrayerDataGridViewTextBoxColumn,
            this.nameOfThePrayerDataGridViewTextBoxColumn,
            this.nameOfTheDayDataGridViewTextBoxColumn,
            this.nameOfTheMonthDataGridViewTextBoxColumn,
            this.notesDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblPrayerBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1113, 561);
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
            // timeDataGridViewTextBoxColumn
            // 
            this.timeDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.timeDataGridViewTextBoxColumn.DataPropertyName = "Time";
            this.timeDataGridViewTextBoxColumn.HeaderText = "Time";
            this.timeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.timeDataGridViewTextBoxColumn.Name = "timeDataGridViewTextBoxColumn";
            this.timeDataGridViewTextBoxColumn.Width = 60;
            // 
            // prayerTimeDataGridViewTextBoxColumn
            // 
            this.prayerTimeDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.prayerTimeDataGridViewTextBoxColumn.DataPropertyName = "PrayerTime";
            this.prayerTimeDataGridViewTextBoxColumn.HeaderText = "Prayer Time";
            this.prayerTimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.prayerTimeDataGridViewTextBoxColumn.Name = "prayerTimeDataGridViewTextBoxColumn";
            this.prayerTimeDataGridViewTextBoxColumn.Width = 125;
            // 
            // timeToGoForPrayerDataGridViewTextBoxColumn
            // 
            this.timeToGoForPrayerDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.timeToGoForPrayerDataGridViewTextBoxColumn.DataPropertyName = "TimeToGoForPrayer";
            this.timeToGoForPrayerDataGridViewTextBoxColumn.HeaderText = "Time To Go For Prayer";
            this.timeToGoForPrayerDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.timeToGoForPrayerDataGridViewTextBoxColumn.Name = "timeToGoForPrayerDataGridViewTextBoxColumn";
            this.timeToGoForPrayerDataGridViewTextBoxColumn.Width = 125;
            // 
            // nameOfThePrayerDataGridViewTextBoxColumn
            // 
            this.nameOfThePrayerDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.nameOfThePrayerDataGridViewTextBoxColumn.DataPropertyName = "NameOfThePrayer";
            this.nameOfThePrayerDataGridViewTextBoxColumn.HeaderText = "Name Of The Prayer";
            this.nameOfThePrayerDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameOfThePrayerDataGridViewTextBoxColumn.Name = "nameOfThePrayerDataGridViewTextBoxColumn";
            this.nameOfThePrayerDataGridViewTextBoxColumn.Width = 125;
            // 
            // nameOfTheDayDataGridViewTextBoxColumn
            // 
            this.nameOfTheDayDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.nameOfTheDayDataGridViewTextBoxColumn.DataPropertyName = "NameOfTheDay";
            this.nameOfTheDayDataGridViewTextBoxColumn.HeaderText = "Name Of The Day";
            this.nameOfTheDayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameOfTheDayDataGridViewTextBoxColumn.Name = "nameOfTheDayDataGridViewTextBoxColumn";
            this.nameOfTheDayDataGridViewTextBoxColumn.Width = 125;
            // 
            // nameOfTheMonthDataGridViewTextBoxColumn
            // 
            this.nameOfTheMonthDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.nameOfTheMonthDataGridViewTextBoxColumn.DataPropertyName = "NameOfTheMonth";
            this.nameOfTheMonthDataGridViewTextBoxColumn.HeaderText = "Name Of The Month";
            this.nameOfTheMonthDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameOfTheMonthDataGridViewTextBoxColumn.Name = "nameOfTheMonthDataGridViewTextBoxColumn";
            this.nameOfTheMonthDataGridViewTextBoxColumn.Width = 125;
            // 
            // notesDataGridViewTextBoxColumn
            // 
            this.notesDataGridViewTextBoxColumn.DataPropertyName = "Notes";
            this.notesDataGridViewTextBoxColumn.HeaderText = "Notes";
            this.notesDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.notesDataGridViewTextBoxColumn.Name = "notesDataGridViewTextBoxColumn";
            // 
            // tblPrayerBindingSource
            // 
            this.tblPrayerBindingSource.DataMember = "tblPrayer";
            this.tblPrayerBindingSource.DataSource = this.timeTableAppDataSet47;
            // 
            // timeTableAppDataSet47
            // 
            this.timeTableAppDataSet47.DataSetName = "TimeTableAppDataSet47";
            this.timeTableAppDataSet47.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // myTableDataSet1
            // 
            this.myTableDataSet1.DataSetName = "MyTableDataSet";
            this.myTableDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Controls.Add(this.pibprt);
            this.groupBoxprt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(1128, 75);
            this.groupBoxprt.TabIndex = 5;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1001, 11);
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
            this.btncls.Location = new System.Drawing.Point(879, 11);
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
            // tblPrayerTableAdapter
            // 
            this.tblPrayerTableAdapter.ClearBeforeFill = true;
            // 
            // ViewPrayerTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1152, 711);
            this.Controls.Add(this.groupBoxprt);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.Name = "ViewPrayerTable";
            this.Text = "View Prayer Table";
            this.Load += new System.EventHandler(this.ViewPrayerTable_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblPrayerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet47)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.myTableDataSet1)).EndInit();
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pibprt)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBox1;
        private BackgroundWorker backgroundWorker1;
        private MyTableDataSet myTableDataSet1;
        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pibprt;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet47 timeTableAppDataSet47;
        private BindingSource tblPrayerBindingSource;
        private TimeTableAppDataSet47TableAdapters.tblPrayerTableAdapter tblPrayerTableAdapter;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn timeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn prayerTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn timeToGoForPrayerDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameOfThePrayerDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameOfTheDayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameOfTheMonthDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn notesDataGridViewTextBoxColumn;
    }
}