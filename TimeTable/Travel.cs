//using Microsoft.Reporting.WinForms;
//using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Xml.Linq;

namespace TimeTable
{
    public partial class Travel : IconForm
    {
        private DataTable MyTravel = new DataTable();
        private DataTable TravelNots = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        //string connectionstring = "Data Source=DESKTOP-A632KPM\\SQLEXPRESS;Initial Catalog=TimeTableApp;Integrated Security=True";
        public Travel()
        {
            InitializeComponent();
            //panel1.AutoScroll = true;
        }
        private Travel travelForm = null;
        private PlanningForLife planningForm = null;
        private TravelNotes travelnotesForm = null;
        private Map mapForm = null;


        private void CreateTravelTable()
        {
            if (MyTravel.Columns.Count > 0)
                return;

            MyTravel.Columns.Add("SerialNumber", typeof(int));
            MyTravel.Columns.Add("ToCity");
            MyTravel.Columns.Add("FromCity");
            MyTravel.Columns.Add("DepartureTime");
            MyTravel.Columns.Add("DepartureDate");
            MyTravel.Columns.Add("ArrivalTime");
            MyTravel.Columns.Add("ArrivalDate");
            MyTravel.Columns.Add("TransportType");
            
        }

        private void btnsubbk_Click(object sender, EventArgs e)
        {
            Map objmp = new Map();
            objmp.ShowDialog();
        }
        
