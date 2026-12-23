//using Microsoft.Reporting.WinForms;
//using Microsoft.ReportingServices.Diagnostics.Internal;
//using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
//using System.Configuration;
using System.Data;
//using System.Data.SqlClient;
using System.Drawing;
//using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Xml.Linq;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TimeTable
{
    public partial class ForMe : IconForm
    {
        private string filePath = "";
        private bool isSaved = true;

        private DataTable reportData;
        private DataTable Students = new DataTable();


        //string connectionstring = "Data Source=DESKTOP-A632KPM\\SQLEXPRESS;Initial Catalog=TimeTableApp;Integrated Security=True";
        public ForMe()
        {
            InitializeComponent();
        }

        public ForMe(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        //DataTable table = new DataTable();
        //DataTable table2 = new DataTable();
        private void textclear()
        {
            //txtTme.Clear();
            //txtMon.Clear();
            //txttue.Clear();
            //txtwed.Clear();
            //txtthu.Clear();
            //txtfri.Clear();
            //txtsat.Clear();
            //txtsun.Clear();
            //txtafh.Clear();
            //txtspc.Clear();
            //txtvod.Clear();
            //txtnts.Clear();
            //txtTme.Focus();
        }

        int currentRow = 0;
        private void ForMe_Load(object sender, EventArgs e)
        {

            //this.tblForMeTableAdapter.Fill(this.MyTimeTablesData.tblForMe);
           


        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //if (e.RowIndex >= 0)
            //{
            //    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            //    txtTme.Text = row.Cells["Time"].Value.ToString();
            //    txtMon.Text = row.Cells["Monday"].Value.ToString();
            //    txtTue.Text = row.Cells["Tuesday"].Value.ToString();
            //    txtWed.Text = row.Cells["Wednesday"].Value.ToString();
            //    txtThu.Text = row.Cells["Thursday"].Value.ToString();
            //    txtFri.Text = row.Cells["Friday"].Value.ToString();
            //    txtSat.Text = row.Cells["Saturday"].Value.ToString();
            //    txtSun.Text = row.Cells["Sunday"].Value.ToString();
            //    txtspc.Text = row.Cells["Special Day"].Value.ToString();
            //    txtafh.Text = row.Cells["A day away from home"].Value.ToString();
            //    txtvod.Text = row.Cells["Do not do this"].Value.ToString();
            //    txtnts.Text = row.Cells["Notes"].Value.ToString();
            //    //txttod.Text = row.Cells["Target of The Day"].Value.ToString();
            //txttow.Text = row.Cells["Target of The Week"].Value.ToString();
            //txttom.Text = row.Cells["Target of The Month"].Value.ToString();
            //txttoy.Text = row.Cells["Target of The Year"].Value.ToString();
        }


        private void btnadd_Click(object sender, EventArgs e)
        {
            //dataGridView1.Rows.Add(txtTme.Text, txtMon.Text, txttue.Text, txtwed.Text, txtthu.Text, txtfri.Text, txtsat.Text, txtsun.Text, txtafh.Text, txtspc.Text, txtvod.Text, txtnts.Text);
            //dataGridView1.DataSource = table;
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objf2 = new Form2();
            objf2.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            ForMe objform = new ForMe();
            objform.ShowDialog();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ForMe objform = new ForMe();
            objform.ShowDialog();

        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
            //ForMe objfrm = new ForMe();
            //objfrm.ShowDialog();
            //}
        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Travel objtrv = new Travel();
            objtrv.ShowDialog();

        }

        private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Childrens objcdn = new Childrens();
            objcdn.ShowDialog();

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
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txttod_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd2_Click(object sender, EventArgs e)
        {


        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnpol_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();

        }

        private void txtWed_TextChanged(object sender, EventArgs e)
        {

        }

        private void timeTablesToolStripMenuItem_Click(object sender, EventArgs e)
        {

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

        private void howToUseMainPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhota = new HelpOfTheApp();
            objhota.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void btntt_Click(object sender, EventArgs e)
        {
            //MyTimeTables objmtt = new MyTimeTables();
            //objmtt.ShowDialog();
        }

        private void howToUseThisPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpMyThisPage objhmtp = new HelpMyThisPage();
            objhmtp.ShowDialog();
        }

        private void txttoy_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void paneltod_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LawnGreen_Click(object sender, EventArgs e)
        {
            //TextBox txt = new TextBox();

            //txt.Multiline = true;
            //txt.Size = new Size(250, 50);
            ////txt.Location = new Point(10, day);

            //paneltod.Controls.Add(txt);

            //day += 60;
        }

        private void btnmortw_Click(object sender, EventArgs e)
        {
            //TextBox txt = new TextBox();

            //txt.Multiline = true;
            //txt.Size = new Size(250, 50);
            ////txt.Location = new Point(10, week);

            //paneltow.Controls.Add(txt);

            //week += 60;
        }

        private void btnmortm_Click(object sender, EventArgs e)
        {
            //TextBox txt = new TextBox();

            //txt.Multiline = true;
            //txt.Size = new Size(250, 50);
            ////            txt.Location = new Point(10, monthY);

            //paneltom.Controls.Add(txt);

            //month += 60;
        }

        private void btnmorty_Click(object sender, EventArgs e)
        {
            //TextBox txt = new TextBox();

            //txt.Multiline = true;
            //txt.Size = new Size(250, 50);
            ////txt.Location = new Point(10, yearY);

            //paneltoy.Controls.Add(txt);

            //year += 60;
        }

        private void btnmornt_Click(object sender, EventArgs e)
        {
            //TextBox txt = new TextBox();

            //txt.Multiline = true;
            //txt.Size = new Size(250, 50);
            ////txt.Location = new Point(10, notes);

            //panelntst.Controls.Add(txt);

            //notes += 60;
        }

        private void paneltoy_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnaddt_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //dataGridView2.Rows.Add(txttod.Text, txttow.Text, txttom.Text, txttoy.Text, txttnts.Text);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ForMe_Load_1(object sender, EventArgs e)
        {
            
            // TODO: This line of code loads data into the 'timeTableAppDataSet90.tblStudents' table. You can move, or remove it, as needed.
            
            filePath = "";
            isSaved = true;

            if (reportData != null)
            {
                const string ds1 = "StudentDataSet";
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("StudentDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {
                this.tblStudentsTableAdapter.Fill(this.timeTableAppDataSet90.tblStudents);

                this.reportViewer1.RefreshReport();
                //this.reportViewer1.RefreshReport();
                // purana fallback: SQL se fill (agar zaroorat ho)
            }


        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
//      
    }

        private void MenuItemnew_Click(object sender, EventArgs e)
        {
            ForMe objfme = new ForMe();
            objfme.ShowDialog();
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuItemtrv_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv .ShowDialog();
        }

        private void MenuItemrlt_Click(object sender, EventArgs e)
        {
           Relatives objrlt = new Relatives();
            objrlt .ShowDialog();
        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr .ShowDialog();
        }

        private void MenuItemshp_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp .ShowDialog();
        }

        private void MenuItempry_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry .ShowDialog();
        }

        private void MenuItembus_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus .ShowDialog();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc .ShowDialog();
        }

        private void howToUseThisPageToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            HelpMyThisPage objhmtp = new HelpMyThisPage();
            objhmtp.ShowDialog();
        }

        private void howToUseMainPageToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            HelpOfTheApp objhoa = new HelpOfTheApp();
            objhoa .ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {
            //dataGridView1.Rows[currentRow].Cells["id"].Value = txtTme.Text;
            //dataGridView1.Rows[currentRow].Cells["tme"].Value = txtTme.Text;
            //dataGridView1.Rows[currentRow].Cells["mon"].Value = txtMon.Text;
            //dataGridView1.Rows[currentRow].Cells["tue"].Value = txttue.Text;
            //dataGridView1.Rows[currentRow].Cells["wed"].Value = txtwed.Text;
            //dataGridView1.Rows[currentRow].Cells["thu"].Value = txtthu.Text;
            //dataGridView1.Rows[currentRow].Cells["fri"].Value = txtfri.Text;
            //dataGridView1.Rows[currentRow].Cells["sat"].Value = txtsat.Text;
            //dataGridView1.Rows[currentRow].Cells["sun"].Value = txtsun.Text;
            //dataGridView1.Rows[currentRow].Cells["vod"].Value = txtvod.Text;
            //dataGridView1.Rows[currentRow].Cells["dafh"].Value = txtafh.Text;
            //dataGridView1.Rows[currentRow].Cells["spcd"].Value = txtspc.Text;
            //dataGridView1.Rows[currentRow].Cells["nts"].Value = txtnts.Text;
            //currentRow++;


            ////MessageBox.Show("ok ");
            //string cn = ConfigurationManager.ConnectionStrings["TimeTable.Properties.Settings.testConnectionString"].ConnectionString;
            //string cnf = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

            //string sp = "uspAddMyNew";

            //SqlConnection Cnn = new SqlConnection(cnf);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //string id = txtid.Text;
            //string time = txtTme.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string dayawayfromhome = txtafh.Text;
            //string specialday = txtspc.Text;
            //string dontdothis = txtvod.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("id", id);
            //cmd.Parameters.AddWithValue("time", time);
            //cmd.Parameters.AddWithValue("monday", monday);
            //cmd.Parameters.AddWithValue("tuesday", tuesday);
            //cmd.Parameters.AddWithValue("wednesday", wednesday);
            //cmd.Parameters.AddWithValue("thursday", thursday);
            //cmd.Parameters.AddWithValue("friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("sunday", sunday);
            //cmd.Parameters.AddWithValue("dayawayfromhome", dayawayfromhome);
            //cmd.Parameters.AddWithValue("specialday", specialday);
            //cmd.Parameters.AddWithValue("dontdothis", dontdothis);
            //cmd.Parameters.AddWithValue("notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            //this.tblMyTableTableAdapter1.Fill(this.timeTableAppDataSet6.tblMyTable);
        }

        private void txtnts_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTme_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMon_TextChanged(object sender, EventArgs e)
        {

        }
        //private MyTimeTables objmtt;
        private void btntt_Click_1(object sender, EventArgs e)
        {
            //MyTimeTables objmtt = new MyTimeTables();

            ////MyTimeTables objmtt = new MyTimeTables();
            //objmtt.ShowDialog();
            //if (objmtt == null || objmtt.IsDisposed)
            //{
            //    objmtt = new MyTimeTables();
            //}

            //objmtt.Show();
            //this.Hide();
        }

        private void btnpol_Click_1(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnbck_Click_1(object sender, EventArgs e)
        {
            //btnbck.AutoSize = false;
            //Form2 objfrm2 = new Form2();
            //objfrm2.ShowDialog();
            //btnbck.Text = "Main Page";
        }

        private void btnt_Click(object sender, EventArgs e)
        {
            MyTargets objmyt = new MyTargets();
            objmyt.ShowDialog();
        }

        private void btnvmtt_Click(object sender, EventArgs e)
        {
            //  string connectionString = "Data Source=DESKTOP-A632KPM\\SQLEXPRESS;Initial Catalog=TimeTableApp;Integrated Security=True";

            //// SQL query to insert record
            //string query = "select * from tblMyTable";

            //SqlConnection connection = new SqlConnection(connectionString);
            //SqlCommand command = new SqlCommand(query, connection);
            //// Open the connection
            //connection.Open();


            //SqlDataAdapter adapter = new SqlDataAdapter(command);

            //DataTable dt = new DataTable();
            //adapter.Fill(dt);

            ////Bind the data table straight to a DataGridView control
            ////dataGridView1.DataSource = dt;

            ////Execute Query
            //command.ExecuteNonQuery();

            ////Close Connection
            //connection.Close();


            //string connectionString = "Data Source=DESKTOP-A632KPM\\SQLEXPRESS;Initial Catalog=TimeTableApp;Integrated Security=True;Encrypt=False";

            //string query = "SELECT * FROM tblForMe";

            //using (SqlConnection cnn = new SqlConnection(connectionString))
            //{
            //    cnn.Open();

            //    SqlDataAdapter adapter = new SqlDataAdapter(query, cnn);
            //    DataTable dt = new DataTable();
            //    adapter.Fill(dt);

            //    //for (int i = 0; i < dt.Rows.Count && i < dataGridView1.Rows.Count; i++)
                //{
                //    dataGridView1.Rows[i].Cells["tme"].Value = dt.Rows[i]["Time"];
                //    dataGridView1.Rows[i].Cells["Mon"].Value = dt.Rows[i]["Monday"];
                //    dataGridView1.Rows[i].Cells["tue"].Value = dt.Rows[i]["Tuesday"];
                //    dataGridView1.Rows[i].Cells["wed"].Value = dt.Rows[i]["Wednesday"];
                //    dataGridView1.Rows[i].Cells["thu"].Value = dt.Rows[i]["Thursday"];
                //    dataGridView1.Rows[i].Cells["fri"].Value = dt.Rows[i]["Friday"];
                //    dataGridView1.Rows[i].Cells["sat"].Value = dt.Rows[i]["Saturday"];
                //    dataGridView1.Rows[i].Cells["sun"].Value = dt.Rows[i]["Sunday"];
                //    dataGridView1.Rows[i].Cells["dafh"].Value = dt.Rows[i]["AwayFromHome"];
                //    dataGridView1.Rows[i].Cells["spcd"].Value = dt.Rows[i]["SpecialDay"];
                //    dataGridView1.Rows[i].Cells["vod"].Value = dt.Rows[i]["DontThis"];
                //    dataGridView1.Rows[i].Cells["nts"].Value = dt.Rows[i]["Notes"];
                //}
            
        }

                //MyTable objmyt = new MyTable();
                //objmyt.ShowDialog();
            

        private void btnsvt_Click(object sender, EventArgs e)
        {
            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //string cons2 = "uspAddNew";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //string id = txtid.Text;
            //string time = txtTme.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string awayfromhome = txtafh.Text;
            //string specialday = txtspc.Text;
            //string dontthis = txtvod.Text;
            //string notes = txtnts.Text;

            ////cmd.Parameters.AddWithValue("id", id);
            //cmd.Parameters.AddWithValue("time", time);
            //cmd.Parameters.AddWithValue("monday", monday);
            //cmd.Parameters.AddWithValue("tuesday", tuesday);
            //cmd.Parameters.AddWithValue("wednesday", wednesday);
            //cmd.Parameters.AddWithValue("thursday", thursday);
            //cmd.Parameters.AddWithValue("friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("sunday", sunday);
            //cmd.Parameters.AddWithValue("awayfromhome", awayfromhome);
            //cmd.Parameters.AddWithValue("specialday", specialday);
            //cmd.Parameters.AddWithValue("dontthis", dontthis);
            //cmd.Parameters.AddWithValue("notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            ////this.tblForMeTableAdapter.Fill(this.timeTableAppDataSet.tblForMe);
        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            ForMe objfme = new ForMe();
            objfme.ShowDialog();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnsv_Click(object sender, EventArgs e)
        {
            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //string cons2 = "uspAddNew";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;


            //string time = txtTme.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string awayfromhome = txtafh.Text;
            //string specialday = txtspc.Text;
            //string dontthis = txtvod.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("time", time);
            //cmd.Parameters.AddWithValue("monday", monday);
            //cmd.Parameters.AddWithValue("tuesday", tuesday);
            //cmd.Parameters.AddWithValue("wednesday", wednesday);
            //cmd.Parameters.AddWithValue("thursday", thursday);
            //cmd.Parameters.AddWithValue("friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("sunday", sunday);
            //cmd.Parameters.AddWithValue("awayfromhome", awayfromhome);
            //cmd.Parameters.AddWithValue("specialday", specialday);
            //cmd.Parameters.AddWithValue("dontthis", dontthis);
            //cmd.Parameters.AddWithValue("notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();
            
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtspc_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;


            //string sp = "uspDelByID";

            ////SqlConnection Cnn = new SqlConnection(cons);
            ////SqlCommand cmd = new SqlCommand(sp, Cnn);
            ////cmd.CommandType = CommandType.StoredProcedure;
            ////int id = Convert.ToInt32(comboBoxID.Text);
            ////cmd.Parameters.AddWithValue("id", id);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();

            //this.tblForMeTableAdapter.Fill(this.timeTableAppDataSet.tblForMe);

        }

        private void btnupd_Click(object sender, EventArgs e)
        {
            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;


            //string sp = "uspUpdateById";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(sp, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;

            //int id = Convert.ToInt32(comboBoxID.Text);
            //string time = txtTme.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string awayfromhome = txtafh.Text;
            //string specialday = txtspc.Text;
            //string dontthis = txtvod.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("id", id);

            //cmd.Parameters.AddWithValue("time", time);
            //cmd.Parameters.AddWithValue("monday", monday);
            //cmd.Parameters.AddWithValue("tuesday", tuesday);
            //cmd.Parameters.AddWithValue("wednesday", wednesday);
            //cmd.Parameters.AddWithValue("thursday", thursday);
            //cmd.Parameters.AddWithValue("friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("sunday", sunday);
            //cmd.Parameters.AddWithValue("awayfromhome", awayfromhome);
            //cmd.Parameters.AddWithValue("specialday", specialday);
            //cmd.Parameters.AddWithValue("dontthis", dontthis);
            //cmd.Parameters.AddWithValue("notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();

            //this.tblForMeTableAdapter.Fill(this.timeTableAppDataSet.tblForMe);

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnprt_Click(object sender, EventArgs e)
        {
            //MyTimeTables objmtt = new MyTimeTables();
            //objmtt.ShowDialog();
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            //string cons2 = "uspAddNew";

            //SqlConnection Cnn = new SqlConnection(cons);
            //SqlCommand cmd = new SqlCommand(cons2, Cnn);
            //cmd.CommandType = CommandType.StoredProcedure;


            //string time = txtTme.Text;
            //string monday = txtMon.Text;
            //string tuesday = txttue.Text;
            //string wednesday = txtwed.Text;
            //string thursday = txtthu.Text;
            //string friday = txtfri.Text;
            //string saturday = txtsat.Text;
            //string sunday = txtsun.Text;
            //string awayfromhome = txtafh.Text;
            //string specialday = txtspc.Text;
            //string dontthis = txtvod.Text;
            //string notes = txtnts.Text;

            //cmd.Parameters.AddWithValue("time", time);
            //cmd.Parameters.AddWithValue("monday", monday);
            //cmd.Parameters.AddWithValue("tuesday", tuesday);
            //cmd.Parameters.AddWithValue("wednesday", wednesday);
            //cmd.Parameters.AddWithValue("thursday", thursday);
            //cmd.Parameters.AddWithValue("friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("sunday", sunday);
            //cmd.Parameters.AddWithValue("awayfromhome", awayfromhome);
            //cmd.Parameters.AddWithValue("specialday", specialday);
            //cmd.Parameters.AddWithValue("dontthis", dontthis);
            //cmd.Parameters.AddWithValue("notes", notes);
            //Cnn.Open();
            //cmd.ExecuteNonQuery();
            //Cnn.Close();
            //textclear();

        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btncls_Click_2(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
