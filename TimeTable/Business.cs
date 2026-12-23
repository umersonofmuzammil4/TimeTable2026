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

namespace TimeTable
{
    public partial class Business : IconForm
    {
        //private DataTable dtBusinessPlanning = new DataTable();
        private DataTable Businessdt = new DataTable();
        private string filePath = "";
        private bool isSaved = true;

        public Business()
        {
            InitializeComponent();
            InitTables();
        }
        DataTable table = new DataTable();
        private void textclear()
        {
            txttme.Clear();
            txtdte.Clear();
            txtday.Clear();
            txtbst.Clear();
            txtpnc.Clear();
            txtloc.Clear();
            txttsm.Clear();
            txtucr.Clear();
txtnts.Clear();
            txtdte.Focus();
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

        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Business Table File";

                saveFileDialog.Filter =
                    "Business Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Business Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Business Table file saved successfully.",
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
                new DataTable("Business Table");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("Date");
            dt.Columns.Add("Time");
            dt.Columns.Add("Day");
            dt.Columns.Add("BusinessTitle");
            dt.Columns.Add("PartnerOrCustomer");
            dt.Columns.Add("Location");
            dt.Columns.Add("Notes");
            dt.Columns.Add("TodaySummary");
            dt.Columns.Add("UpcomingReminders");

            foreach (DataRow sourceRow in Businessdt.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);

                row["Date"] =
    sourceRow["Date"].ToString();

                row["Time"] =
                    sourceRow["Time"].ToString();

                row["Day"] =
                    sourceRow["Day"].ToString();

                row["BusinessTitle"] =
                    sourceRow["BusinessTitle"].ToString();

                row["PartnerOrCustomer"] =
                    sourceRow["PartnerOrCustomer"].ToString();

                row["Location"] =
                    sourceRow["Location"].ToString();

                row["Notes"] =
                    sourceRow["Notes"].ToString();

                row["TodaySummary"] =
                    sourceRow["TodaySummary"].ToString();

                row["UpcomingReminders"] =
                    sourceRow["UpcomingReminders"].ToString();

                dt.Rows.Add(row);
            }

            dt.WriteXml(
                path,
                XmlWriteMode.WriteSchema);
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    //DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //    //txttme.Text = row.Cells["Time"].Value.ToString();
            //    //txtmon.Text = row.Cells["Monday"].Value.ToString();
            //    //txttue.Text = row.Cells["Tuesday"].Value.ToString();
            //    //txtwed.Text = row.Cells["Wednesday"].Value.ToString();
            //    //txtthu.Text = row.Cells["Thursday"].Value.ToString();
            //    //txtfri.Text = row.Cells["Friday"].Value.ToString();
            //    //txtsat.Text = row.Cells["Saturday"].Value.ToString();
            //    //txtsun.Text = row.Cells["Sunday"].Value.ToString();
            //    //txtsno.Text = row.Cells["S.No."].Value.ToString();
            //    //txttsm.Text = row.Cells["Task"].Value.ToString();

