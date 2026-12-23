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
    public partial class Childrens : IconForm
    {
        private DataTable ChildrenTable = new DataTable();


        private string filePath = "";
        private bool isSaved = true;


        public Childrens()
        {
            InitializeComponent();
        }
        //int currentRow = 0;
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
            "ChildrenName",
            "GoalOrPurpose",
            "Time",
            "monday",
            "tuesday",
            "wednesday",
            "thursday",
            "friday",
            "saturday",
            "sunday",

        };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Children Table .tete file.",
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

                ChildrenTable.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        ChildrenTable.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["ChildrenName"] =
                        oldRow["ChildrenName"].ToString();

                    newRow["GoalOrPurpose"] =
                        oldRow["GoalOrPurpose"].ToString();

                    newRow["Time"] =
                        oldRow["Time"].ToString();

                    newRow["monday"] =
                        oldRow["monday"].ToString();

                    newRow["tuesday"] =
                        oldRow["tuesday"].ToString();

                    newRow["wednesday"] =
                        oldRow["wednesday"].ToString();

                    newRow["thursday"] =
                        oldRow["thursday"].ToString();

                    newRow["friday"] =
    oldRow["friday"].ToString();

                    newRow["saturday"] =
    oldRow["saturday"].ToString();


                    newRow["sunday"] =
    oldRow["sunday"].ToString();


                    ChildrenTable.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    ChildrenTable;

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


        private void textclear()
        {
            txttme.Clear();
            txtMon.Clear();
            txttue.Clear();
            txtwed.Clear();
            txtthu.Clear();
            txtfri.Clear();
            txtsat.Clear();
            txtsun.Clear();
            txtname.Clear();
            txtglp.Clear();
            txttme.Focus();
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
        "ChildrenName",
        "GoalOrPurpose",
        "Time",
        "monday",
        "tuesday",
        "wednesday",
        "thursday",
        "friday",
        "saturday",
        "sunday"
    };

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid Travel file. Column '" +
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
                                   "DELETE FROM tblChildrens",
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
                                   "SET IDENTITY_INSERT tblChildrens ON",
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
                            {
                                continue;
                            }

                            string query = @"
