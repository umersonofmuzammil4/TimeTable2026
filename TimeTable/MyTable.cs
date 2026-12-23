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
    public partial class MyTable : IconForm
    {
        private DataTable viewData;
        
        private DataTable MyTables = new DataTable();

        public MyTable()
        {
            InitializeComponent();
            InitTables();
        }

        public MyTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }

        private void InitTables()
        {
            // ---------- Class table (Grid 1) ----------
            MyTables.Columns.Clear();

            MyTables.Columns.Add("SerialNumber", typeof(int));
            MyTables.Columns.Add("Time");
            MyTables.Columns.Add("Monday");
            MyTables.Columns.Add("Tuesday");
            MyTables.Columns.Add("Wednesday");
            MyTables.Columns.Add("Thursday");
            MyTables.Columns.Add("Friday");
            MyTables.Columns.Add("Saturday");
            MyTables.Columns.Add("Sunday");
            MyTables.Columns.Add("DayAwayFromHome");
            MyTables.Columns.Add("SpecialDay");
            MyTables.Columns.Add("DontDoThis");
            MyTables.Columns.Add("Notes");


        }

        private void MyTable_Load(object sender, EventArgs e)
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
                // TODO: This line of code loads data into the 'timeTableAppDataSet7.tblMyTable' table. You can move, or remove it, as needed.
                this.tblMyTableTableAdapter2.Fill(this.timeTableAppDataSet7.tblMyTable);
                //// TODO: This line of code loads data into the 'timeTableAppDataSet4.tblMyTable' table. You can move, or remove it, as needed.
                this.tblMyTableTableAdapter1.Fill(this.timeTableAppDataSet4.tblMyTable);
                //// TODO: This line of code loads data into the 'timeTableAppDataSet3.tblMyTable' table. You can move, or remove it, as needed.
                this.tblMyTableTableAdapter.Fill(this.timeTableAppDataSet3.tblMyTable);
                //// TODO: This line of code loads data into the 'myTableDataSet.tblForMe' table. You can move, or remove it, as needed.
                this.tblForMeTableAdapter.Fill(this.myTableDataSet.tblForMe);

                // purana fallback: TableAdapter.Fill()
            }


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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBoxtbl_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DataTable dtPrint = GetGridDataTable();
            MyTimeTable objmtt = new MyTimeTable(dtPrint);
            objmtt.ShowDialog();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBoxprt_Enter(object sender, EventArgs e)
        {

        }
    }
}
