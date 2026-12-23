namespace TimeTable
{
    partial class TravelNotes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TravelNotes));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.SerialNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Day = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Notes_ToDO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblTravelNtsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timeTableAppDataSet28 = new TimeTable.TimeTableAppDataSet28();
            this.tblTravelNtsTableAdapter = new TimeTable.TimeTableAppDataSet28TableAdapters.tblTravelNtsTableAdapter();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btntvn = new System.Windows.Forms.Button();
            this.btnpln = new System.Windows.Forms.Button();
            this.btnmap = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btncrt = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.travelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemtvn = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemopn = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemext = new System.Windows.Forms.ToolStripMenuItem();
            this.timeTablesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItempry = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemfme = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemcdr = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemshp = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItembus = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemmyc = new System.Windows.Forms.ToolStripMenuItem();
            this.planningForLifeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnext = new System.Windows.Forms.Button();
            this.btnmnpg = new System.Windows.Forms.Button();
            this.btnsav = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label21 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label24 = new System.Windows.Forms.Label();
            this.btnsti = new System.Windows.Forms.Button();
            this.comboBoxSN = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnprt = new System.Windows.Forms.Button();
            this.btnupd = new System.Windows.Forms.Button();
            this.btndlt = new System.Windows.Forms.Button();
            this.btnvmt = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.txtnts = new System.Windows.Forms.TextBox();
            this.button5 = new System.Windows.Forms.Button();
            this.panel8 = new System.Windows.Forms.Panel();
            this.txtday = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txttme = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnhm = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblTravelNtsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet28)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Plum;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SerialNumber,
            this.Time,
            this.Day,
            this.Notes_ToDO});
            this.dataGridView1.DataSource = this.tblTravelNtsBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(474, 84);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1376, 857);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // SerialNumber
            // 
            this.SerialNumber.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.SerialNumber.DataPropertyName = "SerialNumber";
            this.SerialNumber.HeaderText = "Serial Number";
            this.SerialNumber.MinimumWidth = 6;
            this.SerialNumber.Name = "SerialNumber";
            this.SerialNumber.ReadOnly = true;
            this.SerialNumber.Width = 70;
            // 
            // Time
            // 
            this.Time.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Time.DataPropertyName = "Time";
            this.Time.HeaderText = "Time";
            this.Time.MinimumWidth = 6;
            this.Time.Name = "Time";
            this.Time.Width = 80;
            // 
            // Day
            // 
            this.Day.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Day.DataPropertyName = "Day";
            this.Day.HeaderText = "Day";
            this.Day.MinimumWidth = 6;
            this.Day.Name = "Day";
            this.Day.Width = 390;
            // 
            // Notes_ToDO
            // 
            this.Notes_ToDO.DataPropertyName = "Notes_ToDO";
            this.Notes_ToDO.HeaderText = "Notes_To Do";
            this.Notes_ToDO.MinimumWidth = 6;
            this.Notes_ToDO.Name = "Notes_ToDO";
            // 
            // tblTravelNtsBindingSource
            // 
            this.tblTravelNtsBindingSource.DataMember = "tblTravelNts";
            this.tblTravelNtsBindingSource.DataSource = this.timeTableAppDataSet28;
            // 
            // timeTableAppDataSet28
            // 
            this.timeTableAppDataSet28.DataSetName = "TimeTableAppDataSet28";
            this.timeTableAppDataSet28.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblTravelNtsTableAdapter
            // 
            this.tblTravelNtsTableAdapter.ClearBeforeFill = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.LawnGreen;
            this.tableLayoutPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tableLayoutPanel1.BackgroundImage")));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btntvn, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnpln, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.btnmap, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btncrt, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(9, 66);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 23;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 11F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 163F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(172, 875);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // btntvn
            // 
            this.btntvn.BackColor = System.Drawing.Color.LightGreen;
            this.btntvn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntvn.Location = new System.Drawing.Point(3, 255);
            this.btntvn.Name = "btntvn";
            this.btntvn.Size = new System.Drawing.Size(166, 28);
            this.btntvn.TabIndex = 140;
            this.btntvn.Text = "Travel Notes";
            this.btntvn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btntvn.UseVisualStyleBackColor = false;
            this.btntvn.Click += new System.EventHandler(this.btntvn_Click);
            // 
            // btnpln
            // 
            this.btnpln.BackColor = System.Drawing.Color.GreenYellow;
            this.btnpln.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.btnpln.ForeColor = System.Drawing.Color.Black;
            this.btnpln.Location = new System.Drawing.Point(3, 322);
            this.btnpln.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnpln.Name = "btnpln";
            this.btnpln.Size = new System.Drawing.Size(166, 32);
            this.btnpln.TabIndex = 40;
            this.btnpln.Text = "P&lannings";
            this.btnpln.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnpln.UseVisualStyleBackColor = false;
            this.btnpln.Click += new System.EventHandler(this.btnpln_Click);
            // 
            // btnmap
            // 
            this.btnmap.BackColor = System.Drawing.Color.GreenYellow;
            this.btnmap.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.btnmap.ForeColor = System.Drawing.Color.Black;
            this.btnmap.Location = new System.Drawing.Point(3, 288);
            this.btnmap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnmap.Name = "btnmap";
            this.btnmap.Size = new System.Drawing.Size(166, 29);
            this.btnmap.TabIndex = 39;
            this.btnmap.Text = "&Map";
            this.btnmap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnmap.UseVisualStyleBackColor = false;
            this.btnmap.Click += new System.EventHandler(this.btnmap_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Plum;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 70);
            this.label2.TabIndex = 35;
            this.label2.Text = "Time Table Generator";
            // 
            // btncrt
            // 
            this.btncrt.BackColor = System.Drawing.Color.GreenYellow;
            this.btncrt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.btncrt.ForeColor = System.Drawing.Color.Black;
            this.btncrt.Location = new System.Drawing.Point(3, 220);
            this.btncrt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btncrt.Name = "btncrt";
            this.btncrt.Size = new System.Drawing.Size(166, 29);
            this.btncrt.TabIndex = 37;
            this.btncrt.Text = "&Create Time Table";
            this.btncrt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btncrt.UseVisualStyleBackColor = false;
            this.btncrt.Click += new System.EventHandler(this.btncrt_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.timeTablesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1882, 31);
            this.menuStrip1.TabIndex = 74;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator1,
            this.newToolStripMenuItem,
            this.MenuItemopn,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.MenuItemext});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(52, 27);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(221, 6);
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.travelToolStripMenuItem,
            this.MenuItemtvn});
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
            this.newToolStripMenuItem.Text = "&New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // travelToolStripMenuItem
            // 
            this.travelToolStripMenuItem.Name = "travelToolStripMenuItem";
            this.travelToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
            this.travelToolStripMenuItem.Text = "&Travel";
            this.travelToolStripMenuItem.Click += new System.EventHandler(this.travelToolStripMenuItem_Click);
            // 
            // MenuItemtvn
            // 
            this.MenuItemtvn.Name = "MenuItemtvn";
            this.MenuItemtvn.Size = new System.Drawing.Size(224, 28);
            this.MenuItemtvn.Text = "Travel &Notes";
            this.MenuItemtvn.Click += new System.EventHandler(this.MenuItemtvn_Click);
            // 
            // MenuItemopn
            // 
            this.MenuItemopn.Name = "MenuItemopn";
            this.MenuItemopn.Size = new System.Drawing.Size(224, 28);
            this.MenuItemopn.Text = "&Open";
            this.MenuItemopn.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
            this.saveToolStripMenuItem.Text = "&Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
            this.saveAsToolStripMenuItem.Text = "Sa&ve As ";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // MenuItemext
            // 
            this.MenuItemext.Name = "MenuItemext";
            this.MenuItemext.Size = new System.Drawing.Size(224, 28);
            this.MenuItemext.Text = "&Exit";
            this.MenuItemext.Click += new System.EventHandler(this.MenuItemext_Click);
            // 
            // timeTablesToolStripMenuItem
            // 
            this.timeTablesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItempry,
            this.MenuItemfme,
            this.MenuItemcdr,
            this.MenuItemshp,
            this.MenuItembus,
            this.MenuItemmyc,
            this.planningForLifeToolStripMenuItem});
            this.timeTablesToolStripMenuItem.Name = "timeTablesToolStripMenuItem";
            this.timeTablesToolStripMenuItem.Size = new System.Drawing.Size(119, 27);
            this.timeTablesToolStripMenuItem.Text = "&Time Tables";
            // 
            // MenuItempry
            // 
            this.MenuItempry.Name = "MenuItempry";
            this.MenuItempry.Size = new System.Drawing.Size(235, 28);
            this.MenuItempry.Text = "&Pray";
            this.MenuItempry.Click += new System.EventHandler(this.MenuItempry_Click);
            // 
            // MenuItemfme
            // 
            this.MenuItemfme.Name = "MenuItemfme";
            this.MenuItemfme.Size = new System.Drawing.Size(235, 28);
            this.MenuItemfme.Text = "&My Self";
            this.MenuItemfme.Click += new System.EventHandler(this.MenuItemfme_Click);
            // 
            // MenuItemcdr
            // 
            this.MenuItemcdr.Name = "MenuItemcdr";
            this.MenuItemcdr.Size = new System.Drawing.Size(235, 28);
            this.MenuItemcdr.Text = "Child&ren";
            this.MenuItemcdr.Click += new System.EventHandler(this.MenuItemcdr_Click);
            // 
            // MenuItemshp
            // 
            this.MenuItemshp.Name = "MenuItemshp";
            this.MenuItemshp.Size = new System.Drawing.Size(235, 28);
            this.MenuItemshp.Text = "&Shops";
            this.MenuItemshp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.MenuItemshp.Click += new System.EventHandler(this.MenuItemshp_Click);
            // 
            // MenuItembus
            // 
            this.MenuItembus.Name = "MenuItembus";
            this.MenuItembus.Size = new System.Drawing.Size(235, 28);
            this.MenuItembus.Text = "&Business";
            this.MenuItembus.Click += new System.EventHandler(this.MenuItembus_Click);
            // 
            // MenuItemmyc
            // 
            this.MenuItemmyc.Name = "MenuItemmyc";
            this.MenuItemmyc.Size = new System.Drawing.Size(235, 28);
            this.MenuItemmyc.Text = "My &Class";
            this.MenuItemmyc.Click += new System.EventHandler(this.MenuItemmyc_Click);
            // 
            // planningForLifeToolStripMenuItem
            // 
            this.planningForLifeToolStripMenuItem.Name = "planningForLifeToolStripMenuItem";
            this.planningForLifeToolStripMenuItem.Size = new System.Drawing.Size(235, 28);
            this.planningForLifeToolStripMenuItem.Text = "Planning For &Life ";
            this.planningForLifeToolStripMenuItem.Click += new System.EventHandler(this.planningForLifeToolStripMenuItem_Click);
            // 
            // btnext
            // 
            this.btnext.BackColor = System.Drawing.Color.Tomato;
            this.btnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnext.Location = new System.Drawing.Point(1739, 32);
            this.btnext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnext.Name = "btnext";
            this.btnext.Size = new System.Drawing.Size(111, 35);
            this.btnext.TabIndex = 144;
            this.btnext.Text = "&Exit";
            this.btnext.UseVisualStyleBackColor = false;
            this.btnext.Click += new System.EventHandler(this.btnext_Click);
            // 
            // btnmnpg
            // 
            this.btnmnpg.BackColor = System.Drawing.Color.Yellow;
            this.btnmnpg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmnpg.Location = new System.Drawing.Point(1491, 32);
            this.btnmnpg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnmnpg.Name = "btnmnpg";
            this.btnmnpg.Size = new System.Drawing.Size(111, 35);
            this.btnmnpg.TabIndex = 142;
            this.btnmnpg.Text = "Main Pa&ge";
            this.btnmnpg.UseVisualStyleBackColor = false;
            this.btnmnpg.Click += new System.EventHandler(this.btnmnpg_Click);
            // 
            // btnsav
            // 
            this.btnsav.BackColor = System.Drawing.Color.Cyan;
            this.btnsav.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsav.Location = new System.Drawing.Point(1365, 32);
            this.btnsav.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnsav.Name = "btnsav";
            this.btnsav.Size = new System.Drawing.Size(111, 35);
            this.btnsav.TabIndex = 141;
            this.btnsav.Text = "&Save";
            this.btnsav.UseVisualStyleBackColor = false;
            this.btnsav.Click += new System.EventHandler(this.btnsav_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LawnGreen;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(1241, 32);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(111, 35);
            this.button2.TabIndex = 140;
            this.button2.Text = "&New";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.IndianRed;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(1615, 32);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(111, 35);
            this.button4.TabIndex = 143;
            this.button4.Text = "Cl&ose";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.label21.Location = new System.Drawing.Point(569, 53);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(258, 19);
            this.label21.TabIndex = 146;
            this.label21.Text = "Create Time Table For All Your Travel";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(187, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(333, 37);
            this.label1.TabIndex = 145;
            this.label1.Text = "Create Travel Time Table";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Plum;
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.btnsti);
            this.groupBox2.Controls.Add(this.comboBoxSN);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.btnprt);
            this.groupBox2.Controls.Add(this.btnupd);
            this.groupBox2.Controls.Add(this.btndlt);
            this.groupBox2.Controls.Add(this.btnvmt);
            this.groupBox2.Controls.Add(this.panel5);
            this.groupBox2.Controls.Add(this.button5);
            this.groupBox2.Controls.Add(this.panel8);
            this.groupBox2.Controls.Add(this.pictureBox1);
            this.groupBox2.Controls.Add(this.panel2);
            this.groupBox2.Location = new System.Drawing.Point(195, 81);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(253, 665);
            this.groupBox2.TabIndex = 147;
            this.groupBox2.TabStop = false;
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.BackColor = System.Drawing.Color.Plum;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(33, 6);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(199, 20);
            this.label24.TabIndex = 152;
            this.label24.Text = "Add Travel Information";
            // 
            // btnsti
            // 
            this.btnsti.BackColor = System.Drawing.Color.LightGreen;
            this.btnsti.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsti.Location = new System.Drawing.Point(15, 424);
            this.btnsti.Name = "btnsti";
            this.btnsti.Size = new System.Drawing.Size(223, 29);
            this.btnsti.TabIndex = 151;
            this.btnsti.Text = "&Save";
            this.btnsti.UseVisualStyleBackColor = false;
            this.btnsti.Click += new System.EventHandler(this.btnsti_Click);
            // 
            // comboBoxSN
            // 
            this.comboBoxSN.DataSource = this.tblTravelNtsBindingSource;
            this.comboBoxSN.DisplayMember = "SerialNumber";
            this.comboBoxSN.FormattingEnabled = true;
            this.comboBoxSN.Location = new System.Drawing.Point(152, 621);
            this.comboBoxSN.Name = "comboBoxSN";
            this.comboBoxSN.Size = new System.Drawing.Size(88, 24);
            this.comboBoxSN.TabIndex = 150;
            this.comboBoxSN.ValueMember = "SerialNumber";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.LightGreen;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(17, 622);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(111, 17);
            this.label11.TabIndex = 149;
            this.label11.Text = "Serial Number";
            // 
            // btnprt
            // 
            this.btnprt.BackColor = System.Drawing.Color.LightGreen;
            this.btnprt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprt.Location = new System.Drawing.Point(17, 558);
            this.btnprt.Name = "btnprt";
            this.btnprt.Size = new System.Drawing.Size(223, 29);
            this.btnprt.TabIndex = 148;
            this.btnprt.Text = "&Print";
            this.btnprt.UseVisualStyleBackColor = false;
            this.btnprt.Click += new System.EventHandler(this.btnprt_Click);
            // 
            // btnupd
            // 
            this.btnupd.BackColor = System.Drawing.Color.LightGreen;
            this.btnupd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupd.Location = new System.Drawing.Point(16, 491);
            this.btnupd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnupd.Name = "btnupd";
            this.btnupd.Size = new System.Drawing.Size(223, 29);
            this.btnupd.TabIndex = 147;
            this.btnupd.Text = "&Update";
            this.btnupd.UseVisualStyleBackColor = false;
            this.btnupd.Click += new System.EventHandler(this.btnupd_Click);
            // 
            // btndlt
            // 
            this.btndlt.BackColor = System.Drawing.Color.LightGreen;
            this.btndlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndlt.Location = new System.Drawing.Point(17, 524);
            this.btndlt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btndlt.Name = "btndlt";
            this.btndlt.Size = new System.Drawing.Size(223, 29);
            this.btndlt.TabIndex = 146;
            this.btndlt.Text = "&Delete";
            this.btndlt.UseVisualStyleBackColor = false;
            this.btndlt.Click += new System.EventHandler(this.btndlt_Click);
            // 
            // btnvmt
            // 
            this.btnvmt.BackColor = System.Drawing.Color.LightGreen;
            this.btnvmt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvmt.Location = new System.Drawing.Point(16, 458);
            this.btnvmt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnvmt.Name = "btnvmt";
            this.btnvmt.Size = new System.Drawing.Size(223, 29);
            this.btnvmt.TabIndex = 134;
            this.btnvmt.Text = "&View Travel Notes";
            this.btnvmt.UseVisualStyleBackColor = false;
            this.btnvmt.Click += new System.EventHandler(this.btnvmt_Click);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Yellow;
            this.panel5.Controls.Add(this.label10);
            this.panel5.Controls.Add(this.txtnts);
            this.panel5.Location = new System.Drawing.Point(16, 216);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(224, 143);
            this.panel5.TabIndex = 130;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Yellow;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(1, -1);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 23);
            this.label10.TabIndex = 91;
            this.label10.Text = "Notes";
            // 
            // txtnts
            // 
            this.txtnts.Location = new System.Drawing.Point(0, 21);
            this.txtnts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtnts.Multiline = true;
            this.txtnts.Name = "txtnts";
            this.txtnts.Size = new System.Drawing.Size(224, 123);
            this.txtnts.TabIndex = 90;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.LightGreen;
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(16, 391);
            this.button5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(223, 29);
            this.button5.TabIndex = 113;
            this.button5.Text = "&Add";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.LightYellow;
            this.panel8.Controls.Add(this.txtday);
            this.panel8.Controls.Add(this.label5);
            this.panel8.Location = new System.Drawing.Point(16, 133);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(223, 49);
            this.panel8.TabIndex = 124;
            // 
            // txtday
            // 
            this.txtday.Location = new System.Drawing.Point(0, 27);
            this.txtday.Name = "txtday";
            this.txtday.Size = new System.Drawing.Size(223, 22);
            this.txtday.TabIndex = 134;
            this.txtday.TextChanged += new System.EventHandler(this.txtday_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Cyan;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(1, 1);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 23);
            this.label5.TabIndex = 133;
            this.label5.Text = "Day";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(26, 33);
            this.pictureBox1.TabIndex = 123;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Ivory;
            this.panel2.Controls.Add(this.txttme);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(16, 50);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(223, 49);
            this.panel2.TabIndex = 123;
            // 
            // txttme
            // 
            this.txttme.Location = new System.Drawing.Point(0, 27);
            this.txttme.Name = "txttme";
            this.txttme.Size = new System.Drawing.Size(223, 22);
            this.txttme.TabIndex = 135;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.SkyBlue;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(1, -2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 23);
            this.label4.TabIndex = 132;
            this.label4.Text = "Time";
            // 
            // btnhm
            // 
            this.btnhm.BackColor = System.Drawing.Color.NavajoWhite;
            this.btnhm.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhm.Location = new System.Drawing.Point(1114, 32);
            this.btnhm.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnhm.Name = "btnhm";
            this.btnhm.Size = new System.Drawing.Size(111, 35);
            this.btnhm.TabIndex = 148;
            this.btnhm.Text = "&Home";
            this.btnhm.UseVisualStyleBackColor = false;
            this.btnhm.Click += new System.EventHandler(this.btnhm_Click);
            // 
            // TravelNotes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1882, 1013);
            this.Controls.Add(this.btnhm);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnext);
            this.Controls.Add(this.btnmnpg);
            this.Controls.Add(this.btnsav);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "TravelNotes";
            this.Text = "Travel Notes";
            this.Load += new System.EventHandler(this.TravelNotes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblTravelNtsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeTableAppDataSet28)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataGridView dataGridView1;
        private TimeTableAppDataSet28 timeTableAppDataSet28;
        private BindingSource tblTravelNtsBindingSource;
        private TimeTableAppDataSet28TableAdapters.tblTravelNtsTableAdapter tblTravelNtsTableAdapter;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btntvn;
        private Button btnpln;
        private Button btnmap;
        private Label label2;
        private Button btncrt;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem MenuItemopn;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripMenuItem MenuItemext;
        private ToolStripMenuItem timeTablesToolStripMenuItem;
        private ToolStripMenuItem MenuItempry;
        private ToolStripMenuItem MenuItemfme;
        private ToolStripMenuItem MenuItemcdr;
        private ToolStripMenuItem MenuItemshp;
        private ToolStripMenuItem MenuItembus;
        private ToolStripMenuItem planningForLifeToolStripMenuItem;
        private ToolStripMenuItem MenuItemmyc;
        private Button btnext;
        private Button btnmnpg;
        private Button btnsav;
        private Button button2;
        private Button button4;
        private Label label21;
        private Label label1;
        private GroupBox groupBox2;
        private ComboBox comboBoxSN;
        private Label label11;
        private Button btnprt;
        private Button btnupd;
        private Button btndlt;
        private Button btnvmt;
        private Button button5;
        private Panel panel8;
        private Label label5;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label4;
        private TextBox txtday;
        private Panel panel5;
        private Label label10;
        private TextBox txtnts;
        private TextBox txttme;
        private Button btnsti;
        private ToolStripMenuItem travelToolStripMenuItem;
        private ToolStripMenuItem MenuItemtvn;
        private Label label24;
        private DataGridViewTextBoxColumn SerialNumber;
        private DataGridViewTextBoxColumn Time;
        private DataGridViewTextBoxColumn Day;
        private DataGridViewTextBoxColumn Notes_ToDO;
        private Button btnhm;
    }
}