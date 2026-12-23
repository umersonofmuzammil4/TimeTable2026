using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TimeTable
{
    public partial class TableForMe : IconForm
    {

        private DataTable MyTable = new DataTable();
        private DataTable TargetTable = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        public TableForMe()
        {
            InitializeComponent();
        }

        private MyTargets targetForm = null;
        private PlanningForLife planningForm = null;
        private TableForMe timeTableForm = null;

        private void TableForMe_Load(object sender, EventArgs e)
        {
            MyTable.Columns.Clear();

            MyTable.Columns.Add("SerialNumber", typeof(int));
            MyTable.Columns.Add("Time");
            MyTable.Columns.Add("Monday");
            MyTable.Columns.Add("Tuesday");
            MyTable.Columns.Add("Wednesday");
            MyTable.Columns.Add("Thursday");
            MyTable.Columns.Add("Friday");
            MyTable.Columns.Add("Saturday");
            MyTable.Columns.Add("Sunday");
            MyTable.Columns.Add("DayAwayFromHome");
            MyTable.Columns.Add("SpecialDay");
            MyTable.Columns.Add("DontDoThis");
            MyTable.Columns.Add("Notes");

            dataGridView1.DataSource = MyTable;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;

            // TODO: This line of code loads data into the 'timeTableAppDataSet8.tblMyTable' table. You can move, or remove it, as needed.
            //this.tblMyTableTableAdapter1.Fill(this.timeTableAppDataSet8.tblMyTable);
            // TODO: This line of code loads data into the 'timeTableAppDataSet4.tblMyTable' table. You can move, or remove it, as needed.
            
            // TODO: This line of code loads data into the 'timeTableAppDataSet3.tblMyTable' table. You can move, or remove it, as needed.
            //this.tblMyTableTableAdapter.Fill(this.timeTableAppDataSet3.tblMyTable);
            //// Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            //UpdateSerialNumberComboBox();

        }

        private void CreateMyTable()
        {
            if (MyTable.Columns.Count > 0)
                return;

            MyTable.Columns.Add("SerialNumber", typeof(int));
            MyTable.Columns.Add("Time");
            MyTable.Columns.Add("Monday");
            MyTable.Columns.Add("Tuesday");
            MyTable.Columns.Add("Wednesday");
            MyTable.Columns.Add("Thursday");
            MyTable.Columns.Add("Friday");
            MyTable.Columns.Add("Saturday");
            MyTable.Columns.Add("Sunday");
            MyTable.Columns.Add("DayAwayFromHome");
            MyTable.Columns.Add("SpecialDay");
            MyTable.Columns.Add("DontDoThis");
            MyTable.Columns.Add("Notes");
        }

        private void textclear()
        {
            txttme.Clear();
            txtmon.Clear();
            txttue.Clear();
            txtwed.Clear();
            txtthu.Clear();
            txtfri.Clear();
            txtsat.Clear();
            txtsun.Clear();
            txtdafh.Clear();
            txtspcd.Clear();
            txtvod.Clear();
            txtnts.Clear();
            txttme.Focus();
        }

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in MyTable.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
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

        private void CreateNewTable()
        {
            MyTable.Clear();

            dataGridView1.DataSource = MyTable;

            textclear();

            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            filePath = "";
            isSaved = true;
        }
        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save My Table File";

                saveFileDialog.Filter =
                    "My Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "My Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "My Table file saved successfully.",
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
            DataTable dt =
                new DataTable("My Table");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("Time");
            dt.Columns.Add("Monday");
            dt.Columns.Add("Tuesday");
            dt.Columns.Add("Wednesday");
            dt.Columns.Add("Thursday");
            dt.Columns.Add("Friday");
            dt.Columns.Add("Saturday");
            dt.Columns.Add("Sunday");
            dt.Columns.Add("DayAwayFromHome");
            dt.Columns.Add("SpecialDay");
            dt.Columns.Add("DontDoThis");
            dt.Columns.Add("Notes");

            foreach (DataRow sourceRow in MyTable.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);

                row["Time"] =
                    sourceRow["Time"].ToString();

                row["Monday"] =
                    sourceRow["Monday"].ToString();

                row["Tuesday"] =
                    sourceRow["Tuesday"].ToString();

                row["Wednesday"] =
                    sourceRow["Wednesday"].ToString();

                row["Thursday"] =
                    sourceRow["Thursday"].ToString();

                row["Friday"] =
                    sourceRow["Friday"].ToString();

                row["Saturday"] =
                    sourceRow["Saturday"].ToString();

                row["Sunday"] =
                    sourceRow["Sunday"].ToString();

                row["DayAwayFromHome"] =
                    sourceRow["DayAwayFromHome"].ToString();

                row["SpecialDay"] =
                    sourceRow["SpecialDay"].ToString();

                row["DontDoThis"] =
                    sourceRow["DontDoThis"].ToString();

                row["Notes"] =
                    sourceRow["Notes"].ToString();

                dt.Rows.Add(row);
            }

            dt.WriteXml(
                path,
                XmlWriteMode.WriteSchema);
        }

         private void OpenTETEFile(string path)
        {
            try
            {
                DataTable dt =
                    new DataTable();

                dt.ReadXml(path);

                // -------------------------------------------------
                // CHECK FILE COLUMNS
                // -------------------------------------------------

                string[] requiredColumns =
                {
                    "SerialNumber",
                    "Time",
                    "Monday",
                    "Tuesday",
                    "Wednesday",
                    "Thursday",
                    "Friday",
                    "Saturday",
                    "Sunday",
                    "DayAwayFromHome",
                    "SpecialDay",
                    "DontDoThis",
                    "Notes"
                };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Table .tete file.",
                            "Invalid File",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                // -------------------------------------------------
                // RESTORE FILE TO SQL
                // -------------------------------------------------

                RestoreTETEToSQL(dt);

                // -------------------------------------------------
                // CLEAR CURRENT MEMORY TABLE
                // -------------------------------------------------

                MyTable.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        MyTable.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["Time"] =
                        oldRow["Time"].ToString();

                    newRow["Monday"] =
                        oldRow["Monday"].ToString();

                    newRow["Tuesday"] =
                        oldRow["Tuesday"].ToString();

                    newRow["Wednesday"] =
                        oldRow["Wednesday"].ToString();

                    newRow["Thursday"] =
                        oldRow["Thursday"].ToString();

                    newRow["Friday"] =
                        oldRow["Friday"].ToString();

                    newRow["Saturday"] =
                        oldRow["Saturday"].ToString();

                    newRow["Sunday"] =
                        oldRow["Sunday"].ToString();

                    newRow["DayAwayFromHome"] =
                        oldRow["DayAwayFromHome"].ToString();

                    newRow["SpecialDay"] =
                        oldRow["SpecialDay"].ToString();

                    newRow["DontDoThis"] =
                        oldRow["DontDoThis"].ToString();

                    newRow["Notes"] =
                        oldRow["Notes"].ToString();

                    MyTable.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    MyTable;

                // -------------------------------------------------
                // UPDATE COMBOBOX
                // -------------------------------------------------

                UpdateSerialNumberComboBox();

                filePath = path;
                isSaved = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Open Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }




        // =========================================================
        // RESTORE .TETE DATA TO SQL
        // =========================================================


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
                    "The Table .tete file contains no data.");
            }

            string[] requiredColumns =
            {
        "SerialNumber",
        "Time",
        "Monday",
        "Tuesday",
        "Wednesday",
        "Thursday",
        "Friday",
        "Saturday",
        "Sunday",
        "DayAwayFromHome",
        "SpecialDay",
        "DontDoThis",
        "Notes"
    };

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid MyTable .tete file. " +
                        "Column '" + columnName +
                        "' is missing.");
                }
            }

            using (SqlConnection cn = new SqlConnection(cons))
            {
                cn.Open();

                using (SqlTransaction transaction =
                       cn.BeginTransaction())
                {
                    bool identityInsertOn = false;

                    try
                    {
                        // -------------------------------------------------
                        // DELETE OLD SQL DATA
                        // -------------------------------------------------

                       using (SqlCommand deleteCmd =
                               new SqlCommand(
                                   "DELETE FROM tblMyTable",
                                   cn,
                                   transaction))
                        {
                            deleteCmd.ExecuteNonQuery();
                        }

                        // -------------------------------------------------
                        // IDENTITY INSERT ON
                        // -------------------------------------------------

                        using (SqlCommand identityOnCmd =
                               new SqlCommand(
                                   "SET IDENTITY_INSERT tblMyTable ON",
                                   cn,
                                   transaction))
                        {
                            identityOnCmd.ExecuteNonQuery();
                            identityInsertOn = true;
                        }

                        // -------------------------------------------------
                        // INSERT FILE DATA
                        // -------------------------------------------------

                        foreach (DataRow row in dt.Rows)
                        {
                            if (row.RowState == DataRowState.Deleted)
                                continue;

                            string query = @"
INSERT INTO tblMyTable
(
    SerialNumber,
    Time,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday,
    DayAwayFromHome,
    SpecialDay,
    DontDoThis,
    Notes
)
VALUES
(
    @SerialNumber,
    @Time,
    @Monday,
    @Tuesday,
    @Wednesday,
    @Thursday,
    @Friday,
    @Saturday,
    @Sunday,
    @DayAwayFromHome,
    @SpecialDay,
    @DontDoThis,
    @Notes
)";

                            using (SqlCommand cmd =
                                   new SqlCommand(
                                       query,
                                       cn,
                                       transaction))
                            {
                                // -------------------------------------------------
                                // SerialNumber
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@SerialNumber",
                                    SqlDbType.Int).Value =
                                    Convert.ToInt32(
                                        row["SerialNumber"]);

                                // -------------------------------------------------
                                // Time
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Time",
                                    SqlDbType.VarChar,
                                    40).Value =
                                    row["Time"] == DBNull.Value
                                    ? ""
                                    : row["Time"].ToString();

                                // -------------------------------------------------
                                // Monday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Monday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["Monday"] == DBNull.Value
                                    ? ""
                                    : row["Monday"].ToString();

                                // -------------------------------------------------
                                // Tuesday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Tuesday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["Tuesday"] == DBNull.Value
                                    ? ""
                                    : row["Tuesday"].ToString();

                                // -------------------------------------------------
                                // Wednesday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Wednesday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["Wednesday"] == DBNull.Value
                                    ? ""
                                    : row["Wednesday"].ToString();

                                // -------------------------------------------------
                                // Thursday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Thursday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["Thursday"] == DBNull.Value
                                    ? ""
                                    : row["Thursday"].ToString();

                                // -------------------------------------------------
                                // Friday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Friday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["Friday"] == DBNull.Value
                                    ? ""
                                    : row["Friday"].ToString();

                                // -------------------------------------------------
                                // Saturday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Saturday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["Saturday"] == DBNull.Value
                                    ? ""
                                    : row["Saturday"].ToString();

                                // -------------------------------------------------
                                // Sunday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Sunday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["Sunday"] == DBNull.Value
                                    ? ""
                                    : row["Sunday"].ToString();

                                // -------------------------------------------------
                                // DayAwayFromHome
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@DayAwayFromHome",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["DayAwayFromHome"] == DBNull.Value
                                    ? ""
                                    : row["DayAwayFromHome"].ToString();

                                // -------------------------------------------------
                                // SpecialDay
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@SpecialDay",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["SpecialDay"] == DBNull.Value
                                    ? ""
                                    : row["SpecialDay"].ToString();

                                // -------------------------------------------------
                                // DontDoThis
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@DontDoThis",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["DontDoThis"] == DBNull.Value
                                    ? ""
                                    : row["DontDoThis"].ToString();

                                // -------------------------------------------------
                                // Notes
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Notes",
                                    SqlDbType.VarChar,
                                    500).Value =
                                    row["Notes"] == DBNull.Value
                                    ? ""
                                    : row["Notes"].ToString();

                                // -------------------------------------------------
                                // EXECUTE INSERT
                                // -------------------------------------------------

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // -------------------------------------------------
                        // IDENTITY INSERT OFF
                        // -------------------------------------------------

                        using (SqlCommand identityOffCmd =
                               new SqlCommand(
                                   "SET IDENTITY_INSERT tblMyTable OFF",
                                   cn,
                                   transaction))
                        {
                            identityOffCmd.ExecuteNonQuery();
                            identityInsertOn = false;
                        }

                        // -------------------------------------------------
                        // COMMIT
                        // -------------------------------------------------

                        transaction.Commit();
                    }
                    catch
                    {
                        // -------------------------------------------------
                        // TURN IDENTITY INSERT OFF IF IT WAS ON
                        // -------------------------------------------------

                        if (identityInsertOn)
                        {
                            try
                            {
                                using (SqlCommand identityOffCmd =
                                       new SqlCommand(
                                           "SET IDENTITY_INSERT tblMyTable OFF",
                                           cn))
                                {
                                    identityOffCmd.ExecuteNonQuery();
                                }
                            }
                            catch
                            {
                                // Ignore secondary error
                            }
                        }

                        transaction.Rollback();

                        throw;
                    }
                }
            }
        }
        private void btntt_Click(object sender, EventArgs e)
        {
            MyTimeTable objmtt = new MyTimeTable();
            objmtt.ShowDialog();
        }

        private void MenuItemnew_Click(object sender, EventArgs e)
        {
            //TableForMe objtfm = new TableForMe();
            //objtfm.ShowDialog();
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuItempry_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void MenuItemtrv_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void MenuItemrlt_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }


        private void MenuItemshp_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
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

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void howToUseThispageToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            HelpMyThisPage objhmtp = new HelpMyThisPage();
            objhmtp.ShowDialog();
        }

        private void howToUseThisTimeTableapplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhoa = new HelpOfTheApp();
            objhoa.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            DialogResult result =
    MessageBox.Show(
        "Are you sure you want to create a new Table?",
        "New Table",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Current MyTable ka purana data clear
                MyTable.Clear();

                // Grid ko empty MyTable se refresh
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = MyTable;

                // TextBoxes clear
                textclear();

                // Serial Number ComboBox clear
                comboBoxSN.DataSource = null;
                comboBoxSN.Items.Clear();
                comboBoxSN.Text = "";

                // New file
                filePath = "";
                isSaved = true;

                MessageBox.Show(
                    "New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        
                    }
        private void btnbck_Click(object sender, EventArgs e)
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
            //string cnf = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //or
            //string connectionString = "Data Source=DESKTOP-A632KPM\\SQLEXPRESS;Initial Catalog=TimeTableApp;Integrated Security=True;Encrypt=False";

            ////string sp = "uspAddMyNew";
            ////or
            //string query = "insert into tblMyTable(Time,Monday,Tuesday,Wednesday, Thursday,Friday,  Saturday, Sunday,DayAwayFromHome,  SpecialDay,   DontDoThis,Note) VALUES( @Time, @Monday, @Tuesday,@Wednesday, @Thursday,  @Friday, @Saturday,    @Sunday,  @DayAwayFromHome,@SpecialDay, @DontDoThis, @Notes)";
            
           
            
            //cmd.CommandType = CommandType.StoredProcedure;

            ////Data from App
            //string id = txtid.Text;
            //string time = txtTme.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string dayawayfromhome = txtafh.Text;
            //string specialday = txtspc.Text;
            //string dontdothis = txtvod.Text;
            //string notes = txtnts.Text;

            //SqlConnection Cnn = new SqlConnection(connectionString);
            //SqlCommand cmd = new SqlCommand(query, Cnn);
            //cmd.Parameters.AddWithValue("id", id);
            //cmd.Parameters.AddWithValue("@time", time);
            //cmd.Parameters.AddWithValue("@monday", monday);
            //cmd.Parameters.AddWithValue("@tuesday", tuesday);
            //cmd.Parameters.AddWithValue("@wednesday", wednesday);
            //cmd.Parameters.AddWithValue("@thursday", thursday);
            //cmd.Parameters.AddWithValue("@friday", friday);
            //cmd.Parameters.AddWithValue("@Saturday", saturday);
            //cmd.Parameters.AddWithValue("@sunday", sunday);
            //cmd.Parameters.AddWithValue("@dayawayfromhome", dayawayfromhome);
            //cmd.Parameters.AddWithValue("@specialday", specialday);
            //cmd.Parameters.AddWithValue("@dontdothis", dontdothis);
            //cmd.Parameters.AddWithValue("@notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void txtspc_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {
            
            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddMyNew", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Time", txttme.Text);
                    cmd.Parameters.AddWithValue("@Monday", txtmon.Text);
                    cmd.Parameters.AddWithValue("@Tuesday", txttue.Text);
                    cmd.Parameters.AddWithValue("@Wednesday", txtwed.Text);
                    cmd.Parameters.AddWithValue("@Thursday", txtthu.Text);
                    cmd.Parameters.AddWithValue("@Friday", txtfri.Text);
                    cmd.Parameters.AddWithValue("@Saturday", txtsat.Text);
                    cmd.Parameters.AddWithValue("@Sunday", txtsun.Text);
                    cmd.Parameters.AddWithValue("@DayAwayFromHome", txtdafh.Text);
                    cmd.Parameters.AddWithValue("@SpecialDay", txtspcd.Text);
                    cmd.Parameters.AddWithValue("@DontDoThis", txtvod.Text);
                    cmd.Parameters.AddWithValue("@Notes", txtnts.Text);
                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = MyTable.Rows.Count + 1;
                // New record ka SerialNumber get karein
                //int serialNumber;

                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = MyTable.NewRow();

                row["SerialNumber"] = serialNumber;
                row["Time"] = txttme.Text;
                row["Monday"] = txtmon.Text;
                row["Tuesday"] = txttue.Text;
                row["Wednesday"] = txtwed.Text;
                row["Thursday"] = txtthu.Text;
                row["Friday"] = txtfri.Text;
                row["Saturday"] = txtsat.Text;
                row["Sunday"] = txtsun.Text;
                row["DayAwayFromHome"] = txtdafh.Text;
                row["SpecialDay"] = txtspcd.Text;
                row["DontDoThis"] = txtvod.Text;
                row["Notes"] = txtnts.Text;

                MyTable.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "My Table record added successfully.",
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

        private void btnsvt_Click(object sender, EventArgs e)
        {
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
                            "MyTable data saved successfully.",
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
                        "My Table data saved successfully.",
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

        private void btnvmt_Click(object sender, EventArgs e)
        {
            MyTable objmyt = new MyTable(this.MyTable); // current DataTable (field) pass karo
            objmyt.ShowDialog();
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
                            "uspUpdByMyId",
                            cn))
                    {
                        cmd.CommandType =
                            CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue(
                            "@SerialNumber",
                            serialNumber);

                        cmd.Parameters.AddWithValue(
                            "@Time",
                            txttme.Text);

                        cmd.Parameters.AddWithValue(
                            "@Monday",
                            txtmon.Text);

                        cmd.Parameters.AddWithValue(
                            "@Tuesday",
                            txttue.Text);

                        cmd.Parameters.AddWithValue(
                            "@Wednesday",
                            txtwed.Text);

                        cmd.Parameters.AddWithValue(
                            "@Thursday",
                            txtthu.Text);

                        cmd.Parameters.AddWithValue(
                            "@Friday",
                            txtfri.Text);

                        cmd.Parameters.AddWithValue(
                            "@Saturday",
                            txtsat.Text);

                        cmd.Parameters.AddWithValue(
                            "@Sunday",
                            txtsun.Text);

                        cmd.Parameters.AddWithValue(
                            "@DayAwayFromHome",
                            txtdafh.Text);

                        cmd.Parameters.AddWithValue(
                            "@SpecialDay",
                            txtspcd.Text);

                        cmd.Parameters.AddWithValue(
                            "@DontDoThis",
                            txtvod.Text);

                        cmd.Parameters.AddWithValue(
                            "@Notes",
                            txtnts.Text);

                        cn.Open();

                        cmd.ExecuteNonQuery();
                    }

                    // -------------------------------------------------
                    // UPDATE CURRENT MyTable
                    // -------------------------------------------------


                    foreach (DataRow row in MyTable.Rows)
                    {
                        if (Convert.ToInt32(row["SerialNumber"]) ==
                            Convert.ToInt32(comboBoxSN.Text))
                        {
                            row["Time"] = txttme.Text;
                            row["Monday"] = txtmon.Text;
                            row["Tuesday"] = txttue.Text;
                            row["Wednesday"] = txtwed.Text;
                            row["Thursday"] = txtthu.Text;
                            row["Friday"] = txtfri.Text;
                            row["Saturday"] = txtsat.Text;
                            row["Sunday"] = txtsun.Text;
                            row["DayAwayFromHome"] = txtdafh.Text;
                            row["SpecialDay"] = txtspcd.Text;
                            row["DontDoThis"] = txtvod.Text;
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
                            "UspDelByMyId",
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

                    foreach (DataRow row in MyTable.Select())
                    {
                        if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                        {
                            MyTable.Rows.Remove(row);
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
            
        }
        private void btnprt_Click(object sender, EventArgs e)
        {
            MyTimeTable objmtt = new MyTimeTable(MyTable); // current DataTable pass karo
            objmtt.ShowDialog();
        }

        private void btnt_Click(object sender, EventArgs e)
        {

            //if (targetForm == null || targetForm.IsDisposed)
            //{
            //    targetForm = new MyTargets();
            //}

            //targetForm.Show();
            //targetForm.BringToFront();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.AutoResizeRows();
        }

        private void tableLayoutPanel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timeTablesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void myTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new My Table?",
                    "My New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                MyTable.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = MyTable;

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
                    "My New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }
        

        private void MenuItemtgt_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
   "Are you sure you want to create a new Target Table?",
   "New Target Table",
   MessageBoxButtons.YesNo,
   MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                MessageBox.Show(
                    "New Target Table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                MyTargets objmyt = new MyTargets();
                objmyt.ShowDialog();
                

            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog =
                    new OpenFileDialog();

                openFileDialog.Title =
                    "Open My Table File";

                openFileDialog.Filter =
                    "My Table Files (*.tete)|*.tete";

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
                        "My Table file opened successfully.",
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
                        "My Table data saved successfully.",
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

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void btnpol_Click(object sender, EventArgs e)
        {
            //if (planningForm == null || planningForm.IsDisposed)
            //{
            //    planningForm = new PlanningForLife();
            //}

            //planningForm.Show();
            //planningForm.BringToFront();
        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            dataGridView1.AutoResizeRows();
        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }
    }
    }

