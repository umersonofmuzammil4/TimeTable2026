namespace TimeTable
{
    partial class BusinessPlanning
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BusinessPlanning));
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBoxtbl = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dayDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.businessTitleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.partnerOrCustomerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.locationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.notesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.todaySummaryDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.upcomingRemindersDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblBusinessBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet69 = new TimeTable.TimeTableAppDataSet69();
            this.tblBusinessTableAdapter = new TimeTable.TimeTableAppDataSet69TableAdapters.tblBusinessTableAdapter();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBoxtbl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblBusinessBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet69)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.Turquoise;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Controls.Add(this.pictureBox1);
            this.groupBoxprt.Location = new System.Drawing.Point(12, 9);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Size = new System.Drawing.Size(1591, 75);
            this.groupBoxprt.TabIndex = 3;
            this.groupBoxprt.TabStop = false;
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1475, 10);
            this.btnext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnext.Name = "btnext";
            this.btnext.Size = new System.Drawing.Size(111, 35);
            this.btnext.TabIndex = 131;
            this.btnext.Text = "&Exit";
            this.btnext.UseVisualStyleBackColor = false;
            this.btnext.Click += new System.EventHandler(this.btnext_Click);
            // 
            // btncls
            // 
            this.btncls.BackColor = System.Drawing.Color.IndianRed;
            this.btncls.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncls.Location = new System.Drawing.Point(1335, 10);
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
            // groupBoxtbl
            // 
            this.groupBoxtbl.Controls.Add(this.dataGridView1);
            this.groupBoxtbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxtbl.Location = new System.Drawing.Point(17, 87);
            this.groupBoxtbl.Name = "groupBoxtbl";
            this.groupBoxtbl.Size = new System.Drawing.Size(1577, 735);
            this.groupBoxtbl.TabIndex = 2;
            this.groupBoxtbl.TabStop = false;
            this.groupBoxtbl.Text = "Business Schedule";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Turquoise;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.serialNumberDataGridViewTextBoxColumn,
            this.dateDataGridViewTextBoxColumn,
            this.timeDataGridViewTextBoxColumn,
            this.dayDataGridViewTextBoxColumn,
            this.businessTitleDataGridViewTextBoxColumn,
            this.partnerOrCustomerDataGridViewTextBoxColumn,
            this.locationDataGridViewTextBoxColumn,
            this.notesDataGridViewTextBoxColumn,
            this.todaySummaryDataGridViewTextBoxColumn,
            this.upcomingRemindersDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblBusinessBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1571, 710);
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
            // dateDataGridViewTextBoxColumn
            // 
            this.dateDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dateDataGridViewTextBoxColumn.DataPropertyName = "Date";
            this.dateDataGridViewTextBoxColumn.HeaderText = "Date";
            this.dateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dateDataGridViewTextBoxColumn.Name = "dateDataGridViewTextBoxColumn";
            this.dateDataGridViewTextBoxColumn.Width = 90;
            // 
            // timeDataGridViewTextBoxColumn
            // 
            this.timeDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.timeDataGridViewTextBoxColumn.DataPropertyName = "Time";
            this.timeDataGridViewTextBoxColumn.HeaderText = "Time";
            this.timeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.timeDataGridViewTextBoxColumn.Name = "timeDataGridViewTextBoxColumn";
            this.timeDataGridViewTextBoxColumn.Width = 70;
            // 
            // dayDataGridViewTextBoxColumn
            // 
            this.dayDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dayDataGridViewTextBoxColumn.DataPropertyName = "Day";
            this.dayDataGridViewTextBoxColumn.HeaderText = "Day";
            this.dayDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dayDataGridViewTextBoxColumn.Name = "dayDataGridViewTextBoxColumn";
            this.dayDataGridViewTextBoxColumn.Width = 60;
            // 
            // businessTitleDataGridViewTextBoxColumn
            // 
            this.businessTitleDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.businessTitleDataGridViewTextBoxColumn.DataPropertyName = "BusinessTitle";
            this.businessTitleDataGridViewTextBoxColumn.HeaderText = "Business Title";
            this.businessTitleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.businessTitleDataGridViewTextBoxColumn.Name = "businessTitleDataGridViewTextBoxColumn";
            this.businessTitleDataGridViewTextBoxColumn.Width = 210;
            // 
            // partnerOrCustomerDataGridViewTextBoxColumn
            // 
            this.partnerOrCustomerDataGridViewTextBoxColumn.DataPropertyName = "PartnerOrCustomer";
            this.partnerOrCustomerDataGridViewTextBoxColumn.HeaderText = "Partner / Customer";
            this.partnerOrCustomerDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.partnerOrCustomerDataGridViewTextBoxColumn.Name = "partnerOrCustomerDataGridViewTextBoxColumn";
            // 
            // locationDataGridViewTextBoxColumn
            // 
            this.locationDataGridViewTextBoxColumn.DataPropertyName = "Location";
            this.locationDataGridViewTextBoxColumn.HeaderText = "Location";
            this.locationDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.locationDataGridViewTextBoxColumn.Name = "locationDataGridViewTextBoxColumn";
            // 
            // notesDataGridViewTextBoxColumn
            // 
            this.notesDataGridViewTextBoxColumn.DataPropertyName = "Notes";
            this.notesDataGridViewTextBoxColumn.HeaderText = "Notes";
            this.notesDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.notesDataGridViewTextBoxColumn.Name = "notesDataGridViewTextBoxColumn";
            // 
            // todaySummaryDataGridViewTextBoxColumn
            // 
            this.todaySummaryDataGridViewTextBoxColumn.DataPropertyName = "TodaySummary";
            this.todaySummaryDataGridViewTextBoxColumn.HeaderText = "Today\'s Summary";
            this.todaySummaryDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.todaySummaryDataGridViewTextBoxColumn.Name = "todaySummaryDataGridViewTextBoxColumn";
            // 
            // upcomingRemindersDataGridViewTextBoxColumn
            // 
            this.upcomingRemindersDataGridViewTextBoxColumn.DataPropertyName = "UpcomingReminders";
            this.upcomingRemindersDataGridViewTextBoxColumn.HeaderText = "Upcoming Reminders";
            this.upcomingRemindersDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.upcomingRemindersDataGridViewTextBoxColumn.Name = "upcomingRemindersDataGridViewTextBoxColumn";
            // 
            // tblBusinessBindingSource
            // 
            this.tblBusinessBindingSource.DataMember = "tblBusiness";
            this.tblBusinessBindingSource.DataSource = this.timeTableAppDataSet69;
            // 
            // timeTableAppDataSet69
            // 
            this.timeTableAppDataSet69.DataSetName = "TimeTableAppDataSet69";
            this.timeTableAppDataSet69.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblBusinessTableAdapter
            // 
            this.tblBusinessTableAdapter.ClearBeforeFill = true;
            // 
            // BusinessPlanning
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1609, 826);
            this.Controls.Add(this.groupBoxprt);
            this.Controls.Add(this.groupBoxtbl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "BusinessPlanning";
            this.Text = "View Business Schedule";
            this.Load += new System.EventHandler(this.BusinessPlanning_Load);
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBoxtbl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblBusinessBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet69)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pictureBox1;
        private GroupBox groupBoxtbl;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet69 timeTableAppDataSet69;
        private BindingSource tblBusinessBindingSource;
        private TimeTableAppDataSet69TableAdapters.tblBusinessTableAdapter tblBusinessTableAdapter;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn timeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dayDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn businessTitleDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn partnerOrCustomerDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn locationDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn notesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn todaySummaryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn upcomingRemindersDataGridViewTextBoxColumn;
    }
}