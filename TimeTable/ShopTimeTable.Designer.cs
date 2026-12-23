namespace TimeTable
{
    partial class ShopTimeTable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShopTimeTable));
            btnmnpg = new Button();
            btnsv = new Button();
            btnnew = new Button();
            btncls = new Button();
            label22 = new Label();
            label8 = new Label();
            tableLayoutPanel12 = new TableLayoutPanel();
            btnctt = new Button();
            label25 = new Label();
            btncst = new Button();
            btntt = new Button();
            btnptr = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            timeTablesToolStripMenuItem = new ToolStripMenuItem();
            mySelfToolStripMenuItem = new ToolStripMenuItem();
            travelToolStripMenuItem = new ToolStripMenuItem();
            childrenToolStripMenuItem = new ToolStripMenuItem();
            shopesToolStripMenuItem = new ToolStripMenuItem();
            buisnessToolStripMenuItem = new ToolStripMenuItem();
            empToolStripMenuItem = new ToolStripMenuItem();
            shopToolStripMenuItem = new ToolStripMenuItem();
            customersToolStripMenuItem = new ToolStripMenuItem();
            patnersToolStripMenuItem = new ToolStripMenuItem();
            layoutToolStripMenuItem = new ToolStripMenuItem();
            horilo = new ToolStripMenuItem();
            vertlo = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            howToUseThisPageToolStripMenuItem = new ToolStripMenuItem();
            howToUseMainPageToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanel12.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnmnpg
            // 
            btnmnpg.BackColor = Color.Yellow;
            btnmnpg.Location = new Point(1573, 25);
            btnmnpg.Name = "btnmnpg";
            btnmnpg.Size = new Size(94, 29);
            btnmnpg.TabIndex = 100;
            btnmnpg.Text = "&Main Page";
            btnmnpg.UseVisualStyleBackColor = false;
            // 
            // btnsv
            // 
            btnsv.BackColor = Color.Cyan;
            btnsv.Location = new Point(1375, 25);
            btnsv.Name = "btnsv";
            btnsv.Size = new Size(94, 29);
            btnsv.TabIndex = 99;
            btnsv.Text = "&Save";
            btnsv.UseVisualStyleBackColor = false;
            // 
            // btnnew
            // 
            btnnew.BackColor = Color.LawnGreen;
            btnnew.Location = new Point(1156, 25);
            btnnew.Name = "btnnew";
            btnnew.Size = new Size(94, 29);
            btnnew.TabIndex = 98;
            btnnew.Text = "&New";
            btnnew.UseVisualStyleBackColor = false;
            // 
            // btncls
            // 
            btncls.BackColor = Color.IndianRed;
            btncls.Location = new Point(1796, 25);
            btncls.Name = "btncls";
            btncls.Size = new Size(94, 29);
            btncls.TabIndex = 101;
            btncls.Text = "C&lose";
            btncls.UseVisualStyleBackColor = false;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label22.Location = new Point(489, 53);
            label22.Name = "label22";
            label22.Size = new Size(210, 20);
            label22.TabIndex = 124;
            label22.Text = "Here is your total Time Table";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label8.Location = new Point(201, 33);
            label8.Name = "label8";
            label8.Size = new Size(282, 46);
            label8.TabIndex = 123;
            label8.Text = "Shop Time Table";
            // 
            // tableLayoutPanel12
            // 
            tableLayoutPanel12.BackColor = Color.LawnGreen;
            tableLayoutPanel12.ColumnCount = 1;
            tableLayoutPanel12.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel12.Controls.Add(btnctt, 0, 1);
            tableLayoutPanel12.Controls.Add(label25, 0, 0);
            tableLayoutPanel12.Controls.Add(btncst, 0, 2);
            tableLayoutPanel12.Controls.Add(btntt, 0, 4);
            tableLayoutPanel12.Controls.Add(btnptr, 0, 3);
            tableLayoutPanel12.Location = new Point(9, 83);
            tableLayoutPanel12.Name = "tableLayoutPanel12";
            tableLayoutPanel12.RowCount = 6;
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Absolute, 569F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel12.Size = new Size(172, 822);
            tableLayoutPanel12.TabIndex = 122;
            // 
            // btnctt
            // 
            btnctt.BackColor = Color.GreenYellow;
            btnctt.Font = new Font("Segoe UI", 9F);
            btnctt.ForeColor = Color.Black;
            btnctt.Location = new Point(3, 92);
            btnctt.Name = "btnctt";
            btnctt.Size = new Size(166, 36);
            btnctt.TabIndex = 37;
            btnctt.Text = "Create Time Table";
            btnctt.TextAlign = ContentAlignment.MiddleLeft;
            btnctt.UseVisualStyleBackColor = false;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label25.Location = new Point(3, 0);
            label25.Name = "label25";
            label25.Size = new Size(151, 70);
            label25.TabIndex = 35;
            label25.Text = "Time Table Generator";
            // 
            // btncst
            // 
            btncst.BackColor = Color.GreenYellow;
            btncst.Font = new Font("Segoe UI", 9F);
            btncst.ForeColor = Color.Black;
            btncst.Location = new Point(3, 134);
            btncst.Name = "btncst";
            btncst.Size = new Size(166, 35);
            btncst.TabIndex = 40;
            btncst.Text = "Customers";
            btncst.TextAlign = ContentAlignment.MiddleLeft;
            btncst.UseVisualStyleBackColor = false;
            // 
            // btntt
            // 
            btntt.BackColor = Color.LightGreen;
            btntt.Font = new Font("Segoe UI", 9F);
            btntt.ForeColor = Color.Black;
            btntt.Location = new Point(3, 215);
            btntt.Name = "btntt";
            btntt.Size = new Size(166, 34);
            btntt.TabIndex = 38;
            btntt.Text = "Time Tables";
            btntt.TextAlign = ContentAlignment.MiddleLeft;
            btntt.UseVisualStyleBackColor = false;
            // 
            // btnptr
            // 
            btnptr.BackColor = Color.GreenYellow;
            btnptr.Font = new Font("Segoe UI", 9F);
            btnptr.ForeColor = Color.Black;
            btnptr.Location = new Point(3, 175);
            btnptr.Name = "btnptr";
            btnptr.Size = new Size(166, 34);
            btnptr.TabIndex = 41;
            btnptr.Text = "Partners";
            btnptr.TextAlign = ContentAlignment.MiddleLeft;
            btnptr.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Cornsilk;
            label3.Font = new Font("Segoe UI", 30F);
            label3.Location = new Point(907, 107);
            label3.Name = "label3";
            label3.Size = new Size(271, 67);
            label3.TabIndex = 127;
            label3.Text = "Completed";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Cornsilk;
            label2.Font = new Font("Segoe UI", 30F);
            label2.Location = new Point(617, 107);
            label2.Name = "label2";
            label2.Size = new Size(272, 67);
            label2.TabIndex = 126;
            label2.Text = "In Progress";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Cornsilk;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(201, 102);
            label1.Name = "label1";
            label1.Size = new Size(401, 67);
            label1.TabIndex = 125;
            label1.Text = "Total Time Tables";
            // 
            // menuStrip1
            // 
            menuStrip1.BackgroundImageLayout = ImageLayout.None;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, timeTablesToolStripMenuItem, shopToolStripMenuItem, layoutToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1902, 28);
            menuStrip1.TabIndex = 128;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripSeparator1, newToolStripMenuItem, openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "&File";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(144, 6);
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(147, 26);
            newToolStripMenuItem.Text = "&New";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(147, 26);
            openToolStripMenuItem.Text = "&Open";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(147, 26);
            saveToolStripMenuItem.Text = "&Save";
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(147, 26);
            saveAsToolStripMenuItem.Text = "Sa&ve As ";
            // 
            // timeTablesToolStripMenuItem
            // 
            timeTablesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mySelfToolStripMenuItem, travelToolStripMenuItem, childrenToolStripMenuItem, shopesToolStripMenuItem, buisnessToolStripMenuItem, empToolStripMenuItem });
            timeTablesToolStripMenuItem.Name = "timeTablesToolStripMenuItem";
            timeTablesToolStripMenuItem.Size = new Size(101, 24);
            timeTablesToolStripMenuItem.Text = "&Time Tables";
            // 
            // mySelfToolStripMenuItem
            // 
            mySelfToolStripMenuItem.Name = "mySelfToolStripMenuItem";
            mySelfToolStripMenuItem.Size = new Size(158, 26);
            mySelfToolStripMenuItem.Text = "&My Self";
            // 
            // travelToolStripMenuItem
            // 
            travelToolStripMenuItem.Name = "travelToolStripMenuItem";
            travelToolStripMenuItem.Size = new Size(158, 26);
            travelToolStripMenuItem.Text = "T&ravel";
            // 
            // childrenToolStripMenuItem
            // 
            childrenToolStripMenuItem.Name = "childrenToolStripMenuItem";
            childrenToolStripMenuItem.Size = new Size(158, 26);
            childrenToolStripMenuItem.Text = "My Class";
            // 
            // shopesToolStripMenuItem
            // 
            shopesToolStripMenuItem.Name = "shopesToolStripMenuItem";
            shopesToolStripMenuItem.Size = new Size(158, 26);
            shopesToolStripMenuItem.Text = "&Children";
            // 
            // buisnessToolStripMenuItem
            // 
            buisnessToolStripMenuItem.Name = "buisnessToolStripMenuItem";
            buisnessToolStripMenuItem.Size = new Size(158, 26);
            buisnessToolStripMenuItem.Text = "&Business";
            // 
            // empToolStripMenuItem
            // 
            empToolStripMenuItem.Name = "empToolStripMenuItem";
            empToolStripMenuItem.Size = new Size(158, 26);
            empToolStripMenuItem.Text = "&Employee";
            empToolStripMenuItem.Click += empToolStripMenuItem_Click;
            // 
            // shopToolStripMenuItem
            // 
            shopToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { customersToolStripMenuItem, patnersToolStripMenuItem });
            shopToolStripMenuItem.Name = "shopToolStripMenuItem";
            shopToolStripMenuItem.Size = new Size(57, 24);
            shopToolStripMenuItem.Text = "&Shop";
            // 
            // customersToolStripMenuItem
            // 
            customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            customersToolStripMenuItem.Size = new Size(161, 26);
            customersToolStripMenuItem.Text = "&Customers";
            // 
            // patnersToolStripMenuItem
            // 
            patnersToolStripMenuItem.Name = "patnersToolStripMenuItem";
            patnersToolStripMenuItem.Size = new Size(161, 26);
            patnersToolStripMenuItem.Text = "&Partners";
            // 
            // layoutToolStripMenuItem
            // 
            layoutToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { horilo, vertlo });
            layoutToolStripMenuItem.Name = "layoutToolStripMenuItem";
            layoutToolStripMenuItem.Size = new Size(67, 24);
            layoutToolStripMenuItem.Text = "Layout";
            // 
            // horilo
            // 
            horilo.Name = "horilo";
            horilo.Size = new Size(162, 26);
            horilo.Text = "Horizon&tal";
            // 
            // vertlo
            // 
            vertlo.Name = "vertlo";
            vertlo.Size = new Size(162, 26);
            vertlo.Text = "Verti&cal";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { howToUseThisPageToolStripMenuItem, howToUseMainPageToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // howToUseThisPageToolStripMenuItem
            // 
            howToUseThisPageToolStripMenuItem.Name = "howToUseThisPageToolStripMenuItem";
            howToUseThisPageToolStripMenuItem.Size = new Size(249, 26);
            howToUseThisPageToolStripMenuItem.Text = "How to use this page?";
            // 
            // howToUseMainPageToolStripMenuItem
            // 
            howToUseMainPageToolStripMenuItem.Name = "howToUseMainPageToolStripMenuItem";
            howToUseMainPageToolStripMenuItem.Size = new Size(249, 26);
            howToUseMainPageToolStripMenuItem.Text = "How to use main page?";
            // 
            // ShopTimeTable
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1902, 1033);
            Controls.Add(menuStrip1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label22);
            Controls.Add(label8);
            Controls.Add(tableLayoutPanel12);
            Controls.Add(btnmnpg);
            Controls.Add(btnsv);
            Controls.Add(btnnew);
            Controls.Add(btncls);
            Name = "ShopTimeTable";
            Text = "ShopTimeTable";
            tableLayoutPanel12.ResumeLayout(false);
            tableLayoutPanel12.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnmnpg;
        private Button btnsv;
        private Button btnnew;
        private Button btncls;
        private Label label22;
        private Label label8;
        private TableLayoutPanel tableLayoutPanel12;
        private Button btnctt;
        private Label label25;
        private Button btncst;
        private Button btntt;
        private Button btnptr;
        private Label label3;
        private Label label2;
        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripMenuItem timeTablesToolStripMenuItem;
        private ToolStripMenuItem mySelfToolStripMenuItem;
        private ToolStripMenuItem travelToolStripMenuItem;
        private ToolStripMenuItem childrenToolStripMenuItem;
        private ToolStripMenuItem shopesToolStripMenuItem;
        private ToolStripMenuItem buisnessToolStripMenuItem;
        private ToolStripMenuItem empToolStripMenuItem;
        private ToolStripMenuItem shopToolStripMenuItem;
        private ToolStripMenuItem customersToolStripMenuItem;
        private ToolStripMenuItem patnersToolStripMenuItem;
        private ToolStripMenuItem layoutToolStripMenuItem;
        private ToolStripMenuItem horilo;
        private ToolStripMenuItem vertlo;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem howToUseThisPageToolStripMenuItem;
        private ToolStripMenuItem howToUseMainPageToolStripMenuItem;
    }
}