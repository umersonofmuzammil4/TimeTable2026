using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using System.Runtime.Remoting.Metadata.W3cXsd2001;
//using System.Drawing;
//using System.Linq;
//using System.Runtime.Remoting.Metadata.W3cXsd2001;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace TimeTable
{
    public partial class Shop : IconForm
    {
        private DataTable MyShop = new DataTable();
        private DataTable Customers = new DataTable();
        private DataTable Partners = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        public Shop()
        {
            InitializeComponent();
        }
        private Shop shopForm = null;
        private PlanningForLife planningForm = null;
        private CustomersInShop customerForm = null;
        private PatnersOfMyShop partnerForm = null;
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
            txtsnm.Clear();
            txtname.Clear();
            txtsnm.Clear();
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
                    "Save Shop Table File";

                saveFileDialog.Filter =
                    "Shop Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Shop Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Shop Table file saved successfully.",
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
                new DataTable("Shop");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("YourName");
            dt.Columns.Add("ShopName");
            dt.Columns.Add("Time");
            dt.Columns.Add("monday");
            dt.Columns.Add("tuesday");
            dt.Columns.Add("wednesday");
            dt.Columns.Add("thursday");
            dt.Columns.Add("friday");
            dt.Columns.Add("Saturday");
            dt.Columns.Add("sunday");
            dt.Columns.Add("notes");

            foreach (DataRow sourceRow in MyShop.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);

                row["YourName"] =
                    sourceRow["YourName"].ToString();

                row["ShopName"] =
                    sourceRow["ShopName"].ToString();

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

                row["notes"] =
    sourceRow["notes"].ToString();
                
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
            "YourName",
            "ShopName",
            "Time",
            "monday",
            "tuesday",
            "wednesday",
            "thursday",
            "friday",
            "saturday",
            "sunday",
            "notes"

        };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Shop Table .tete file.",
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

                MyShop.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        MyShop.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["YourName"] =
                        oldRow["YourName"].ToString();

                    newRow["ShopName"] =
                        oldRow["ShopName"].ToString();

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

                    newRow["notes"] =
    oldRow["notes"].ToString();



                    MyShop.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    MyShop;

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
                    "The Shop .tete file contains no data.");
            }

            string[] requiredColumns =
            {
        "SerialNumber",
        "YourName",
        "ShopName",
        "Time",
        "Monday",
        "Tuesday",
        "Wednesday",
        "Thursday",
        "Friday",
        "Saturday",
        "Sunday",
        "Notes"
    };

            foreach (string columnName in requiredColumns)
            {
                if (!dt.Columns.Contains(columnName))
                {
                    throw new Exception(
                        "Invalid Shop .tete file. " +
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
                                   "DELETE FROM tblShop",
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
                                   "SET IDENTITY_INSERT tblShop ON",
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
INSERT INTO tblShop
(
    SerialNumber,
    YourName,
        ShopName,
        Time,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday,
        Notes
)
VALUES
(
    @SerialNumber,
     @YourName,
        @ShopName,
        @Time,
        @Monday,
        @Tuesday,
        @Wednesday,
        @Thursday,
        @Friday,
        @Saturday,
        @Sunday,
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
                                // YourName
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@YourName",
                                    SqlDbType.VarChar,
                                    100).Value =
                                    row["YourName"] == DBNull.Value
                                    ? ""
                                    : row["YourName"].ToString();

                                // -------------------------------------------------
                                // ShopName
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@ShopName",
                                    SqlDbType.VarChar,
                                    100).Value =
                                    row["ShopName"] == DBNull.Value
                                    ? ""
                                    : row["ShopName"].ToString();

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
                                    200).Value =
                                    row["Monday"] == DBNull.Value
                                    ? ""
                                    : row["Monday"].ToString();

                                // -------------------------------------------------
                                // Tuesday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Tuesday",
                                    SqlDbType.VarChar,
                                    200).Value =
                                    row["Tuesday"] == DBNull.Value
                                    ? ""
                                    : row["Tuesday"].ToString();

                                // -------------------------------------------------
                                // Wednesday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Wednesday",
                                    SqlDbType.VarChar,
                                    200).Value =
                                    row["Wednesday"] == DBNull.Value
                                    ? ""
                                    : row["Wednesday"].ToString();

                                // -------------------------------------------------
                                // Thursday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Thursday",
                                    SqlDbType.VarChar,
                                    200).Value =
                                    row["Thursday"] == DBNull.Value
                                    ? ""
                                    : row["Thursday"].ToString();

                                // -------------------------------------------------
                                // Friday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Friday",
                                    SqlDbType.VarChar,
                                    200).Value =
                                    row["Friday"] == DBNull.Value
                                    ? ""
                                    : row["Friday"].ToString();

                                // -------------------------------------------------
                                // Saturday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Saturday",
                                    SqlDbType.VarChar,
                                    200).Value =
                                    row["Saturday"] == DBNull.Value
                                    ? ""
                                    : row["Saturday"].ToString();

                                // -------------------------------------------------
                                // Sunday
                                // -------------------------------------------------

                                cmd.Parameters.Add(
                                    "@Sunday",
                                    SqlDbType.VarChar,
                                    200).Value =
                                    row["Sunday"] == DBNull.Value
                                    ? ""
                                    : row["Sunday"].ToString();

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
                                   "SET IDENTITY_INSERT tblShop OFF",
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
                                           "SET IDENTITY_INSERT tblShop OFF",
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

            foreach (DataRow row in MyShop.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
            }
        }
        private void CreateShopTable()
        {
            if (MyShop.Columns.Count > 0)
                return;

           MyShop.Columns.Add("SerialNumber", typeof(int));
            MyShop.Columns.Add("YourName");
            MyShop.Columns.Add("ShopName");
           MyShop.Columns.Add("time");
            MyShop.Columns.Add("monday");
            MyShop.Columns.Add("tuesday");
            MyShop.Columns.Add("wednesday");
           MyShop.Columns.Add("thursday");
            MyShop.Columns.Add("friday");
           MyShop.Columns.Add("saturday");
            MyShop.Columns.Add("sunday");
            MyShop.Columns.Add("notes");

        }
        private void tableLayoutPanel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Shop_Load(object sender, EventArgs e)
        {
            //table.Columns.Add("Time", typeof(string));
            //table.Columns.Add("Monday", typeof(string));
            //table.Columns.Add("Tuesday", typeof(string));
            //table.Columns.Add("Wednesday", typeof(string));
            //table.Columns.Add("Thursday", typeof(string));
            //table.Columns.Add("Friday", typeof(string));
            //table.Columns.Add("Saturday", typeof(string));
            //table.Columns.Add("Sunday", typeof(string));
            //table.Columns.Add("New Customer", typeof(string));
            //table.Columns.Add("Old Customer", typeof(string));

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //    txttme.Text = row.Cells["Time"].Value.ToString();
            //    txtmon.Text = row.Cells["Monday"].Value.ToString();
            //    txttue.Text = row.Cells["Tuesday"].Value.ToString();
            //    txtwed.Text = row.Cells["Wednesday"].Value.ToString();
            //    txtthu.Text = row.Cells["Thursday"].Value.ToString();
            //    txtfri.Text = row.Cells["Friday"].Value.ToString();
            //    txtsat.Text = row.Cells["Saturday"].Value.ToString();
            //    txtsun.Text = row.Cells["Sunday"].Value.ToString();
            //    txtnwc.Text = row.Cells["New Customer"].Value.ToString();
            //    txtoldc.Text = row.Cells["Old Customer"].Value.ToString();
            //txtvod.Text = row.Cells["Do not do this"].Value.ToString();
            //txtnts.Text = row.Cells["Notes"].Value.ToString();
            //txttod.Text = row.Cells["Target of The Day"].Value.ToString();
            //txttow.Text = row.Cells["Target of The Week"].Value.ToString();
            //txttom.Text = row.Cells["Target of The Month"].Value.ToString();
            //txttoy.Text = row.Cells["Target of The Year"].Value.ToString();
        }


        private void btnmnpg_Click(object sender, EventArgs e)
        {
            Form2 objfr2 = new Form2();
            objfr2.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ForMe objfme = new ForMe();
            objfme.ShowDialog();

        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();

        }

        private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();

        }

        private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();

        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
            //Staff objstf = new Staff();
            //objstf.ShowDialog();

        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CustomersInShop objcis = new CustomersInShop();
            objcis.ShowDialog();
        }

        private void patnersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatnersOfMyShop objpoms = new PatnersOfMyShop();
            objpoms.ShowDialog();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {

            //dataGridView1.DataSource = table;

        }

        private void howToUseThisPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //HelpPageOfShopTiming objhpost = new HelpPageOfShopTiming();
            //objhpost.ShowDialog();
        }

        private void howToUseMainPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //HelpPageOfShopTiming objhpost = new HelpPageOfShopTiming();
            //objhpost.ShowDialog();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void MenuItemother_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {

        }

        private void btntt_Click(object sender, EventArgs e)
        {
            ShopTimeTable objstt = new ShopTimeTable();
            objstt.ShowDialog();
        }

        private void btnpol_Click(object sender, EventArgs e)
        {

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

        private void Shop_Load_1(object sender, EventArgs e)
        {
            MyShop.Columns.Clear();

            MyShop.Columns.Add("SerialNumber", typeof(int));
            MyShop.Columns.Add("YourName");
            MyShop.Columns.Add("ShopName");
            MyShop.Columns.Add("Time");
            MyShop.Columns.Add("Monday");
            MyShop.Columns.Add("Tuesday");
            MyShop.Columns.Add("Wednesday");
            MyShop.Columns.Add("Thursday");
            MyShop.Columns.Add("Friday");
            MyShop.Columns.Add("Saturday");
            MyShop.Columns.Add("Sunday");
           MyShop.Columns.Add("Notes");
            dataGridView1.DataSource = MyShop;

            filePath = "";
            isSaved = true;
            // TODO: This line of code loads data into the 'timeTableAppDataSet53.tblShop' table. You can move, or remove it, as needed.
            //this.tblShopTableAdapter1.Fill(this.timeTableAppDataSet53.tblShop);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet51.tblShop' table. You can move, or remove it, as needed.
            //this.tblShopTableAdapter.Fill(this.timeTableAppDataSet51.tblShop);

            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnmnpg_Click_1(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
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
                        "Shop Table data saved successfully.",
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

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Shop Table?",
                    "Shop New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                MyShop.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = MyShop;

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
                    "Shop New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void btnadd_Click_2(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddShop", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@YourName", txtname.Text);
                    cmd.Parameters.AddWithValue("@ShopName", txtsnm.Text);
                    cmd.Parameters.AddWithValue("@Time", txttme.Text);
                    cmd.Parameters.AddWithValue("@monday", txtmon.Text);
                    cmd.Parameters.AddWithValue("@tuesday", txttue.Text);
                    cmd.Parameters.AddWithValue("@wednesday", txtwed.Text);
                    cmd.Parameters.AddWithValue("@thursday", txtthu.Text);
                    cmd.Parameters.AddWithValue("@friday", txtfri.Text);
                    cmd.Parameters.AddWithValue("@saturday", txtsat.Text);
                    cmd.Parameters.AddWithValue("@sunday", txtsun.Text);
                    cmd.Parameters.AddWithValue("@notes", txtnts.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = MyShop.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = MyShop.NewRow();

                row["SerialNumber"] = serialNumber;
                row["YourName"] = txtname.Text;
                row["ShopName"] = txtsnm.Text;
                row["Time"] = txttme.Text;
                row["monday"] = txtmon.Text;
                row["tuesday"] = txttue.Text;
                row["wednesday"] = txtwed.Text;
                row["thursday"] = txtthu.Text;
                row["friday"] = txtfri.Text;
                row["saturday"] = txtsat.Text;
                row["sunday"] = txtsun.Text;
                row["notes"] = txtnts.Text;

                MyShop.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Shop Table record added successfully.",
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
            //string cons2 = "uspAddShop";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //string YourName = txtname.Text;
            //string ShopName = txtsnm.Text;
            //string time = txttme.Text;
            //string monday = txtmon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("YourName", YourName);
            //cmd.Parameters.AddWithValue("ShopName", ShopName);
            //cmd.Parameters.AddWithValue("Time", time);
            //cmd.Parameters.AddWithValue("Monday", monday);
            //cmd.Parameters.AddWithValue("Tuesday", tuesday);
            //cmd.Parameters.AddWithValue("Wednesday", wednesday);
            //cmd.Parameters.AddWithValue("Thursday", thursday);
            //cmd.Parameters.AddWithValue("Friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("Sunday", sunday);
            //cmd.Parameters.AddWithValue("notes", notes);

            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblShopTableAdapter.Fill(this.timeTableAppDataSet51.tblShop);


        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            BusinessTimeTable objpst = new BusinessTimeTable(MyShop);
            objpst.ShowDialog();
        }

        private void btnvmt_Click(object sender, EventArgs e)
        {
            Books objvst = new Books(this.MyShop);
            objvst.ShowDialog();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtname_TextChanged_1(object sender, EventArgs e)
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
                        "uspUpdShop",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cmd.Parameters.AddWithValue(
                        "@YourName",
                        txtname.Text);

                    cmd.Parameters.AddWithValue(
                        "@ShopName",
                        txtsnm.Text);

                    cmd.Parameters.AddWithValue(
                        "@Time",
                        txttme.Text);

                    cmd.Parameters.AddWithValue(
                        "@monday",
                        txtmon.Text);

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



                    cmd.Parameters.AddWithValue(
                        "@notes",
                        txtnts.Text);
                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in MyShop.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["YourName"] = txtname.Text;
                        row["ShopName"] = txtsnm.Text;
                        row["Time"] = txttme.Text;
                        row["monday"] = txtmon.Text;
                        row["tuesday"] = txttue.Text;
                        row["wednesday"] = txtwed.Text;
                        row["thursday"] = txtthu.Text;
                        row["friday"] = txtfri.Text;
                        row["saturday"] = txtsat.Text;
                        row["sunday"] = txtsun.Text;
                        row["notes"] = txtnts.Text;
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
            //string sp = "uspUpdShop";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);

            //string YourName = txtname.Text;
            //string ShopName = txtsnm.Text;
            //string time = txttme.Text;
            //string monday = txtmon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            //cmd.Parameters.AddWithValue("YourName", YourName);
            //cmd.Parameters.AddWithValue("ShopName", ShopName);
            //cmd.Parameters.AddWithValue("time", time);
            //cmd.Parameters.AddWithValue("monday", monday);
            //cmd.Parameters.AddWithValue("tuesday", tuesday);
            //cmd.Parameters.AddWithValue("wednesday", wednesday);
            //cmd.Parameters.AddWithValue("thursday", thursday);
            //cmd.Parameters.AddWithValue("friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("sunday", sunday);
            //cmd.Parameters.AddWithValue("notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblShopTableAdapter.Fill(this.timeTableAppDataSet51.tblShop);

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
                        "UspDelShop",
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

                foreach (DataRow row in MyShop.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        MyShop.Rows.Remove(row);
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
            //{f
            //    DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //        string storedProcedure = "UspDelShop";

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
            //                this.tblShopTableAdapter.Fill(this.timeTableAppDataSet51.tblShop);

            //            }
            //        }
            //    }
            //}
        }

        private void btnpol_Click_1(object sender, EventArgs e)
        {
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
         
        }

        private void newToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void MenuItemshp_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Shop Table?",
                    "Shop New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                MyShop.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = MyShop;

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
                    "Shop New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void MenuItemcst_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Customers Table?",
                    "Customers New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                //// Purana data MyTable se remove
                MessageBox.Show(
                    "Customers New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                CustomersInShop objcus = new CustomersInShop();
                objcus.ShowDialog();
                
            }

        }

        private void MenuItemprt_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Partner Table?",
                    "Partner New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
                MessageBox.Show(
                    "Partners New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                PatnersOfMyShop objpat = new PatnersOfMyShop();
                objpat.ShowDialog();
                
            }

        }

        private void empToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Pray objpray = new Pray();
            objpray.ShowDialog();
        }

        private void travelToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void MenuItempfl_Click_1(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();

        }

        private void MenuItembus_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();

        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();

        }

        private void mySelfToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            TableForMe objfme = new TableForMe();
            objfme.ShowDialog();
        }

        private void customersToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            CustomersInShop objcus = new CustomersInShop();
            objcus.ShowDialog();
        }

        private void MenuItempat_Click(object sender, EventArgs e)
        {
            PatnersOfMyShop objpat = new PatnersOfMyShop();
            objpat.ShowDialog();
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
                        "Shop Table data saved successfully.",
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
                        "Shop Table data saved successfully.",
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
                    "Open Shop Table File";

                openFileDialog.Filter =
                    "Shop Table Files (*.tete)|*.tete";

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
                        "Shop Table file opened successfully.",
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

        private void btntt_Click_1(object sender, EventArgs e)
        {
            //if (planningForm == null || planningForm.IsDisposed)
            //{
            //    planningForm = new PlanningForLife();
            //}

            //planningForm.Show();
            //planningForm.BringToFront();
        }

        private void MenuItemsas_Click_1(object sender, EventArgs e)
        {
            SaveAsTETE();
        }

        private void howToUseThisPageToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            HelpPageOfShopTiming objshp = new HelpPageOfShopTiming();
            objshp.ShowDialog();

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void howToUseMainPageToolStripMenuItem_Click_1(object sender, EventArgs e)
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
