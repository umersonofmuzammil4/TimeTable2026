//using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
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
    public partial class MyTargets : IconForm
    {
        private DataTable MyTable = new DataTable();
        private DataTable TargetTable = new DataTable();
        private string filePath = "";
        private bool isSaved = true;
      

        public MyTargets()
        {
            InitializeComponent();
        }
        private MyTargets targetForm = null;
        private PlanningForLife planningForm = null;
        private TableForMe timeTableForm = null;

        private void textclear()
        {
            //txtsn.Clear();
            txttod.Clear();
            txttow.Clear();
            txttom.Clear();
            txttoy.Clear();
            txttnts.Clear();
            txttod.Focus();

        }

        private void CreateMyTable()
        {
            if (TargetTable.Columns.Count > 0)
                return;

            TargetTable.Columns.Clear();

            TargetTable.Columns.Add("SerialNumber", typeof(int));
            TargetTable.Columns.Add("TargetOfTheDay");
            TargetTable.Columns.Add("TargetOfTheWeek");
            TargetTable.Columns.Add("TargetOfTheMonth");
            TargetTable.Columns.Add("TargetOfTheYear");
            TargetTable.Columns.Add("Notes");

        }

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in TargetTable.Rows)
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
            TargetTable.Clear();

            dataGridView1.DataSource = TargetTable;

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
                    "Save Target Table File";

                saveFileDialog.Filter =
                    "Target Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Target Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Target Table file saved successfully.",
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


        private void button1_Click(object sender, EventArgs e)
        {
           
            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddMyTgt", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TargetOfTheDay", txttod.Text);
                    cmd.Parameters.AddWithValue("@TargetOfTheWeek", txttow.Text);
                    cmd.Parameters.AddWithValue("@TargetOfTheMonth", txttom.Text);
                    cmd.Parameters.AddWithValue("@TargetOfTheYear", txttoy.Text);
                    cmd.Parameters.AddWithValue("@Notes", txttnts.Text);
                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = TargetTable.Rows.Count + 1;
                // New record ka SerialNumber get karein
                //int serialNumber;

                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = TargetTable.NewRow();

                row["SerialNumber"] = serialNumber;
                row["TargetOfTheDay"] = txttod.Text;
                row["TargetOfTheWeek"] = txttow.Text;
                row["TargetOfTheMonth"] = txttom.Text;
                row["TargetOfTheYear"] = txttoy.Text;
                row["Notes"] = txttnts.Text;

                TargetTable.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Target Table record added successfully.",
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
        private void SaveDataGridViewToTETE(string path)
        {
            DataTable dt =
                new DataTable("Target Table");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("TargetOfTheDay");
            dt.Columns.Add("TargetOfTheWeek");
            dt.Columns.Add("TargetOfTheMonth");
            dt.Columns.Add("TargetOfTheYear");
            dt.Columns.Add("Notes");

            foreach (DataRow sourceRow in TargetTable.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);

                row["TargetOfTheDay"] =
                    sourceRow["TargetOfTheDay"].ToString();

                row["TargetOfTheWeek"] =
                    sourceRow["TargetOfTheWeek"].ToString();

                row["TargetOfTheMonth"] =
                    sourceRow["TargetOfTheMonth"].ToString();

                row["TargetOfTheYear"] =
                    sourceRow["TargetOfTheYear"].ToString();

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
                    "TargetOfTheDay",
                    "TargetOfTheWeek",
                    "TargetOfTheMonth",
                    "TargetOfTheYear",
                    "Notes"
                };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Target Table .tete file.",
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

                TargetTable.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        TargetTable.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["TargetOfTheDay"] =
                        oldRow["TargetOfTheDay"].ToString();

                    newRow["TargetOfTheWeek"] =
                        oldRow["TargetOfTheWeek"].ToString();

                    newRow["TargetOfTheMonth"] =
                        oldRow["TargetOfTheMonth"].ToString();

                    newRow["TargetOfTheYear"] =
                        oldRow["TargetOfTheYear"].ToString();

                    newRow["Notes"] =
                        oldRow["Notes"].ToString();

                    TargetTable.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    TargetTable;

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
                    "The MyTarget .tete file contains no data.");
            }

            string[] requiredColumns =
            {
        "SerialNumber",
        "TargetOfTheDay",
        "TargetOfTheWeek",
        "TargetOfTheMonth",
        "TargetOfTheYear",
        "Notes"
    };

            // -------------------------------------------------
            // CHECK REQUIRED COLUMNS
            // -------------------------------------------------

    //        string[] requiredColumns =
    //        {
    //    "SerialNumber",
    //    "TargetOfTheDay",
    //    "TargetOfTheWeek",
    //    "TargetOfTheMonth",
    //    "TargetOfTheYear",
    //    "Notes"
    //};

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid MyTarget .tete file. Column '" +
                        columnName +
                        "' is missing.");
                }
            }

            using (SqlConnection cn =
                   new SqlConnection(cons))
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
                                   "DELETE FROM tblMyTarget",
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
                                   "SET IDENTITY_INSERT tblMyTarget ON",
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
                            if (row.RowState ==
                                DataRowState.Deleted)
                                continue;
                            

                            string query = @"
