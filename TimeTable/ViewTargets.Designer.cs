namespace TimeTable
{
    partial class ViewTargets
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewTargets));
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBoxtgt = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.targetOfTheDayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.targetOfTheWeekDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.targetOfTheMonthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.targetOfTheYearDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.notesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblMyTargetsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet33 = new TimeTable.TimeTableAppDataSet33();
            this.tblMyTargetsTableAdapter = new TimeTable.TimeTableAppDataSet33TableAdapters.tblMyTargetsTableAdapter();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBoxtgt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblMyTargetsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet33)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.White;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Controls.Add(this.pictureBox1);
            this.groupBoxprt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(1128, 75);
            this.groupBoxprt.TabIndex = 3;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1011, 11);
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
            this.btncls.Location = new System.Drawing.Point(871, 11);
            this.btncls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(111, 35);
            this.btncls.TabIndex = 130;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(11, 11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(87, 58);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // groupBoxtgt
            // 
            this.groupBoxtgt.Controls.Add(this.dataGridView1);
            this.groupBoxtgt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxtgt.Location = new System.Drawing.Point(17, 94);
            this.groupBoxtgt.Name = "groupBoxtgt";
            this.groupBoxtgt.Size = new System.Drawing.Size(1119, 586);
            this.groupBoxtgt.TabIndex = 4;
            this.groupBoxtgt.TabStop = false;
            this.groupBoxtgt.Text = "Targets";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.serialNumberDataGridViewTextBoxColumn,
            this.targetOfTheDayDataGridViewTextBoxColumn,
            this.targetOfTheWeekDataGridViewTextBoxColumn,
            this.targetOfTheMonthDataGridViewTextBoxColumn,
            this.targetOfTheYearDataGridViewTextBoxColumn,
            this.notesDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblMyTargetsBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1113, 561);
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
            // targetOfTheDayDataGridViewTextBoxColumn
            // 
            this.targetOfTheDayDataGridViewTextBoxColumn.DataPropertyName = "TargetOfTheDay";
            this.targetOfTheDayDataGridViewTextBoxColumn.HeaderText = "Target Of The Day";
            this.targetOfTheDayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.targetOfTheDayDataGridViewTextBoxColumn.Name = "targetOfTheDayDataGridViewTextBoxColumn";
            // 
            // targetOfTheWeekDataGridViewTextBoxColumn
            // 
            this.targetOfTheWeekDataGridViewTextBoxColumn.DataPropertyName = "TargetOfTheWeek";
            this.targetOfTheWeekDataGridViewTextBoxColumn.HeaderText = "Target Of The Week";
            this.targetOfTheWeekDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.targetOfTheWeekDataGridViewTextBoxColumn.Name = "targetOfTheWeekDataGridViewTextBoxColumn";
            // 
            // targetOfTheMonthDataGridViewTextBoxColumn
            // 
            this.targetOfTheMonthDataGridViewTextBoxColumn.DataPropertyName = "TargetOfTheMonth";
            this.targetOfTheMonthDataGridViewTextBoxColumn.HeaderText = "Target Of The Month";
            this.targetOfTheMonthDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.targetOfTheMonthDataGridViewTextBoxColumn.Name = "targetOfTheMonthDataGridViewTextBoxColumn";
            // 
            // targetOfTheYearDataGridViewTextBoxColumn
            // 
            this.targetOfTheYearDataGridViewTextBoxColumn.DataPropertyName = "TargetOfTheYear";
            this.targetOfTheYearDataGridViewTextBoxColumn.HeaderText = "Target Of The Year";
            this.targetOfTheYearDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.targetOfTheYearDataGridViewTextBoxColumn.Name = "targetOfTheYearDataGridViewTextBoxColumn";
            // 
            // notesDataGridViewTextBoxColumn
            // 
            this.notesDataGridViewTextBoxColumn.DataPropertyName = "Notes";
            this.notesDataGridViewTextBoxColumn.HeaderText = "Notes";
            this.notesDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.notesDataGridViewTextBoxColumn.Name = "notesDataGridViewTextBoxColumn";
            // 
            // tblMyTargetsBindingSource
            // 
            this.tblMyTargetsBindingSource.DataMember = "tblMyTargets";
            this.tblMyTargetsBindingSource.DataSource = this.timeTableAppDataSet33;
            // 
            // timeTableAppDataSet33
            // 
            this.timeTableAppDataSet33.DataSetName = "TimeTableAppDataSet33";
            this.timeTableAppDataSet33.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblMyTargetsTableAdapter
            // 
            this.tblMyTargetsTableAdapter.ClearBeforeFill = true;
            // 
            // ViewTargets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1152, 711);
            this.Controls.Add(this.groupBoxtgt);
            this.Controls.Add(this.groupBoxprt);
            this.Name = "ViewTargets";
            this.Text = "View Targets";
            this.Load += new System.EventHandler(this.ViewTargets_Load);
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBoxtgt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblMyTargetsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet33)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pictureBox1;
        private GroupBox groupBoxtgt;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet33 timeTableAppDataSet33;
        private BindingSource tblMyTargetsBindingSource;
        private TimeTableAppDataSet33TableAdapters.tblMyTargetsTableAdapter tblMyTargetsTableAdapter;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn targetOfTheDayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn targetOfTheWeekDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn targetOfTheMonthDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn targetOfTheYearDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn notesDataGridViewTextBoxColumn;
    }
}