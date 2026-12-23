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
    public partial class ChildrenTimeTable : IconForm
    {

        private DataTable viewData;
        private DataTable ChildrenTable = new DataTable();
        public ChildrenTimeTable()
        {
            InitializeComponent();
            InitTables();
        }

        public ChildrenTimeTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }

        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
            ChildrenTable.Columns.Clear();

            ChildrenTable.Columns.Add("SerialNumber", typeof(int));
            ChildrenTable.Columns.Add("ChildrenName");
            ChildrenTable.Columns.Add("GoalOrPurpose");
            ChildrenTable.Columns.Add("time");
            ChildrenTable.Columns.Add("monday");
            ChildrenTable.Columns.Add("tuesday");
            ChildrenTable.Columns.Add("wednesday");
            ChildrenTable.Columns.Add("thursday");
            ChildrenTable.Columns.Add("friday");
            ChildrenTable.Columns.Add("saturday");
            ChildrenTable.Columns.Add("sunday");
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void ChildrenTimeTable_Load(object sender, EventArgs e)
        {

        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void pibprt_Click(object sender, EventArgs e)
        {
            DataTable dtPrint = GetGridDataTable();
            PrintChildren_sTable objpct = new PrintChildren_sTable(dtPrint);
            objpct.ShowDialog();
        }

        private void ChildrenTimeTable_Load_1(object sender, EventArgs e)
        {
            
            //// Long text show karne ke liye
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
                // TODO: This line of code loads data into the 'timeTableAppDataSet46.tblChildrens' table. You can move, or remove it, as needed.
                this.tblChildrensTableAdapter.Fill(this.timeTableAppDataSet46.tblChildrens);

            }
        }
        }
}
