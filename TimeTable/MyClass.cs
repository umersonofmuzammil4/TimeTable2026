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

    public partial class MyClass : IconForm
    {

        private DataTable HelpRelativesPage = new DataTable();
        private DataTable HelpTravelNotes = new DataTable();
        private DataTable Class = new DataTable();
        private DataTable ClassDnB = new DataTable();
        private DataTable Principle = new DataTable();
        private DataTable Students = new DataTable();
        private DataTable Owners = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        public MyClass()
        {
            InitializeComponent();
            InitTables();
        }
        //private MyTargets targetForm = null;
        //private PlanningForLife planningForm = null;
        //private TableForMe timeTableForm = null;

        private void textclear()
        {
            txtstm.Clear();
            txtetm.Clear();
            txttue.Clear();
            txtwed.Clear();
            txtthu.Clear();
            txtfri.Clear();
            txtsat.Clear();
            txtsun.Clear();
            txtprd.Clear();
            txtMon.Clear();
            
            txtnts.Clear();
            
            txtstm.Focus();

        }

        private void textclearCD()
        {
            txtady.Clear();
            txtdin.Clear();
            txtpcn.Clear();
            txtesy.Clear();
            txtset.Clear();
            txtdin.Focus();
        }

        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
            Class.Columns.Clear();
            Class.Columns.Add("SerialNumber", typeof(int));
            Class.Columns.Add("StartTime");
            Class.Columns.Add("EndTime");
            Class.Columns.Add("Period");
            Class.Columns.Add("Monday");
            Class.Columns.Add("Tuesday");
            Class.Columns.Add("Wednesday");
            Class.Columns.Add("Thursday");
            Class.Columns.Add("Friday");
            Class.Columns.Add("Saturday");
            Class.Columns.Add("Sunday");
            Class.Columns.Add("Notes");

            // ---------- ClassDnB table (Grid 2) ----------
            ClassDnB.Columns.Clear();
            ClassDnB.Columns.Add("SerialNumber", typeof(int));
            ClassDnB.Columns.Add("DepartmentName");
            ClassDnB.Columns.Add("EducationSystem");
            ClassDnB.Columns.Add("ProgramOrCourse");
            ClassDnB.Columns.Add("SemesterOrTerm");
            ClassDnB.Columns.Add("AvailableTimesAndDays");

            //dataGridView2.DataSource = null;
            //dataGridView2.DataSource = ClassDnB;
        }

        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Class Table File";

                saveFileDialog.Filter =
                    "Class Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Class Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Class Table file saved successfully.",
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

//        private void SaveDataGridViewToTETE(string path)
//        {
//            DataTable dt =
//                new DataTable("Class Table");


//            dt.Columns.Add(
//                "SerialNumber",
//                typeof(int));

//            dt.Columns.Add("StartTime");
//            dt.Columns.Add("EndTime");
//            dt.Columns.Add("Period");
//            dt.Columns.Add("Monday");
//            dt.Columns.Add("Tuesday");
//            dt.Columns.Add("Wednesday");
//            dt.Columns.Add("Thursday");
//            dt.Columns.Add("Friday");
//            dt.Columns.Add("Saturday");
//            dt.Columns.Add("Sunday");
//            dt.Columns.Add("Notes");
//            dt.Columns.Add("DepartmentName");
//            dt.Columns.Add("EducationSystem");
//            dt.Columns.Add("ProgramOrCourse");
//            dt.Columns.Add("SemesterOrTerm");
//            dt.Columns.Add("AvailableTimesAndDays");

//            foreach (DataRow sourceRow in Class.Rows)
//            {
//                DataRow row = dt.NewRow();

//                row["SerialNumber"] =
//                    Convert.ToInt32(
//                        sourceRow["SerialNumber"]);

//               row["StartTime"] = sourceRow["StartTime"].ToString();
//row["EndTime"] = sourceRow["EndTime"].ToString();
//row["Period"] = sourceRow["Period"].ToString();
//row["Monday"] = sourceRow["Monday"].ToString();
//row["Tuesday"] = sourceRow["Tuesday"].ToString();
//row["Wednesday"] = sourceRow["Wednesday"].ToString();
//row["Thursday"] = sourceRow["Thursday"].ToString();
//row["Friday"] = sourceRow["Friday"].ToString();
//row["Saturday"] = sourceRow["Saturday"].ToString();
//row["Sunday"] = sourceRow["Sunday"].ToString();
//row["Notes"] = sourceRow["Notes"].ToString();
//                row["DepartmentName"] = sourceRow["DepartmentName"].ToString();
//                row["EducationSystem"] = sourceRow["EducationSystem"].ToString();
//                row["ProgramOrCourse"] = sourceRow["ProgramOrCourse"].ToString();
//                row["SemesterOrTerm"] = sourceRow["SemesterOrTerm"].ToString();
//                row["AvailableTimesAndDays"] = sourceRow["AvailableTimesAndDays"].ToString();

