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
    public partial class ViewRelativesTable : IconForm
    {
        private DataTable viewData;
        private DataTable Students = new DataTable();

        public ViewRelativesTable()
        {
            InitializeComponent();
            InitTables();
        }
        public ViewRelativesTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }

        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
            Students.Columns.Clear();

            Students.Columns.Add("SerialNumber", typeof(int));
            Students.Columns.Add("SchoolName");
            Students.Columns.Add("ClassName");
            Students.Columns.Add("Period");
            Students.Columns.Add("Monday");
            Students.Columns.Add("Tuesday");
            Students.Columns.Add("Wednesday");
            Students.Columns.Add("Thursday");
            Students.Columns.Add("Friday");
            Students.Columns.Add("Saturday");
            Students.Columns.Add("Sunday");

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

            ForMe objprt = new ForMe(dtPrint);
            objprt.ShowDialog();
        }

        private void ViewRelativesTable_Load(object sender, EventArgs e)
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
                this.tblStudentsTableAdapter1.Fill(this.timeTableAppDataSet88.tblStudents);
                // TODO: This line of code loads data into the 'timeTableAppDataSet87.tblStudents' table. You can move, or remove it, as needed.
                this.tblStudentsTableAdapter.Fill(this.timeTableAppDataSet87.tblStudents);
                // TODO: This line of code loads data into the 'timeTableAppDataSet42.tblRelativesAndInfo' table. You can move, or remove it, as needed.
                this.tblRelativesAndInfoTableAdapter.Fill(this.timeTableAppDataSet42.tblRelativesAndInfo);

            }


            // TODO: This line of code loads data into the 'timeTableAppDataSet88.tblStudents' table. You can move, or remove it, as needed.

        }

        private void groupBoxprt_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