        private void textclear()
        {
            txtto.Clear();
            txtfrm.Clear();
            txtdtme.Clear();
            txtddte.Clear();
            txtatme.Clear();
            txtadte.Clear();
            txtttyp.Clear();
            txtto.Focus();
        }
        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in MyTravel.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
            }
        }

        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Travel Table File";

                saveFileDialog.Filter =
                    "Travel Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Travel Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Travel Table file saved successfully.",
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


        private void SaveDataGridViewToTETE(string path)
        {
            DataTable dt =
                new DataTable("Travel Table");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("ToCity");
            dt.Columns.Add("FromCity");
            dt.Columns.Add("DepartureTime");
            dt.Columns.Add("DepartureDate");
            dt.Columns.Add("ArrivalTime");
            dt.Columns.Add("ArrivalDate");
            dt.Columns.Add("TransportType");
            
            foreach (DataRow sourceRow in MyTravel.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);

                row["ToCity"] =
                    sourceRow["ToCity"].ToString();

                row["FromCity"] =
                    sourceRow["FromCity"].ToString();

                row["DepartureTime"] =
                    sourceRow["DepartureTime"].ToString();

                row["DepartureDate"] =
                    sourceRow["DepartureDate"].ToString();

                row["ArrivalTime"] =
                    sourceRow["ArrivalTime"].ToString();

                row["ArrivalDate"] =
                    sourceRow["ArrivalDate"].ToString();

                row["TransportType"] =
                    sourceRow["TransportType"].ToString();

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
            "ToCity",
            "FromCity",
            "DepartureTime",
            "DepartureDate",
            "ArrivalTime",
            "ArrivalDate",
            "TransportType",
            
        };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Travel Table .tete file.",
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

                MyTravel.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        MyTravel.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["ToCity"] =
                        oldRow["ToCity"].ToString();

                    newRow["FromCity"] =
                        oldRow["FromCity"].ToString();

                    newRow["DepartureTime"] =
                        oldRow["DepartureTime"].ToString();

                    newRow["DepartureDate"] =
                        oldRow["DepartureDate"].ToString();

                    newRow["ArrivalTime"] =
                        oldRow["ArrivalTime"].ToString();

                    newRow["ArrivalDate"] =
                        oldRow["ArrivalDate"].ToString();

                    newRow["TransportType"] =
                        oldRow["TransportType"].ToString();

                    MyTravel.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    MyTravel;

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
        "ToCity",
        "FromCity",
        "DepartureTime",
        "DepartureDate",
        "ArrivalTime",
        "ArrivalDate",
        "TransportType"
    };

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid Travel Info .tete file. Column '" +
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
                                   "DELETE FROM tblTravelInfo",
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
                                   "SET IDENTITY_INSERT tblTravelInfo ON",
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
INSERT INTO tblTravelInfo
(
    SerialNumber,
    ToCity,
    FromCity,
    DepartureTime,
    DepartureDate,
    ArrivalTime,
    ArrivalDate,
    TransportType
)
VALUES
(
    @SerialNumber,
    @ToCity,
    @FromCity,
    @DepartureTime,
    @DepartureDate,
    @ArrivalTime,
    @ArrivalDate,
    @TransportType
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
                                // ToCity
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@ToCity",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["ToCity"] == DBNull.Value
                                    ? ""
                                    : row["ToCity"].ToString();

                                // -------------------------------------------------
                                // FromCity
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@FromCity",
                                    SqlDbType.VarChar,
                                    240).Value =
                                    row["FromCity"] == DBNull.Value
                                    ? ""
                                    : row["FromCity"].ToString();

                                // -------------------------------------------------
                                // DepartureTime
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@DepartureTime",
                                    SqlDbType.VarChar,
                                    40).Value =
                                    row["DepartureTime"] == DBNull.Value
                                    ? ""
                                    : row["DepartureTime"].ToString();

                                // -------------------------------------------------
                                // DepartureDate
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@DepartureDate",
                                    SqlDbType.VarChar,
                                    40).Value =
                                    row["DepartureDate"] == DBNull.Value
                                    ? ""
                                    : row["DepartureDate"].ToString();

                                // -------------------------------------------------
                                // ArrivalTime
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@ArrivalTime",
                                    SqlDbType.VarChar,
                                    40).Value =
                                    row["ArrivalTime"] == DBNull.Value
                                    ? ""
                                    : row["ArrivalTime"].ToString();

                                // -------------------------------------------------
                                // ArrivalDate
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@ArrivalDate",
                                    SqlDbType.VarChar,
                                    40).Value =
                                    row["ArrivalDate"] == DBNull.Value
                                    ? ""
                                    : row["ArrivalDate"].ToString();

                                // -------------------------------------------------
                                // TransportType
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@TransportType",
                                    SqlDbType.VarChar,
                                    100).Value =
                                    row["TransportType"] == DBNull.Value
                                    ? ""
                                    : row["TransportType"].ToString();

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
                                   "SET IDENTITY_INSERT tblTravelInfo OFF",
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
                                           "SET IDENTITY_INSERT tblTravelInfo OFF",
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
        private void btnmort_Click(object sender, EventArgs e)
        {
            ////textbox
            //TextBox objtxt = new TextBox();
            //objtxt.Location = new Point(100, y);
            //objtxt.Size = new Size(358, 102);


            ////add in panel
            //panel1.Controls.Add(objtxt);

            ////new location of txt box
            //y = y + 70;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            TravelTimeTable objttt = new TravelTimeTable();
            objttt.ShowDialog();
        }

        private void btnpln_Click(object sender, EventArgs e)
        {
            TravelPlanning objtrvpl = new TravelPlanning();
            objtrvpl.ShowDialog();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objf2 = new Form2();
            objf2.ShowDialog();
        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ForMe objfrm = new ForMe();
            objfrm.ShowDialog();
        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
            //Children objcdn = new Children();
            //objcdn.ShowDialog();
        }

        private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shop objsp = new Shop();
            objsp.ShowDialog();

        }

        private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Staff objstf = new Staff();
            //objstf.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv = new Travel();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //dataGridView1.Columns.Add("To", "Column 1");
            //dataGridView1.Columns.Add("From", "Column 2");
            //dataGridView1.Columns.Add("Departure Time", "Column 3");
            //dataGridView1.Columns.Add("Arrival Time", "Column 4");
            //dataGridView1.Columns.Add("Departure Date", "Column 5");
            //dataGridView1.Columns.Add("Arrival Date", "Column 6");
            //dataGridView1.Columns.Add("Transport Type", "Column 7");
        }


        private void Travel_Load(object sender, EventArgs e)
        {
            //
            //table.Columns.Add("Saturday", typeof(string));
            //table.Columns.Add("Sunday", typeof(string));
            //table.Columns.Add("A day away from home", typeof(string));
            //table.Columns.Add("Special Day", typeof(string));
            //table.Columns.Add("Do not do this", typeof(string));
            //table.Columns.Add("Notes", typeof(string));
            //dataGridView1.DataSource = table;
            //table2.Columns.Add("Time", typeof(string));
            //table2.Columns.Add("Day", typeof(string));
            //table2.Columns.Add("Notes / To Do", typeof(string));
            //dataGridViewmor.DataSource = table2;
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(txtto.Text, txtfrm.Text, txtdtme.Text, txtatme.Text, txtddte.Text, txtadte.Text, txtttyp.Text);
            //dataGridView1.DataSource = table;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnaddm_Click(object sender, EventArgs e)
        {

            //dataGridViewmor.Rows.Add(txttme.Text, txtday.Text, txtnts.Text);
            //.DataSource = table2;

        }

        private void dataGridViewmor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //    txttme.Text = row.Cells["Time"].Value.ToString();
            //    txtday.Text = row.Cells["Day"].Value.ToString();
            //    txtnts.Text = row.Cells["Notes / To Do"].Value.ToString();

        }

        private void horilo_Click(object sender, EventArgs e)
        {
            TravelHelp objthp = new TravelHelp();
            objthp.ShowDialog();
        }

        private void otherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void planningForLifeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void vertlo_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhota = new HelpOfTheApp();
            objhota.ShowDialog();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void btncrt_Click(object sender, EventArgs e)
        {

        }

        private void myClassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();

        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Travel_Load_1(object sender, EventArgs e)
        {
            MyTravel.Columns.Clear();

            MyTravel.Columns.Add("SerialNumber", typeof(int));
            MyTravel.Columns.Add("ToCity");
            MyTravel.Columns.Add("FromCity");
            MyTravel.Columns.Add("DepartureTime");
            MyTravel.Columns.Add("DepartureDate");
            MyTravel.Columns.Add("ArrivalTime");
            MyTravel.Columns.Add("ArrivalDate");
            MyTravel.Columns.Add("TransportType");



            dataGridView1.DataSource = MyTravel;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;

            // TODO: This line of code loads data into the 'timeTableAppDataSet31.tblTravelInfo' table. You can move, or remove it, as needed.
            //this.tblTravelInfoTableAdapter1.Fill(this.timeTableAppDataSet31.tblTravelInfo);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet28.tblTravelNts' table. You can move, or remove it, as needed.
            //this.tblTravelNtsTableAdapter.Fill(this.timeTableAppDataSet28.tblTravelNts);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet27.tblTravelInfo' table. You can move, or remove it, as needed.
            //this.tblTravelInfoTableAdapter.Fill(this.timeTableAppDataSet27.tblTravelInfo);
            //dataGridView1.Rows.Clear();
            //dataGridViewmor.Rows.Clear();


            textclear();
            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            //UpdateSerialNumberComboBox();

        }

        private void newToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            //Travel objtrv = new Travel();
            //objtrv.ShowDialog();
        }

        private void MenuItemext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void planningForLifeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void MenuItemrlt_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void MenuItembus_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void MenuItemshp_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void MenuItempry_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void MenuItemfme_Click(object sender, EventArgs e)
        {
            TableForMe objfme = new TableForMe();
            objfme.ShowDialog();
        }

        private void horilo_Click_1(object sender, EventArgs e)
        {
            TravelHelp objthp = new TravelHelp();
            objthp.ShowDialog();
        }

        private void vertlo_Click_1(object sender, EventArgs e)
        {
            HelpOfTheApp objhota = new HelpOfTheApp();
            objhota.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Travel Table?",
                    "New Travel Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                MyTravel.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = MyTravel;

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
                    "Travel Table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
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
                        "Travel Table data saved successfully.",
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

        private void btnmnpg_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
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
                using (SqlCommand cmd = new SqlCommand("uspAddTravel", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ToCity", txtto.Text);
                    cmd.Parameters.AddWithValue("@FromCity", txtfrm.Text);
                    cmd.Parameters.AddWithValue("@DepartureTime", txtdtme.Text);
                    cmd.Parameters.AddWithValue("@DepartureDate", txtddte.Text);
                    cmd.Parameters.AddWithValue("@ArrivalTime", txtatme.Text);
                    cmd.Parameters.AddWithValue("@ArrivalDate", txtadte.Text);
                    cmd.Parameters.AddWithValue("@TransportType", txtttyp.Text);
                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = MyTravel.Rows.Count + 1;
                // New record ka SerialNumber get karein
                //int serialNumber;

                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = MyTravel.NewRow();

                row["SerialNumber"] = serialNumber;
                row["ToCity"] = txtto.Text;
                row["fromCity"] = txtfrm.Text;
                row["departureTime"] = txtdtme.Text;
                row["departureDate"] = txtddte.Text;
                row["arrivalTime"] = txtatme.Text;
                row["ArrivalDate"] = txtadte.Text;
                row["TransportType"] = txtttyp.Text;

               MyTravel.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Travel Table record added successfully.",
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

        private void btnaddm_Click_1(object sender, EventArgs e)
        {
            //dataGridViewmor.Rows.Add(txttme.Text, txtday.Text, txtnts.Text);
        }

        private void dataGridViewmor_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            //        dataGridViewmor.Columns["Notes / To Do"].AutoSizeMode =
            //DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnttt_Click(object sender, EventArgs e)
        {
            TravelTimeTable objttt = new TravelTimeTable();
            objttt.ShowDialog();
        }

        private void btnmap_Click(object sender, EventArgs e)
        {
            Map objmap = new Map();
            objmap.ShowDialog();

        }

        private void btnpln_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnaddm_Click_2(object sender, EventArgs e)
        {
            //dataGridViewmor.Rows.Add(txttme.Text, txtday.Text, txtnts.Text);

            //dataGridViewmor.Rows[currentRow].Cells["tme"].Value = txttme.Text;
            //dataGridViewmor.Rows[currentRow].Cells["day"].Value = txtday.Text;
            //dataGridViewmor.Rows[currentRow].Cells["nts"].Value = txtnts.Text;
            //currentRow++;

            //txttme.Clear();
            //txtday.Clear();
            //txtnts.Clear();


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
                        "Travel Table data saved successfully.",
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

        private void btnsvn_Click(object sender, EventArgs e)
        {
            // Connection String
            string connectionString = "Data Source=DESKTOP-A632KPM\\SQLEXPRESS;Initial Catalog=TimeTableApp;Integrated Security=True";

            //    // SQL query to insert record
            string query = "insert into tbltravelN(Time, Day,  Notes_ToDo) values(@Time, @Day,  @Notes_ToDo)";
            ////Data from App
            //string time = txttme.Text;
            //string Day = txtday.Text;
            //string Notes = txtnts.Text;
            //string Wednesday = txtwed.Text;
            //string Thursday = txtthu.Text;
            //string Friday = txtfri.Text;
            //string Saturday = txtsat.Text;
            //string Sunday = txtsun.Text;
            //string DontThis = txtvod.Text;
            //string AwayHome = txtafh.Text;
            //string Special = txtspc.Text;
            //string Notes = txtnts.Text;



            SqlConnection connection = new SqlConnection(connectionString);


            SqlCommand command = new SqlCommand(query, connection);


            //    // Add parameters to prevent SQL injection

            //command.Parameters.AddWithValue("@Time", time);
            //command.Parameters.AddWithValue("@Day", Day);
            //command.Parameters.AddWithValue("@Notes_ToDo", Notes);



            // Open the connection
            connection.Open();

            //    //Execute Query
            command.ExecuteNonQuery();

            //    //Close Connection
            connection.Close();


            //    //Show Message
            MessageBox.Show("Alhamdulillah, One Record Added Successfully...");

        }

        private void btnstt_Click(object sender, EventArgs e)
        {
            //SqlConnection objsqc = new SqlConnection(connectionstring);
            //objsqc.Open();
            //try
            //{
            //    string sql = "select * from tbltravelN";
            //    SqlCommand cmd = new SqlCommand(sql, objsqc);
            //    SqlDataAdapter objadp = new SqlDataAdapter(cmd);
            //    DataSet objdats = new DataSet();
            //    objadp.Fill(objdats, "tbltravelN");
            //    DataTable objdatt = new DataTable();
            //    objadp.Fill(objdatt);
            //    if (objdatt.Rows.Count > 0)
            //    {
            //        string appth = Application.StartupPath;
            //        string reportpath = @"TravelTimeTablesReport/TravelTimeTablesReport.rdlc";
            //        string fullpath = Path.Combine(appth, reportpath);
            //        TravelTimeTable objttt = new TravelTimeTable();
            //        //objttt.ReportData = objdatt;
            //        objttt.ShowDialog();
            //    }
            //    else
            //    {
            //        MessageBox.Show("No Record Found");
            //    }

            //}
            //catch (Exception ex)
            //{

            //    MessageBox.Show(ex.Message);
            //    MessageBox.Show(ex.Message);
            //}

        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void panel17_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void btntvn_Click(object sender, EventArgs e)
        {
            
        }

        private void btnsitt_Click(object sender, EventArgs e)
        {
            ViewTravelTable objvtt = new ViewTravelTable(this.MyTravel);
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
                        "uspUpdTrvBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cmd.Parameters.AddWithValue(
                        "@toCity",
                        txtto.Text);

                    cmd.Parameters.AddWithValue(
                        "@fromCity",
                        txtfrm.Text);

                    cmd.Parameters.AddWithValue(
                        "@departureTime",
                        txtdtme.Text);

                    cmd.Parameters.AddWithValue(
                        "@departureDate",
                        txtddte.Text);

                    cmd.Parameters.AddWithValue(
                        "@arrivalTime",
                        txtatme.Text);

                    cmd.Parameters.AddWithValue(
                        "@arrivalDate",
                        txtadte.Text);

                    cmd.Parameters.AddWithValue(
                        "@transporttype",
                        txtttyp.Text);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in MyTravel.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["toCity"] = txtto.Text;
                        row["fromCity"] = txtfrm.Text;
                        row["departureTime"] = txtdtme.Text;
                        row["departureDate"] = txtddte.Text;
                        row["arrivalTime"] = txtatme.Text;
                        row["arrivalDate"] = txtadte.Text;
                        row["transporttype"] = txtttyp.Text;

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
            //string sp = "uspUpdTrvBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);

            //string toCity = txtto.Text;
            //string fromCity = txtfrm.Text;
            //string departureTime = txtdtme.Text;
            //string departureDate = txtddte.Text;
            //string arrivalTime = txtatme.Text;
            //string arrivalDate = txtadte.Text;
            //string transporttype = txtttyp.Text;

            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);

            //cmd.Parameters.AddWithValue("ToCity", toCity);
            //cmd.Parameters.AddWithValue("FromCity", fromCity);
            //cmd.Parameters.AddWithValue("DepartureTime", departureTime);
            //cmd.Parameters.AddWithValue("DepartureDate", departureDate);
            //cmd.Parameters.AddWithValue("ArrivalTime", arrivalTime);
            //cmd.Parameters.AddWithValue("ArrivalDate", arrivalDate);
            //cmd.Parameters.AddWithValue("TransportType", transporttype);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblTravelInfoTableAdapter.Fill(this.timeTableAppDataSet27.tblTravelInfo);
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
                        "UspDelTrvBySN",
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

                foreach (DataRow row in MyTravel.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        MyTravel.Rows.Remove(row);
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
            PrintTravelTable objptt = new PrintTravelTable(MyTravel);
            objptt.ShowDialog();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog =
                    new OpenFileDialog();

                openFileDialog.Title =
                    "Open Travel Table File";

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
                        "Travel Table file opened successfully.",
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
                        "Travel Table data saved successfully.",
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

        private void MenuItemntr_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Travel Table?",
                    "New Travel Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                MyTravel.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = MyTravel;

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
                    "Travel table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void MenuItemntn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
   "Are you sure you want to create a new Travel Notes?",
   "New Travel Notes",
   MessageBoxButtons.YesNo,
   MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "New Travel Notes created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TravelNotes objmyt = new TravelNotes();
                objmyt.ShowDialog();
                
            }
        }

        private void MenuItemsas_Click(object sender, EventArgs e)
        {
            SaveAsTETE();
        }

        private void MenuItemsas_Click_1(object sender, EventArgs e)
        {
            SaveAsTETE();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btncrt_Click_1(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }
    }
}
