using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace TimeTable
{
    public partial class Relatives : Form
    {
        public Relatives()
        {
            InitializeComponent();
        }
        //DataTable table = new DataTable();
        //public enum Type
        //{
        //    //Brother = Brother,



        //}
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtafh_TextChanged(object sender, EventArgs e)
        {

        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void btnpol_Click(object sender, EventArgs e)
        {

        }

        private void Relatives_Load(object sender, EventArgs e)
        {

        }

        private void btntt_Click(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            //dataGridView1.Rows.Add(txttme.Text, txtmon.Text, txttue.Text, txtwed.Text, txtthu.Text, txtfri.Text, txtsat.Text, txtsun.Text, txtafh.Text, txtspcd.Text, txtmsg.Text);
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.Show();
        }

        private void btnmnpg_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2 = new Form2();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.Show();
        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ForMe objfme = new ForMe();
            objfme.Show();
        }

        private void MenuItemtrv_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();

        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdn = new Childrens();
            objcdn.ShowDialog();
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
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RelativesTimeTable objrtt   = new RelativesTimeTable();
            objrtt.ShowDialog();
        }

        private void Relatives_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'timeTableAppDataSet41.tblRelativesAndInfo' table. You can move, or remove it, as needed.
            this.tblRelativesAndInfoTableAdapter1.Fill(this.timeTableAppDataSet41.tblRelativesAndInfo);
            // TODO: This line of code loads data into the 'timeTableAppDataSet41.tblRelativesAndInfo' table. You can move, or remove it, as needed.
            this.tblRelativesAndInfoTableAdapter1.Fill(this.timeTableAppDataSet41.tblRelativesAndInfo);
            // TODO: This line of code loads data into the 'timeTableAppDataSet40.tblRelativesAndInfo' table. You can move, or remove it, as needed.
            this.tblRelativesAndInfoTableAdapter.Fill(this.timeTableAppDataSet40.tblRelativesAndInfo);
            // TODO: This line of code loads data into the 'timeTableAppDataSet39.tblRelatives' table. You can move, or remove it, as needed.
            this.tblRelativesTableAdapter.Fill(this.timeTableAppDataSet39.tblRelatives);
            // TODO: This line of code loads data into the 'timeTableAppDataSet38.tblRelativesInfo' table. You can move, or remove it, as needed.
            this.tblRelativesInfoTableAdapter1.Fill(this.timeTableAppDataSet38.tblRelativesInfo);
            // TODO: This line of code loads data into the 'timeTableAppDataSet39.tblRelativesInfo' table. You can move, or remove it, as needed.
            //this.tblRelativesInfoTableAdapter2.Fill(this.timeTableAppDataSet39.tblRelativesInfo);
            // TODO: This line of code loads data into the 'timeTableAppDataSet38.tblRelativesInfo' table. You can move, or remove it, as needed.
            this.tblRelativesInfoTableAdapter1.Fill(this.timeTableAppDataSet38.tblRelativesInfo);
            // TODO: This line of code loads data into the 'timeTableAppDataSet37.tblRelativesInfo' table. You can move, or remove it, as needed.
            //this.tblRelativesInfoTableAdapter.Fill(this.timeTableAppDataSet37.tblRelativesInfo);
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

            // Long text show karne ke liye
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            //for (int i = 0; i < 96; i++)
            //{
            //    dataGridView1.Rows.Add();
            //}

        }

        private void btnadd_Click_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //dataGridView1.Rows.Add(txttme.Text, txtmon.Text, txttue.Text, txtwed.Text, txtthu.Text, txtfri.Text, txtsat.Text, txtsun.Text, txtafh.Text, txtspcd.Text, txtmsg.Text);

        }

        private void howToUsethisPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpRelativesPage objhrp = new HelpRelativesPage();
            objhrp.ShowDialog();
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            if (comboBoxSN.Text == string.Empty)
            {
                MessageBox.Show("Please check the SerialNumber.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string connString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                    string storedProcedure = "UspDelByMyId";

                    using (SqlConnection cn = new SqlConnection(connString))
                    {
                        using (SqlCommand cmd = new SqlCommand(storedProcedure, cn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            int SerialNumber = int.Parse(comboBoxSN.Text);

                            cn.Open();
                            cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber);
                            cmd.ExecuteNonQuery();
                            cn.Close();
                            MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //this.tblMyTableTableAdapter.Fill(this.timeTableAppDataSet3.tblMyTable);
                            //this.tblForMeTableAdapter.Fill(this.timeTableAppDataSet.tblForMe);
                        }
                    }
                }
            }

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            string cons2 = "uspAddRelInfo";
            SqlConnection Cnn = new SqlConnection(cons);
            SqlCommand cmd = new SqlCommand(cons2, Cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            // Get selected RadioButton value
            string relation = "";

            if (rdbbos.Checked)
                relation = rdbbos.Text;
            else if (rdbfrd.Checked)
                relation = rdbfrd.Text;
            //else if (rdbrel.Checked)
            //    relation = rdbrel.Text;
            else if (rdbbfd.Checked)
                relation = rdbbfd.Text;

            //// Send value to SQL
            cmd.Parameters.AddWithValue("@Relation", relation);

            string Name = txtname.Text;
            string Relation = txtrel.Text;
            string Goal = txtgol.Text;
            //string BrotherSister = rdbbos.Text;
            //string Friend = rdbfrd.Text;
            //string Relatives = rdbrel.Text;
            //string BestFriend = rdbbfd.Text;
            ////string sunday = txtsun.Text;
            ////string dayawayfromhome = txtdafh.Text;
            ////string specialday = txtspcd.Text;
            ////string dontdothis = txtvod.Text;
            ////string notes = txtnts.Text;
            cmd.Parameters.AddWithValue("Name", Name);
            cmd.Parameters.AddWithValue("Relation", Relation);
            cmd.Parameters.AddWithValue("Goal", Goal);
            //cmd.Parameters.AddWithValue("BrotherSister", BrotherSister);
            //cmd.Parameters.AddWithValue("Friend", Friend);
            //cmd.Parameters.AddWithValue("Relatives", Relatives);
            //cmd.Parameters.AddWithValue("BestFriend", BestFriend);
            ////cmd.Parameters.AddWithValue("Sunday", sunday);
            //////cmd.Parameters.AddWithValue("DayAwayFromHome", dayawayfromhome);
            //////cmd.Parameters.AddWithValue("SpecialDay", specialday);
            //////cmd.Parameters.AddWithValue("DontDoThis", dontdothis);
            //////cmd.Parameters.AddWithValue("Notes", notes);

            Cnn.Open();
            cmd.ExecuteNonQuery();
            Cnn.Close();
            //this.tblRelativesInfoTableAdapter.Fill(this.timeTableAppDataSet37.tblRelativesInfo);
        }

        private void btnvmtt_Click(object sender, EventArgs e)
        {

        }

        private void btnprt_Click(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtmon_TextChanged(object sender, EventArgs e)
        {

        }

        private void timeTablesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void MenuItempry_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void mySelfToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            TableForMe objtfm = new TableForMe();
            objtfm.ShowDialog();
        }

        private void newToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void MenuItemext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuItemtrv_Click_1(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void MenuItemcdr_Click_1(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void MenuItemshp_Click_1(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void MenuItembus_Click_1(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void MenuItemmyc_Click_1(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void MenuItempfl_Click_1(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtmsg_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsv_Click(object sender, EventArgs e)
        {

        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {

        }

        private void panel13_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void rdbbos_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbfrd_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbbfd_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnaddi_Click(object sender, EventArgs e)
        {
            string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            string cons2 = "uspAddRelInfo";
            SqlConnection Cnn = new SqlConnection(cons);
            SqlCommand cmd = new SqlCommand(cons2, Cnn);
            cmd.CommandType = CommandType.StoredProcedure;
            // Get selected RadioButton value
            string relation = "";

            if (rdbbos.Checked)
                relation = rdbbos.Text;
            else if (rdbfrd.Checked)
                relation = rdbfrd.Text;
            //else if (rdbrel.Checked)
            //    relation = rdbrel.Text;
            else if (rdbbfd.Checked)
                relation = rdbbfd.Text;

            // Send value to SQL
            cmd.Parameters.AddWithValue("@Relation", relation);

            string Name = txtname.Text;
            string Relationship = txtrel.Text;
            string Goal = txtgol.Text;
            string Brother_Sister = rdbbos.Text;
            string Friend = rdbfrd.Text;
            //string Relatives = rdbrel.Text;
            string BestFriend = rdbbfd.Text;
            ////string sunday = txtsun.Text;
            ////string dayawayfromhome = txtdafh.Text;
            ////string specialday = txtspcd.Text;
            ////string dontdothis = txtvod.Text;
            ////string notes = txtnts.Text;
            cmd.Parameters.AddWithValue("Name", Name);
            cmd.Parameters.AddWithValue("Relationship", Relationship);
            cmd.Parameters.AddWithValue("Goal", Goal);
            cmd.Parameters.AddWithValue("Brother_Sister", Brother_Sister);
            cmd.Parameters.AddWithValue("Friend", Friend);
            //cmd.Parameters.AddWithValue("Relatives", Relatives);
            cmd.Parameters.AddWithValue("BestFriend", BestFriend);
            ////cmd.Parameters.AddWithValue("Sunday", sunday);
            ////cmd.Parameters.AddWithValue("DayAwayFromHome", dayawayfromhome);
            ////cmd.Parameters.AddWithValue("SpecialDay", specialday);
            ////cmd.Parameters.AddWithValue("DontDoThis", dontdothis);
            ////cmd.Parameters.AddWithValue("Notes", notes);


            Cnn.Open();
            cmd.ExecuteNonQuery();
            Cnn.Close();
            this.tblRelativesAndInfoTableAdapter1.Fill(this.timeTableAppDataSet41.tblRelativesAndInfo);
        }

        private void groupBoxrli_Enter(object sender, EventArgs e)
        {

        }

        private void btnupd_Click(object sender, EventArgs e)
        {
            string cons = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            string sp = "uspUpdByMyId";

            SqlConnection Cnn = new SqlConnection(cons);
            SqlCommand cmd = new SqlCommand(sp, Cnn);
            cmd.CommandType = CommandType.StoredProcedure;

            int SerialNumber = Convert.ToInt32(comboBoxSN.Text);
            string time = txttme.Text;
            string monday = txtmon.Text;
            string tuesday = txttue.Text;
            string wednesday = txtwed.Text;
            string thursday = txtthu.Text;
            string friday = txtfri.Text;
            string saturday = txtsat.Text;
            string sunday = txtsun.Text;
            //string dayawayfromhome = txtdafh.Text;
            //string specialday = txtspcd.Text;
            //string dontdothis = txtvod.Text;
            //string notes = txtnts.Text;

            cmd.Parameters.AddWithValue("SerialNumber", SerialNumber);

            cmd.Parameters.AddWithValue("time", time);
            cmd.Parameters.AddWithValue("monday", monday);
            cmd.Parameters.AddWithValue("tuesday", tuesday);
            cmd.Parameters.AddWithValue("wednesday", wednesday);
            //cmd.Parameters.AddWithValue("thursday", thursday);
            //cmd.Parameters.AddWithValue("friday", friday);
            //cmd.Parameters.AddWithValue("Saturday", saturday);
            //cmd.Parameters.AddWithValue("sunday", sunday);
            //cmd.Parameters.AddWithValue("dayawayfromhome", dayawayfromhome);
            //cmd.Parameters.AddWithValue("specialday", specialday);
            //cmd.Parameters.AddWithValue("dontdothis", dontdothis);
            //cmd.Parameters.AddWithValue("notes", notes);
            Cnn.Open();
            cmd.ExecuteNonQuery();
            Cnn.Close();

        }
    }
}
