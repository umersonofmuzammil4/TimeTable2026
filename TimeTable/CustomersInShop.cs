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
//using System.Xml.Linq;

namespace TimeTable
{
    public partial class CustomersInShop : IconForm
    {
        private DataTable MyShop = new DataTable();
        private DataTable Customers = new DataTable();
        private DataTable Partners = new DataTable();

        private string filePath = "";
        private bool isSaved = true;


        public CustomersInShop()
        {
            InitializeComponent();
        }
        private Shop shopForm = null;
        private PlanningForLife planningForm = null;
        private CustomersInShop customerForm = null;
        private PatnersOfMyShop partnerForm = null;

        //DataTable table = new DataTable();
        private void textclear()
        {
            txtcstt.Clear();
            txtccn.Clear();
            txtcstn.Clear();
            txtcnts.Clear();
            txtcstn.Focus();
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
            "CustomerName",
            "CustomerType",
            "CustomerContactNumber",
            "notes"

        };

                foreach (string column in requiredColumns)
                {
                    if (!dt.Columns.Contains(column))
                    {
                        MessageBox.Show(
                            "This file is not a valid Customers Table .tete file.",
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

                Customers.Clear();

                // -------------------------------------------------
                // LOAD FILE DATA INTO MyTable
                // -------------------------------------------------

                foreach (DataRow oldRow in dt.Rows)
                {
                    DataRow newRow =
                        Customers.NewRow();

                    newRow["SerialNumber"] =
                        Convert.ToInt32(
                            oldRow["SerialNumber"]);

                    newRow["CustomerName"] =
                        oldRow["CustomerName"].ToString();

                    newRow["CustomerType"] =
                        oldRow["CustomerType"].ToString();

                    newRow["CustomerContactNumber"] =
                        oldRow["CustomerContactNumber"].ToString();

                    newRow["notes"] =
    oldRow["notes"].ToString();



                    Customers.Rows.Add(newRow);
                }

                // -------------------------------------------------
                // RECONNECT GRID
                // -------------------------------------------------

                dataGridView1.DataSource =
                    Customers;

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

        private void CreateCustomerTable()
        {
            if (Customers.Columns.Count > 0)
                return;

            Customers.Columns.Add("SerialNumber", typeof(int));
            Customers.Columns.Add("CustomerName");
            Customers.Columns.Add("CustomerType");
            Customers.Columns.Add("CustomerContactNumber");
            Customers.Columns.Add("notes");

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
                            "DELETE FROM tblCustomers",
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
                            "SET IDENTITY_INSERT tblCustomers ON",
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
INSERT INTO tblCustomers
(
    SerialNumber,

    CustomerName,
CustomerType,
CustomerContactNumber,
notes
)
VALUES
(
    @SerialNumber,

@CustomerName,
@CustomerType,
    @CustomerContactNumber,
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
                                "@CustomerName",
                                row["CustomerName"].ToString());

                            cmd.Parameters.AddWithValue(
    "@CustomerType",
    row["CustomerType"].ToString());


                            cmd.Parameters.AddWithValue(
    "@CustomerContactNumber",
    row["CustomerContactNumber"].ToString());

                            cmd.Parameters.AddWithValue("@notes", row["notes"].ToString());


                            cmd.ExecuteNonQuery();
                        }
                    }

                    // -------------------------------------------------
                    // IDENTITY INSERT OFF
                    // -------------------------------------------------

                    using (SqlCommand identityOffCmd =
                        new SqlCommand(
                            "SET IDENTITY_INSERT tblCustomers OFF",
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

        private void SaveDataGridViewToTETE(string path)
        {
            DataTable dt =
                new DataTable("Customers Table");

            dt.Columns.Add(
                "SerialNumber",
                typeof(int));

            dt.Columns.Add("CustomerName");
            dt.Columns.Add("CustomerType");
            dt.Columns.Add("CustomerContactNumber");
            dt.Columns.Add("notes");

            foreach (DataRow sourceRow in Customers.Rows)
            {
                DataRow row = dt.NewRow();

                row["SerialNumber"] =
                    Convert.ToInt32(
                        sourceRow["SerialNumber"]);

                row["CustomerName"] =
                    sourceRow["CustomerName"].ToString();

                row["CustomerType"] =
                    sourceRow["CustomerType"].ToString();

                row["CustomerContactNumber"] =
                    sourceRow["CustomerContactNumber"].ToString();

                row["notes"] =
    sourceRow["notes"].ToString();

                dt.Rows.Add(row);
            }

            dt.WriteXml(
                path,
                XmlWriteMode.WriteSchema);
        }

        private void SaveAsTETE()
        {
            try
            {
                SaveFileDialog saveFileDialog =
                    new SaveFileDialog();

                saveFileDialog.Title =
                    "Save Customers Table File";

                saveFileDialog.Filter =
                    "Customers Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Customers Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Customers Table file saved successfully.",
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

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSN.DataSource = null;
            comboBoxSN.Items.Clear();
            comboBoxSN.Text = "";

            foreach (DataRow row in Customers.Rows)
            {
                comboBoxSN.Items.Add(
                    row["SerialNumber"].ToString());
            }
        }


        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void CustomersInShop_Load(object sender, EventArgs e)
        {
            //table.Columns.Add("Time", typeof(string));
            //table.Columns.Add("Monday", typeof(string));
            //table.Columns.Add("Tuesday", typeof(string));
            //table.Columns.Add("Wednesday", typeof(string));
            //table.Columns.Add("Thursday", typeof(string));
            //table.Columns.Add("Id", typeof(string));
            //table.Columns.Add("Customer Name", typeof(string));
            //table.Columns.Add("Customer Type", typeof(string));
            //table.Columns.Add("Customer Contact Num", typeof(string));
            //table.Columns.Add("Notes", typeof(string));


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //    txtid.Text = row.Cells["Id"].Value.ToString();
            //    txtcstn.Text = row.Cells["Customer Name"].Value.ToString();
            //    txtcstt.Text = row.Cells["Customer Type"].Value.ToString();
            //    txtccn.Text = row.Cells["Customer Contact Num"].Value.ToString();
            //    txtnts.Text = row.Cells["Notes"].Value.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {

            //dataGridView1.Rows.Add(txtid.Text, txtcstn.Text, txtcstt.Text, txtccn.Text, txtnts.Text);
            //dataGridView1.DataSource = table;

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
            Shop objshp = new Shop();
            objshp.ShowDialog();
                //CustomersInShop objcis = new CustomersInShop();
            //objcis.ShowDialog();
        }

        private void patnersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatnersOfMyShop objpoms = new PatnersOfMyShop();
            objpoms.ShowDialog();
        }

        private void howToUseThisPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //HelpPageOfShopTiming objhpost = new HelpPageOfShopTiming();
            //objhpost.ShowDialog();
        }

        private void howToUseMainPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpPageOfShopTiming objhpost = new HelpPageOfShopTiming();
            objhpost.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PatnersOfMyShop objpoms = new PatnersOfMyShop();
            objpoms.ShowDialog();
        }

        private void btntt_Click(object sender, EventArgs e)
        {
            ShopTimeTable objstt = new ShopTimeTable();
            objstt.ShowDialog();
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void otherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void txtpryt_TextChanged(object sender, EventArgs e)
        {

        }

        private void CustomersInShop_Load_1(object sender, EventArgs e)
        {

            Customers.Columns.Clear();

            Customers.Columns.Add("SerialNumber", typeof(int));
            Customers.Columns.Add("CustomerName");
            Customers.Columns.Add("CustomerType");
            Customers.Columns.Add("CustomerContactNumber");
            Customers.Columns.Add("notes");


            dataGridView1.DataSource = Customers;

            filePath = "";
            isSaved = true;

            // TODO: This line of code loads data into the 'timeTableAppDataSet58.tblCustomers' table. You can move, or remove it, as needed.
            //this.tblCustomersTableAdapter1.Fill(this.timeTableAppDataSet58.tblCustomers);
            // TODO: This line of code loads data into the 'timeTableAppDataSet55.tblCustomers' table. You can move, or remove it, as needed.
            //this.tblCustomersTableAdapter.Fill(this.timeTableAppDataSet55.tblCustomers);
            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddCustomers", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerName", txtcstn.Text);
                    cmd.Parameters.AddWithValue("@CustomerType", txtcstt.Text);
                    cmd.Parameters.AddWithValue("@CustomerContactNumber", txtccn.Text);
                    cmd.Parameters.AddWithValue("@notes", txtcnts.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = Customers.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = Customers.NewRow();

                row["SerialNumber"] = serialNumber;
                row["CustomerName"] = txtcstn.Text;
                row["CustomerType"] = txtcstt.Text;
                row["CustomerContactNumber"] = txtccn.Text;
                row["notes"] = txtcnts.Text;

                Customers.Rows.Add(row);

                textclear();
                isSaved = false;

                MessageBox.Show(
    "Customer Table record added successfully.",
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
            //string cons2 = "uspAddCustomers";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //string CustomerName = txtcstn.Text;
            //string CustomerType = txtcstt.Text;
            //string CustomerContactNumber = txtccn.Text;
            //string notes = txtcnts.Text;
            //cmd.Parameters.AddWithValue("CustomerName", CustomerName);
            //cmd.Parameters.AddWithValue("CustomerType", CustomerType);
            //cmd.Parameters.AddWithValue("CustomerContactNumber", CustomerContactNumber);
            //cmd.Parameters.AddWithValue("Notes", notes);

            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblCustomersTableAdapter.Fill(this.timeTableAppDataSet55.tblCustomers);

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
                        "Customer Table data saved successfully.",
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

        private void btnvmtt_Click(object sender, EventArgs e)
        {
            SubjectsNBooks objvct = new SubjectsNBooks(this.Customers);
            objvct.ShowDialog();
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
                        "uspUpdCustomers",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);

                    cmd.Parameters.AddWithValue(
                        "@CustomerName",
                        txtcstn.Text);

                    cmd.Parameters.AddWithValue(
                        "@CustomerType",
                        txtcstt.Text);

                    cmd.Parameters.AddWithValue(
                        "@CustomerContactNumber",
                        txtccn.Text);



                    cmd.Parameters.AddWithValue(
                        "@notes",
                        txtcnts.Text);
                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in Customers.Rows)
                {   
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSN.Text))
                    {
                        row["CustomerName"] = txtcstn.Text;
                        row["CustomerType"] = txtcstt.Text;
                        row["CustomerContactNumber"] = txtccn.Text;
                        row["notes"] = txtcnts.Text;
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
            //string sp = "uspUpdCustomers";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int SerialNumber = Convert.ToInt32(comboBoxSN.Text);
            //string CustomerName = txtcstn.Text;
            //string CustomerType = txtcstt.Text;
            //string CustomerContactNumber = txtccn.Text;
            //string notes = txtcnts.Text;

            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);

            //cmd.Parameters.AddWithValue("CustomerName", CustomerName);
            //cmd.Parameters.AddWithValue("CustomerType", CustomerType);
            //cmd.Parameters.AddWithValue("CustomerContactNumber", CustomerContactNumber);
            //cmd.Parameters.AddWithValue("notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblCustomersTableAdapter.Fill(this.timeTableAppDataSet55.tblCustomers);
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
                        "UspDelCustomers",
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

                foreach (DataRow row in Customers.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        Customers.Rows.Remove(row);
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
            //        string storedProcedure = "UspDelCustomers";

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
            //                this.tblCustomersTableAdapter.Fill(this.timeTableAppDataSet55.tblCustomers);

            //            }
            //        }
            //    }
            //}

        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            PrintCustomerTable objpct = new PrintCustomerTable(Customers);
            objpct.ShowDialog();
        }

        private void comboBoxSN_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtcnts_TextChanged(object sender, EventArgs e)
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
                    "Are you sure you want to create a new Customers Table?",
                    "Customers New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Customers.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Customers;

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
                    "Customers New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }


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
                MessageBox.Show(
                    "Shop New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Shop objshop = new Shop();
                objshop.ShowDialog();
               
            }

        }

        private void MenuItemcst_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Customers Table?",
                    "Cusotmers New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                Customers.Clear();

                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = Customers;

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
                    "Customers New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void MenuItempat_Click(object sender, EventArgs e)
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

        private void MenuItemext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mySelfToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            TableForMe objtfm = new TableForMe();
            objtfm.ShowDialog();
        }

        private void MenuItemtrv_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void shopesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void MenuItempray_Click(object sender, EventArgs e)
        {
            Pray objpray = new Pray();
            objpray.ShowDialog();
        }

        private void buisnessToolStripMenuItem_Click_1(object sender, EventArgs e)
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
            objpfl.ShowDialog();
        }

        private void MenuItemshop_Click(object sender, EventArgs e)
        {
            Shop objshop = new Shop();
            objshop.ShowDialog();
        }

        private void MenuItempart_Click(object sender, EventArgs e)
        {
            PatnersOfMyShop objpart = new PatnersOfMyShop();
            objpart.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void MenuItemhtutp_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            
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
                        "Customer Table data saved successfully.",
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
                        "Customers Table data saved successfully.",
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
                    "Open Customers Table File";

                openFileDialog.Filter =
                    "Customers Table Files (*.tete)|*.tete";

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
                        "Customers Table file opened successfully.",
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

        private void btnpol_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //if (partnerForm == null || partnerForm.IsDisposed)
            //{
            //    partnerForm = new PatnersOfMyShop();
            //}

            //partnerForm.Show();
            //partnerForm.BringToFront();
        }

        private void btntt_Click_1(object sender, EventArgs e)
        {

        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }





        //}
    }
}

