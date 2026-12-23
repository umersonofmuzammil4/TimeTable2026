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
    public partial class RelativesTimeTable : IconForm
    {
        private DataTable viewData;
        private DataTable Partners = new DataTable();

        public RelativesTimeTable()
        {
            InitializeComponent();
        }
        public RelativesTimeTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            viewData = dt;
        }
        private void InitTables()
        {


        }
        private void RelativesTimeTable_Load(object sender, EventArgs e)
        {

        }

        private void MenuItemnew_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.Show();
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuItemmys_Click(object sender, EventArgs e)
        {
            ForMe objfme = new ForMe();
            objfme.ShowDialog();
        }

        private void MenuItemtrv_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void MenuItemshp_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop();
            objshp.ShowDialog();
        }

        private void MenuItempry_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();
        }

        private void MenuItembus_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void howToUseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhoa = new HelpOfTheApp();
            objhoa.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void btnmnpg_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RelativesTimeTable_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'timeTableAppDataSet61.tblPartners' table. You can move, or remove it, as needed.
            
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
                this.tblPartnersTableAdapter.Fill(this.timeTableAppDataSet61.tblPartners);
            }
            }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            PrintPartnerTable objppt = new PrintPartnerTable();
            objppt.ShowDialog();
        }
    }
}
