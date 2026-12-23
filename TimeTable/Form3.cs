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
    public partial class Form3 : IconForm
    {
        private DataTable viewData;
        private DataTable Class = new DataTable();
        public Form3()
        {
            InitializeComponent();
            InitTables();
        }
        public Form3(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }

        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
            Class.Columns.Clear();
            Class.Columns.Add("SerialNumber", typeof(int));
            Class.Columns.Add("StartTime");
            Class.Columns.Add("EndTime");
            Class.Columns.Add("Period");
            Class.Columns.Add("Monday");
            Class.Columns.Add("Tuesday");
            Class.Columns.Add("Wednesday");
            Class.Columns.Add("Thursday");
            Class.Columns.Add("Friday");
            Class.Columns.Add("Saturday");
            Class.Columns.Add("Sunday");
            Class.Columns.Add("Notes");

        }
        private void smartShapeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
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
                // TODO: This line of code loads data into the 'timeTableAppDataSet96.tblClass' table. You can move, or remove it, as needed.
                this.tblClassTableAdapter.Fill(this.timeTableAppDataSet96.tblClass);
                // TODO: This line of code loads data into the 'timeTableAppDataSet76.tblMyClass' table. You can move, or remove it, as needed.
                this.tblMyClassTableAdapter.Fill(this.timeTableAppDataSet76.tblMyClass);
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

            HelpRelativesPages objpct = new HelpRelativesPages(dtPrint);
            objpct.ShowDialog();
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


    }
}
