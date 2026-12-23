using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeTable
{
    public partial class BusinessPlanning : IconForm
    {
        private DataTable viewData;

        public BusinessPlanning()
        {
            InitializeComponent();
        }

        public BusinessPlanning(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void BusinessPlanning_Load(object sender, EventArgs e)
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

                // TODO: This line of code loads data into the 'timeTableAppDataSet69.tblBusiness' table. You can move, or remove it, as needed.
                this.tblBusinessTableAdapter.Fill(this.timeTableAppDataSet69.tblBusiness);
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            FuturePlanning objpbs = new FuturePlanning();
            objpbs.ShowDialog();
        }
    }
}
