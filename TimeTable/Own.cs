//using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
//using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using System.Drawing;
using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TimeTable
{
    public partial class Own : IconForm
    {
        private DataTable OwnersBI = new DataTable();
        private DataTable OwnersUC = new DataTable();
        private DataTable OwnersD = new DataTable();
        private DataTable Owners = new DataTable();

        private string filePath = "";
        private bool isSaved = true;

        public Own()
        {
            InitializeComponent();
            InitTables();
        }

        private void textclearD()
        {
            txtinm.Clear();
            txttnm.Clear();
            txttdt.Clear();
            txtsnm.Clear();
            txtwnm.Clear();
            txtwdl.Clear();
            txtnts.Clear();

            txtinm.Focus();
        }
        private void textclearT()
        {
            txtdin.Clear();
            txtloc.Clear();
            txttte.Clear();
            txttstu.Clear   ();
            txttwk.Clear();
            txttdp.Clear();
            txttcl.Clear();
            txttcs.Clear();
            txttrv.Clear();
            txtdin.Focus();
        }
private void textclearE()
        {
            txtdte.Clear();
            txtday.Clear();
            txtuce.Clear();
            txtntc.Clear();
            txtdte.Focus();
        }

        private void InitTables()
        {
            // ---------- Students table ----------
           OwnersBI.Columns.Clear();

          OwnersBI.Columns.Add("SerialNumber", typeof(int));
           OwnersBI.Columns.Add("institutionName");
            OwnersBI.Columns.Add("location");
            OwnersBI.Columns.Add("totalTeachers");
       OwnersBI.Columns.Add("totalStudnts");
            OwnersBI.Columns.Add("totalWorkers");
            OwnersBI.Columns.Add("totalDepartments");
           OwnersBI.Columns.Add("totalClass");
            OwnersBI.Columns.Add("totalCourses");
           OwnersBI.Columns.Add("totalRevenue");

            OwnersUC.Columns.Clear();

            OwnersUC.Columns.Add("SerialNumber", typeof(int));
            OwnersUC.Columns.Add("date");
            OwnersUC.Columns.Add("day");
          OwnersUC.Columns.Add("upcomingEvents");
            OwnersUC.Columns.Add("notice");

           OwnersD.Columns.Clear();

           OwnersD.Columns.Add("SerialNumber", typeof(int));
            OwnersD.Columns.Add("institutionName");
           OwnersD.Columns.Add("teacherName");
           OwnersD.Columns.Add("studentName");
           OwnersD.Columns.Add("teacherDetails");
           OwnersD.Columns.Add("workerName");
          OwnersD.Columns.Add("workerDetails");
           OwnersD.Columns.Add("notes");
        }

        private bool TryGetSerialNumber(out int serialNumber)
        {
            serialNumber = 0;

            if (string.IsNullOrWhiteSpace(comboBoxSNT.Text))
            {
                MessageBox.Show(
                    "Please select the SerialNumber.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return false;
            }

            if (!int.TryParse(comboBoxSNT.Text, out serialNumber))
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

        private bool TryGetSerialNumberUE(out int serialNumberE)
        {
            serialNumberE = 0;

            if (string.IsNullOrWhiteSpace(comboBoxSNE.Text))
            {
                MessageBox.Show(
                    "Please select the SerialNumber.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return false;
            }

            if (!int.TryParse(comboBoxSNE.Text, out serialNumberE))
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


        private bool TryGetSerialNumberD(out int serialNumberD)
        {
            serialNumberD = 0;

            if (string.IsNullOrWhiteSpace(comboBoxSND.Text))
            {
                MessageBox.Show(
                    "Please select the SerialNumber.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return false;
            }

            if (!int.TryParse(comboBoxSND.Text, out serialNumberD))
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
                    "Save owner's Table File";

                saveFileDialog.Filter =
                    "Owner's Table Files (*.tete)|*.tete";

                saveFileDialog.DefaultExt =
                    "tete";

                saveFileDialog.AddExtension =
                    true;

                saveFileDialog.FileName =
                    "Owner's Table";

                if (saveFileDialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    filePath =
                        saveFileDialog.FileName;

                    SaveDataGridViewToTETE(filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Owner's Table file saved successfully.",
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
            DataSet ds = new DataSet("Owner'sFile");

            DataTable t1 = OwnersBI.Copy();
            t1.TableName = "BasicInfo";

            DataTable t2 = OwnersUC.Copy();
            t2.TableName = "UpcomingEvents";

            DataTable t3 = OwnersD.Copy();
            t3.TableName = "Details";

            ds.Tables.Add(t1);
            ds.Tables.Add(t2);
            ds.Tables.Add(t3);
            ds.WriteXml(path, XmlWriteMode.WriteSchema);


        }

        private void UpdateSerialNumberComboBox()
        {
            comboBoxSNT.DataSource = null;
            comboBoxSNT.Items.Clear();
            comboBoxSNT.Text = "";

            foreach (DataRow row in OwnersBI.Rows)
            {
                comboBoxSNT.Items.Add(
                    row["SerialNumber"].ToString());
            }

        }

        private void UpdateSerialNumberComboBoxE()
        {
            comboBoxSNE.DataSource = null;
            comboBoxSNE.Items.Clear();
            comboBoxSNE.Text = "";

            foreach (DataRow row in OwnersUC.Rows)
            {
                comboBoxSNE.Items.Add(
                    row["SerialNumber"].ToString());
            }

        }

        private void UpdateSerialNumberComboBoxD()
        {
            comboBoxSND.DataSource = null;
            comboBoxSND.Items.Clear();
            comboBoxSND.Text = "";

            foreach (DataRow row in OwnersD.Rows)
            {
                comboBoxSND.Items.Add(
                    row["SerialNumber"].ToString());
            }

        }
        private void OpenTETEFile(string path)
        {
            try
            {
                DataSet ds = new DataSet();
                ds.ReadXml(path);

                if (!ds.Tables.Contains("InstitutionOverview") || !ds.Tables.Contains("UpcomingEvent") || !ds.Tables.Contains("InstitutionDetail"))
                {
                    MessageBox.Show("This file is not a valid Owner's Table .tete file.",
                        "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OwnersBI.Clear();
                foreach (DataRow r in ds.Tables["InstitutionOverview"].Rows)
                    OwnersBI.ImportRow(r);

                OwnersUC.Clear();
                foreach (DataRow r in ds.Tables["UpcomingEvent"].Rows)
                    OwnersUC.ImportRow(r);
                
                OwnersD.Clear();
                foreach (DataRow r in ds.Tables["InstitutionDetail"].Rows)
                    OwnersD.ImportRow(r);

                dataGridView1.DataSource = OwnersBI;
                dataGridView3.DataSource = OwnersD;
               dataGridView2.DataSource = OwnersUC;

                UpdateSerialNumberComboBox();
                filePath = path;
                isSaved = true;
                UpdateSerialNumberComboBoxD();
                filePath = path;
                isSaved = true;
                UpdateSerialNumberComboBoxE();
                filePath = path;
                isSaved = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        private void Own_Load(object sender, EventArgs e)
        {
            OwnersBI.Columns.Clear();

            OwnersBI.Columns.Add("SerialNumber", typeof(int));
            OwnersBI.Columns.Add("institutionName");
            OwnersBI.Columns.Add("location");
            OwnersBI.Columns.Add("totalTeachers");
            OwnersBI.Columns.Add("totalStudnts");
            OwnersBI.Columns.Add("totalWorkers");
            OwnersBI.Columns.Add("totalDepartments");
            OwnersBI.Columns.Add("totalClass");
            OwnersBI.Columns.Add("totalCourses");
            OwnersBI.Columns.Add("totalRevenue");

            OwnersUC.Columns.Clear();

            OwnersUC.Columns.Add("SerialNumber", typeof(int));
            OwnersUC.Columns.Add("date");
            OwnersUC.Columns.Add("day");
            OwnersUC.Columns.Add("upcomingEvents");
            OwnersUC.Columns.Add("notice");

            OwnersD.Columns.Clear();

            OwnersD.Columns.Add("SerialNumber", typeof(int));
            OwnersD.Columns.Add("institutionName");
            OwnersD.Columns.Add("teacherName");
            OwnersD.Columns.Add("studentName");
            OwnersD.Columns.Add("teacherDetails");
            OwnersD.Columns.Add("workerName");
            OwnersD.Columns.Add("workerDetails");
            OwnersD.Columns.Add("notes");
            //// TODO: This line of code loads data into the 'timeTableAppDataSet137.tblOwnerTotalDtl' table. You can move, or remove it, as needed.
            //this.tblOwnerTotalDtlTableAdapter2.Fill(this.timeTableAppDataSet137.tblOwnerTotalDtl);
            dataGridView1.DataSource = OwnersBI;
            dataGridView2.DataSource = OwnersUC;
            dataGridView3.DataSource = OwnersD;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            foreach (DataGridViewColumn col in dataGridView3.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            filePath = "";
            isSaved = true;

            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            // Long text show karne ke liye
            dataGridView2.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            // Long text show karne ke liye
            dataGridView3.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView3.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


            

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {


            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddOwner", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@institutionName", txtinm.Text);
                    cmd.Parameters.AddWithValue("@teacherName", txttnm.Text);
                    cmd.Parameters.AddWithValue("@studentName", txtsnm.Text);
                    cmd.Parameters.AddWithValue("@teacherDetails", txttdt.Text);
                    cmd.Parameters.AddWithValue("@workerName", txtwnm.Text);
                    cmd.Parameters.AddWithValue("@workerDetails", txtwdl.Text);
                    cmd.Parameters.AddWithValue("@notes", txtnts.Text);




                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumberD = OwnersD.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = OwnersD.NewRow();

                row["SerialNumber"] = serialNumberD;
                row["institutionName"] = txtinm.Text;
                row["teacherName"] = txttnm.Text;
                row["teacherDetails"] = txttdt.Text;
                row["studentName"] = txtsnm.Text;
                row["workerName"] = txtwnm.Text;
                row["workerDetails"] = txtwdl.Text;
                row["notes"] = txtnts.Text;
                OwnersD.Rows.Add(row);

                textclearD();
                isSaved = false;

                MessageBox.Show(
    "Institution record added.",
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

        private void btnupd_Click(object sender, EventArgs e)
        {


            try
            {
                int serialNumberD;

                if (!TryGetSerialNumberD(
                    out serialNumberD))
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
                        "uspUpdOwnBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumberD);
                    cmd.Parameters.AddWithValue("@institutionName", txtinm.Text);
                    cmd.Parameters.AddWithValue("@teacherName", txttnm.Text);
                    cmd.Parameters.AddWithValue("@studentName", txtsnm.Text);
                    cmd.Parameters.AddWithValue("@workerName", txtwnm.Text);
                    cmd.Parameters.AddWithValue("@teacherDetails", txttdt.Text);
                    cmd.Parameters.AddWithValue("@workerDetails", txtwdl.Text);
                    cmd.Parameters.AddWithValue("@notes", txtnts.Text);


                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // --1-----------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in OwnersD.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSND.Text))
                    {
                        row["SerialNumber"] = serialNumberD;
                        row["institutionName"] = txtinm.Text;
                        row["teacherName"] = txttnm.Text;
                        row["teacherDetails"] = txttdt.Text;
                        row["studentName"] = txtsnm.Text;
                        row["workerName"] = txtwnm.Text;
                        row["workerDetails"] = txtwdl.Text;
                        row["notes"] = txtnts.Text;


                        break;
                    }
                }



                isSaved = false;

                MessageBox.Show(
                    "Institution record updated successfully.",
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
textclearD();

        }

        private void btnsvd_Click(object sender, EventArgs e)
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
                        "Record saved.",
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

        private void btndld_Click(object sender, EventArgs e)
        {
            if (!TryGetSerialNumberD(out int serialNumberD))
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
                        "UspDelOwnBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumberD);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // DELETE FROM CURRENT MyTable
                // -------------------------------------------------

                foreach (DataRow row in OwnersD.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumberD)
                    {
                        OwnersD.Rows.Remove(row);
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

                UpdateSerialNumberComboBoxD();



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

            
            textclearD();
            //                this.tblOwnerTableAdapter.Fill(this.timeTableAppDataSet112.tblOwner);

            //            }
            //        }
            //    }
            //}  
        }

        private void btnadt_Click(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddOwnerTD", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;



                    cmd.Parameters.AddWithValue("@institutionName", txtdin.Text);
                    cmd.Parameters.AddWithValue("@location", txtloc.Text);
                    cmd.Parameters.AddWithValue("@totalTeachers", txttte.Text);
                    cmd.Parameters.AddWithValue("@totalStudnts", txttstu.Text);
                    cmd.Parameters.AddWithValue("@totalWorkers", txttwk.Text);
                    cmd.Parameters.AddWithValue("@totalDepartments" , txttdp.Text);
                    cmd.Parameters.AddWithValue("@totalClass" ,txttcl.Text);
                    cmd.Parameters.AddWithValue("@totalCourses", txttcs.Text);
                    cmd.Parameters.AddWithValue("@totalRevenue",  txttrv.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumber = OwnersBI.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = OwnersBI.NewRow();

                row["SerialNumber"] = serialNumber;
                row["institutionName"] = txtdin.Text;
                row["location"] = txtloc.Text;
                row["totalTeachers"] = txttte.Text;
                row["totalStudnts"] = txttstu.Text;
                row["totalWorkers"] = txttwk.Text;
                row["totalDepartments"] = txttdp.Text;
                row["totalClass"] = txttcl.Text;
                row["totalCourses"] = txttcs.Text;
                row["totalRevenue"] = txttrv.Text;
                OwnersBI.Rows.Add(row);

                textclearT();
                isSaved = false;

                MessageBox.Show(
    "Owner's Information Table record added successfully.",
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
            //string cons2 = "uspAddOwnerTD";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;


            //string institutionName = txtdin.Text;
            //string location = txtloc.Text;
            //string totalTeachers = txttte.Text;
            //string totalStudnts = txttstu.Text;
            //string totalWorkers = txttwk.Text;
            //string totalDepartments = txttdp.Text;
            //string totalClass = txttcl.Text;
            //string totalCourses = txttcs.Text;
            //string totalRevenue = txttrv.Text;

            //cmd.Parameters.AddWithValue("InstitutionName", institutionName);
            //cmd.Parameters.AddWithValue("Location", location);
            //cmd.Parameters.AddWithValue("TotalTeachers", totalTeachers);
            //cmd.Parameters.AddWithValue("TotalStudnts", totalStudnts);
            //cmd.Parameters.AddWithValue("TotalWorkers", totalWorkers);
            //cmd.Parameters.AddWithValue("TotalDepartments", totalDepartments);
            //cmd.Parameters.AddWithValue("TotalClass", totalClass);
            //cmd.Parameters.AddWithValue("TotalCourses", totalCourses);
            //cmd.Parameters.AddWithValue("TotalRevenue", totalRevenue);

            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblOwnerTotalDtlTableAdapter.Fill(this.timeTableAppDataSet110.tblOwnerTotalDtl);

            //textclearT();
                }

        private void btnupt_Click(object sender, EventArgs e)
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
                        "uspUpdOwnTDBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumber);
                    cmd.Parameters.AddWithValue("@institutionName",txtdin.Text);
                    cmd.Parameters.AddWithValue("@location", txtloc.Text);
                    cmd.Parameters.AddWithValue("@totalTeachers" ,txttte.Text);
                    cmd.Parameters.AddWithValue("@totalStudnts" ,txttstu.Text);
                    cmd.Parameters.AddWithValue("@totalWorkers",txttwk.Text);
                    cmd.Parameters.AddWithValue("@totalDepartments" ,txttdp.Text);
                    cmd.Parameters.AddWithValue("@totalClass" ,txttcl.Text);
                    cmd.Parameters.AddWithValue("@totalCourses", txttcs.Text);
                    cmd.Parameters.AddWithValue("@totalRevenue", txttrv.Text);


                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // --1-----------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in OwnersBI.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSNT.Text))
                    {
                        row["SerialNumber"] = serialNumber;
                        row["institutionName"] = txtdin.Text;
                        row["location"] = txtloc.Text;
                        row["totalTeachers"]= txttte.Text;
                        row["totalStudnts"] = txttstu.Text;
                        row["totalWorkers"] = txttwk.Text;
                        row["totalDepartments"] = txttdp.Text;
                        row["totalClass"] = txttcl.Text;
                        row["totalCourses"] = txttcs.Text;
                        row["totalRevenue"] = txttrv.Text;



                        break;
                    }
                }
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
            //string cons2 = "uspUpdOwnTDBySN";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;
            //int SerialNumber = Convert.ToInt32(comboBoxSNT.Text);


            //string institutionName = txtdin.Text;
            //string location = txtloc.Text;
            //string totalTeachers = txttte.Text;
            //string totalStudnts = txttstu.Text;
            //string totalWorkers = txttwk.Text;
            //string totalDepartments = txttdp.Text;
            //string totalClass = txttcl.Text;
            //string totalCourses = txttcs.Text;
            //string totalRevenue = txttrv.Text;

            //cmd.Parameters.AddWithValue("InstitutionName", institutionName);
            //cmd.Parameters.AddWithValue("Location", location);
            //cmd.Parameters.AddWithValue("TotalTeachers", totalTeachers);
            //cmd.Parameters.AddWithValue("TotalStudnts", totalStudnts);
            //cmd.Parameters.AddWithValue("TotalWorkers", totalWorkers);
            //cmd.Parameters.AddWithValue("TotalDepartments", totalDepartments);
            //cmd.Parameters.AddWithValue("TotalClass", totalClass);
            //cmd.Parameters.AddWithValue("TotalCourses", totalCourses);
            //cmd.Parameters.AddWithValue("TotalRevenue", totalRevenue);
            //cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblOwnerTotalDtlTableAdapter.Fill(this.timeTableAppDataSet110.tblOwnerTotalDtl);
            textclearT();
        }

        private void btnade_Click(object sender, EventArgs e)
        {

            try
            {
                string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                //string cons2 = ;

                using (SqlConnection Cnn = new SqlConnection(cons))
                using (SqlCommand cmd = new SqlCommand("uspAddOwnerEve", Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                   cmd.Parameters.AddWithValue("@notice", txtntc.Text);
                    cmd.Parameters.AddWithValue("@upcomingEvents", txtuce.Text);
                    cmd.Parameters.AddWithValue("@day", txtday.Text);
                    cmd.Parameters.AddWithValue("@date", txtdte.Text);

                    Cnn.Open();
                    cmd.ExecuteNonQuery();
                }
                int serialNumberE = OwnersUC.Rows.Count + 1;
                // New record ka SerialNumber get karein


                // Sirf abhi add kiya hua record DataGridView mein show hoga
                DataRow row = OwnersUC.NewRow();

                row["SerialNumber"] = serialNumberE;
                row["notice"] = txtntc.Text;
                row["upcomingEvents"] = txtuce.Text;
                row["day"] = txtday.Text;
                row["date"] = txtdte.Text;
                OwnersUC.Rows.Add(row);

                //textclearT();
                isSaved = false;

                MessageBox.Show(
    "Owner's Information Table record added successfully.",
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
            //string cons2 = "uspAddOwnerEve";
            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);

            //cmd.CommandType = CommandType.StoredProcedure;
            //string date = txtdte.Text;
            //string day = txtday.Text;
            //string upcomingEvents = txtuce.Text;
            //string notice = txtntc.Text;

            //cmd.Parameters.AddWithValue("Date", date);
            //cmd.Parameters.AddWithValue("Day", day);
            //cmd.Parameters.AddWithValue("UpcomingEvents", upcomingEvents);
            //cmd.Parameters.AddWithValue("Notice", notice);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //this.tblOwnerEventsTableAdapter.Fill(this.timeTableAppDataSet111.tblOwnerEvents);
            textclearE();
        }

        private void btnupe_Click(object sender, EventArgs e)
        {

            try
            {
                int serialNumberE;

                if (!TryGetSerialNumberUE(
                    out serialNumberE))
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
                        "uspUpdOwnEveBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumberE);
                    cmd.Parameters.AddWithValue("@notice", txtntc.Text);
                    cmd.Parameters.AddWithValue("@upcomingEvents", txtuce.Text);
                    cmd.Parameters.AddWithValue("@day", txtday.Text);
                    cmd.Parameters.AddWithValue("@date", txtdte.Text);


                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // --1-----------------------------------------------
                // UPDATE CURRENT MyTable
                // -------------------------------------------------


                foreach (DataRow row in OwnersUC.Rows)
                {
                    if (Convert.ToInt32(row["SerialNumber"]) ==
                        Convert.ToInt32(comboBoxSNE.Text))
                    {
                        row["SerialNumber"] = serialNumberE;
                        row["notice"] = txtntc.Text;
                        row["upcomingEvents"] = txtuce.Text;
                        row["day"] = txtday.Text;
                        row["date"] = txtdte.Text;


                        break;
                    }
                }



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

            textclearE();        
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
                        "UspDelOwnTDBySN",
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

                foreach (DataRow row in OwnersBI.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumber)
                    {
                        OwnersBI.Rows.Remove(row);
                        break;
                    }
                }

                // -------------------------------------------------
                // UPDATE GRID
                // -------------------------------------------------

                // -------------------------------------------------
                // UPDATE COMBOBOX
                // -------------------------------------------------

                UpdateSerialNumberComboBox();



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


            //if (comboBoxSNT.Text == string.Empty)
            //{
            //    MessageBox.Show("Please check the SerialNumber.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //        string storedProcedure = "UspDelOwnTDBySN";

            //        using (SqlConnection cn = new SqlConnection(connString))
            //        {
            //            using (SqlCommand cmd = new SqlCommand(storedProcedure, cn))
            //            {
            //                cmd.CommandType = CommandType.StoredProcedure;
            //                int SerialNumber = int.Parse(comboBoxSNT.Text);

            //                cn.Open();
            //                cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber);
            //                cmd.ExecuteNonQuery();
            //                cn.Close();
            //                MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                this.tblOwnerTotalDtlTableAdapter.Fill(this.timeTableAppDataSet110.tblOwnerTotalDtl);
            textclearT();


        }

        private void btndle_Click(object sender, EventArgs e)
        {
            if (!TryGetSerialNumberUE(out int serialNumberE))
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
                        "UspDelOwnEveBySN",
                        cn))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@SerialNumber",
                        serialNumberE);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }

                // -------------------------------------------------
                // DELETE FROM CURRENT MyTable
                // -------------------------------------------------

                foreach (DataRow row in OwnersUC.Select())
                {
                    if (Convert.ToInt32(row["SerialNumber"]) == serialNumberE)
                    {
                        OwnersUC.Rows.Remove(row);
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

                UpdateSerialNumberComboBoxE();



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


            //if (comboBoxSNE.Text == string.Empty)
            //{
            //    MessageBox.Show("Please check the SerialNumber.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //        string storedProcedure = "UspDelOwnEveBySN";

            //        using (SqlConnection cn = new SqlConnection(connString))
            //        {
            //            using (SqlCommand cmd = new SqlCommand(storedProcedure, cn))
            //            {
            //                cmd.CommandType = CommandType.StoredProcedure;
            //                int SerialNumber = int.Parse(comboBoxSNE.Text);

            //                cn.Open();
            //                cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber);
            //                cmd.ExecuteNonQuery();
            //                cn.Close();
            //                MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                this.tblOwnerEventsTableAdapter.Fill(this.timeTableAppDataSet111.tblOwnerEvents);
            textclearE();
            //            }
            //        }
            //    }
            //}
        }

        private void btnvmtt_Click(object sender, EventArgs e)
        {
            LifeOfChildren objvob = new LifeOfChildren(this.OwnersBI);
            objvob.ShowDialog();
        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            MyPlannings objpbi = new MyPlannings(OwnersBI);
            objpbi.ShowDialog();
        }

        private void btnvmte_Click(object sender, EventArgs e)
        {
            TravelTimeTable objvoet = new TravelTimeTable(this.OwnersUC);
            objvoet.ShowDialog();
        }

        private void btnpre_Click(object sender, EventArgs e)
        {
            TravelPlanning objpnne = new TravelPlanning(OwnersUC);
            objpnne.ShowDialog();
        }

        private void btnvmtd_Click(object sender, EventArgs e)
        {
            ViewOwnerForm objvoi = new ViewOwnerForm(this.OwnersD);
            objvoi.ShowDialog();
        }

        private void btnprd_Click(object sender, EventArgs e)
        {
            
            PrintOwnerTable objpoi = new PrintOwnerTable(OwnersD);
            objpoi.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Create a new entry in Owner's section?",
                    "Owners New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                OwnersBI.Clear();
                OwnersUC.Clear();
                OwnersD.Clear();
                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = OwnersBI;
                dataGridView2.DataSource = OwnersUC;
                dataGridView3.DataSource = OwnersD;
                // TextBoxes clear
                textclearE();
                textclearD();
                textclearT();

                // Serial Number clear
                comboBoxSNE.DataSource = null;
                comboBoxSNE.Items.Clear();
                comboBoxSNE.Text = "";


                // Serial Number clear
                comboBoxSNT.DataSource = null;
                comboBoxSNT.Items.Clear();
                comboBoxSNT.Text = "";


                // Serial Number clear
                comboBoxSND.DataSource = null;
                comboBoxSND.Items.Clear();
                comboBoxSND.Text = "";

                // New file
                filePath = "";
                isSaved = true;

                MessageBox.Show(
                    "New entry in Owner's section created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void btnmpg_Click(object sender, EventArgs e)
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

        private void MenuItemprc_Click(object sender, EventArgs e)
        {
            DialogResult result =
MessageBox.Show(
"Are you sure you want to create a new Principal Table?",
"Principal New Table",
MessageBoxButtons.YesNo,
MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Principal New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Principle objprc = new Principle();
                objprc.ShowDialog();


            }

        }

        private void MenuItemtea_Click(object sender, EventArgs e)
        {
            DialogResult result =
    MessageBox.Show(
        "Are you sure you want to create a new Class Table?",
        "Class New Table",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                 "Class New table created successfully.",
                 "New",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Information);

                MyClass objmyc = new MyClass();
                objmyc.ShowDialog();

                filePath = "";
                isSaved = true;

            }

        }

        private void MenuItemstu_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to create a new Student Table?",
                    "Student New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Student New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Stu objstu = new Stu();
                objstu.ShowDialog();
                
            }
            
        }

        private void MenuItemown_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Create a new entry in Owner's section?",
                    "Owner's New Table",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Purana data MyTable se remove
                OwnersBI.Clear();
                OwnersUC.Clear();
                OwnersD.Clear();
                // Grid ko dobara MyTable se bind karein
                dataGridView1.DataSource = OwnersBI;
                dataGridView2.DataSource = OwnersUC;
                dataGridView3.DataSource = OwnersD;
                // TextBoxes clear
                textclearE();
                textclearD();
                textclearT();

                // Serial Number clear
                comboBoxSNE.DataSource = null;
                comboBoxSNE.Items.Clear();
                comboBoxSNE.Text = "";


                // Serial Number clear
                comboBoxSNT.DataSource = null;
                comboBoxSNT.Items.Clear();
                comboBoxSNT.Text = "";


                // Serial Number clear
                comboBoxSND.DataSource = null;
                comboBoxSND.Items.Clear();
                comboBoxSND.Text = "";

                // New file
                filePath = "";
                isSaved = true;

                MessageBox.Show(
                    "Owners New table created successfully.",
                    "New",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void prayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pray objpray = new Pray();
            objpray.ShowDialog();
        }

        private void MenuItemfme_Click(object sender, EventArgs e)
        {
            TableForMe objmyt = new TableForMe();
            objmyt.ShowDialog();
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

        private void MenuItemast_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void MenuItemaap_Click(object sender, EventArgs e)
        {
            Principle objprc = new Principle();
            objprc.ShowDialog();
        }

        private void MenuItemfst_Click(object sender, EventArgs e)
        {
            Stu objstu = new Stu();
            objstu.ShowDialog();
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void txtntc_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxSNE_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void btnsve_Click(object sender, EventArgs e)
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
                        "Record saved.",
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

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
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
                        "Record saved.",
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
                    SaveDataGridViewToTETE(
                        filePath);

                    isSaved = true;

                    MessageBox.Show(
                        "Changes saved.",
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
                        "Changes saved.",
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

        private void txtloc_TextChanged(object sender, EventArgs e)
        {

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void txttcs_TextChanged(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog =
                    new OpenFileDialog();

                openFileDialog.Title =
                    "Open Owner's Table File";

                openFileDialog.Filter =
                    "Owner's Table Files (*.tete)|*.tete";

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
                        "Owner's Table file opened successfully.",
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

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void btnts_Click(object sender, EventArgs e)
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