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
    public partial class Principle : IconForm
    {
        private DataTable TeachInfo = new DataTable();
        private DataTable PrcCls = new DataTable();
        private DataTable Class = new DataTable();
        private DataTable Principles = new DataTable();
        private DataTable Students = new DataTable();
        private DataTable Owners = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        public Principle()
        {
            InitializeComponent();
            InitTables();
        }

        private void textclear()
        {
            //txttme.Clear();
            txtdte.Clear();
            txtprd.Clear();
            txtmon.Clear();
            txttue.Clear();
            txtwed.Clear();
            txtthu.Clear();
            txtfri.Clear();
            txtsat.Clear();
            txtsun.Clear();
            txtdte.Focus();
        }
        private void textclearb()
        {
            txtdin.Clear();
            txtacl.Clear();
            txttcs.Clear();
            txttti.Clear();
            txtnots.Clear();
            txtuce.Clear();
            txtdin.Focus();
        }
        private void textcleart()
        {
            txttnm.Clear();
            txtatad.Clear();
            txtnts.Clear();
            txttnm.Focus();
        }
        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Principle Table File";

                saveFileDialog.Filter =
                    "Principle Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Principle Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Principle Table file saved successfully.",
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

        private void SaveDataGridViewToTETE(string path)
        {
            DataSet ds = new DataSet("PrincipalFile");

            DataTable t1 = Principles.Copy();
            t1.TableName = "PrincipalsTable";

            DataTable t2 = TeachInfo.Copy();
            t2.TableName = "TeacherDetails";

            DataTable t3 = PrcCls.Copy();
            t3.TableName = "ClassActivities";

            ds.Tables.Add(t1);
            ds.Tables.Add(t2);
            ds.Tables.Add(t3);
            ds.WriteXml(path, XmlWriteMode.WriteSchema);

            
        }

        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
            Principles.Columns.Clear();
           Principles.Columns.Add("SerialNumber", typeof(int));
            Principles.Columns.Add("DepartmentName");
           Principles.Columns.Add("AcademicLevel");
            Principles.Columns.Add("TotalClasses");
            Principles.Columns.Add("TotalTeachers");
           Principles.Columns.Add("UpcomingEvent");
            Principles.Columns.Add("Notice");

            // ---------- Class table (Grid 2) ----------
            TeachInfo.Columns.Clear();
            TeachInfo.Columns.Add("SerialNumber ", typeof(int));
            TeachInfo.Columns.Add("TeacherName");
            TeachInfo.Columns.Add("availableTimesAndDays");
            TeachInfo.Columns.Add("Notes");

            // ---------- ClassDnB table (Grid 3) ----------
            PrcCls.Columns.Clear();
            PrcCls.Columns.Add("SerialNumber", typeof(int));
            PrcCls.Columns.Add("date");
            PrcCls.Columns.Add("period");
            PrcCls.Columns.Add("monday");
            PrcCls.Columns.Add("tuesday");
            PrcCls.Columns.Add("Wednesday");
            PrcCls.Columns.Add("Thursday");
            PrcCls.Columns.Add("Friday");
            PrcCls.Columns.Add("Saturday");
            PrcCls.Columns.Add("Sunday");
            //dataGridView2.DataSource = null;
            //dataGridView2.DataSource = ClassDnB;
        }
        private bool TryGetSerialNumber(out int serialNumber)
        {
            serialNumber = 0;

            if (string.IsNullOrWhiteSpace(comboBoxSNB.Text))
            {
                MessageBox.Show(
                    "Please select the SerialNumber.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return false;
            }
            
            if (!int.TryParse(comboBoxSNB.Text, out serialNumber))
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

        private bool TryGetSerialNumberPC(out int serialNumber)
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

        private bool TryGetSerialNumberTI(out int serialNumberT)
        {
            serialNumberT = 0;

            if (string.IsNullOrWhiteSpace(comboBoxSNT.Text))
            {
                MessageBox.Show(
                    "Please select the SerialNumber.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return false;
            }

            if (!int.TryParse(comboBoxSNT.Text, out serialNumberT))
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
            comboBoxSNB.DataSource = null;
            comboBoxSNB.Items.Clear();
            comboBoxSNB.Text = "";

            foreach (DataRow row in Principles.Rows)
            {
                comboBoxSNB.Items.Add(
                    row["SerialNumber"].ToString());
            }

        }

        private void UpdateSerialNumberComboBoxTI()
        {
            comboBoxSNT.DataSource = null;
            comboBoxSNT.Items.Clear();
            comboBoxSNT.Text = "";

            foreach (DataRow row in TeachInfo.Rows)
            {
                comboBoxSNT.Items.Add(
                    row["SerialNumber"].ToString());
            }

        }

        private void UpdateSerialNumberComboBoxPC()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in PrcCls.Rows)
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

                if (!ds.Tables.Contains("TeacherInformation") || !ds.Tables.Contains("EducationSystem") || !ds.Tables.Contains("Class"))
                {
                    MessageBox.Show("This file is not a valid Principal Table .tete file.",
                        "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TeachInfo.Clear();
                foreach (DataRow r in ds.Tables["TeacherInformation"].Rows)
                    TeachInfo.ImportRow(r);

                Principles.Clear();
                foreach (DataRow r in ds.Tables["EducationSystem"].Rows)
                    Principles.ImportRow(r);
                PrcCls.Clear();
                foreach (DataRow r in ds.Tables["Class"].Rows)
                    PrcCls.ImportRow(r);

                dgvbsi.DataSource = Principles;
                dgviat.DataSource = TeachInfo;
                dgvman.DataSource = PrcCls;

                UpdateSerialNumberComboBox();
                filePath = path;
                isSaved = true;
                UpdateSerialNumberComboBoxPC();
                filePath = path;
                isSaved = true;
                UpdateSerialNumberComboBoxTI();
                filePath = path;
                isSaved = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mitEduPrin_Click(object sender, EventArgs e)
        {
            //MyClass objt = new MyClass();
            //objt.ShowDialog();
        }

        private void asAnOwnerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Own objo = new Own();
            objo.ShowDialog();
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void listBox6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void forStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stu objstu = new Stu();
            objstu.ShowDialog();
        }

        private void btnmort_Click(object sender, EventArgs e)
        {

        }

        private void btnstd_Click(object sender, EventArgs e)
        {
            MoreStudents objmors = new MoreStudents();
            objmors.ShowDialog();
        }

        private void Principle_Load(object sender, EventArgs e)
        {

        }

        private void btnts_Click(object sender, EventArgs e)
        {

        }

        private void btnpln_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {
                   }

        private void Principle_Load_1(object sender, EventArgs e)
        {
            Principles.Columns.Clear();
            Principles.Columns.Add("SerialNumber", typeof(int));
            Principles.Columns.Add("DepartmentName");
            Principles.Columns.Add("AcademicLevel");
            Principles.Columns.Add("TotalClasses");
            Principles.Columns.Add("TotalTeachers");
            Principles.Columns.Add("UpcomingEvent");
            Principles.Columns.Add("Notice");

            // ---------- Class table (Grid 2) ----------
            TeachInfo.Columns.Clear();
            TeachInfo.Columns.Add("SerialNumber", typeof(int));
            TeachInfo.Columns.Add("TeacherName");
            TeachInfo.Columns.Add("availableTimesAndDays");
            TeachInfo.Columns.Add("Notes");

            // ---------- ClassDnB table (Grid 3) ----------
            PrcCls.Columns.Clear();
            PrcCls.Columns.Add("SerialNumber", typeof(int));
            PrcCls.Columns.Add("date");
            PrcCls.Columns.Add("period");
            PrcCls.Columns.Add("monday");
            PrcCls.Columns.Add("tuesday");
            PrcCls.Columns.Add("Wednesday");
            PrcCls.Columns.Add("Thursday");
            PrcCls.Columns.Add("Friday");
            PrcCls.Columns.Add("Saturday");
            PrcCls.Columns.Add("Sunday");

            dgvbsi.DataSource = Principles;
            dgviat.DataSource = TeachInfo;
            dgvman.DataSource = PrcCls;
            foreach (DataGridViewColumn col in dgvbsi.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            foreach (DataGridViewColumn col in dgviat.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            foreach (DataGridViewColumn col in dgvman.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;

            // Long text show karne ke liye
            dgvbsi.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvbsi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            // Long text show karne ke liye
            dgviat.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgviat.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            // Long text show karne ke liye
            dgvman.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvman.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            //// TODO: This line of code loads data into the 'timeTableAppDataSet107.tblPrinciple' table. You can move, or remove it, as needed.
            //this.tblPrincipleTableAdapter3.Fill(this.timeTableAppDataSet107.tblPrinciple);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet106.tblPrincipleITeacher' table. You can move, or remove it, as needed.
            //this.tblPrincipleITeacherTableAdapter2.Fill(this.timeTableAppDataSet106.tblPrincipleITeacher);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet105.tblPrincipleITeacher' table. You can move, or remove it, as needed.
            //this.tblPrincipleITeacherTableAdapter1.Fill(this.timeTableAppDataSet105.tblPrincipleITeacher);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet104.tblPrincipleBInfo' table. You can move, or remove it, as needed.
            //this.tblPrincipleBInfoTableAdapter1.Fill(this.timeTableAppDataSet104.tblPrincipleBInfo);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet99.tblPrinciple' table. You can move, or remove it, as needed.
            //this.tblPrincipleTableAdapter2.Fill(this.timeTableAppDataSet99.tblPrinciple);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet98.tblPrincipleITeacher' table. You can move, or remove it, as needed.
            //this.tblPrincipleITeacherTableAdapter.Fill(this.timeTableAppDataSet98.tblPrincipleITeacher);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet97.tblPrincipleBInfo' table. You can move, or remove it, as needed.
            //this.tblPrincipleBInfoTableAdapter.Fill(this.timeTableAppDataSet97.tblPrincipleBInfo);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet81.tblPrinciple' table. You can move, or remove it, as needed.
            //this.tblPrincipleTableAdapter1.Fill(this.timeTableAppDataSet81.tblPrinciple);
            // TODO: This line of code loads data into the 'timeTableAppDataSet79.tblPrinciple' table. You can move, or remove it, as needed.
            //this.tblPrincipleTableAdapter.Fill(this.timeTableAppDataSet79.tblPrinciple);
            //// Long text show karne ke liye
            //dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            //dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void principleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Principal Table?",
                    "Principal New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Principles.Clear();

                // Grid ko dobara MyTable se bind karein
                dgvbsi.DataSource = Principles;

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
                    "Principal New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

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
                    "Teacher New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                MyClass objmyc = new MyClass();
                objmyc.ShowDialog();

                //// Purana data MyTable se remove
                //Class.Clear();

                //// Grid ko dobara MyTable se bind karein
                //dgvbsi.DataSource = Class;

                //// TextBoxes clear
                //textclear();

                ////// Serial Number clear
                //comboBoxSN.DataSource = null;
                //comboBoxSN.Items.Clear();
                //comboBoxSN.Text = "";
                //// New file
                //filePath = "";
                //isSaved = true;

                
            }

        }

        private void MenuItemstu_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Student Table?",
                    "Student New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Student New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Stu objstu = new Stu();
                objstu.ShowDialog();

                //// Purana data MyTable se remove
                //Students.Clear();

                //// Grid ko dobara MyTable se bind karein
                //dgvbsi.DataSource = Students;

                //// TextBoxes clear
                //textclear();

                //// Serial Number clear
                //comboBoxSN.DataSource = null;
                //comboBoxSN.Items.Clear();
                //comboBoxSN.Text = "";
                //// New file
                //filePath = "";
                //isSaved = true;


            }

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
                    "New owner table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Own objown = new Own();
                objown.ShowDialog();

            
            }

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void prayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void MenuItemfme_Click(object sender, EventArgs e)
        {
            TableForMe objfme = new TableForMe();
            objfme.ShowDialog();
        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
           Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
                objcdr.ShowDialog();
        }

        private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void MenuItemast_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void MenuItemaao_Click(object sender, EventArgs e)
        {
            Own objown = new Own();
            objown.ShowDialog();
        }

        private void MenuItemfst_Click(object sender, EventArgs e)
        {
            Stu objstu = new Stu();
            objstu.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Principal Table?",
                    "Principal New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Principles.Clear();

                // Grid ko dobara MyTable se bind karein
                dgvbsi.DataSource = Principles;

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
                    "Principal New table created successfully.",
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

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddPrinciple", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;


                    cmd.Parameters.AddWithValue("@date", txtdte.Text);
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
                int serialNumberA = PrcCls.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = PrcCls.NewRow();

                row["SerialNumber"] = serialNumberA;
                row["date"] = txtdte.Text;
                row["period"] = txtprd.Text;
                row["monday"] = txtmon.Text;
                row["tuesday"] = txttue.Text;
                row["wednesday"] = txtwed.Text;
                row["thursday"] = txtthu.Text;
                row["friday"] = txtfri.Text;
                row["saturday"] = txtsat.Text;
                row["sunday"] = txtsun.Text;

                
                PrcCls.Rows.Add(row);
                UpdateSerialNumberComboBoxPC();
                textcleart();
                isSaved = false;

                MessageBox.Show(
    "Class record added successfully.",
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
            //string cons2 = "uspAddPrinciple";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;
            //string date = txtdte.Text;
            //string period = txtprd.Text;
            //string monday = txtmon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            ////string notice = txtnots.Text;


            ////cmd.Parameters.AddWithValue("Time", time);
            //cmd.Parameters.AddWithValue("Date", date);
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
            //this.tblPrincipleTableAdapter2.Fill(this.timeTableAppDataSet99.tblPrinciple);
            textclear();
        }

        private void label14_Click_1(object sender, EventArgs e)
        {

        }

        private void btnvmtt_Click(object sender, EventArgs e)
        {
            PlanningForPrays objvpt = new PlanningForPrays(this.PrcCls);
            objvpt.ShowDialog();
        }

        private void btnupd_Click(object sender, EventArgs e)
        {

            try
            {
                int serialNumberA;

                if (!TryGetSerialNumberPC(
                    out serialNumberA))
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
                        "uspUpdPrcBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumberA);
                    cmd.Parameters.AddWithValue("@date", txtdte.Text);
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


                foreach (DataRow row in PrcCls.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["SerialNumber"] = serialNumberA;
                        row["date"] = txtdte.Text;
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
            //string sp = "uspUpdPrcBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);
            ////string teacherName = txttnm.Text;
            ////string availableTimesAndDays = txtatad.Text;
            //////string time = txttme.Text;
            //string date = txtdte.Text;
            //string period = txtprd.Text;
            //string monday = txtmon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;

            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            ////cmd.Parameters.AddWithValue("TeacherName", teacherName);
            ////cmd.Parameters.AddWithValue("AvailableTimesAndDays", availableTimesAndDays);
            //////cmd.Parameters.AddWithValue("Time", time);
            //cmd.Parameters.AddWithValue("Date", date);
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
            //this.tblPrincipleTableAdapter2.Fill(this.timeTableAppDataSet99.tblPrinciple);
            textclear();
        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            if (!TryGetSerialNumberPC(out int serialNumberA))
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
                        "UspDelPrcBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumberA);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // DELETE FROM CURRENT MyTable
                // -------------------------------------------------

                foreach (DataRow row in PrcCls.Select())
                {
                    if (Convert.ToInt32(row[    "SerialNumber"]) == serialNumberA)
                    {
                        PrcCls.Rows.Remove(row);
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

                UpdateSerialNumberComboBoxPC();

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
            //        string storedProcedure = "UspDelPrcBySN";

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
            //                this.tblPrincipleTableAdapter.Fill(this.timeTableAppDataSet79.tblPrinciple);

            //            }
            //        }
            //    }
            //}

        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            TimeTablesClass objppt = new TimeTablesClass(PrcCls);
            objppt.ShowDialog();
        }

        private void educationTimeTableToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void txttcs_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnadb_Click(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddPrcBInfo", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    
                    cmd.Parameters.AddWithValue("@departmentName", txtdin.Text);
                    cmd.Parameters.AddWithValue("@academicLevel", txtacl.Text);
                    cmd.Parameters.AddWithValue("@totalClasses", txttcs.Text);
                    cmd.Parameters.AddWithValue("@totalTeachers", txttti.Text);
                    cmd.Parameters.AddWithValue("@upcomingEvent", txtuce.Text);
                    cmd.Parameters.AddWithValue("@notice", txtnots.Text);
                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = Principles.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = Principles.NewRow();

                row["SerialNumber"] = serialNumber;
                row["departmentName"] = txtdin.Text;
                row["academicLevel"] = txtacl.Text;
                row["totalClasses"] = txttcs.Text;
                row["totalTeachers"] = txttti.Text;
                row["upcomingEvent"] = txtuce.Text;
                row["notice"] = txtnots.Text;
                
                Principles.Rows.Add(row);

                textclearb();
                isSaved = false;

                MessageBox.Show(
    "Principle Table record added successfully.",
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
            //string cons2 = "uspAddPrcBInfo";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;
            //string departmentName = txtdin.Text;
            //string academicLevel = txtacl.Text;
            //string totalClasses = txttcs.Text;
            //string totalTeachers = txttti.Text;
            //string upcomingEvent = txtuce.Text;
            //string notice = txtnots.Text;


            //cmd.Parameters.AddWithValue("DepartmentName", departmentName);
            //cmd.Parameters.AddWithValue("AcademicLevel", academicLevel);
            //cmd.Parameters.AddWithValue("TotalClasses", totalClasses);
            //cmd.Parameters.AddWithValue("TotalTeachers", totalTeachers);
            //cmd.Parameters.AddWithValue("UpcomingEvent", upcomingEvent);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblPrincipleBInfoTableAdapter.Fill(this.timeTableAppDataSet97.tblPrincipleBInfo);
            textclearb();

        }

        private void btnupb_Click(object sender, EventArgs e)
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
                        "uspUpdPrcBIBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);
                    cmd.Parameters.AddWithValue("@departmentName", txtdin.Text);
                    cmd.Parameters.AddWithValue("@academicLevel", txtacl.Text);
                    cmd.Parameters.AddWithValue("@totalClasses", txttcs.Text);
                    cmd.Parameters.AddWithValue("@totalTeachers", txttti.Text);
                    cmd.Parameters.AddWithValue("@upcomingEvent", txtuce.Text);
                    cmd.Parameters.AddWithValue("@notice", txtnots.Text);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // --1-----------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in Principles.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSNB.Text))
                    {
                        row["SerialNumber"] = serialNumber;
                        row["departmentName"] = txtdin.Text;
                        row["academicLevel"] = txtacl.Text;
                        row["totalClasses"] = txttcs.Text;
                        row["totalTeachers"] = txttti.Text;
                        row["upcomingEvent"] = txtuce.Text;
                        row["notice"] = txtnots.Text;
                        

                        break;
                    }
                }

                textclearb();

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
                   }

        private void btnsvb_Click(object sender, EventArgs e)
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
                        "Principal Table data saved successfully.",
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

        private void btndlb_Click(object sender, EventArgs e)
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

                foreach (DataRow row in Principles.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        Principles.Rows.Remove(row);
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

                textclearb();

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

            
        }

        private void btnvmtb_Click(object sender, EventArgs e)
        {
            MoreTeachers objvbit = new MoreTeachers(this.Principles);
            objvbit.ShowDialog();
        }

        private void btnprb_Click(object sender, EventArgs e)
        {
            MoreStudents objppt = new MoreStudents(Principles);
            objppt.ShowDialog   ();
        }

        private void btnvmyt_Click(object sender, EventArgs e)
        {
            MyEducation objvtit = new MyEducation(this.TeachInfo);
            objvtit.ShowDialog ();
        }

        private void btnadt_Click(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddPrcITeacher", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@teacherName", txttnm.Text);
                    cmd.Parameters.AddWithValue("@availableTimesAndDays", txtatad.Text);
                    cmd.Parameters.AddWithValue("@notes", txtnts.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumberT = TeachInfo.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = TeachInfo.NewRow();

                row["SerialNumber"] = serialNumberT;
                row["teacherName"] = txttnm.Text;
                row["availableTimesAndDays"] = txtatad.Text;
                row["notes"] = txtnts.Text;


               TeachInfo.Rows.Add(row);
                //UpdateSerialNumberComboBoxTI();
                //textclearb();
                isSaved = false;

                MessageBox.Show(
    "Principle Table record added successfully.",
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
            //string cons2 = "uspAddPrcITeacher";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;
            //string teacherName = txttnm.Text;
            //string availableTimesAndDays = txtatad.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("TeacherName", teacherName);
            //cmd.Parameters.AddWithValue("AvailableTimesAndDays", availableTimesAndDays);
            //cmd.Parameters.AddWithValue("Notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblPrincipleITeacherTableAdapter.Fill(this.timeTableAppDataSet98.tblPrincipleITeacher);
            textcleart();

        }

        private void btnupt_Click(object sender, EventArgs e)
        {

            try
            {
                int serialNumberT;

                if (!TryGetSerialNumberTI(
                    out serialNumberT))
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
                        "uspUpdPrcITBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumberT);
                    cmd.Parameters.AddWithValue("@teacherName", txttnm.Text);
                    cmd.Parameters.AddWithValue("@availableTimesAndDays", txtatad.Text);
                    cmd.Parameters.AddWithValue("@notes", txtnts.Text);


                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // --1-----------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in TeachInfo.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSNT.Text))
                    {
                        row["SerialNumber"] = serialNumberT;
                        row["teacherName"] = txttnm.Text;
                        row["availableTimesAndDays"] = txtatad.Text;
                        row["notes"] = txtnts.Text;


                        break;
                    }
                }

                textcleart();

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
            //string sp = "uspUpdPrcITBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSNT.Text);
            //string teacherName = txttnm.Text;
            //string availableTimesAndDays = txtatad.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            //cmd.Parameters.AddWithValue("TeacherName", teacherName);
            //cmd.Parameters.AddWithValue("AvailableTimesAndDays", availableTimesAndDays);
            //cmd.Parameters.AddWithValue("Notes", notes);

            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblPrincipleITeacherTableAdapter.Fill(this.timeTableAppDataSet98.tblPrincipleITeacher);
            textcleart();

        }

        private void btndltt_Click(object sender, EventArgs e)
        {
            if (!TryGetSerialNumberTI(out int serialNumberT))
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
                        "UspDelPrcITBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumberT);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // DELETE FROM CURRENT MyTable
                // -------------------------------------------------

                foreach (DataRow row in TeachInfo.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumberT)
                    {
                        TeachInfo.Rows.Remove(row);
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

                UpdateSerialNumberComboBoxTI();

                textcleart();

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

            //if (comboBoxSNT.Text == string.Empty)
            //{
            //    MessageBox.Show("Please check the SerialNumber.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //        string storedProcedure = "UspDelPrcITBySN";

            //        using (SqlConnection cn = new SqlConnection(connString))
            //        {
            //            using (SqlCommand cmd = new SqlCommand(storedProcedure, cn))
            //            {
            //                cmd.CommandType = CommandType.StoredProcedure;
            //                int SerialNumber = int.Parse(comboBoxSNT.Text);

            //                cn.Open();
            //                cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber);
            //                cmd.ExecuteNonQuery();
            //                cn.Close();
            //                MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                textcleart();
            //                this.tblPrincipleITeacherTableAdapter.Fill(this.timeTableAppDataSet98.tblPrincipleITeacher);

            //            }
            //        }
            //    }
            //}
        }

        private void btnprtt_Click(object sender, EventArgs e)
        {
            Planning objptit = new Planning(TeachInfo);
            objptit.ShowDialog();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxSN_SelectedIndexChanged(object sender, EventArgs e)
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
                        "Principal Table data saved successfully.",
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
                        "Principal Table data saved successfully.",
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

        private void MenuItemsas_Click(object sender, EventArgs e)
        {
            SaveAsTETE();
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
                        "Principal Table data saved successfully.",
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

        private void dgvbsi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgviat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog =
                    new OpenFileDialog();

                openFileDialog.Title =
                    "Open Principal Table File";

                openFileDialog.Filter =
                    "Principal Table Files (*.tete)|*.tete";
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
                        "Principal Table file opened successfully.",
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

        private void button1_Click(object sender, EventArgs e)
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

        private void btnsvtech_Click(object sender, EventArgs e)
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
                        "Principal Table data saved successfully.",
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
    }
}
