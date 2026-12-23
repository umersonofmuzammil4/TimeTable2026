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
    public partial class PlanningForPrays : IconForm
    {
        private DataTable PrcCls = new DataTable();
        private DataTable viewData;

        public PlanningForPrays()
        {
            InitializeComponent();
            InitTables();
        }
        public PlanningForPrays(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }

        private void InitTables()
        {
            PrcCls.Columns.Clear();
            PrcCls.Columns.Add("SerialNumberA", typeof(int));
            PrcCls.Columns.Add("date");
            PrcCls.Columns.Add("period");
            PrcCls.Columns.Add("monday");
            PrcCls.Columns.Add("tuesday");
            PrcCls.Columns.Add("Wednesday");
            PrcCls.Columns.Add("Thursday");
            PrcCls.Columns.Add("Friday");
            PrcCls.Columns.Add("Saturday");
            PrcCls.Columns.Add("Sunday");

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

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();

        }

        //private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        //{

        //}

        //private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        //{

        //}

        //private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
        //{

        //}

        //private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
        //{



        //}

        //private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        //{

        //}

        //private void empToolStripMenuItem_Click(object sender, EventArgs e)
        //{

        //}

        //private void planningForLifeToolStripMenuItem_Click(object sender, EventArgs e)
        //{

        //    Planning_For_LIfe objpfl = new Planning_For_LIfe();
        //    objpfl.ShowDialog();
        //}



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

        private void btntt_Click(object sender, EventArgs e)
        {
            PrayTimeTables objptt = new PrayTimeTables();
            objptt.ShowDialog();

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

        private void tableLayoutPanel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBoxprt_Enter(object sender, EventArgs e)
        {

        }

        private void PlanningForPrays_Load(object sender, EventArgs e)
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
                this.tblPrincipleTableAdapter1.Fill(this.timeTableAppDataSet134.tblPrinciple);
                // TODO: This line of code loads data into the 'timeTableAppDataSet82.tblPrinciple' table. You can move, or remove it, as needed.
                this.tblPrincipleTableAdapter.Fill(this.timeTableAppDataSet82.tblPrinciple);
            }



        }

        private void pibprt_Click(object sender, EventArgs e)
        {
            DataTable dtPrint = GetGridDataTable();
            TimeTablesClass objpct = new TimeTablesClass(dtPrint);
            objpct.ShowDialog();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