//                dt.Rows.Add(row);
//            }

//            dt.WriteXml(
//                path,
//                XmlWriteMode.WriteSchema);
//        }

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
            //if (string.IsNullOrWhiteSpace(comboBox1.Text))
            //{
            //    MessageBox.Show(
            //        "Please select the SerialNumber.",
            //        "Information",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Information);

            //    return false;
            //}

            if (!int.TryParse(comboBoxSN.Text, out serialNumber))
            {
                MessageBox.Show(
                    "Invalid SerialNumber.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }

            //if (!int.TryParse(comboBoxSN.Text, out serialNumber))
            //{
            //    MessageBox.Show(
            //        "Invalid SerialNumber.",
            //        "Error",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Error);

            //    return false;
            //}

            return true;

        }

        private bool TryGetSerialNumberDB(out int serialNumberDnB)
        {
            serialNumberDnB = 0;

            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Please select the SerialNumber.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (!int.TryParse(comboBox1.Text, out serialNumberDnB))
            {
                MessageBox.Show("Invalid SerialNumber.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;   
        }

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in Class.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
            }
        }

        private void UpdateSerialNumberComboBoxDnB()
        {

            comboBox1.DataSource = null;
            comboBox1.Items.Clear();
            comboBox1.Text = "";

            foreach (DataRow row in ClassDnB.Rows)
            {
                comboBox1.Items.Add(
                    row["SerialNumber"].ToString());

            }
        }
        private void SaveDataGridViewToTETE(string path)
        {
            DataSet ds = new DataSet("ClassFile");

            DataTable t1 = Class.Copy();
            t1.TableName = "ClassTable";

            DataTable t2 = ClassDnB.Copy();
            t2.TableName = "ClassDetails";

            ds.Tables.Add(t1);
            ds.Tables.Add(t2);

            ds.WriteXml(path, XmlWriteMode.WriteSchema);
        }

        private void OpenTETEFile(string path)
        {
            try
            {
                DataSet ds = new DataSet();
                ds.ReadXml(path);

                if (!ds.Tables.Contains("ClassTable") || !ds.Tables.Contains("ClassDetails"))
                {
                    MessageBox.Show("This file is not a valid Class Table .tete file.",
                        "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Class.Clear();
                foreach (DataRow r in ds.Tables["ClassTable"].Rows)
                    Class.ImportRow(r);

                ClassDnB.Clear();
                foreach (DataRow r in ds.Tables["ClassDetails"].Rows)
                    ClassDnB.ImportRow(r);

                dataGridView1.DataSource = Class;
                dataGridView2.DataSource = ClassDnB;

                UpdateSerialNumberComboBox();
                filePath = path;
                isSaved = true;
                UpdateSerialNumberComboBoxDnB();
                filePath = path;
                isSaved = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //        private void OpenTETEFile(string path)
        //        {
        //            try
        //            {
        //                DataTable dt =
        //                    new DataTable();

        //                dt.ReadXml(path);

        //                // -------------------------------------------------
        //                // CHECK FILE COLUMNS
        //                // -------------------------------------------------

        //                string[] requiredColumns =
        // {
        //    "SerialNumber",
        //    "StartTime",
        //"EndTime",
        //"Period",
        //"Monday",
        //"Tuesday",
        //"Wednesday",
        //"Thursday",
        //"Friday",
        //"Saturday",
        //"Sunday",
        //"Notes",
        //"DepartmentName",
        //"EducationSystem",
        //"ProgramOrCourse",
        //"SemesterOrTerm",
        //"AvailableTimesAndDays"

        //};
        //                foreach (string column in requiredColumns)
        //                {
        //                    if (!dt.Columns.Contains(column))
        //                    {
        //                        MessageBox.Show(
        //                            "This file is not a valid Class Table .tete file.",
        //                            "Invalid File",
        //                            MessageBoxButtons.OK,
        //                            MessageBoxIcon.Warning);

        //                        return;
        //                    }
        //                }

        //                // -------------------------------------------------
        //                // RESTORE FILE TO SQL
        //                // -------------------------------------------------

        //                RestoreTETEToSQL(dt);

        //                // -------------------------------------------------
        //                // CLEAR CURRENT MEMORY TABLE
        //                // -------------------------------------------------

        //                Class.Clear();

        //                // -------------------------------------------------
        //                // LOAD FILE DATA INTO MyTable
        //                // -------------------------------------------------

        //                foreach (DataRow oldRow in dt.Rows)
        //                {
        //                    DataRow newRow =
        //                        Class.NewRow();

        //                    newRow["SerialNumber"] =
        //    Convert.ToInt32(
        //        oldRow["SerialNumber"]);

        //                    newRow["StartTime"] =
        //     oldRow["StartTime"].ToString();

        //                    newRow["EndTime"] =
        //                        oldRow["EndTime"].ToString();

        //                    newRow["Period"] =
        //                        oldRow["Period"].ToString();

        //                    newRow["Monday"] =
        //                        oldRow["Monday"].ToString();

        //                    newRow["Tuesday"] =
        //                        oldRow["Tuesday"].ToString();


        private void RestoreTETEToSQL(DataTable dt)
        {
            string cons =
                ConfigurationManager.ConnectionStrings["db"].ConnectionString;

            // -------------------------------------------------
            // CHECK FILE DATA
            // -------------------------------------------------

            if (dt == null)
            {
                throw new Exception(
                    "The Class Table .tete file contains no data.");
            }

            string[] requiredColumns =
            {
        "SerialNumber",
     "StartTime",
"EndTime",
"Period",
"Monday",
"Tuesday",
"Wednesday",
"Thursday",
"Friday",
"Saturday",
"Sunday",
"Notes",
"DepartmentName",
"EducationSystem",
"ProgramOrCourse",
"SemesterOrTerm",
"AvailableTimesAndDays"
};

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid Class Table .tete file. " +
                        "Column '" + columnName +
                        "' is missing.");
                }
            }


        }
        private void button3_Click(object sender, EventArgs e)
        {
            TimeTablesClass objttc = new TimeTablesClass();
            objttc.ShowDialog();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 objnw = new Form2();
            objnw.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objf2 = new Form2();
            objf2.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void tableLayoutPanel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnsubbk_Click(object sender, EventArgs e)
        {
            Books objbk = new Books();
            objbk.ShowDialog();
        }

        private void btnpln_Click(object sender, EventArgs e)
        {
            Planning objpln = new Planning();
            objpln.ShowDialog();
        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {
//            Staff objstf = new Staff();
  //          objstf.ShowDialog();
        }

        private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shop objsp = new Shop();
            objsp.ShowDialog();
        }

        private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Children objcdn = new Children();
            //objcdn.ShowDialog();
        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ForMe objfrm = new ForMe();
            objfrm.ShowDialog();
        }

        private void mitEduPrin_Click(object sender, EventArgs e)
        {
            Principle objprc = new Principle();
            objprc.ShowDialog();
        }

        private void asAnOwnerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Own objown = new Own();
            objown.ShowDialog();
        }

        private void forStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stu objstu = new Stu();
            objstu.ShowDialog();
        }

        private void clenderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Clender objcdr = new Clender();
            //objcdr.ShowDialog();
        }

        private void myPlainingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Planning objpl = new Planning();
            objpl.ShowDialog();
        }

        private void btntt_Click(object sender, EventArgs e)
        {
            TimeTablesClass objttc = new TimeTablesClass();
            objttc.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Books objbk = new Books();
            objbk.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MyPlannings objmyp = new MyPlannings();
            objmyp.ShowDialog();
        }

        private void btnts_Click(object sender, EventArgs e)
        {
            MoreStudents objmors = new MoreStudents();
            objmors.ShowDialog();
        }

        private void btnprc_Click(object sender, EventArgs e)
        {
            Principle objprc = new Principle();
            objprc.ShowDialog();
        }

        private void btntea_Click(object sender, EventArgs e)
        {
            Stu objstu = new Stu();
            objstu.ShowDialog();
        }

        private void btnown_Click(object sender, EventArgs e)
        {
            Own objown = new Own();
            objown.ShowDialog();
        }

        private void MyClass_Load(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MyClass_Load_1(object sender, EventArgs e)
        {
            Class.Columns.Clear();

            Class.Columns.Add("SerialNumber", typeof(int));
            Class.Columns.Add("StartTime");
            Class.Columns.Add("EndTime");
            Class.Columns.Add("Period");
            Class.Columns.Add("Monday");
            Class.Columns.Add("Tuesday");
            Class.Columns.Add("Wednesday");
            Class.Columns.Add("Thursday");
            Class.Columns.Add("Friday");
            Class.Columns.Add("Saturday");
            Class.Columns.Add("Sunday");
            Class.Columns.Add("Notes");

            ClassDnB.Columns.Clear();
            
            ClassDnB.Columns.Add("SerialNumber", typeof(int));
            ClassDnB.Columns.Add("DepartmentName");
            ClassDnB.Columns.Add("EducationSystem");
            ClassDnB.Columns.Add("ProgramOrCourse");
            ClassDnB.Columns.Add("SemesterOrTerm");
            ClassDnB.Columns.Add("AvailableTimesAndDays");

            // TODO: This line of code loads data into the 'timeTableAppDataSet92.tblClassDnB' table. You can move, or remove it, as needed.
            //this.tblClassDnBTableAdapter1.Fill(this.timeTableAppDataSet92.tblClassDnB);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet91.tblClassDnB' table. You can move, or remove it, as needed.
            //this.tblClassDnBTableAdapter.Fill(this.timeTableAppDataSet91.tblClassDnB);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet9.tblClass' table. You can move, or remove it, as needed.
            //this.tblClassTableAdapter.Fill(this.timeTableAppDataSet9.tblClass);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet91.tblClass' table. You can move, or remove it, as needed.
            ////this.tblClassTableAdapter.Fill(this.timeTableAppDataSet91.tblClass);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet80.tblPrinciple' table. You can move, or remove it, as needed.
            ////this.tblPrincipleTableAdapter.Fill(this.timeTableAppDataSet80.tblPrinciple);
            ////// TODO: This line of code loads data into the 'timeTableAppDataSet75.tblMyClass' table. You can move, or remove it, as needed.
            //this.tblMyClassTableAdapter3.Fill(this.timeTableAppDataSet75.tblMyClass);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet74.tblMyClass' table. You can move, or remove it, as needed.
            //this.tblMyClassTableAdapter2.Fill(this.timeTableAppDataSet74.tblMyClass);
            // TODO: This line of code loads data into the 'timeTableAppDataSet73.tblMyClass' table. You can move, or remove it, as needed.
            //this.tblMyClassTableAdapter1.Fill(this.timeTableAppDataSet73.tblMyClass);
            // TODO: This line of code loads data into the 'timeTableAppDataSet72.tblMyClass' table. You can move, or remove it, as needed.
            //this.tblMyClassTableAdapter.Fill(this.timeTableAppDataSet72.tblMyClass);
            //dataGridView1.Rows.Clear();

            dataGridView1.DataSource = Class;
            dataGridView2.DataSource = ClassDnB;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;

            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            // Long text show karne ke liye
            dataGridView2.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Class Table?",
                    "Class New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Class.Clear();
                ClassDnB.Clear();
                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Class;
                dataGridView2.DataSource = ClassDnB;
                // TextBoxes clear
                textclear();
                textclearCD();
                // Serial Number clear
                comboBoxSN.DataSource = null;
                comboBoxSN.Items.Clear();
                comboBoxSN.Text = "";

                comboBox1.DataSource = null;
                comboBox1.Items.Clear();
                comboBox1.Text = "";

                // New file
                filePath = "";
                isSaved = true;

                MessageBox.Show(
                    "Class New table created successfully.",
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

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddClass", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@StartTime", txtstm.Text);
                    cmd.Parameters.AddWithValue("@EndTime", txtetm.Text);
                    cmd.Parameters.AddWithValue("@Period", txtprd.Text);
                    cmd.Parameters.AddWithValue("@Monday", txtMon.Text);
                    cmd.Parameters.AddWithValue("@Tuesday", txttue.Text);
                    cmd.Parameters.AddWithValue("@Wednesday", txtwed.Text);
                    cmd.Parameters.AddWithValue("@Thursday", txtthu.Text);
                    cmd.Parameters.AddWithValue("@Friday", txtfri.Text);
                    cmd.Parameters.AddWithValue("@Saturday", txtsat.Text);
                    cmd.Parameters.AddWithValue("@Sunday", txtsun.Text);
                    cmd.Parameters.AddWithValue("@Notes", txtnts.Text);
                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = Class.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = Class.NewRow();

                row["SerialNumber"] = serialNumber;
                row["StartTime"] = txtstm.Text;
                row["EndTime"] = txtetm.Text;
                row["Period"] = txtprd.Text;
                row["Monday"] = txtMon.Text;
                row["Tuesday"] = txttue.Text;
                row["Wednesday"] = txtwed.Text;
                row["Thursday"] = txtthu.Text;
                row["Friday"] = txtfri.Text;
                row["Saturday"] = txtsat.Text;
                row["Sunday"] = txtsun.Text;
                row["Notes"] = txtnts.Text;

                Class.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Class Table record added successfully.",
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


            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //string cons2 = "uspAddClass";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //string startTime = txtstm.Text;
            //string endTime = txtetm.Text;
            //string period = txtprd.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("StartTime", startTime);
            //cmd.Parameters.AddWithValue("EndTime", endTime);
            //cmd.Parameters.AddWithValue("Period", period);
            //cmd.Parameters.AddWithValue("Monday", monday);
            //cmd.Parameters.AddWithValue("Tuesday", tuesday);
            //cmd.Parameters.AddWithValue("Wednesday", wednesday);
            //cmd.Parameters.AddWithValue("Thursday", thursday);
            //cmd.Parameters.AddWithValue("Friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("Sunday", sunday);
            //cmd.Parameters.AddWithValue("Notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblClassTableAdapter.Fill(this.timeTableAppDataSet9.tblClass);
            //textclear();            
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnvmtt_Click(object sender, EventArgs e)
        {
            Form3 objfrm3 = new Form3(this.Class);
            objfrm3.ShowDialog();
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
                        "uspUpdClsBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cmd.Parameters.AddWithValue("@StartTime", txtstm.Text);
                    cmd.Parameters.AddWithValue("@EndTime", txtetm.Text);
                    cmd.Parameters.AddWithValue("@Period", txtprd.Text);
                    cmd.Parameters.AddWithValue("@Monday", txtMon.Text);
                    cmd.Parameters.AddWithValue("@Tuesday", txttue.Text);
                    cmd.Parameters.AddWithValue("@Wednesday", txtwed.Text);
                    cmd.Parameters.AddWithValue("@Thursday", txtthu.Text);
                    cmd.Parameters.AddWithValue("@Friday", txtfri.Text);
                    cmd.Parameters.AddWithValue("@Saturday", txtsat.Text);
                    cmd.Parameters.AddWithValue("@Sunday", txtsun.Text);
                    cmd.Parameters.AddWithValue("@Notes", txtnts.Text);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in Class.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["SerialNumber"] = serialNumber;
                        row["StartTime"] = txtstm.Text;
                        row["EndTime"] = txtetm.Text;
                        row["Period"] = txtprd.Text;
                        row["Monday"] = txtMon.Text;
                        row["Tuesday"] = txttue.Text;
                        row["Wednesday"] = txtwed.Text;
                        row["Thursday"] = txtthu.Text;
                        row["Friday"] = txtfri.Text;
                        row["Saturday"] = txtsat.Text;
                        row["Sunday"] = txtsun.Text;
                        row["Notes"] = txtnts.Text;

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
            //string sp = "uspUpdClsBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);

            //string startTime = txtstm.Text;
            //string endTime = txtetm.Text;
            //string period = txtprd.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            //cmd.Parameters.AddWithValue("StartTime", startTime);
            //cmd.Parameters.AddWithValue("EndTime", endTime);
            //cmd.Parameters.AddWithValue("Period", period);
            //cmd.Parameters.AddWithValue("Monday", monday);
            //cmd.Parameters.AddWithValue("Tuesday", tuesday);
            //cmd.Parameters.AddWithValue("Wednesday", wednesday);
            //cmd.Parameters.AddWithValue("Thursday", thursday);
            //cmd.Parameters.AddWithValue("Friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("Sunday", sunday);
            //cmd.Parameters.AddWithValue("Notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblClassTableAdapter.Fill(this.timeTableAppDataSet9.tblClass);
            //textclear();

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
                        "uspDelClsBySN",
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

                foreach (DataRow row in Class.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        Class.Rows.Remove(row);
                        break;
                    }
                }

                // -------------------------------------------------
                // UPDATE GRID
                // -------------------------------------------------

                //dataGridView1.DataSource = null;
                //dataGridView1.DataSource = MyTable;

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


            //if (comboBoxSN.Text == string.Empty)
            //{
            //    MessageBox.Show("Please check the SerialNumber.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //        string storedProcedure = "uspDelClsBySN";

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
            //                this.tblClassTableAdapter.Fill(this.timeTableAppDataSet9.tblClass);
            //            }
            //        }
            //    }
            //}

        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            HelpRelativesPages objpctt = new HelpRelativesPages(Class);
            objpctt.ShowDialog();
        }

        private void MenuItemnew_Click(object sender, EventArgs e)
        {

        }

        private void MenuItemprc_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Principle Table?",
                    "Principle New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
        
                MessageBox.Show(
                    "Principle New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Principle objprc = new Principle();
                objprc.ShowDialog();

            }

        }

        private void MenuItempray_Click(object sender, EventArgs e)
        {
            Pray objpray = new Pray();
            objpray.ShowDialog();
        }

        private void MenuItemfme_Click(object sender, EventArgs e)
        {
            TableForMe objfme = new TableForMe();
            objfme.ShowDialog();
        }

        private void MenuItemtrv_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void MenuItemshp_Click(object sender, EventArgs e)
        {
            Shop objshp    = new Shop();
            objshp.ShowDialog();
        }

        private void MenuItembus_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void MenuItemaap_Click(object sender, EventArgs e)
        {
            
                Principle objprc = new Principle();
                objprc.ShowDialog();
            
        }

        private void MenuItemfst_Click(object sender, EventArgs e)
        {
            
                Stu objstu = new Stu();
                objstu.ShowDialog();
            
        }

        private void MenuItemaao_Click(object sender, EventArgs e)
        {
                Own objown = new Own();
                objown.ShowDialog();
        
        }

        private void howToUseThispageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpEduPage objhep = new HelpEduPage();
            objhep.ShowDialog();
        }

        private void MenuItemstu_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Students Table?",
                    "Students New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove

                MessageBox.Show(
                    "Students New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Stu objstu = new Stu();
                objstu.ShowDialog();


            }

        }

        private void teacherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Class Table?",
                    "Class New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Class.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Class;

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
                    "Class New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MenuItemown_Click(object sender, EventArgs e)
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

        private void txtsat_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxSN_SelectedIndexChanged(object sender, EventArgs e)
        {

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
                        "Class Table data saved successfully.",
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

        private void btnabd_Click(object sender, EventArgs e)
        {
            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddClsDnB", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DepartmentName", txtdin.Text);
                    cmd.Parameters.AddWithValue("@EducationSystem", txtesy.Text);
                    cmd.Parameters.AddWithValue("@ProgramOrCourse", txtpcn.Text);
                    cmd.Parameters.AddWithValue("@SemesterOrTerm", txtset.Text);
                    cmd.Parameters.AddWithValue("@AvailableTimesAndDays", txtady.Text);
                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int SerialNumberDnB = ClassDnB.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = ClassDnB.NewRow();

                row["SerialNumber"] = SerialNumberDnB;
                row["DepartmentName"] = txtdin.Text;
                row["EducationSystem"] = txtesy.Text;
                row["ProgramOrCourse"] = txtpcn.Text;
                row["SemesterOrTerm"] = txtset.Text;
                row["AvailableTimesAndDays"] = txtady.Text;


                ClassDnB.Rows.Add(row);
                UpdateSerialNumberComboBoxDnB();
                textclearCD();
                isSaved = false;

                MessageBox.Show(
    "Class Details Table record added successfully.",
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

            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //string cons2 = "uspAddClsDnB";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //string departmentName = txtdin.Text;
            //string educationSystem = txtesy.Text;
            //string programOrCourse = txtpcn.Text;
            //string semesterOrTerm = txtset.Text;
            //string availableTimesAndDays = txtady.Text;


            //cmd.Parameters.AddWithValue("DepartmentName", departmentName);
            //cmd.Parameters.AddWithValue("EducationSystem", educationSystem);
            //cmd.Parameters.AddWithValue("ProgramOrCourse", programOrCourse);
            //cmd.Parameters.AddWithValue("SemesterOrTerm", semesterOrTerm);
            //cmd.Parameters.AddWithValue("AvailableTimesAndDays", availableTimesAndDays);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblClassDnBTableAdapter.Fill(this.timeTableAppDataSet91.tblClassDnB);
            //textclear();

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
           try
            {
                int SerialNumberDn;

                if (!TryGetSerialNumberDB(
                    out SerialNumberDn))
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
                        "UpdClsDnBBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;
                    //                int serialNumber = Convert.ToInt32(
                    //    dataGridView1.CurrentRow.Cells["SerialNumber"].Value
                    //);
                    //                cmd.Parameters.AddWithValue(
                    //                    "@SerialNumberDB",
                    //                    serialNumberDBDataGridViewTextBoxColumn);
                    cmd.Parameters.AddWithValue(
                               "@SerialNumberDB",
                               SerialNumberDn);


                    cmd.Parameters.AddWithValue("@DepartmentName", txtdin.Text);
                    cmd.Parameters.AddWithValue("@EducationSystem", txtesy.Text);
                    cmd.Parameters.AddWithValue("@ProgramOrCourse", txtpcn.Text);
                    cmd.Parameters.AddWithValue("@SemesterOrTerm", txtset.Text);
                    cmd.Parameters.AddWithValue("@AvailableTimesAndDays", txtady.Text);

                    cn.Open();
                      cmd.ExecuteNonQuery();

                    //int affected = cmd.ExecuteNonQuery();
                    //if (affected == 0)
                    //{
                    //    MessageBox.Show("No row was updated. Please check the SerialNumber.");
                    //    return;
                    //}
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in ClassDnB.Rows)
                {

                    //if (Convert.ToInt32(row["serialNumberDBDataGridViewTextBoxColumn"]) ==
                    //    Convert.ToInt32(comboBox1.Text))


                    if (Convert.ToInt32(row["SerialNumberDnB"]) == SerialNumberDn)
                        

                    //if (Convert.ToInt32(row["SerialNumberDB"]) ==
                    //    Convert.ToInt32(comboBox1.Text))

                        //if (Convert.ToInt32(row["SerialNumber"]) == serialNumberDB)
                    {
                        row["SerialNumberDnB"] = SerialNumberDn;
                        row["DepartmentName"] = txtdin.Text;
                        row["EducationSystem"] = txtesy.Text;
                        row["ProgramOrCourse"] = txtpcn.Text;
                        row["SemesterOrTerm"] = txtset.Text;
                        row["AvailableTimesAndDays"] = txtady.Text;
                        break;
                    }
                }
                
                textclearCD();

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


            //try
            //{
            //    int serialNumber;

            //    if (!TryGetSerialNumber(
            //        out serialNumber))
            //    {
            //        return;
            //    }

            //    string cons =
            //        ConfigurationManager
            //        .ConnectionStrings["db"]
            //        .ConnectionString;

            //    // -------------------------------------------------
            //    // UPDATE SQL
            //    // -------------------------------------------------

            //    using (SqlConnection cn =
            //        new SqlConnection(cons))
            //    using (SqlCommand cmd =
            //        new SqlCommand(
            //            "uspUpdClsBySN",
            //            cn))
            //    {
            //        cmd.CommandType =
            //            CommandType.StoredProcedure;

            //        cmd.Parameters.AddWithValue(
            //            "@SerialNumber",
            //            serialNumber);

            //        cmd.Parameters.AddWithValue("@StartTime", txtstm.Text);
            //        cmd.Parameters.AddWithValue("@EndTime", txtetm.Text);
            //        cmd.Parameters.AddWithValue("@Period", txtprd.Text);
            //        cmd.Parameters.AddWithValue("@Monday", txtMon.Text);
            //        cmd.Parameters.AddWithValue("@Tuesday", txttue.Text);
            //        cmd.Parameters.AddWithValue("@Wednesday", txtwed.Text);
            //        cmd.Parameters.AddWithValue("@Thursday", txtthu.Text);
            //        cmd.Parameters.AddWithValue("@Friday", txtfri.Text);
            //        cmd.Parameters.AddWithValue("@Saturday", txtsat.Text);
            //        cmd.Parameters.AddWithValue("@Sunday", txtsun.Text);
            //        cmd.Parameters.AddWithValue("@Notes", txtnts.Text);

            //        cn.Open();

            //        cmd.ExecuteNonQuery();
            //    }

            //    // -------------------------------------------------
            //    // UPDATE CURRENT MyTable
            //    // -------------------------------------------------


            //    foreach (DataRow row in Class.Rows)
            //    {
            //        if (Convert.ToInt32(row["SerialNumber"]) ==
            //            Convert.ToInt32(comboBoxSN.Text))
            //        {
            //            row["SerialNumber"] = serialNumber;
            //            row["StartTime"] = txtstm.Text;
            //            row["EndTime"] = txtetm.Text;
            //            row["Period"] = txtprd.Text;
            //            row["Monday"] = txtMon.Text;
            //            row["Tuesday"] = txttue.Text;
            //            row["Wednesday"] = txtwed.Text;
            //            row["Thursday"] = txtthu.Text;
            //            row["Friday"] = txtfri.Text;
            //            row["Saturday"] = txtsat.Text;
            //            row["Sunday"] = txtsun.Text;
            //            row["Notes"] = txtnts.Text;

            //            break;
            //        }
            //    }

            //    textclear();

            //    isSaved = false;

            //    MessageBox.Show(
            //        "Record updated successfully.",
            //        "Update",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Information);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(
            //        ex.Message,
            //        "Error",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Error);
            //}
            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //string sp = "uspUpdateClassDnBBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);

            //string departmentName = txtdin.Text;
            //string educationSystem = txtesy.Text;
            //string programOrCourse = txtpcn.Text;
            //string semesterOrTerm = txtset.Text;
            //string availableTimesAndDays = txtady.Text;


            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            //cmd.Parameters.AddWithValue("DepartmentName", departmentName);
            //cmd.Parameters.AddWithValue("EducationSystem", educationSystem);
            //cmd.Parameters.AddWithValue("ProgramOrCourse", programOrCourse);
            //cmd.Parameters.AddWithValue("SemesterOrTerm", semesterOrTerm);
            //cmd.Parameters.AddWithValue("AvailableTimesAndDays", availableTimesAndDays);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblClassDnBTableAdapter.Fill(this.timeTableAppDataSet91.tblClassDnB);


        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnddb_Click(object sender, EventArgs e)
        {

           if (!TryGetSerialNumberDB(out int serialNumberDB))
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
                        "DelClsDnBBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumberDB",
                        serialNumberDB);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // DELETE FROM CURRENT MyTable
                // -------------------------------------------------

                foreach (DataRow row in ClassDnB.Select())
                {
                    if (Convert.ToInt32(row["SerialNumberDnB"]) == serialNumberDB)
                    {
                        ClassDnB.Rows.Remove(row);
                        break;
                    }
                }

                // -------------------------------------------------
                // UPDATE GRID
                // -------------------------------------------------

                //dataGridView1.DataSource = null;
                //dataGridView1.DataSource = MyTable;

                // -------------------------------------------------
                // UPDATE COMBOBOX
                // -------------------------------------------------

                UpdateSerialNumberComboBoxDnB();

                textclearCD();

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

          

            //if (comboBoxSN.Text == string.Empty)
            //{
            //    MessageBox.Show("Please check the SerialNumber.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //        string storedProcedure = "uspDelClsDnBBySN";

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
            //                this.tblClassDnBTableAdapter.Fill(this.timeTableAppDataSet91.tblClassDnB);
            //            }
            //        }
            //    }
            //}

        }

        private void btnvcdbt_Click(object sender, EventArgs e)
        {
            HelpRelativesPage objvcip = new HelpRelativesPage(this.ClassDnB);
            objvcip.ShowDialog();
        }

        private void btnpdb_Click(object sender, EventArgs e)
        {
            HelpTravelNotes objpcip = new HelpTravelNotes(ClassDnB);
            objpcip.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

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
                        "Class Table data saved successfully.",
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
                        "Class Table data saved successfully.",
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnsav_Click(object sender, EventArgs e)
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
                        "Class Details Table data saved successfully.",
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

        private void MenuItemopn_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog =
                    new OpenFileDialog();

                openFileDialog.Title =
                    "Open Class Table File";

                openFileDialog.Filter =
                    "Class Table Files (*.tete)|*.tete";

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
                        "Class Table file opened successfully.",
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

        private void MenuItemsas_Click(object sender, EventArgs e)
        {
            SaveAsTETE();
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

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

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnpfl_Click(object sender, EventArgs e)
        {

        }

        private void howToUseThisTimeTableapplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhtuta = new HelpOfTheApp();
            objhtuta.ShowDialog();

        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }
    }
}
