using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Data;
//using System.Drawing;
using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeTable
{
    public partial class TravelTimeTable : IconForm
    {
        private DataTable viewData;
        private DataTable OwnersUC = new DataTable();

        public TravelTimeTable()
        {
            InitializeComponent();
            InitTables();
        }
        public TravelTimeTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }
        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------


            OwnersUC.Columns.Clear();

            OwnersUC.Columns.Add("SerialNumber", typeof(int));
            OwnersUC.Columns.Add("date");
            OwnersUC.Columns.Add("day");
            OwnersUC.Columns.Add("upcomingEvents");
            OwnersUC.Columns.Add("notice");

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnmp_Click(object sender, EventArgs e)
        {
            Map objmp = new Map();
            objmp.ShowDialog();
        }

        private void btntrv_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void btnpln_Click(object sender, EventArgs e)
        {
            TravelPlanning objtrvpl = new TravelPlanning();
            objtrvpl.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btntrv_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            TravelPlanning objtrvpl = new TravelPlanning();
            objtrvpl.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objf2 = new Form2();
            objf2.ShowDialog();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ForMe objfme = new ForMe();
            objfme.ShowDialog();
        }

        private void myClassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
            //    //ForMe objfrm = new ForMe();
            //    //objfrm.ShowDialog();

        }

        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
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


            //private void empToolStripMenuItem_Click(object sender, EventArgs e)
            //{
            //    //Staff objstf = new Staff();
            //    //objstf.ShowDialog();

            //}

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

        private void horilo_Click(object sender, EventArgs e)
        {
            //TravelTimeTableHelp objttth = new TravelTimeTableHelp();
            //objttth.ShowDialog();
        }

        private void vertlo_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhota = new HelpOfTheApp();
            objhota.ShowDialog();
        }

        private DataTable GetGridDataTable()
        {
            // Case 1: grid ka DataSource seedha DataTable hai (viewData wala case)
            if (dataGridView1.DataSource is DataTable dt)
                return dt;

            // Case 2: DataSource BindingSource hai (TableAdapter wala case)
            if (dataGridView1.DataSource is BindingSource bs)
            {
                if (bs.DataSource is DataTable dt2)
                    return dt2;

                if (bs.List is DataView dv)
                    return dv.ToTable();
            }

            // Case 3: fallback - grid ki rows se manually table banao
            DataTable result = new DataTable();
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (col.Visible)
                    result.Columns.Add(col.Name, typeof(string));
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                DataRow newRow = result.NewRow();
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.Visible)
                        newRow[col.Name] = row.Cells[col.Index].Value?.ToString() ?? "";
                }
                result.Rows.Add(newRow);
            }
            return result;
        }

        private void TravelTimeTable_Load(object sender, EventArgs e)
        {

        }

        private void TravelTimeTable_Load_1(object sender, EventArgs e)
        {
            
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            if (viewData != null)
            {
                dataGridView1.DataSource = viewData; // ya jo bhi grid ka naam hai is form mein
            }
            else
            {
                this.tblOwnerEventsTableAdapter.Fill(this.timeTableAppDataSet116.tblOwnerEvents);
            }
            //this.reportViewer1.RefreshReport();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pibprt_Click(object sender, EventArgs e)
        {
            DataTable dtPrint = GetGridDataTable();
            TravelPlanning objpnne = new TravelPlanning(dtPrint);
            objpnne.ShowDialog();
        }
    }
}
