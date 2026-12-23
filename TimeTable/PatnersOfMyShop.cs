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
    public partial class PatnersOfMyShop : IconForm
    {
        private DataTable MyShop = new DataTable();
        private DataTable Customers = new DataTable();
        private DataTable Partners = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        public PatnersOfMyShop()
        {
            InitializeComponent();
        }
        //DataTable table = new DataTable();
        private void textclear()
        {
            txtpid.Clear();
            txtptrn.Clear();
            txtpcn.Clear();
            txtptra.Clear();
            txtptd.Clear();
            txtpnts.Clear();
            txtpid.Focus();
        }

        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Partners Table File";

                saveFileDialog.Filter =
                    "Partners Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Partners Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Partners Table file saved successfully.",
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
                new DataTable("Partners Table");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("PartnerID");
            dt.Columns.Add("PartnerName");
            dt.Columns.Add("PartnerAddress");
            dt.Columns.Add("PartnerContactNumber");
            dt.Columns.Add("Days");
            dt.Columns.Add("notes");


            foreach (DataRow sourceRow in Partners.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);

                row["PartnerID"] =
                    sourceRow["PartnerID"].ToString();

                row["PartnerName"] =
                    sourceRow["PartnerName"].ToString();

                row["PartnerAddress"] =
                    sourceRow["PartnerAddress"].ToString();


                row["PartnerContactNumber"] =
    sourceRow["PartnerContactNumber"].ToString();


                row["Days"] =
    sourceRow["Days"].ToString();

                row["notes"] =
    sourceRow["notes"].ToString();

                dt.Rows.Add(row);
            }

            dt.WriteXml(
                path,
                XmlWriteMode.WriteSchema);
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

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in Partners.Rows)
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
            "PartnerID",
            "PartnerName",
            "PartnerAddress",
            "PartnerContactNumber",
            "Days",
            "notes"

        };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Partner Table .tete file.",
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

                Partners.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        Partners.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["PartnerID"] =
                        oldRow["PartnerID"].ToString();

                    newRow["PartnerName"] =
                        oldRow["PartnerName"].ToString();

                    newRow["PartnerAddress"] =
                        oldRow["PartnerAddress"].ToString();

                    newRow["PartnerContactNumber"] =
                        oldRow["PartnerContactNumber"].ToString();

                    newRow["Days"] =
                        oldRow["Days"].ToString();


                    newRow["notes"] =
    oldRow["notes"].ToString();



                    Partners.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    Partners;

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
            string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(cons))
            {
                cn.Open();

                SqlTransaction transaction = cn.BeginTransaction();

                try
                {
                    // -------------------------------------------------
                    // DELETE OLD SQL DATA
                    // -------------------------------------------------

                    using (SqlCommand deleteCmd =
                        new SqlCommand(
                            "DELETE FROM tblPartners",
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
                            "SET IDENTITY_INSERT tblPartners ON",
                            cn,
                            transaction))
                    {
                        identityOnCmd.ExecuteNonQuery();
                    }

                    // -------------------------------------------------
                    // INSERT FILE DATA
                    // -------------------------------------------------

                    foreach (DataRow row in dt.Rows)
                    {
                        string query = @"
INSERT INTO tblPartners
(
    SerialNumber,

    PartnerID,
            PartnerName,
            PartnerAddress,
            PartnerContactNumber,
          Days,
notes
)
VALUES
(
    @SerialNumber,

@PartnerID,
@PartnerName,
@PartnerAddress,
@PartnerContactNumber,
@Days,
@notes
)";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                query,
                                cn,
                                transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@SerialNumber",
                                Convert.ToInt32(
                                    row["SerialNumber"]));


                            cmd.Parameters.AddWithValue(
                                "@PartnerID",
                                row["PartnerID"].ToString());

                            cmd.Parameters.AddWithValue(
    "@PartnerName",
    row["PartnerName"].ToString());


                            cmd.Parameters.AddWithValue(
    "@PartnerContactNumber",
    row["PartnerContactNumber"].ToString());


                            cmd.Parameters.AddWithValue(
    "@Days",
    row["Days"].ToString());


                            cmd.Parameters.AddWithValue("@notes", row["notes"].ToString());


                            cmd.ExecuteNonQuery();
                        }
                    }

                    // -------------------------------------------------
                    // IDENTITY INSERT OFF
                    // -------------------------------------------------

                    using (SqlCommand identityOffCmd =
                        new SqlCommand(
                            "SET IDENTITY_INSERT tblPartners OFF",
                            cn,
                            transaction))
                    {
                        identityOffCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private void CreatePartnersTable()
        {
            if (Customers.Columns.Count > 0)
                return;

            Customers.Columns.Add("SerialNumber", typeof(int));
            Customers.Columns.Add("PartnerID");
            Customers.Columns.Add("PartnerName");
            Customers.Columns.Add("PartnerAddress");
            Customers.Columns.Add("PartnerContactNumber");
            Customers.Columns.Add("Days");
            Customers.Columns.Add("notes");

        }


        private void btncst_Click(object sender, EventArgs e)
        {
            CustomersInShop objcis = new CustomersInShop();
            objcis.ShowDialog();
        }

        private void btntt_Click(object sender, EventArgs e)
        {
            ShopTimeTable objstt = new ShopTimeTable();
            objstt.ShowDialog();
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



        private void travelToolStripMenuItem_Click_1(object sender, EventArgs e)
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
            Shop objshp = new Shop();
            objshp.ShowDialog();
            //PatnersOfMyShop objpoms = new PatnersOfMyShop();
            //objpoms.ShowDialog();
        }

        private void howToUseThisPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //HelpPageOfShopTiming objhpost = new HelpPageOfShopTiming();
            //objhpost.ShowDialog();


            //private void howToUseMainPageToolStripMenuItem_Click(object sender, EventArgs e)
            //{

        }

        private void howToUseMainPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpPageOfShopTiming objhpost = new HelpPageOfShopTiming();
            objhpost.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void btnmnpg_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void PatnersOfMyShop_Load(object sender, EventArgs e)
        {
            //table.Columns.Add("Partner Name", typeof(string));
            //table.Columns.Add("Partner Category", typeof(string));
            //table.Columns.Add("Partner Time In", typeof(string));
            //table.Columns.Add("Partner Time Out", typeof(string));
            //table.Columns.Add("Partner Contact Number", typeof(string));
            //table.Columns.Add("Partner Address", typeof(string));
            //table.Columns.Add("Notes", typeof(string));
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //    txtptrn.Text = row.Cells["Id"].Value.ToString();
            //    txtptrc.Text = row.Cells["Customer Name"].Value.ToString();
            //    txtpti.Text = row.Cells["Customer Type"].Value.ToString();
            //    txtpto.Text = row.Cells["Customer Type"].Value.ToString();
            //    txtpcn.Text = row.Cells["Customer Contact Num"].Value.ToString();
            //    txtptra.Text = row.Cells["Notes"].Value.ToString();
            //    txtnts.Text = row.Cells["Notes"].Value.ToString();
        }


        private void btnadd_Click(object sender, EventArgs e)
        {
            //dataGridView1.Rows.Add(txtptrn.Text, txtptd.Text, txtpti.Text, txtpto.Text, txtpcn.Text, txtptra.Text, txtnts.Text);
            //dataGridView1.DataSource = table;

        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void MenuItemrlt_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void PatnersOfMyShop_Load_1(object sender, EventArgs e)
        {
            Partners.Columns.Clear();
            Partners.Columns.Add("SerialNumber", typeof(int));
            Partners.Columns.Add("PartnerID");
            Partners.Columns.Add("PartnerName");
            Partners.Columns.Add("PartnerAddress");
            Partners.Columns.Add("PartnerContactNumber");
            Partners.Columns.Add("Days");
            Partners.Columns.Add("notes");



            dataGridView1.DataSource = Partners;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;

            // TODO: This line of code loads data into the 'timeTableAppDataSet64.tblPartners' table. You can move, or remove it, as needed.
            //this.tblPartnersTableAdapter1.Fill(this.timeTableAppDataSet64.tblPartners);
            //// TODO: This line of code loads data into the 'timeTableAppDataSet60.tblPartners' table. You can move, or remove it, as needed.
            //this.tblPartnersTableAdapter.Fill(this.timeTableAppDataSet60.tblPartners);
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void txtptrn_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpcn_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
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

        private void btnmnpg_Click_1(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            DialogResult result =
    MessageBox.Show(
        "Are you sure you want to create a new Partners Table?",
        "Partners New Table",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Partners.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Partners;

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
                    "Partners New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddPartners", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PartnerID", txtpid.Text);
                    cmd.Parameters.AddWithValue("@PartnerName", txtptrn.Text);
                    cmd.Parameters.AddWithValue("@PartnerAddress", txtptra.Text);
                    cmd.Parameters.AddWithValue("@PartnerContactNumber", txtpcn.Text);
                    cmd.Parameters.AddWithValue("@Days", txtptd.Text);
                    cmd.Parameters.AddWithValue("@notes", txtpnts.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = Partners.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = Partners.NewRow();

                row["SerialNumber"] = serialNumber;
                row["PartnerID"] = txtpid.Text;
                row["PartnerName"] = txtptrn.Text;
                row["PartnerAddress"] = txtptra.Text;
                row["PartnerContactNumber"] = txtpcn.Text;
                row["Days"] = txtptd.Text;
                row["notes"] = txtpnts.Text;

                Partners.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Partners Table record added successfully.",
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
            //string cons2 = "uspAddPartners";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //string PartnerID = txtpid.Text;
            //string PartnerName = txtptrn.Text;
            //string PartnerAddress = txtptra.Text;
            //string PartnerContactNumber = txtptra.Text;
            //string Days = txtptd.Text;
            //string notes = txtpnts.Text;
            //cmd.Parameters.AddWithValue("PartnerID", PartnerID);
            //cmd.Parameters.AddWithValue("PartnerName", PartnerName);
            //cmd.Parameters.AddWithValue("PartnerAddress", PartnerAddress);
            //cmd.Parameters.AddWithValue("PartnerContactNumber", PartnerContactNumber);
            //cmd.Parameters.AddWithValue("Days", Days);
            //cmd.Parameters.AddWithValue("Notes", notes);

            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblPartnersTableAdapter.Fill(this.timeTableAppDataSet60.tblPartners);
            //textclear();

        }

        private void btnvmtt_Click(object sender, EventArgs e)
        {
            RelativesTimeTable objvpt = new RelativesTimeTable(this.Partners);
            objvpt.ShowDialog();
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
                        "uspUpdPatBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cmd.Parameters.AddWithValue("@PartnerID", txtpid.Text);
                    cmd.Parameters.AddWithValue("@PartnerName", txtptrn.Text);
                    cmd.Parameters.AddWithValue("@PartnerAddress", txtptra.Text);
                    cmd.Parameters.AddWithValue("@PartnerContactNumber", txtpcn.Text);
                    cmd.Parameters.AddWithValue("@Days", txtptd.Text);
                    cmd.Parameters.AddWithValue("@notes", txtpnts.Text);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in Partners.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["SerialNumber"] = serialNumber;
                        row["PartnerID"] = txtpid.Text;
                        row["PartnerName"] = txtptrn.Text;
                        row["PartnerAddress"] = txtptra.Text;
                        row["PartnerContactNumber"] = txtpcn.Text;
                        row["Days"] = txtptd.Text;
                        row["notes"] = txtpnts.Text;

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
            //string sp = "uspUpdPatBySN";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);

            //string PartnerID = txtpid.Text;
            //string PartnerName = txtptrn.Text;
            //string PartnerAddress = txtptra.Text;
            //string PartnerContactNumber = txtptra.Text;
            //string Days = txtptd.Text;
            //string notes = txtpnts.Text;
            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            //cmd.Parameters.AddWithValue("PartnerID", PartnerID);
            //cmd.Parameters.AddWithValue("PartnerName", PartnerName);
            //cmd.Parameters.AddWithValue("PartnerAddress", PartnerAddress);
            //cmd.Parameters.AddWithValue("PartnerContactNumber", PartnerContactNumber);
            //cmd.Parameters.AddWithValue("Days", Days);
            //cmd.Parameters.AddWithValue("Notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblPartnersTableAdapter.Fill(this.timeTableAppDataSet60.tblPartners);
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
                        "UspDelPatBySN",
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

                foreach (DataRow row in Partners.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        Partners.Rows.Remove(row);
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
            //        string storedProcedure = "UspDelPatBySN";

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
            //                this.tblPartnersTableAdapter.Fill(this.timeTableAppDataSet60.tblPartners);

            //            }
            //        }
            //    }
            //}

        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            PrintPartnerTable objppt = new PrintPartnerTable(Partners);
            objppt.ShowDialog();
        }

        private void shopToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Shop Table?",
                    "Shop New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Shop New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Shop objshop = new Shop();
                objshop.ShowDialog();

            }

        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void MenuItempat_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Partners Table?",
                    "Partners New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Partners.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Partners;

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
                    "Partners New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void MenuItemext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void MenuItempfl_Click_1(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog   ();
        }

        private void MenuItemcus_Click(object sender, EventArgs e)
        {
            CustomersInShop objcus = new CustomersInShop();
            objcus.ShowDialog();
        }

        private void MenuItemshp_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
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
                        "Partners Table data saved successfully.",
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
                        "Partners Table data saved successfully.",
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
                    "Open Partners Table File";

                openFileDialog.Filter =
                    "Partners Table Files (*.tete)|*.tete";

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
                        "Partners Table file opened successfully.",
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

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAsTETE();
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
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
                        "Partners Table data saved successfully.",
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

        private void btntt_Click_1(object sender, EventArgs e)
        {

        }

        private void btncst_Click_1(object sender, EventArgs e)
        {

        }

        private void btnptr_Click(object sender, EventArgs e)
        {

        }

        private void btnctt_Click(object sender, EventArgs e)
        {

        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }
    }


}