INSERT INTO tblMyTarget
(
    SerialNumber,
    TargetOfTheDay,
    TargetOfTheWeek,
    TargetOfTheMonth,
    TargetOfTheYear,
    Notes
)
VALUES
(
    @SerialNumber,
    @TargetOfTheDay,
    @TargetOfTheWeek,
    @TargetOfTheMonth,
    @TargetOfTheYear,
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
                                // TargetOfTheDay
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@TargetOfTheDay",
                                    SqlDbType.VarChar,
                                    320).Value =
                                    row["TargetOfTheDay"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["TargetOfTheDay"].ToString();

                                // -------------------------------------------------
                                // TargetOfTheWeek
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@TargetOfTheWeek",
                                    SqlDbType.VarChar,
                                    320).Value =
                                    row["TargetOfTheWeek"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["TargetOfTheWeek"].ToString();

                                // -------------------------------------------------
                                // TargetOfTheMonth
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@TargetOfTheMonth",
                                    SqlDbType.VarChar,
                                    320).Value =
                                    row["TargetOfTheMonth"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["TargetOfTheMonth"].ToString();

                                // -------------------------------------------------
                                // TargetOfTheYear
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@TargetOfTheYear",
                                    SqlDbType.VarChar,
                                    320).Value =
                                    row["TargetOfTheYear"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["TargetOfTheYear"].ToString();

                                // -------------------------------------------------
                                // Notes
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Notes",
                                    SqlDbType.VarChar,
                                    500).Value =
                                    row["Notes"] ==
                                    DBNull.Value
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
                                   "SET IDENTITY_INSERT tblMyTarget OFF",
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
                        // IDENTITY INSERT OFF IF IT WAS ON
                        // -------------------------------------------------

                        if (identityInsertOn)
                        {
                            try
                            {
                                using (SqlCommand identityOffCmd =
                                       new SqlCommand(
                                           "SET IDENTITY_INSERT tblMyTarget OFF",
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
        private void MyTargets_Load(object sender, EventArgs e)
        {
            TargetTable.Columns.Clear();

            TargetTable.Columns.Add("SerialNumber", typeof(int));
            TargetTable.Columns.Add("TargetOfTheDay");
            TargetTable.Columns.Add("TargetOfTheWeek");
            TargetTable.Columns.Add("TargetOfTheMonth");
            TargetTable.Columns.Add("TargetOfTheYear");
            TargetTable.Columns.Add("Notes");

            dataGridView1.DataSource = TargetTable;


            foreach (DataGridViewColumn col in dataGridView1.Columns)
  {
      col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
  }
  filePath = "";
  isSaved = true;
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void CreateTargetTable()
        {
            if (TargetTable.Columns.Count > 0)
                return;

            TargetTable.Columns.Add("SerialNumber", typeof(int));
           TargetTable.Columns.Add("Time");
            TargetTable.Columns.Add("Monday");
            TargetTable.Columns.Add("Tuesday");
            TargetTable.Columns.Add("Wednesday");
            TargetTable.Columns.Add("Notes");
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void MenuItempry_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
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

        private void btnnew_Click(object sender, EventArgs e)
        {
            DialogResult result =
               MessageBox.Show(
                   "Are you sure you want to create a new Target table?",
                   "New Target Table",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                TargetTable.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = TargetTable;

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
                    "Target table created successfully.",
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

        private void MenuItemnew_Click(object sender, EventArgs e)
        {
            //MyTargets objmyt = new MyTargets();
            //objmyt.ShowDialog();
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
                        "Target Table data saved successfully.",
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
                        "Target Table data saved successfully.",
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

        private void btnstt_Click(object sender, EventArgs e)
        {
            ViewTargets objvtt = new ViewTargets(this.TargetTable);
            objvtt.ShowDialog();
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
                        "uspUpdMyTgtBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cmd.Parameters.AddWithValue(
                        "@TargetOfTheDay",
                        txttod.Text);

                    cmd.Parameters.AddWithValue(
                        "@TargetOfTheWeek",
                        txttow.Text);

                    cmd.Parameters.AddWithValue(
                        "@TargetOfTheMonth",
                        txttom.Text);

                    cmd.Parameters.AddWithValue(
                        "@TargetOfTheYear",
                        txttoy.Text);

                    cmd.Parameters.AddWithValue(
                        "@Notes",
                        txttnts.Text);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in TargetTable.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["TargetOfTheDay"] = txttod.Text;
                        row["TargetOfTheWeek"] = txttow.Text;
                        row["TargetOfTheMonth"] = txttom.Text;
                        row["TargetOfTheYear"] = txttoy.Text;
                        row["Notes"] = txttnts.Text;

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
                        "UspDelMyTgtBySN",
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

                foreach (DataRow row in TargetTable.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        TargetTable.Rows.Remove(row);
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
            PrintTarget objprtt = new PrintTarget(TargetTable);
            objprtt.ShowDialog();
        }

        private void myTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
   "Are you sure you want to create a new Table?",
   "New Table",
   MessageBoxButtons.YesNo,
   MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                MessageBox.Show(
                    "New Table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                TableForMe objfme = new TableForMe();
                objfme.ShowDialog();
                //dataGridView1.DataSource = null;
                //dataGridView1.Rows.Clear();

                //textclear();

                //comboBoxSN.Text = "";

                //filePath = "";
                //isSaved = true;

            }
        }

        private void MenuItemtgt_Click(object sender, EventArgs e)
        {
            DialogResult result =
               MessageBox.Show(
                   "Are you sure you want to create a new Target table?",
                   "New Target Table",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                TargetTable.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = TargetTable;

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
                    "Target table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void btnpol_Click(object sender, EventArgs e)
        {
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
            }

        private void MenuItemopn_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog =
                    new OpenFileDialog();

                openFileDialog.Title =
                    "Open Target Table File";

                openFileDialog.Filter =
                    "Target Target Files (*.tete)|*.tete";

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
                        "My Target file opened successfully.",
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

        private void MenuItemsave_Click(object sender, EventArgs e)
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
                        "Target Table data saved successfully.",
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

        private void MenuItemsvas_Click(object sender, EventArgs e)
        {
            SaveAsTETE();
        }

        private void btnt_Click(object sender, EventArgs e)
        {

        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }
    }
} 