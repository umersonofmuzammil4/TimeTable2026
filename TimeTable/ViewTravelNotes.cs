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
    public partial class ViewTravelNotes : IconForm
    {

        private DataTable viewData;

        private DataTable TravelNotes = new DataTable();

        public ViewTravelNotes()
        {
            InitializeComponent();
            InitTables();
        }

        public ViewTravelNotes(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }

        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
            
            TravelNotes.Columns.Clear();

            TravelNotes.Columns.Add("SerialNumber", typeof(int));
            TravelNotes.Columns.Add("Time");
            TravelNotes.Columns.Add("Day");
            TravelNotes.Columns.Add("Notes_ToDo");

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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DataTable dtPrint = GetGridDataTable();
            PrintTravelNotes objptn = new PrintTravelNotes(dtPrint);
            objptn.ShowDialog();
        }

        private void ViewTravelNotes_Load(object sender, EventArgs e)
        {

            // TODO: This line of code loads data into the 'timeTableAppDataSet32.tblTravelNts' table. You can move, or remove it, as needed.
            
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
                this.tblTravelNtsTableAdapter.Fill(this.timeTableAppDataSet32.tblTravelNts);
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBoxtnt_Enter(object sender, EventArgs e)
        {

        }

        private void btnext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
