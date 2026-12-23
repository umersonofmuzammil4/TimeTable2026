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
    public partial class LifeOfChildren : IconForm
    {
        private DataTable viewData;
        private DataTable OwnersBI = new DataTable();

        public LifeOfChildren()
        {
            InitializeComponent();
            InitTables();
        }

        public LifeOfChildren(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }
        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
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

        private void LifeOfChildren_Load(object sender, EventArgs e)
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
                this.tblOwnerTotalDtlTableAdapter.Fill(this.timeTableAppDataSet113.tblOwnerTotalDtl);
            }


            

        }

        private void btncls_Click(object sender, EventArgs e)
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


            MyPlannings objpbi = new MyPlannings(dtPrint);
                objpbi.ShowDialog();
        }
    }
}
