using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using System.Drawing;
using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeTable
{
    public partial class Stu : IconForm
    {
        private DataTable TeachInfo = new DataTable();
        private DataTable PrcCls = new DataTable();
        //private DataTable Class = new DataTable();
        private DataTable Principles = new DataTable();
        private DataTable Students = new DataTable();
        private DataTable Owners = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        //int topposition = 10;
        public Stu()
        {
            InitializeComponent();
            InitTables();
            //panel1.AutoScroll = true;
        }
        private void textclear()
        {
            txtsnm.Clear();
            txtcls.Clear();
            txtprd.Clear();
            txtmon.Clear();
            txttue.Clear();
            txtwed.Clear();
            txtthu.Clear();
            txtfri.Clear();
            txtsat.Clear();
            txtsun.Clear();
            txtsnm.Focus();
        }

        private void InitTables()
        {
            // ---------- Students table ----------
            Students.Columns.Clear();

            Students.Columns.Add("SerialNumber", typeof(int));
            Students.Columns.Add("SchoolName");
            Students.Columns.Add("Class");
            Students.Columns.Add("Period");
            Students.Columns.Add("Monday");
            Students.Columns.Add("Tuesday");
            Students.Columns.Add("Wednesday");
            Students.Columns.Add("Thursday");
            Students.Columns.Add("Friday");
            Students.Columns.Add("Saturday");
            Students.Columns.Add("Sunday");
        }

        private void SaveDataGridViewToTETE(string path)
        {
            DataSet ds = new DataSet("StudentFile");

            DataTable t1 = Students.Copy();
            t1.TableName = "StudentsTable";

            //DataTable t2 = TeachInfo.Copy();
            //t2.TableName = "TeacherDetails";

            //DataTable t3 = PrcCls.Copy();
            //t3.TableName = "ClassActivities";

            ds.Tables.Add(t1);
            //ds.Tables.Add(t2);
            //ds.Tables.Add(t3);
            ds.WriteXml(path, XmlWriteMode.WriteSchema);


        }

        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Student Table File";

                saveFileDialog.Filter =
                    "Student Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Student Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Student Table file saved successfully.",
                        "Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool TryGetSerialNumber(out int serialNumber)
        {
            serialNumber = 0;

            if (string.IsNullOrWhiteSpace(comboBoxSN.Text))
            {
                MessageBox.Show(
                    "Please select the SerialNumber.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return false;
            }

            if (!int.TryParse(comboBoxSN.Text, out serialNumber))
            {
                MessageBox.Show(
                    "Invalid SerialNumber.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
            return true;

        }

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in Students.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
            }

        }

        private void OpenTETEFile(string path)
        {
            try
            {
                DataSet ds = new DataSet();
                ds.ReadXml(path);

                if (!ds.Tables.Contains("StudentsInformation")) 
                {
                    MessageBox.Show("This file is not a valid Students Table .tete file.",
                        "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Students.Clear();
                foreach (DataRow r in ds.Tables["StudentsInformation"].Rows)
                    Students.ImportRow(r);

                
                dataGridView1.DataSource = Students;
                
                UpdateSerialNumberComboBox();
                filePath = path;
                isSaved = true;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
            //label10 objl = new label10();

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Form2 objnw = new Form2();
            objnw.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //private void button1_Click(object sender, EventArgs e)
        //{

        //}
        //int y = 20; 
        //private void btnmor_Click(object sender, EventArgs e)
        //{
        //textbox
        //TextBox objtxt = new TextBox();
        //objtxt.Location = new Point(10, topposition);
        //objtxt.Multiline = true;
        //objtxt.Size = new Size(303, 52);


        ////add in panel
        //panel1.Controls.Add(objtxt);

        //// Button ko neeche move karo
        //topposition += 35;

        //btnmor.Location = new Point(18, topposition);

        //// Next textbox position
        //topposition += 10;
        //}

        private void btncrt_Click(object sender, EventArgs e)
        {

        }

        private void btnts_Click(object sender, EventArgs e)
        {
            MoreStudents objmorst = new MoreStudents();
            objmorst.ShowDialog();
        }

        private void btnpln_Click(object sender, EventArgs e)
        {
            Planning objpln = new Planning();
            objpln.ShowDialog();
        }

        private void btnsubbk_Click(object sender, EventArgs e)
        {
            Books objbk = new Books();
            objbk.ShowDialog();
        }

        private void btnprc_Click(object sender, EventArgs e)
        {
            Principle objprc = new Principle();
            objprc.ShowDialog();
        }

        private void btntea_Click(object sender, EventArgs e)
        {
            MyClass objtea = new MyClass();
            objtea.ShowDialog();
        }

        private void btnown_Click(object sender, EventArgs e)
        {
            Own objown = new Own();
            objown.ShowDialog();
        }

        //private void btnmor_Click_1(object sender, EventArgs e)
        //{
        //    //textbox
        //    TextBox objtxt = new TextBox();
        //    objtxt.Location = new Point(10, topposition);
        //    objtxt.Multiline = true;
        //    objtxt.Size = new Size(303, 52);


        //    //add in panel
        //    panel1.Controls.Add(objtxt);

        //    // Button ko neeche move karo
        //    // topposition += 35;

        //    //btnmor.Location = new Point(18, topposition);

        //    // Next textbox position
        //    topposition += 10;

        //}

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        int y = 20;
        private void btnmor_Click(object sender, EventArgs e)
        {
            //textbox
            TextBox objtxt = new TextBox();
            objtxt.Location = new Point(100, y);
            objtxt.Size = new Size(358, 102);


            //add in panel
            panel1.Controls.Add(objtxt);

            //new location of txt box
            y = y + 70;

        }

        private void btnbck_Click(object sender, EventArgs e)
        {

        }

        private void textBox82_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btntt_Click(object sender, EventArgs e)
        {
            StudentTimeTable objstt = new StudentTimeTable();
            objstt.ShowDialog();
        }

        private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mitEduPrin_Click(object sender, EventArgs e)
        {
            MyClass objmyc   = new MyClass();
            objmyc.ShowDialog();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddStudents", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;


                    cmd.Parameters.AddWithValue("@schoolName", txtsnm.Text);
                    cmd.Parameters.AddWithValue("@class", txtcls.Text);
                    cmd.Parameters.AddWithValue("@period", txtprd.Text);
                    cmd.Parameters.AddWithValue("@monday", txtmon.Text);
                    cmd.Parameters.AddWithValue("@tuesday", txttue.Text);
                    cmd.Parameters.AddWithValue("@wednesday", txtwed.Text);
                    cmd.Parameters.AddWithValue("@thursday", txtthu.Text);
                    cmd.Parameters.AddWithValue("@friday", txtfri.Text);
                    cmd.Parameters.AddWithValue("@saturday", txtsat.Text);
                    cmd.Parameters.AddWithValue("@sunday", txtsun.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = Students.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = Students.NewRow();

                row["SerialNumber"] = serialNumber;
                row["schoolName"] = txtsnm.Text;
                row["class"] = txtcls.Text;
                row["period"] = txtprd.Text;
                row["monday"] = txtmon.Text;
                row["tuesday"] = txttue.Text;
                row["wednesday"] = txtwed.Text;
                row["thursday"] = txtthu.Text;
                row["friday"] = txtfri.Text;
                row["saturday"] = txtsat.Text;
                row["sunday"] = txtsun.Text;
                Students.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Student Table record added successfully.",
    "Success",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }


           
        }

        private void Stu_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Students;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;

            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            //// Long text show karne ke liye


            // TODO: This line of code loads data into the 'timeTableAppDataSet86.tblStudents' table. You can move, or remove it, as needed.
            //this.tblStudentsTableAdapter1.Fill(this.timeTableAppDataSet86.tblStudents);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet85.tblStudents' table. You can move, or remove it, as needed.
            //this.tblStudentsTableAdapter.Fill(this.timeTableAppDataSet85.tblStudents);

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnupd_Click(object sender, EventArgs e)
        {

            try
            {
                int serialNumber;

                if (!TryGetSerialNumber(
                    out serialNumber))
                {
                    return;
                }

                string cons =
                    ConfigurationManager
                    .ConnectionStrings["db"]
                    .ConnectionString;

                // -------------------------------------------------
                // UPDATE SQL
                // -------------------------------------------------

                using (SqlConnection cn =
                    new SqlConnection(cons))
                using (SqlCommand cmd =
                    new SqlCommand(
                        "uspUpdStuBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);
                    cmd.Parameters.AddWithValue("@schoolName", txtsnm.Text);
                    cmd.Parameters.AddWithValue("@class", txtcls.Text);
                    cmd.Parameters.AddWithValue("@period", txtprd.Text);
                    cmd.Parameters.AddWithValue("@monday", txtmon.Text);
                    cmd.Parameters.AddWithValue("@tuesday", txttue.Text);
                    cmd.Parameters.AddWithValue("@wednesday", txtwed.Text);
                    cmd.Parameters.AddWithValue("@thursday", txtthu.Text);
                    cmd.Parameters.AddWithValue("@friday", txtfri.Text);
                    cmd.Parameters.AddWithValue("@saturday", txtsat.Text);
                    cmd.Parameters.AddWithValue("@sunday", txtsun.Text);
                    
                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // --1-----------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in Students.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["SerialNumber"] = serialNumber;
                        row["schoolName"] = txtsnm.Text;
                        row["class"] = txtcls.Text;
                        row["period"] = txtprd.Text;
                        row["monday"] = txtmon.Text;
                        row["tuesday"] = txttue.Text;
                        row["wednesday"] = txtwed.Text;
                        row["thursday"] = txtthu.Text;
                        row["friday"] = txtfri.Text;
                        row["saturday"] = txtsat.Text;
                        row["sunday"] = txtsun.Text;


                        break;
                    }
                }

                textclear();

                isSaved = false;

                MessageBox.Show(
                    "Record updated successfully.",
                    "Update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //string sp = "uspUpdStuBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);

            //string schoolName = txtsnm.Text;
            //string className = txtcls.Text;
            //string period = txtprd.Text;
            //string monday = txtmon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;

            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);


            //cmd.Parameters.AddWithValue("SchoolName", schoolName);
            //cmd.Parameters.AddWithValue("Class", className);
            //cmd.Parameters.AddWithValue("Period", period);
            //cmd.Parameters.AddWithValue("Monday", monday);
            //cmd.Parameters.AddWithValue("Tuesday", tuesday);
            //cmd.Parameters.AddWithValue("Wednesday", wednesday);
            //cmd.Parameters.AddWithValue("Thursday", thursday);
            //cmd.Parameters.AddWithValue("Friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("Sunday", sunday);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblStudentsTableAdapter.Fill(this.timeTableAppDataSet85.tblStudents);
        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            if (!TryGetSerialNumber(out int serialNumber))
            {
                return;
            }
            DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this record?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                string connString =
                    ConfigurationManager
                    .ConnectionStrings["db"]
                    .ConnectionString;

                // -------------------------------------------------
                // DELETE FROM SQL
                // -------------------------------------------------

                using (SqlConnection cn =
                    new SqlConnection(connString))
                using (SqlCommand cmd =
                    new SqlCommand(
                        "UspDelPrcBIBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // DELETE FROM CURRENT MyTable
                // -------------------------------------------------

                foreach (DataRow row in Students.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        Students.Rows.Remove(row);
                        break;
                    }
                }

                // -------------------------------------------------
                // UPDATE GRID
                // -------------------------------------------------

                // -------------------------------------------------
                // UPDATE COMBOBOX
                // -------------------------------------------------

                UpdateSerialNumberComboBox();

                   textclear();

                isSaved = false;

                MessageBox.Show(
                    "Record deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }


            //else
            //{
            //    DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //        string storedProcedure = "uspDelStudBySN";

            //        using (SqlConnection cn = new SqlConnection(connString))
            //        {
            //            using (SqlCommand cmd = new SqlCommand(storedProcedure, cn))
            //            {
            //                cmd.CommandType = CommandType.StoredProcedure;
            //                int SerialNumber = int.Parse(comboBoxSN.Text);

            //                cn.Open();
            //                cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber);
            //                cmd.ExecuteNonQuery();
            //                cn.Close();
            //                MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                textclear();
            //                this.tblStudentsTableAdapter.Fill(this.timeTableAppDataSet85.tblStudents);

            //            }
            //        }
            //    }
            //}

        }

        private void btnvmt_Click(object sender, EventArgs e)
        {
            ViewRelativesTable objvst = new ViewRelativesTable(this.Students);
             objvst.ShowDialog();
        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            ForMe objpst = new ForMe(Students);
            objpst.ShowDialog();
        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Student Table?",
                    "Student New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Students.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Students;

                // TextBoxes clear
                textclear();

                // Serial Number clear
                comboBoxSN.DataSource = null;
                comboBoxSN.Items.Clear();
                comboBoxSN.Text = "";
                // New file
                filePath = "";
                isSaved = true;

                MessageBox.Show(
                    "Student New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void btnmpg_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void MenuItemtea_Click(object sender, EventArgs e)
        {
            DialogResult result =
    MessageBox.Show(
        "Are you sure you want to create a new Class Table?",
        "Class New Table",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                 "Class New table created successfully.",
                 "New",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Information);

                MyClass objmyc = new MyClass();
                objmyc.ShowDialog();
             
            
            }
        }
        private void MenuItemprc_Click(object sender, EventArgs e)
        {
            DialogResult result =
    MessageBox.Show(
        "Are you sure you want to create a new Principal Table?",
        "Principal New Table",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Principal New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Principle objprc = new Principle();
                objprc.ShowDialog();


            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Student Table?",
                    "Student New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Students.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Students;

                // TextBoxes clear
                textclear();

                // Serial Number clear
                comboBoxSN.DataSource = null;
                comboBoxSN.Items.Clear();
                comboBoxSN.Text = "";
                // New file
                filePath = "";
                isSaved = true;

                MessageBox.Show(
                    "Student New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void ownerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result =
    MessageBox.Show(
        "Are you sure you want to create a new Owner Table?",
        "Owner New Table",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Owner New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Own objown = new Own();
                objown.ShowDialog();


            }
        }

        private void empToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Pray objpray = new Pray();
            objpray.ShowDialog();
        }

        private void MenuItemfme_Click(object sender, EventArgs e)
        {
            TableForMe objmyt = new TableForMe();
            objmyt.ShowDialog();
        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void MenuItemshp_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void asAnOwnerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Principle objprc = new Principle();
            objprc.ShowDialog();
        }

        private void MenuItemfst_Click(object sender, EventArgs e)
        {
            Own objown = new Own();
            objown.ShowDialog();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnsv_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    SaveAsTETE();
                }
                else
                {
                    SaveDataGridViewToTETE(
                        filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Student Table data saved successfully.",
                        "Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void btnsvt_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    SaveAsTETE();
                }
                else
                {
                    SaveDataGridViewToTETE(
                        filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Student Table data saved successfully.",
                        "Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void MenuItemsav_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    SaveAsTETE();
                }
                else
                {
                    SaveDataGridViewToTETE(
                        filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Student Table data saved successfully.",
                        "Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAsTETE();
        }

        private void educationTimeTableToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog =
                    new OpenFileDialog();

                openFileDialog.Title =
                    "Open Student Table File";

                openFileDialog.Filter =
                    "Student Table Files (*.tete)|*.tete";

                openFileDialog.Multiselect =
                    false;

                if (openFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    string selectedPath =
                        openFileDialog.FileName;

                    OpenTETEFile(
                        selectedPath);

                    filePath =
                        selectedPath;

                    isSaved = true;

                    MessageBox.Show(
                        "Student Table file opened successfully.",
                        "Open",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void btnts_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }
    }
}