            //    //txtvod.Text = row.Cells["Do not do this"].Value.ToString();
            //    //txtnts.Text = row.Cells["Notes"].Value.ToString();
            //    //txttod.Text = row.Cells["Target of The Day"].Value.ToString();
            //    //txttow.Text = row.Cells["Target of The Week"].Value.ToString();
            //    //txttom.Text = row.Cells["Target of The Month"].Value.ToString();
            //    //txttoy.Text = row.Cells["Target of The Year"].Value.ToString();
            //}
        }

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in Businessdt.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
            }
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
    "Date",
    "Time",
    "Day",
    "BusinessTitle",
    "PartnerOrCustomer",
    "Location",
    "Notes",
    "TodaySummary",
    "UpcomingReminders"
};
                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Business Table .tete file.",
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

                Businessdt.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        Businessdt.NewRow();

                    newRow["SerialNumber"] =
    Convert.ToInt32(
        oldRow["SerialNumber"]);

                    newRow["Date"] =
                        oldRow["Date"].ToString();

                    newRow["Time"] =
                        oldRow["Time"].ToString();

                    newRow["Day"] =
                        oldRow["Day"].ToString();

                    newRow["BusinessTitle"] =
                        oldRow["BusinessTitle"].ToString();

                    newRow["PartnerOrCustomer"] =
                        oldRow["PartnerOrCustomer"].ToString();

                    newRow["Location"] =
                        oldRow["Location"].ToString();

                    newRow["Notes"] =
                        oldRow["Notes"].ToString();

                    newRow["TodaySummary"] =
                        oldRow["TodaySummary"].ToString();

                    newRow["UpcomingReminders"] =
                        oldRow["UpcomingReminders"].ToString();
                    Businessdt.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    Businessdt;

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
                    "The Business Table .tete file contains no data.");
            }

            string[] requiredColumns =
            {
        "SerialNumber",
    "Date",
    "Time",
    "Day",
    "BusinessTitle",
    "PartnerOrCustomer",
    "Location",
    "Notes",
    "TodaySummary",
    "UpcomingReminders"
    };

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid Business Table .tete file. " +
                        "Column '" + columnName +
                        "' is missing.");
                }
            }


        }

        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
            Businessdt.Columns.Clear();

            Businessdt.Columns.Add("SerialNumber", typeof(int));
            Businessdt.Columns.Add("Date");
            Businessdt.Columns.Add("Time");
            Businessdt.Columns.Add("Day");
            Businessdt.Columns.Add("BusinessTitle");
            Businessdt.Columns.Add("PartnerOrCustomer");
            Businessdt.Columns.Add("Location");
            Businessdt.Columns.Add("Notes");
            Businessdt.Columns.Add("TodaySummary");
            Businessdt.Columns.Add("UpcomingReminders");

        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            //table.Rows.Add(txttme.Text, txtmon.Text, txttue.Text, txtwed.Text, txtthu.Text, txtfri.Text, txtsat.Text, txtsun.Text, txtsno.Text, txttsm.Text, txtnts.Text);
            //dataGridView1.DataSource = table;

        }

        private void Business_Load(object sender, EventArgs e)
        {
            //table.Columns.Add("Time", typeof(string));
            //table.Columns.Add("Monday", typeof(string));
            //table.Columns.Add("Tuesday", typeof(string));
            //table.Columns.Add("Wednesday", typeof(string));
            //table.Columns.Add("Thursday", typeof(string));
            //table.Columns.Add("Friday", typeof(string));
            //table.Columns.Add("Saturday", typeof(string));
            //table.Columns.Add("Sunday", typeof(string));
            //table.Columns.Add("S.No.", typeof(string));
            //table.Columns.Add("Task", typeof(string));
            //table.Columns.Add("Notes", typeof(string));
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void btntt_Click(object sender, EventArgs e)
        {
            BusinessTimeTable objbtt = new BusinessTimeTable();
            objbtt.ShowDialog();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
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

        private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();

        }

        private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ForMe objfme = new ForMe();
            objfme.ShowDialog();

        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Business_Load_1(object sender, EventArgs e)
        {
            Businessdt.Columns.Clear();
            
            Businessdt.Columns.Add("SerialNumber", typeof(int));
            Businessdt.Columns.Add("Date");
            Businessdt.Columns.Add("Time");
            Businessdt.Columns.Add("Day");
            Businessdt.Columns.Add("BusinessTitle");
            Businessdt.Columns.Add("PartnerOrCustomer");
            Businessdt.Columns.Add("Location");
            Businessdt.Columns.Add("Notes");
            Businessdt.Columns.Add("TodaySummary");
            Businessdt.Columns.Add("UpcomingReminders");
            // TODO: This line of code loads data into the 'timeTableAppDataSet68.tblBusiness' table. You can move, or remove it, as needed.
            //this.tblBusinessTableAdapter3.Fill(this.timeTableAppDataSet68.tblBusiness);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet67.tblBusiness' table. You can move, or remove it, as needed.
            //this.tblBusinessTableAdapter2.Fill(this.timeTableAppDataSet67.tblBusiness);
            // TODO: This line of code loads data into the 'timeTableAppDataSet66.tblBusiness' table. You can move, or remove it, as needed.
            //this.tblBusinessTableAdapter1.Fill(this.timeTableAppDataSet66.tblBusiness);
            // TODO: This line of code loads data into the 'timeTableAppDataSet65.tblBusiness' table. You can move, or remove it, as needed.
            //this.tblBusinessTableAdapter.Fill(this.timeTableAppDataSet65.tblBusiness);
            dataGridView1.DataSource = Businessdt;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;
            //// Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {


            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddBusiness", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Date", txtdte.Text);
                    cmd.Parameters.AddWithValue("@Time", txttme.Text);
                    cmd.Parameters.AddWithValue("@Day", txtday.Text);
                    cmd.Parameters.AddWithValue("@BusinessTitle", txtbst.Text);
                    cmd.Parameters.AddWithValue("@PartnerOrCustomer", txtpnc.Text);
                    cmd.Parameters.AddWithValue("@Location", txtloc.Text);
                    cmd.Parameters.AddWithValue("@Notes", txtnts.Text);
                    cmd.Parameters.AddWithValue("@TodaySummary", txttsm.Text);
                    cmd.Parameters.AddWithValue("@UpcomingReminders", txtucr.Text);
                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = Businessdt.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = Businessdt.NewRow();

                row["SerialNumber"] = serialNumber;
                row["Date"] = txtdte.Text;
                row["Time"] = txttme.Text;
                row["Day"] = txtday.Text;
                row["BusinessTitle"] = txtbst.Text;
                row["PartnerOrCustomer"] = txtpnc.Text;
                row["Location"] = txtloc.Text;
                row["Notes"] = txtnts.Text;
                row["TodaySummary"] = txttsm.Text;
                row["UpcomingReminders"] = txtucr.Text;

                Businessdt.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Business Table record added successfully.",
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
            //string cons2 = "uspAddBusiness";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //string date = txtdte.Text;
            //string time = txttme.Text;
            //string day = txtday.Text;
            //string businessTitle = txtbst.Text;
            //string partnerOrCustomer = txtpnc.Text;
            //string location = txtloc.Text;
            //string notes = txtnts.Text;
            //string todaySummary = txttsm.Text;
            //string upcomingReminders = txtucr.Text;

            //cmd.Parameters.AddWithValue("Date", date);
            //cmd.Parameters.AddWithValue("Time", time);
            //cmd.Parameters.AddWithValue("Day", day);
            //cmd.Parameters.AddWithValue("BusinessTitle", businessTitle);
            //cmd.Parameters.AddWithValue("PartnerOrCustomer", partnerOrCustomer);
            //cmd.Parameters.AddWithValue("Location", location);
            //cmd.Parameters.AddWithValue("Notes", notes);
            //cmd.Parameters.AddWithValue("TodaySummary", todaySummary);
            //cmd.Parameters.AddWithValue("UpcomingReminders", upcomingReminders);

            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblBusinessTableAdapter2.Fill(this.timeTableAppDataSet67.tblBusiness);
        }

        private void label2_Click(object sender, EventArgs e)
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
                        "uspUpdBusBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cmd.Parameters.AddWithValue("@Date", txtdte.Text);
                    cmd.Parameters.AddWithValue("@Time", txttme.Text);
                    cmd.Parameters.AddWithValue("@Day", txtday.Text);
                    cmd.Parameters.AddWithValue("@BusinessTitle", txtbst.Text);
                    cmd.Parameters.AddWithValue("@PartnerOrCustomer", txtpnc.Text);
                    cmd.Parameters.AddWithValue("@Location", txtloc.Text);
                    cmd.Parameters.AddWithValue("@Notes", txtnts.Text);
                    cmd.Parameters.AddWithValue("@TodaySummary", txttsm.Text);
                    cmd.Parameters.AddWithValue("@UpcomingReminders", txtucr.Text);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in Businessdt.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["SerialNumber"] = serialNumber;
                        row["Date"] = txtdte.Text;
                        row["Time"] = txttme.Text;
                        row["Day"] = txtday.Text;
                        row["BusinessTitle"] = txtbst.Text;
                        row["PartnerOrCustomer"] = txtpnc.Text;
                        row["Location"] = txtloc.Text;
                        row["Notes"] = txtnts.Text;
                        row["TodaySummary"] = txttsm.Text;
                        row["UpcomingReminders"] = txtucr.Text;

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
            //string sp = "uspUpdBusBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);
            //string date = txtdte.Text;
            //string time = txttme.Text;
            //string day = txtday.Text;
            //string businessTitle = txtbst.Text;
            //string partnerOrCustomer = txtpnc.Text;
            //string location = txtloc.Text;
            //string notes = txtnts.Text;
            //string todaySummary = txttsm.Text;
            //string upcomingReminders = txtucr.Text;
            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            //cmd.Parameters.AddWithValue("Date", date);
            //cmd.Parameters.AddWithValue("Time", time);
            //cmd.Parameters.AddWithValue("Day", day);
            //cmd.Parameters.AddWithValue("BusinessTitle", businessTitle);
            //cmd.Parameters.AddWithValue("PartnerOrCustomer", partnerOrCustomer);
            //cmd.Parameters.AddWithValue("Location", location);
            //cmd.Parameters.AddWithValue("Notes", notes);
            //cmd.Parameters.AddWithValue("TodaySummary", todaySummary);
            //cmd.Parameters.AddWithValue("UpcomingReminders", upcomingReminders);

            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblBusinessTableAdapter2.Fill(this.timeTableAppDataSet67.tblBusiness);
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
                        "UspDelBusBySN",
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

                foreach (DataRow row in Businessdt.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        Businessdt.Rows.Remove(row);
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
            //        string storedProcedure = "UspDelBusBySN";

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
            //                this.tblBusinessTableAdapter2.Fill(this.timeTableAppDataSet67.tblBusiness);
            //            }
            //        }
            //    }
            //}

        }

        private void btnvmt_Click(object sender, EventArgs e)
        {
            BusinessPlanning objvbt = new BusinessPlanning(this.Businessdt); // current DataTable (field) pass karo
            objvbt.ShowDialog();
        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            FuturePlanning objpbt = new FuturePlanning(Businessdt);
            objpbt.ShowDialog();
        }

        private void newToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DialogResult result =
     MessageBox.Show(
         "Are you sure you want to create a new Business Table?",
         "Business New Table",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Businessdt.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Businessdt;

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
                    "Business New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            DialogResult result =
    MessageBox.Show(
        "Are you sure you want to create a new Business Table?",
        "Business New Table",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Businessdt.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Businessdt;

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
                    "Business New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnbck_Click_1(object sender, EventArgs e)
        {
            Form2 objfrm2   = new Form2();
            objfrm2.ShowDialog();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void empToolStripMenuItem_Click_1(object sender, EventArgs e)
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
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void howToUseThisPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objhbp = new Planning_For_LIfe();
            objhbp.ShowDialog();
        }

        private void btnpol_Click(object sender, EventArgs e)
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
                        "Business Table data saved successfully.",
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

        private void dataGridView1_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            dataGridView1.AutoResizeRows();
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
                        "Business Table data saved successfully.",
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
                        "Business Table data saved successfully.",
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
                    "Open Business Table File";

                openFileDialog.Filter =
                    "Business Table Files (*.tete)|*.tete";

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
                        "Business Table file opened successfully.",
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

        private void button7_Click(object sender, EventArgs e)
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

        //private void textBox1_TextChanged(object sender, EventArgs e)
        //{

        //}

        //private void textBox7_TextChanged(object sender, EventArgs e)
        //{

        //}
    }
}
