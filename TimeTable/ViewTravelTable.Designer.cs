namespace TimeTable
{
    partial class ViewTravelTable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewTravelTable));
            this.groupBoxprt = new System.Windows.Forms.GroupBox();
            this.btnext = new System.Windows.Forms.Button();
            this.btncls = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBoxttb = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.serialNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toCityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fromCityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.departureTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.departureDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.arrivalTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.arrivalDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.transportTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblTravelInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet36 = new TimeTable.TimeTableAppDataSet36();
            this.tblTravelInfoTableAdapter = new TimeTable.TimeTableAppDataSet36TableAdapters.tblTravelInfoTableAdapter();
            this.groupBoxprt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBoxttb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblTravelInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet36)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxprt
            // 
            this.groupBoxprt.BackColor = System.Drawing.Color.SpringGreen;
            this.groupBoxprt.Controls.Add(this.btnext);
            this.groupBoxprt.Controls.Add(this.btncls);
            this.groupBoxprt.Controls.Add(this.pictureBox1);
            this.groupBoxprt.Location = new System.Drawing.Point(8, 8);
            this.groupBoxprt.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.groupBoxprt.Name = "groupBoxprt";
            this.groupBoxprt.Padding = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.groupBoxprt.Size = new System.Drawing.Size(1342, 69);
            this.groupBoxprt.TabIndex = 5;
            this.groupBoxprt.TabStop = false;
            this.groupBoxprt.Enter += new System.EventHandler(this.groupBoxprt_Enter);
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1218, 7);
            this.btnext.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnext.Name = "btnext";
            this.btnext.Size = new System.Drawing.Size(111, 35);
            this.btnext.TabIndex = 136;
            this.btnext.Text = "&Exit";
            this.btnext.UseVisualStyleBackColor = false;
            this.btnext.Click += new System.EventHandler(this.btnext_Click);
            // 
            // btncls
            // 
            this.btncls.BackColor = System.Drawing.Color.IndianRed;
            this.btncls.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncls.Location = new System.Drawing.Point(1068, 7);
            this.btncls.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(111, 35);
            this.btncls.TabIndex = 135;
            this.btncls.Text = "&Close";
            this.btncls.UseVisualStyleBackColor = false;
            this.btncls.Click += new System.EventHandler(this.btncls_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(11, 11);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(87, 58);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // groupBoxttb
            // 
            this.groupBoxttb.Controls.Add(this.dataGridView1);
            this.groupBoxttb.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxttb.Location = new System.Drawing.Point(10, 81);
            this.groupBoxttb.Name = "groupBoxttb";
            this.groupBoxttb.Size = new System.Drawing.Size(1340, 860);
            this.groupBoxttb.TabIndex = 6;
            this.groupBoxttb.TabStop = false;
            this.groupBoxttb.Text = "Travel Table";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.SpringGreen;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.serialNumberDataGridViewTextBoxColumn,
            this.toCityDataGridViewTextBoxColumn,
            this.fromCityDataGridViewTextBoxColumn,
            this.departureTimeDataGridViewTextBoxColumn,
            this.departureDateDataGridViewTextBoxColumn,
            this.arrivalTimeDataGridViewTextBoxColumn,
            this.arrivalDateDataGridViewTextBoxColumn,
            this.transportTypeDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblTravelInfoBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 22);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1334, 835);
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
            // toCityDataGridViewTextBoxColumn
            // 
            this.toCityDataGridViewTextBoxColumn.DataPropertyName = "ToCity";
            this.toCityDataGridViewTextBoxColumn.HeaderText = "To";
            this.toCityDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.toCityDataGridViewTextBoxColumn.Name = "toCityDataGridViewTextBoxColumn";
            // 
            // fromCityDataGridViewTextBoxColumn
            // 
            this.fromCityDataGridViewTextBoxColumn.DataPropertyName = "FromCity";
            this.fromCityDataGridViewTextBoxColumn.HeaderText = "From";
            this.fromCityDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.fromCityDataGridViewTextBoxColumn.Name = "fromCityDataGridViewTextBoxColumn";
            // 
            // departureTimeDataGridViewTextBoxColumn
            // 
            this.departureTimeDataGridViewTextBoxColumn.DataPropertyName = "DepartureTime";
            this.departureTimeDataGridViewTextBoxColumn.HeaderText = "Departure Time";
            this.departureTimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.departureTimeDataGridViewTextBoxColumn.Name = "departureTimeDataGridViewTextBoxColumn";
            // 
            // departureDateDataGridViewTextBoxColumn
            // 
            this.departureDateDataGridViewTextBoxColumn.DataPropertyName = "DepartureDate";
            this.departureDateDataGridViewTextBoxColumn.HeaderText = "Departure Date";
            this.departureDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.departureDateDataGridViewTextBoxColumn.Name = "departureDateDataGridViewTextBoxColumn";
            // 
            // arrivalTimeDataGridViewTextBoxColumn
            // 
            this.arrivalTimeDataGridViewTextBoxColumn.DataPropertyName = "ArrivalTime";
            this.arrivalTimeDataGridViewTextBoxColumn.HeaderText = "Arrival Time";
            this.arrivalTimeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.arrivalTimeDataGridViewTextBoxColumn.Name = "arrivalTimeDataGridViewTextBoxColumn";
            // 
            // arrivalDateDataGridViewTextBoxColumn
            // 
            this.arrivalDateDataGridViewTextBoxColumn.DataPropertyName = "ArrivalDate";
            this.arrivalDateDataGridViewTextBoxColumn.HeaderText = "Arrival Date";
            this.arrivalDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.arrivalDateDataGridViewTextBoxColumn.Name = "arrivalDateDataGridViewTextBoxColumn";
            // 
            // transportTypeDataGridViewTextBoxColumn
            // 
            this.transportTypeDataGridViewTextBoxColumn.DataPropertyName = "TransportType";
            this.transportTypeDataGridViewTextBoxColumn.HeaderText = "Transport Type";
            this.transportTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.transportTypeDataGridViewTextBoxColumn.Name = "transportTypeDataGridViewTextBoxColumn";
            // 
            // tblTravelInfoBindingSource
            // 
            this.tblTravelInfoBindingSource.DataMember = "tblTravelInfo";
            this.tblTravelInfoBindingSource.DataSource = this.timeTableAppDataSet36;
            // 
            // timeTableAppDataSet36
            // 
            this.timeTableAppDataSet36.DataSetName = "TimeTableAppDataSet36";
            this.timeTableAppDataSet36.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblTravelInfoTableAdapter
            // 
            this.tblTravelInfoTableAdapter.ClearBeforeFill = true;
            // 
            // ViewTravelTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1375, 1013);
            this.Controls.Add(this.groupBoxttb);
            this.Controls.Add(this.groupBoxprt);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ViewTravelTable";
            this.Text = "View Travel Table";
            this.Load += new System.EventHandler(this.ViewTravelTable_Load);
            this.groupBoxprt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBoxttb.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblTravelInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet36)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxprt;
        private Button btnext;
        private Button btncls;
        private PictureBox pictureBox1;
        private GroupBox groupBoxttb;
        private DataGridView dataGridView1;
        private TimeTableAppDataSet36 timeTableAppDataSet36;
        private BindingSource tblTravelInfoBindingSource;
        private TimeTableAppDataSet36TableAdapters.tblTravelInfoTableAdapter tblTravelInfoTableAdapter;
        private DataGridViewTextBoxColumn serialNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn toCityDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fromCityDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn departureTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn departureDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn arrivalTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn arrivalDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn transportTypeDataGridViewTextBoxColumn;
    }
}