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

namespace TimeTable
{
    public partial class TravelNotes : IconForm
    {
        private DataTable MyTravel = new DataTable();
        private DataTable TravelNots = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        public TravelNotes()
        {
            InitializeComponent();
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
        private void CreateTravelNotes()
        {
            if (TravelNots.Columns.Count > 0)
                return;

            TravelNots.Columns.Add("SerialNumber", typeof(int));
                        TravelNots.Columns.Add("Time");
                TravelNots.Columns.Add("Day");
            TravelNots.Columns.Add("Notes_ToDo");

        }

        private void TravelNotes_Load(object sender, EventArgs e)
        {
            // ---------- Class table (Grid 1) ----------

            TravelNots.Columns.Clear();

            TravelNots.Columns.Add("SerialNumber", typeof(int));
            TravelNots.Columns.Add("Time");
            TravelNots.Columns.Add("Day");
            TravelNots.Columns.Add("Notes_ToDo");



            dataGridView1.DataSource = TravelNots;

            filePath = "";
            isSaved = true;

            // TODO: This line of code loads data into the 'timeTableAppDataSet28.tblTravelNts' table. You can move, or remove it, as needed.
            //this.tblTravelNtsTableAdapter.Fill(this.timeTableAppDataSet28.tblTravelNts);
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            //UpdateSerialNumberComboBox();
        }
        private void textclear()
        {
            txttme.Clear();
            txtday.Clear();
            txtnts.Clear();
            txttme.Focus();

        }
        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Travel Notes File";

                saveFileDialog.Filter =
                    "Travel Notes Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Travel Notes";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Travel Notes file saved successfully.",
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
                new DataTable("Travel Notes");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("Time");
            dt.Columns.Add("Day");
            dt.Columns.Add("Notes_ToDo");

            foreach (DataRow sourceRow in TravelNots.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);

                row["Time"] =
                    sourceRow["Time"].ToString();

                row["Day"] =
                    sourceRow["Day"].ToString();

                row["Notes_ToDo"] =
                    sourceRow["Notes_ToDo"].ToString();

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
            "Day",
            "Notes_ToDo",

        };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Travel Notes .tete file.",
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

                TravelNots.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        TravelNots.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["Time"] =
                        oldRow["Time"].ToString();

                    newRow["Day"] =
                        oldRow["Day"].ToString();

                    newRow["Notes_ToDo"] =
                        oldRow["Notes_ToDo"].ToString();

TravelNots.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    TravelNots;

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
            // CHECK REQUIRED COLUMNS
            // -------------------------------------------------

            string[] requiredColumns =
            {
        "SerialNumber",
        "Time",
        "Day",
        "Notes_ToDo"
    };

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid Travel Notes .tete file. Column '" +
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
                                   "DELETE FROM tblTravelNts",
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
                                   "SET IDENTITY_INSERT tblTravelNts ON",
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
                            {
                                continue;
                            }

                            string query = @"
INSERT INTO tblTravelNts
(
    SerialNumber,
    Time,
    Day,
    Notes_ToDo
)
VALUES
(
    @SerialNumber,
    @Time,
    @Day,
    @Notes_ToDo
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
                                // Day
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Day",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["Day"] == DBNull.Value
                                    ? ""
                                    : row["Day"].ToString();

                                // -------------------------------------------------
                                // Notes_ToDo
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Notes_ToDo",
                                    SqlDbType.VarChar,
                                    500).Value =
                                    row["Notes_ToDo"] == DBNull.Value
                                    ? ""
                                    : row["Notes_ToDo"].ToString();

                                // -------------------------------------------------
                                // EXECUTE
                                // -------------------------------------------------

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // -------------------------------------------------
                        // IDENTITY INSERT OFF
                        // -------------------------------------------------

                        using (SqlCommand identityOffCmd =
                               new SqlCommand(
                                   "SET IDENTITY_INSERT tblTravelNts OFF",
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
                        // IDENTITY INSERT OFF IF NEEDED
                        // -------------------------------------------------

                        if (identityInsertOn)
                        {
                            try
                            {
                                using (SqlCommand identityOffCmd =
                                       new SqlCommand(
                                           "SET IDENTITY_INSERT tblTravelNts OFF",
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

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in TravelNots.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
            }
        }

        private void btntvn_Click(object sender, EventArgs e)
        {

        }

        private void btncrt_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void txtto_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddTrvNts", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Time", txttme.Text);
                    cmd.Parameters.AddWithValue("@Day", txtday.Text);
                    cmd.Parameters.AddWithValue("@Notes_ToDo", txtnts.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = TravelNots.Rows.Count + 1;
                // New record ka SerialNumber get karein
                //int serialNumber;

                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = TravelNots.NewRow();

                row["SerialNumber"] = serialNumber;
                row["Time"] = txttme.Text;
                row["Day"] = txtday.Text;
                row["Notes_ToDo"] = txtnts.Text;


                TravelNots.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Travel Notes record added successfully.",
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

        private void txtday_TextChanged(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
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
                        "uspUpdTrvNtsBySN",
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
                        "@day",
                        txtday.Text);

                    cmd.Parameters.AddWithValue(
                        "@Notes_ToDo",
                        txtnts.Text);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in TravelNots.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["time"] = txttme.Text;
                        row["day"] = txtday.Text;
                        row["Notes_ToDo"] = txtnts.Text;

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

        private void btnvmt_Click(object sender, EventArgs e)
        {
            ViewTravelNotes objvtn = new ViewTravelNotes(this.TravelNots);
            objvtn.ShowDialog();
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
                        "uspDelTrvNtsBySN",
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

                foreach (DataRow row in TravelNots.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        TravelNots.Rows.Remove(row);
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
            PrintTravelNotes objptn = new PrintTravelNotes(TravelNots);
            objptn.ShowDialog();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnmnpg_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Travel Notes?",
                    "New Travel Notes",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                TravelNots.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = TravelNots;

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
                    "Travel Notes created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //TravelNotes objtnt = new TravelNotes();
            //objtnt.ShowDialog();
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuItempry_Click(object sender, EventArgs e)
        {
            Pray objpray = new Pray();
            objpray.ShowDialog();
        }

        private void MenuItemfme_Click(object sender, EventArgs e)
        {
            TableForMe objmyt = new TableForMe();
            objmyt.ShowDialog();
        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void MenuItemrlt_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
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

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();    
        }

        private void planningForLifeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void horilo_Click(object sender, EventArgs e)
        {
            HelpTravelNotes objhtn = new HelpTravelNotes();
            objhtn.ShowDialog();
        }

        private void btnmap_Click(object sender, EventArgs e)
        {
            Map objmap = new Map();
            objmap.ShowDialog();
        }

        private void btnpln_Click(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
   "Are you sure you want to create a new Travel Table?",
   "New Travel Table",
   MessageBoxButtons.YesNo,
   MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "New Travel Table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Travel objmyt = new Travel();
                objmyt.ShowDialog();

            }
        }

        private void MenuItemtvn_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Travel Notes?",
                    "New Travel Notes",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                TravelNots.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = TravelNots;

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
                    "Travel Notes created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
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
                        "Travel Notes data saved successfully.",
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

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog =
                    new OpenFileDialog();

                openFileDialog.Title =
                    "Open Travel Notes Table File";

                openFileDialog.Filter =
                    "Travel Table Files (*.tete)|*.tete";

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
                        "Travel Notes Table file opened successfully.",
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

        private void btnsti_Click(object sender, EventArgs e)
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
                        "Travel Notes data saved successfully.",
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

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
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
                        "Travel Notes data saved successfully.",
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

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }
    }
}