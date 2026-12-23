//using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
//using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Configuration;
//using System.IO;
using System.Data;
using System.Data.SqlClient;
//using System.Drawing;
using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TimeTable
{
    public partial class Pray : IconForm
    {

        private DataTable PrayerTable = new DataTable();
        private string filePath = "";
        private bool isSaved = true;
        public Pray()
        {
            InitializeComponent();
        }

        private PlanningForLife planningForm = null;



        //int currentRow = 0;        //DataTable table = new DataTable();
        //private int docNumInteger = 0;

        private void CreatePrayerTable()
        {
            if (PrayerTable.Columns.Count > 0)
                return;

            PrayerTable.Columns.Add("SerialNumber", typeof(int));
           PrayerTable.Columns.Add("Time");
            PrayerTable.Columns.Add("PrayerTime");
            PrayerTable.Columns.Add("TimeToGoForPrayer");
            PrayerTable.Columns.Add("NameOfThePrayer");
            PrayerTable.Columns.Add("NameOfTheDay");
           PrayerTable.Columns.Add("NameOfTheMonth");
            PrayerTable.Columns.Add("Notes");
        }

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in PrayerTable.Rows)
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
            PrayerTable.Clear();

            dataGridView1.DataSource = PrayerTable;

            textclear();

            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            filePath = "";
            isSaved = true;
        }
        private void Pray_Load(object sender, EventArgs e)
        {
        }
        private void SaveAsTETE()
        {
            
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();

                saveFileDialog.Title = "Save Prayer File";
                saveFileDialog.Filter = "Prayer Files (*.tete)|*.tete";
                saveFileDialog.DefaultExt = "tete";
                saveFileDialog.AddExtension = true;
                saveFileDialog.FileName = "Prayer";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Prayer file saved successfully.",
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
            DataTable dt = new DataTable("Prayer");

            dt.Columns.Add("SerialNumber", typeof(int));
            dt.Columns.Add("Time");
            dt.Columns.Add("PrayerTime");
            dt.Columns.Add("TimeToGoForPrayer");
            dt.Columns.Add("NameOfThePrayer");
            dt.Columns.Add("NameOfTheDay");
            dt.Columns.Add("NameOfTheMonth");
            dt.Columns.Add("Notes");

            foreach (DataRow sourceRow in PrayerTable.Rows)
            {
                DataRow row = dt.NewRow();
                //DataRow dr = dt.NewRow();

                row["SerialNumber"] =
                      Convert.ToInt32(
                          sourceRow["SerialNumber"]);

                row["Time"] =
                    sourceRow["Time"].ToString();

                row["PrayerTime"] =
                    sourceRow["PrayerTime"].ToString();

                row["TimeToGoForPrayer"] =
                    sourceRow["TimeToGoForPrayer"].ToString();

                row["NameOfThePrayer"] =
                    sourceRow["NameOfThePrayer"].ToString();

                row["NameOfTheMonth"] =
                    sourceRow["NameOfTheMonth"].ToString();

                 row["Notes"] =
                    sourceRow["Notes"].ToString();

                dt.Rows.Add(row);
            }

            dt.WriteXml(path, XmlWriteMode.WriteSchema);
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
                    "PrayerTime",
                    "TimeToGoForPrayer",
                    "NameOfThePrayer",
                    "NameOfTheMonth",
                    "Notes"
                };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Prayer Table .tete file.",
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

                PrayerTable.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        PrayerTable.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["Time"] =
                        oldRow["Time"].ToString();

                    newRow["PrayerTime"] =
                        oldRow["PrayerTime"].ToString();

                    newRow["TimeToGoForPrayer"] =
                        oldRow["TimeToGoForPrayer"].ToString();

                    newRow["NameOfThePrayer"] =
                        oldRow["NameOfThePrayer"].ToString();

                      newRow["NameOfTheDay"] =
                        oldRow["NameOfTheDay"].ToString();

                    newRow["NameOfTheMonth"] =
                        oldRow["NameOfTheMonth"].ToString();


                    newRow["Notes"] =
                        oldRow["Notes"].ToString();

                    PrayerTable.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    PrayerTable;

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

            if (dt == null)
            {
                throw new Exception("The .tete file contains no data.");
            }

            string[] requiredColumns =
                {
                    "SerialNumber",
                    "Time",
                    "PrayerTime",
                    "TimeToGoForPrayer",
                    "NameOfThePrayer",
                    "NameOfTheDay",
                    "NameOfTheMonth",
                    "Notes"
                };
            //if (!dt.Columns.Contains("SerialNumber") ||
            //       !dt.Columns.Contains("Time") ||
            //       !dt.Columns.Contains("PrayerTime") ||
            //       !dt.Columns.Contains("TimeToGoForPrayer") ||
            //       !dt.Columns.Contains("NameOfThePrayer") ||
            //       !dt.Columns.Contains("NameOfTheDay") ||
            //       !dt.Columns.Contains("NameOfTheMonth") ||
            //       !dt.Columns.Contains("Notes"))

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid PrayerTable .tete file. " +
                        "Column '" + columnName +
                        "' is missing.");
                }
            }


            using (SqlConnection cn = new SqlConnection(cons))
            {
                cn.Open();

                using (SqlTransaction transaction = cn.BeginTransaction())
                {
                    bool identityInsertOn = false;

                    try
                    {
                        using (SqlCommand deleteCmd =
                            new SqlCommand(

                            "DELETE FROM tblPrayer",
                        cn,
                        transaction))
                        {
                            deleteCmd.ExecuteNonQuery();
                        }
                        // Allow SerialNumber to be inserted manually
                        // -------------------------------------------------
                        // IDENTITY INSERT ON
                        // -------------------------------------------------

                        using (SqlCommand identityOnCmd = new SqlCommand(
                         "SET IDENTITY_INSERT tblPrayer ON",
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

                            // Empty rows skip
                            if (row.RowState == DataRowState.Deleted)
                                continue;

                            string query = @"
                    INSERT INTO tblPrayer
                    (
                        SerialNumber,
                        Time,
                        PrayerTime,
                        TimeToGoForPrayer,
                        NameOfThePrayer,
                        NameOfTheDay,
                        NameOfTheMonth,
                        Notes
                    )
                    VALUES
                    (
                        @SerialNumber,
                        @Time,
                        @PrayerTime,
                        @TimeToGoForPrayer,
                        @NameOfThePrayer,
                        @NameOfTheDay,
                        @NameOfTheMonth,
                        @Notes
                    )";

                            using (SqlCommand cmd =
                                new SqlCommand(query, cn, transaction))
                            {
                                //cmd.Parameters.AddWithValue(
                                //    "@SerialNumber",
                                //    Convert.ToInt32(row["SerialNumber"]));

                                //cmd.Parameters.AddWithValue(
                                //    "@Time",
                                //    row["Time"].ToString());

                                //cmd.Parameters.AddWithValue(
                                //    "@PrayerTime",
                                //    row["PrayerTime"].ToString());

                                //cmd.Parameters.AddWithValue(
                                //    "@TimeToGoForPrayer",
                                //    row["TimeToGoForPrayer"].ToString());

                                //cmd.Parameters.AddWithValue(
                                //    "@NameOfThePrayer",
                                //    row["NameOfThePrayer"].ToString());

                                //cmd.Parameters.AddWithValue(
                                //    "@NameOfTheDay",
                                //    row["NameOfTheDay"].ToString());

                                //cmd.Parameters.AddWithValue(
                                //    "@NameOfTheMonth",
                                //    row["NameOfTheMonth"].ToString());

                                //cmd.Parameters.AddWithValue(
                                //    "@Notes",
                                //    row["Notes"].ToString());
                                cmd.Parameters.Add(
                            "@SerialNumber",
                            SqlDbType.Int).Value =
                            Convert.ToInt32(row["SerialNumber"]);

                                cmd.Parameters.Add(
                                    "@Time",
                                    SqlDbType.VarChar, 40).Value = row["Time"] == DBNull.Value
                                    ? ""
                                    : row["Time"].ToString();
                                //row["Time"]?.ToString() ?? "";

                                cmd.Parameters.Add(
                                    "@PrayerTime",
                                    SqlDbType.VarChar, 40).Value = row["PrayerTime"] == DBNull.Value
                                        ? ""
                                    : row["PrayerTime"].ToString();

                                cmd.Parameters.Add(
                                    "@TimeToGoForPrayer",
                                    SqlDbType.VarChar, 40).Value = row["TimeToGoForPrayer"] == DBNull.Value
                                    ? ""
                                    : row["TimeToGoForPrayer"].ToString();

                                cmd.Parameters.Add(
                                    "@NameOfThePrayer",
                                    SqlDbType.VarChar, 50).Value = row["NameOfThePrayer"] == DBNull.Value
                                    ? ""
                                    : row["NameOfThePrayer"].ToString();

                                cmd.Parameters.Add(
                                    "@NameOfTheDay",
                                    SqlDbType.VarChar, 50).Value = row["NameOfTheDay"] == DBNull.Value
                                    ? ""
                                    : row["NameOfTheDay"].ToString();

                                cmd.Parameters.Add(
                                    "@NameOfTheMonth",
                                    SqlDbType.VarChar, 62).Value = row["NameOfTheMonth"] == DBNull.Value
                                    ? ""
                                    : row["NameOfTheMonth"].ToString();

                                cmd.Parameters.Add(
                                    "@Notes",
                                    SqlDbType.VarChar, 300).Value = row["Notes"] == DBNull.Value
                                    ? ""
                                    : row["Notes"].ToString();

                                cmd.ExecuteNonQuery();
                            }
                        }


                        //cmd.ExecuteNonQuery();


                        // Turn identity insert OFF
                        // -------------------------------------------------
                        // IDENTITY INSERT OFF
                        // -------------------------------------------------

                        using (SqlCommand identityOffCmd = new SqlCommand(
                                            "SET IDENTITY_INSERT tblPrayer OFF",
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

                        if (identityInsertOn)
                        {
                            try
                            {
                                using (SqlCommand identityOffCmd =
                                    new SqlCommand(
                                        "SET IDENTITY_INSERT tblPrayer OFF",
                                        cn))
                                {
                                    identityOffCmd.ExecuteNonQuery();
                                }
                            }
                            catch
                            {
                                // Ignore secondary error
                            }
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
        }
        private void textclear()
        {
            txttme.Clear();
            txtpryt.Clear();
            txtttgfp.Clear();
            txtnop.Clear();
            txtnod.Clear();
            txtnom.Clear();
            txtnts.Clear();
            txttme.Focus();
        }
        private void DataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            comboBoxSN.Text =
                row.Cells["SerialNumber"].Value?.ToString() ?? "";

            txttme.Text =
                row.Cells["time"].Value?.ToString() ?? "";

            txtpryt.Text =
                row.Cells["PrayerTime"].Value?.ToString() ?? "";

            txtttgfp.Text =
                row.Cells["TimeToGoForPrayer"].Value?.ToString() ?? "";

            txtnop.Text =
                row.Cells["NameOfThePrayer"].Value?.ToString() ?? "";

            txtnod.Text =
                row.Cells["NameOfTheDay"].Value?.ToString() ?? "";

            txtnom.Text =
                row.Cells["NameOfTheMonth"].Value?.ToString() ?? "";

            txtnts.Text =
                row.Cells["Notes"].Value?.ToString() ?? "";
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //    txttme.Text = row.Cells["Time"].Value.ToString();
            //    txtpryt.Text = row.Cells["Prayer Time"].Value.ToString();
            //    txtttgfp.Text = row.Cells["Time to go for Prayer"].Value.ToString();
            //    txtnop.Text = row.Cells["Name of the Prayer"].Value.ToString();
            //    txtnod.Text = row.Cells["Name of the Day"].Value.ToString();
            //    txtnom.Text = row.Cells["Name of the Months"].Value.ToString();
            //    txtnts.Text = row.Cells["Notes"].Value.ToString();
        }


        private void btnadd_Click(object sender, EventArgs e)
        {
            //dataGridView1.Rows.Add(txttme.Text, txtpryt.Text, txtttgfp.Text, txtnop.Text, txtnod.Text, txtnom.Text, txtnts.Text);
            //dataGridView1.DataSource = table;

        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void btnmp_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnptt_Click(object sender, EventArgs e)
        {
            PrayTimeTables objptt = new PrayTimeTables();
            objptt.ShowDialog();
        }

        private void btnpfp_Click(object sender, EventArgs e)
        {
            PlanningForPrays objpfp = new PlanningForPrays();
            objpfp.ShowDialog();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();

        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MyClass objmyc = new MyClass();
            //objmyc.ShowDialog();
            MyClass objmyc = new MyClass();
            //objmyc.ShowDialog();
            //objmyc.MdiParent = this;
            objmyc.Show();

        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            //objtrv.MdiParent = this;
            //docNumInteger = docNumInteger + 1; //  docNumInteger++;
            //objtrv.Text = "Travel" + docNumInteger;
            objtrv.ShowDialog();
        }

        private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void planningForLifeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void horilo_Click(object sender, EventArgs e)
        {
            //LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void vertlo_Click(object sender, EventArgs e)
        {
            //LayoutMdi(MdiLayout.TileVertical);
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {

            //    dataGridView1.Rows[currentRow].Cells["tme"].Value = txttme.Text;
            //    dataGridView1.Rows[currentRow].Cells["pryt"].Value = txtpryt.Text;
            //    dataGridView1.Rows[currentRow].Cells["tgfp"].Value = txtttgfp.Text;
            //    dataGridView1.Rows[currentRow].Cells["prynm"].Value = txtnop.Text;
            //    dataGridView1.Rows[currentRow].Cells["nof"].Value = txtnod.Text;
            //    dataGridView1.Rows[currentRow].Cells["nom"].Value = txtnom.Text;
            //    dataGridView1.Rows[currentRow].Cells["nts"].Value = txtnts.Text;
            //    //dataGridView1.Rows[currentRow].Cells["sun"].Value = txtsun.Text;

            //    //currentRow++;

            //    txttme.Clear();
            //    txtpryt.Clear();
            //    txtttgfp.Clear();
            //    txtnop.Clear();
            //    txtnod.Clear();
            //    txtnom.Clear();
            //    txtnts.Clear();
            //    //txtsun.Clear();

        }

        private void Pray_Load_1(object sender, EventArgs e)
        {
            // DataTable ko initialize karne ke baad, usme ye columns add karein:
            PrayerTable.Columns.Clear();
            PrayerTable.Columns.Add("SerialNumber", typeof(int)); // Agar aap ko serial number chahiye to
            PrayerTable.Columns.Add("Time");
            PrayerTable.Columns.Add("PrayerTime");
            PrayerTable.Columns.Add("TimeToGoForPrayer");
            PrayerTable.Columns.Add("NameOfThePrayer");
            PrayerTable.Columns.Add("NameOfTheDay");
            PrayerTable.Columns.Add("NameOfTheMonth");
            PrayerTable.Columns.Add("Notes");

            //CreatePrayerTable();
            //dataGridView1.DataSource = null;
            dataGridView1.DataSource = PrayerTable;
            //dataGridView1.Rows.Clear();

            filePath = "";
            isSaved = true;
            // TODO: This line of code loads data into the 'timeTableAppDataSet22.tblPrayer' table. You can move, or remove it, as needed.
            //this.tblPrayerTableAdapter1.Fill(this.timeTableAppDataSet22.tblPrayer);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet21.tblPrayer' table. You can move, or remove it, as needed.
            //this.tblPrayerTableAdapter.Fill(this.timeTableAppDataSet21.tblPrayer);
            
            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            //UpdateSerialNumberComboBox();
        }



        //private void textclear()
        //{
        //    txttme.Clear();
        //    txtpryt.Clear();
        //    txtttgfp.Clear();
        //     txtnop.Clear();
        //    txtnod.Clear();
        //    txtnom.Clear();
        //    txtnts.Clear();
        //    txttme.Focus();
        //}
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void newToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Are you sure you want to create a new Prayer table?",
    "New Prayer Table",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                PrayerTable.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = PrayerTable;

                //dataGridView1.DataSource = null;
                //dataGridView1.Rows.Clear();

                textclear();

                // Serial Number clear
                comboBoxSN.DataSource = null;
                comboBoxSN.Items.Clear();
                comboBoxSN.Text = "";
                // New file
                filePath = "";
                isSaved = true;

                MessageBox.Show(
                    "New Prayer table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void MenuItemext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mySelfToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            TableForMe objfme = new TableForMe();
            objfme.ShowDialog();
        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
  "Are you sure you want to create a new Prayer table?",
  "New Prayer Table",
  MessageBoxButtons.YesNo,
  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                PrayerTable.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = PrayerTable;

                //dataGridView1.DataSource = null;
                //dataGridView1.Rows.Clear();

                textclear();

                // Serial Number clear
                comboBoxSN.DataSource = null;
                comboBoxSN.Items.Clear();
                comboBoxSN.Text = "";
                // New file
                filePath = "";
                isSaved = true;

                MessageBox.Show(
                    "New Prayer table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void btnmp_Click_1(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void travelToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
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

        private void btnptt_Click_1(object sender, EventArgs e)
        {
            PrayTimeTables objptt = new PrayTimeTables();
            objptt.ShowDialog();
        }

        private void btnpfp_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void txtttgfp_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttme_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnupd_Click(object sender, EventArgs e)
        {
            //{

//        

            //        foreach (DataRow row in MyTable.Rows)
            //        {
            //            if (Convert.ToInt32(row["SerialNumber"]) ==
            //                Convert.ToInt32(comboBoxSN.Text))
            //            {
            //                row["Time"] = txttme.Text;
            //                row["Monday"] = txtmon.Text;
            //                row["Tuesday"] = txttue.Text;
            //                row["Wednesday"] = txtwed.Text;
            //                row["Thursday"] = txtthu.Text;
            //                row["Friday"] = txtfri.Text;
            //                row["Saturday"] = txtsat.Text;
            //                row["Sunday"] = txtsun.Text;
            //                row["DayAwayFromHome"] = txtdafh.Text;
            //                row["SpecialDay"] = txtspcd.Text;
            //                row["DontDoThis"] = txtvod.Text;
            //                row["Notes"] = txtnts.Text;

            //                break;
            //            }
            //        }

            //        textclear();

            //        isSaved = false;

            //        MessageBox.Show(
            //            "Record updated successfully.",
            //            "Update",
            //            MessageBoxButtons.OK,
            //            MessageBoxIcon.Information);
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(
            //            ex.Message,
            //            "Error",
            //            MessageBoxButtons.OK,
            //            MessageBoxIcon.Error);
            //    }
            //}
            try
            {
                int serialNumber;

                if (!TryGetSerialNumber(out serialNumber))
                {
                    return;
                }

                string cons =ConfigurationManager
                    .ConnectionStrings["db"]
                    .ConnectionString;

                //        // -------------------------------------------------
                //        // UPDATE SQL
                //        // -------------------------------------------------

                using (SqlConnection cn =
                    new SqlConnection(cons))
                using (SqlCommand cmd =
                    new SqlCommand(
                        "uspUpdPrayerBySN",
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
                        "@PrayerTime",
                        txtpryt.Text);


                    cmd.Parameters.AddWithValue(
                        "@TimeToGoForPrayer",
                        txtttgfp.Text);

                    cmd.Parameters.AddWithValue(
    "@NameOfThePrayer",
    txtnop.Text);

                    cmd.Parameters.AddWithValue(
    "@NameOfTheDay",
    txtnod.Text);


                    cmd.Parameters.AddWithValue(
                        "@NameOfTheMonth",
                        txtnom.Text);

                    cmd.Parameters.AddWithValue(
    "@Notes",
    txtnts.Text);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }
                // -------------------------------------------------
                //        // UPDATE CURRENT MyTable
                //        // -------------------------------------------------

                foreach (DataRow row in PrayerTable.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["Time"] = txttme.Text;
                        row["PrayerTime"] = txtpryt.Text;
                        row["TimeToGoForPrayer"] = txtttgfp.Text;
                        row["NameOfThePrayer"] = txtnop.Text;
                        row["NameOfTheDay"]= txtnod.Text;
                        row["NameOfTheMonth"] = txtnom.Text;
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
        

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click_2(object sender, EventArgs e)
        {
            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = "uspAddNewPrayer";

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddNewPrayer", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //string time = txttme.Text;
                    //string PrayerTime = txtpryt.Text;
                    //string TimeToGoForPrayer = txtttgfp.Text;
                    //string NameOfThePrayer = txtnop.Text;
                    //string NameOfTheDay = txtnod.Text;
                    //string NameOfTheMonth = txtnom.Text;
                    //string Notes = txtnts.Text;

                    cmd.Parameters.AddWithValue("@Time", txttme.Text);
                    cmd.Parameters.AddWithValue("@PrayerTime", txtpryt.Text);
                    cmd.Parameters.AddWithValue("@TimeToGoForPrayer", txtttgfp.Text);
                    cmd.Parameters.AddWithValue("@NameOfThePrayer", txtnop.Text);
                    cmd.Parameters.AddWithValue("@NameOfTheDay", txtnod.Text);
                    cmd.Parameters.AddWithValue("@NameOfTheMonth", txtnom.Text);
                    cmd.Parameters.AddWithValue("@Notes", txtnts.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }

                
                int serialNumber = PrayerTable.Rows.Count + 1;
                DataRow row = PrayerTable.NewRow();

                row["SerialNumber"] = serialNumber;
                row["Time"] = txttme.Text;
                row["PrayerTime"] = txtpryt.Text;
                row["TimeToGoForPrayer"] = txtttgfp.Text;
                row["NameOfThePrayer"] = txtnop.Text;
                row["NameOfTheDay"] = txtnod.Text;
                row["NameOfTheMonth"] = txtnom.Text;
                row["Notes"] = txtnts.Text;

                PrayerTable.Rows.Add(row);
                textclear();
                isSaved = false;

                MessageBox.Show(
   "Prayer Table record added successfully.",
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

        private void btnvmtt_Click(object sender, EventArgs e)
        {
            ViewPrayerTable objvpt = new ViewPrayerTable(this.PrayerTable);
            objvpt.ShowDialog();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btndlt_Click(object sender, EventArgs e)
        {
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
                            "uspDelPrayerBySN",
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

                    foreach (DataRow row in PrayerTable.Select())
                    {
                        if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                        {
                            PrayerTable.Rows.Remove(row);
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
            //        string storedProcedure = "uspDelPrayerBySN";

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
            //                this.tblPrayerTableAdapter.Fill(this.timeTableAppDataSet21.tblPrayer);

            //            }
            //        }
            //    }
            //}

        

        private void btnprt_Click(object sender, EventArgs e)
        {
            PrintPrayerTable objppt = new PrintPrayerTable(PrayerTable);
            objppt.ShowDialog();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void howToUseThisPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpPrayerPage objhpp = new HelpPrayerPage();
            objhpp.ShowDialog();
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
                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Prayer data saved successfully.",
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
                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Prayer data saved successfully.",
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
                OpenFileDialog openFileDialog = new OpenFileDialog();

                openFileDialog.Title = "Open Prayer Table File";
                openFileDialog.Filter = "Prayer Files (*.tete)|*.tete";
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath =
                        openFileDialog.FileName;

                    OpenTETEFile(
                        selectedPath);
                    filePath =
                        selectedPath;

                    isSaved = true;

                    MessageBox.Show(
                        "Prayer table file opened successfully.",
                        "Open",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }

            //    }
            //}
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
                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Prayer data saved successfully.",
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

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void howToUseMainPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhoa = new HelpOfTheApp();
            objhoa.ShowDialog();

        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }

        private void btncls_Click_2(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