INSERT INTO tblChildrens
(
    SerialNumber,
    ChildrenName,
    GoalOrPurpose,
    Time,
    monday,
    tuesday,
    wednesday,
    thursday,
    friday,
    saturday,
    sunday
)
VALUES
(
    @SerialNumber,
    @ChildrenName,
    @GoalOrPurpose,
    @Time,
    @monday,
    @tuesday,
    @wednesday,
    @thursday,
    @friday,
    @saturday,
    @sunday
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
                                // ChildrenName
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@ChildrenName",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["ChildrenName"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["ChildrenName"].ToString();

                                // -------------------------------------------------
                                // GoalOrPurpose
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@GoalOrPurpose",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["GoalOrPurpose"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["GoalOrPurpose"].ToString();

                                // -------------------------------------------------
                                // Time
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Time",
                                    SqlDbType.VarChar,
                                    40).Value =
                                    row["Time"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["Time"].ToString();

                                // -------------------------------------------------
                                // Monday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@monday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["monday"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["monday"].ToString();

                                // -------------------------------------------------
                                // Tuesday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@tuesday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["tuesday"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["tuesday"].ToString();

                                // -------------------------------------------------
                                // Wednesday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@wednesday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["wednesday"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["wednesday"].ToString();

                                // -------------------------------------------------
                                // Thursday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@thursday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["thursday"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["thursday"].ToString();

                                // -------------------------------------------------
                                // Friday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@friday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["friday"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["friday"].ToString();

                                // -------------------------------------------------
                                // Saturday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@saturday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["saturday"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["saturday"].ToString();

                                // -------------------------------------------------
                                // Sunday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@sunday",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["sunday"] ==
                                    DBNull.Value
                                    ? ""
                                    : row["sunday"].ToString();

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
                                   "SET IDENTITY_INSERT tblChildrens OFF",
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
                                           "SET IDENTITY_INSERT tblChildrens OFF",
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
        //        private void RestoreTETEToSQL(DataTable dt)
        //        {
        //            string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        //            using (SqlConnection cn = new SqlConnection(cons))
        //            {


        //                SqlTransaction transaction = cn.BeginTransaction();

        //                try
        //                {
        //                    // -------------------------------------------------
        //                    // DELETE OLD SQL DATA
        //                    // -------------------------------------------------

        //                    using (SqlCommand deleteCmd =
        //                        new SqlCommand(
        //                            "DELETE FROM tblTravelNts",
        //                            cn,
        //                            transaction))
        //                    {
        //                        deleteCmd.ExecuteNonQuery();
        //                    }

        //                    // -------------------------------------------------
        //                    // IDENTITY INSERT ON
        //                    // -------------------------------------------------

        //                    using (SqlCommand identityOnCmd =
        //                        new SqlCommand(
        //                            "SET IDENTITY_INSERT tblTravelNts ON",
        //                            cn,
        //                            transaction))
        //                    {
        //                        identityOnCmd.ExecuteNonQuery();
        //                    }

        //                    // -------------------------------------------------
        //                    // INSERT FILE DATA
        //                    // -------------------------------------------------

        //                    foreach (DataRow row in dt.Rows)
        //                    {
        //                        string query = @"
        //INSERT INTO tblTravelNts
        //(
        //    SerialNumber,
        //    ChildrenName,
        //    GoalOrPurpose,
        //    Time,
        //    monday,
        //    tuesday,
        //    wednesday,
        //    thursday,
        //    friday,
        //saturday,
        //sunday,
        //)
        //VALUES
        //(
        //    @SerialNumber,
        //    @ChildrenName,
        //    @GoalOrPurpose,
        //    @Time,
        //    @monday,
        //    @tuesday,
        //    @wednesday,
        //    @thursday,
        //@friday,
        //@saturday,
        //    @sunday,
        //)";

        //                        using (SqlCommand cmd =
        //                            new SqlCommand(
        //                                query,
        //                                cn,
        //                                transaction))
        //                        {
        //                            cmd.Parameters.AddWithValue(
        //                                "@SerialNumber",
        //                                Convert.ToInt32(
        //                                    row["SerialNumber"]));

        //                            cmd.Parameters.AddWithValue(
        //                                "@ChildrenName",
        //                                row["ChildrenName"].ToString());

        //                            cmd.Parameters.AddWithValue(
        //                                "@GoalOrPurpose",
        //                                row["GoalOrPurpose"].ToString());

        //                            cmd.Parameters.AddWithValue(
        //                                "@Time",
        //                                row["Time"].ToString());

        //                            cmd.Parameters.AddWithValue(
        //                                "@monday",
        //                                row["monday"].ToString());

        //                            cmd.Parameters.AddWithValue(
        //                                "@tuesday",
        //                                row["tuesday"].ToString());

        //                            cmd.Parameters.AddWithValue(
        //                                "@wednesday",
        //                                row["wednesday"].ToString());

        //                            cmd.Parameters.AddWithValue(
        //                                "@thursday",
        //                                row["thursday"].ToString());

        //                            cmd.Parameters.AddWithValue(
        //                                "@friday",
        //                                row["friday"].ToString());

        //                            cmd.Parameters.AddWithValue(
        //    "@saturday",
        //    row["saturday"].ToString());


        //                            cmd.Parameters.AddWithValue(
        //    "@sunday",
        //    row["sunday"].ToString());


        //                            cmd.ExecuteNonQuery();
        //                        }
        //                    }

        //                    // -------------------------------------------------
        //                    // IDENTITY INSERT OFF
        //                    // -------------------------------------------------

        //                    using (SqlCommand identityOffCmd =
        //                        new SqlCommand(
        //                            "SET IDENTITY_INSERT tblTravelNts OFF",
        //                            cn,
        //                            transaction))
        //                    {
        //                        identityOffCmd.ExecuteNonQuery();
        //                    }

        //                    transaction.Commit();
        //                }
        //                catch
        //                {
        //                    transaction.Rollback();
        //                    throw;
        //                }
        //            }
        //        }

        private void CreateChildrenTable()
        {
            if (ChildrenTable.Columns.Count > 0)
                return;

            

        }
        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Children Table File";

                saveFileDialog.Filter =
                    "Children Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Children Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Children Table file saved successfully.",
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

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in ChildrenTable.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
            }
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            //Childrens objcdr = new Childrens();
            //objcdr.ShowDialog();
        }

        private void btnmnpg_Click(object sender, EventArgs e)
        {
            //Form2 objfrm2 = new Form2();
            //objfrm2.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            //this.Close();
        }

        private void btntt_Click(object sender, EventArgs e)
        {
            //ChildrenTimeTable objctt = new ChildrenTimeTable();
            //objctt.ShowDialog();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Childrens objcdr = new Childrens();
            //objcdr.ShowDialog();
        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //ForMe objfme = new ForMe();
            //objfme.ShowDialog();
        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Travel objtrv = new Travel();
            //objtrv.ShowDialog();
        }

        private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MyClass objmyc = new MyClass();
            //objmyc.ShowDialog();
        }

        private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Shop objshp = new Shop();
            //objshp.ShowDialog();
        }

        private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Business objbus = new Business();
            //objbus.ShowDialog();

        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Staff objstf = new Staff();
            //objstf.ShowDialog();
        }

        private void Childrens_Load(object sender, EventArgs e)
        {
            //table.Columns.Add("Time", typeof(string));
            //table.Columns.Add("Monday", typeof(string));
            //table.Columns.Add("Tuesday", typeof(string));
            //table.Columns.Add("Wednesday", typeof(string));
            //table.Columns.Add("Thursday", typeof(string));
            //table.Columns.Add("Friday", typeof(string));
            //table.Columns.Add("Saturday", typeof(string));
            //table.Columns.Add("Sunday", typeof(string));
            //table.Columns.Add("A day away from home", typeof(string));
            //table.Columns.Add("Special Day", typeof(string));
            //table.Columns.Add("Do not do this", typeof(string));
            //table.Columns.Add("Notes", typeof(string));
            //table.Columns.Add("Target of The Day", typeof(string));
            //table.Columns.Add("Target of The Week", typeof(string));
            //table.Columns.Add("Target of The Month", typeof(string));
            //table.Columns.Add("Target of The Year", typeof(string));
            //dataGridView1.DataSource = table;


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //    txttme.Text = row.Cells["Time"].Value.ToString();
            //    txtMon.Text = row.Cells["Monday"].Value.ToString();
            //    txttue.Text = row.Cells["Tuesday"].Value.ToString();
            //    txtwed.Text = row.Cells["Wednesday"].Value.ToString();
            //    txtthu.Text = row.Cells["Thursday"].Value.ToString();
            //    txtfri.Text = row.Cells["Friday"].Value.ToString();
            //    txtsat.Text = row.Cells["Saturday"].Value.ToString();
            //    txtsun.Text = row.Cells["Sunday"].Value.ToString();
            //}
        }

        private void btnadd_Click(object sender, EventArgs e)
        {

            
            //dataGridView1.DataSource = table;
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            //{
            //    selectedRow = e.RowIndex;
            //    selectedColumn = e.ColumnIndex;

            //    object value = dataGridView1.Rows[e.RowIndex]
            //                                .Cells[e.ColumnIndex]
            //                                .Value;

            //    txtshw.Text = value == null ? "" : value.ToString();
            //}
        }

        private void newToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DialogResult result =
                            MessageBox.Show(
                                "Are you sure you want to create a new Children Table?",
                                "New Children Table",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                ChildrenTable.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = ChildrenTable;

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
                    "Children Table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mySelfToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            TableForMe objfme = new TableForMe();
            objfme.ShowDialog();
        }

        private void travelToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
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

        private void MenuItempray_Click(object sender, EventArgs e)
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

        private void empToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Children Table?",
                    "New Children Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                ChildrenTable.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = ChildrenTable;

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
                    "Children Table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnmnpg_Click_1(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {
            //dataGridView1.Rows.Add(txttme.Text, txtMon.Text, txttue.Text, txtwed.Text, txtthu.Text, txtfri.Text, txtsat.Text, txtsun.Text);
        }

        private void txtwed_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ChildrenTimeTable objctt = new ChildrenTimeTable();
            objctt.ShowDialog();
        }

        private void btnsubbk_Click(object sender, EventArgs e)
        {
           
        }

        private void Childrens_Load_1(object sender, EventArgs e)
        {
            ChildrenTable.Columns.Clear();

            ChildrenTable.Columns.Add("SerialNumber", typeof(int));
            ChildrenTable.Columns.Add("ChildrenName");
            ChildrenTable.Columns.Add("GoalOrPurpose");
            ChildrenTable.Columns.Add("time");
            ChildrenTable.Columns.Add("monday");
            ChildrenTable.Columns.Add("tuesday");
            ChildrenTable.Columns.Add("wednesday");
            ChildrenTable.Columns.Add("thursday");
            ChildrenTable.Columns.Add("friday");
            ChildrenTable.Columns.Add("saturday");
            ChildrenTable.Columns.Add("sunday");


            dataGridView1.DataSource = ChildrenTable;


            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;

            //// TODO: This line of code loads data into the 'timeTableAppDataSet45.tblChildrens' table. You can move, or remove it, as needed.
            //this.tblChildrensTableAdapter1.Fill(this.timeTableAppDataSet45.tblChildrens);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet44.tblChildrens' table. You can move, or remove it, as needed.
            //this.tblChildrensTableAdapter.Fill(this.timeTableAppDataSet44.tblChildrens);
            //dataGridView1.Rows.Clear();
            // Column width
            //dataGridView1.Columns["tme"].Width = 100;
            //dataGridView1.Columns["mon"].Width = 100;
            //dataGridView1.Columns["tue"].Width = 100;
            //dataGridView1.Columns["wed"].Width = 100;
            //dataGridView1.Columns["thu"].Width = 100;
            //dataGridView1.Columns["fri"].Width = 100;
            //dataGridView1.Columns["sat"].Width = 100;
            //dataGridView1.Columns["sun"].Width = 100;
            textclear();
            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            
        }

        private void txtshw_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtshw_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnadd_Click_2(object sender, EventArgs e)
        {

        //    dataGridView1.DefaultCellStyle.WrapMode =
        //DataGridViewTriState.True;

        //    dataGridView1.AutoSizeRowsMode =
        //        DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void SaveDataGridViewToTETE(string path)
        {
            DataTable dt =
                new DataTable("Children Table");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("ChildrenName");
            dt.Columns.Add("GoalOrPurpose");
            dt.Columns.Add("Time");
            dt.Columns.Add("monday");
            dt.Columns.Add("tuesday");
            dt.Columns.Add("wednesday");
            dt.Columns.Add("thursday");
            dt.Columns.Add("friday");
            dt.Columns.Add("Saturday");
            dt.Columns.Add("sunday");

            foreach (DataRow sourceRow in ChildrenTable.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);
                
                row["ChildrenName"] =
                    sourceRow["ChildrenName"].ToString();

                row["GoalOrPurpose"] =
                    sourceRow["GoalOrPurpose"].ToString();

                row["Time"] =
                    sourceRow["Time"].ToString();

                row["monday"] =
                    sourceRow["monday"].ToString();

                row["tuesday"] =
                    sourceRow["tuesday"].ToString();

                row["wednesday"] =
                    sourceRow["wednesday"].ToString();

                row["thursday"] =
                    sourceRow["thursday"].ToString();

                row["friday"] =
    sourceRow["friday"].ToString();

                row["Saturday"] =
    sourceRow["Saturday"].ToString();

                row["sunday"] =
    sourceRow["sunday"].ToString();

                dt.Rows.Add(row);
            }

            dt.WriteXml(
                path,
                XmlWriteMode.WriteSchema);
        }

        private void btnsav(object sender, EventArgs e)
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
                        "Children Table data saved successfully.",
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

        private void btnmnpg(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            //objfrm2.ShowDialog();
        }

        private void btncls(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnmp(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();

        }

        private void MenuItemhmp_Click(object sender, EventArgs e)
        {
            HelpChildrensPage objhcp = new HelpChildrensPage();
            objhcp.ShowDialog();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnadd_Click_3(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddChildrens", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ChildrenName", txtname.Text);
                    cmd.Parameters.AddWithValue("@GoalOrPurpose", txtglp.Text);
                    cmd.Parameters.AddWithValue("@Time", txttme.Text);
                    cmd.Parameters.AddWithValue("@monday", txtMon.Text);
                    cmd.Parameters.AddWithValue("@tuesday", txttue.Text);
                    cmd.Parameters.AddWithValue("@wednesday", txtwed.Text);
                    cmd.Parameters.AddWithValue("@thursday", txtthu.Text);
                    cmd.Parameters.AddWithValue("@friday", txtfri.Text);
                    cmd.Parameters.AddWithValue("@saturday", txtsat.Text);
                    cmd.Parameters.AddWithValue("@sunday", txtsun.Text);
                    
                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = ChildrenTable.Rows.Count + 1;
                // New record ka SerialNumber get karein
               

                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = ChildrenTable.NewRow();

                row["SerialNumber"] = serialNumber;
                row["ChildrenName"] = txtname.Text;
                row["GoalOrPurpose"] = txtglp.Text;
                row["Time"] = txttme.Text;
                row["monday"] = txtMon.Text;
                row["tuesday"] = txttue.Text;
                row["wednesday"] = txtwed.Text;
                row["thursday"] = txtthu.Text;
                row["friday"] = txtfri.Text;
                row["saturday"] = txtsat.Text;
                row["sunday"] = txtsun.Text;

                ChildrenTable.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Children Table record added successfully.",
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
            //string cons2 = "uspAddChildrens";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            ////int SerialNumber = Convert.ToInt32(comboBoxSN.Text);
            //string ChildrenName = txtname.Text;
            //string GoalOrPurpose = txtglp.Text;
            //string time = txttme.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            ////string dontdothis = txtvod.Text;
            ////string notes = txtnts.Text;
            //cmd.Parameters.AddWithValue("ChildrenName", ChildrenName);
            //cmd.Parameters.AddWithValue("GoalOrPurpose", GoalOrPurpose);
            ////cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            //cmd.Parameters.AddWithValue("Time", time);
            //cmd.Parameters.AddWithValue("Monday", monday);
            //cmd.Parameters.AddWithValue("Tuesday", tuesday);
            //cmd.Parameters.AddWithValue("Wednesday", wednesday);
            //cmd.Parameters.AddWithValue("Thursday", thursday);
            //cmd.Parameters.AddWithValue("Friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("Sunday", sunday);
            ////cmd.Parameters.AddWithValue("DontDoThis", dontdothis);
            ////cmd.Parameters.AddWithValue("Notes", notes);

            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblChildrensTableAdapter.Fill(this.timeTableAppDataSet44.tblChildrens);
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
                        "uspUpdCdrBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cmd.Parameters.AddWithValue(
                        "@ChildrenName",
                        txtname.Text);

                    cmd.Parameters.AddWithValue(
                        "@GoalOrPurpose",
                        txtglp.Text);

                    cmd.Parameters.AddWithValue(
                        "@Time",
                        txttme.Text);

                    cmd.Parameters.AddWithValue(
                        "@monday",
                        txtMon.Text);

                    cmd.Parameters.AddWithValue(
                        "@tuesday",
                        txttue.Text);

                    cmd.Parameters.AddWithValue(
                        "@wednesday",
                        txtwed.Text);

                    cmd.Parameters.AddWithValue(
                        "@thursday",
                        txtthu.Text);

                    cmd.Parameters.AddWithValue(
                        "@friday",
                        txtfri.Text);

                    cmd.Parameters.AddWithValue(
                        "@saturday",
                        txtsat.Text);

                    cmd.Parameters.AddWithValue(
                        "@sunday",
                        txtsun.Text);
                    
                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in ChildrenTable.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["ChildrenName"] = txtname.Text;
                        row["GoalOrPurpose"] = txtglp.Text;
                        row["Time"] = txttme.Text;
                        row["monday"] = txtMon.Text;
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
            //string sp = "uspUpdCdrBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);

            //string ChildrenName = txtname.Text;
            //string GoalOrPurpose = txtglp.Text;
            //string time = txttme.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            ////string dayawayfromhome = txtdafh.Text;
            ////string specialday = txtspcd.Text;
            ////string dontdothis = txtvod.Text;
            ////string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);

            //cmd.Parameters.AddWithValue("ChildrenName", ChildrenName);
            //cmd.Parameters.AddWithValue("GoalOrPurpose", GoalOrPurpose);
            //cmd.Parameters.AddWithValue("time", time);
            //cmd.Parameters.AddWithValue("monday", monday);
            //cmd.Parameters.AddWithValue("tuesday", tuesday);
            //cmd.Parameters.AddWithValue("wednesday", wednesday);
            //cmd.Parameters.AddWithValue("thursday", thursday);
            //cmd.Parameters.AddWithValue("friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("sunday", sunday);
            ////cmd.Parameters.AddWithValue("dayawayfromhome", dayawayfromhome);
            ////cmd.Parameters.AddWithValue("specialday", specialday);
            ////cmd.Parameters.AddWithValue("dontdothis", dontdothis);
            ////cmd.Parameters.AddWithValue("notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblChildrensTableAdapter.Fill(this.timeTableAppDataSet44.tblChildrens);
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
                        "UspDelCdrTBySN",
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

                foreach (DataRow row in ChildrenTable.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        ChildrenTable.Rows.Remove(row);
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
            //        string storedProcedure = "UspDelCdrTBySN";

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
            //                this.tblChildrensTableAdapter.Fill(this.timeTableAppDataSet44.tblChildrens);
            //            }
            //        }
            //    }
            //}

        }

        private void btnvmtt_Click(object sender, EventArgs e)
        {
            ChildrenTimeTable objctt = new ChildrenTimeTable(this.ChildrenTable);
            objctt.ShowDialog();
        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            PrintChildren_sTable objpct = new PrintChildren_sTable(ChildrenTable);
            objpct.ShowDialog();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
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
                        "Children Table data saved successfully.",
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
                        "Children Table data saved successfully.",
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
                    "Open Children Table File";

                openFileDialog.Filter =
                    "Children Table Files (*.tete)|*.tete";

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
                        "Children Table file opened successfully.",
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

        private void btncrt_Click(object sender, EventArgs e)
        {

        }

        private void MenuItemhpa_Click(object sender, EventArgs e)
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

