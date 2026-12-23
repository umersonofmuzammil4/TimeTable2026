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
    public partial class HelpRelativesPage : IconForm
    {

        private DataTable ClassDnB = new DataTable();
        private DataTable viewData;
        public HelpRelativesPage()
        {
            InitTables();
            InitializeComponent();
        }

        public HelpRelativesPage(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }

        private void InitTables()
        {

            // ---------- ClassDnB table (Grid 2) ----------
            ClassDnB.Columns.Clear();
            ClassDnB.Columns.Add("SerialNumberDnB", typeof(int));
            ClassDnB.Columns.Add("DepartmentName");
            ClassDnB.Columns.Add("EducationSystem");
            ClassDnB.Columns.Add("ProgramOrCourse");
            ClassDnB.Columns.Add("SemesterOrTerm");
            ClassDnB.Columns.Add("AvailableTimesAndDays");
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void pibprt_Click(object sender, EventArgs e)
        {
            DataTable dtPrint = GetGridDataTable();

            HelpTravelNotes objpcip = new HelpTravelNotes(dtPrint);
            objpcip.ShowDialog();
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


        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void HelpRelativesPage_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'timeTableAppDataSet131.tblClassDnB' table. You can move, or remove it, as needed.

            // TODO: This line of code loads data into the 'timeTableAppDataSet130.tblClassDnB' table. You can move, or remove it, as needed.

            ////// Long text show karne ke liye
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
                this.tblClassDnBTableAdapter1.Fill(this.timeTableAppDataSet130.tblClassDnB);
                this.tblClassDnBTableAdapter2.Fill(this.timeTableAppDataSet131.tblClassDnB);
            }

            // TODO: This line of code loads data into the 'timeTableAppDataSet93.tblClassDnB' table. You can move, or remove it, as needed.
            

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
