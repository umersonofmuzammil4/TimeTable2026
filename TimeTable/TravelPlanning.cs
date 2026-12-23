using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeTable
{
    public partial class TravelPlanning : IconForm
    {
        private string filePath = "";
        private bool isSaved = true;

        private DataTable reportData;
        private DataTable OwnersUC = new DataTable();


        public TravelPlanning()
        {
            InitializeComponent();
        }
        public TravelPlanning(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }


        private void travelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pray objpry = new Pray();
            objpry.ShowDialog();

        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ForMe objfme = new ForMe();
            objfme.ShowDialog();

            //private void btnbck_Click(object sender, EventArgs e)
            //{
            //    Form2 objf2 = new Form2();
            //    objf2.ShowDialog();
            //}

            //private void newToolStripMenuItem_Click(object sender, EventArgs e)
            //{
            //    Travel objtrv = new Travel();
            //    objtrv.ShowDialog();
            //}

            //private void mySelfToolStripMenuItem_Click(object sender, EventArgs e)
            //{

            //}

            //private void myClassToolStripMenuItem_Click(object sender, EventArgs e)
            //{

            //    //    //ForMe objfrm = new ForMe();
            //    //    //objfrm.ShowDialog();

            //}

            //private void travelToolStripMenuItem_Click(object sender, EventArgs e)
            //{


            //private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
            //{

            //}

            //private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
            //{

            //}

            //private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
            //{



            //    //private void empToolStripMenuItem_Click(object sender, EventArgs e)
            //    //{
            //    //    //Staff objstf = new Staff();
            //    //    //objstf.ShowDialog();

            //    //}

            //}

            //private void otherToolStripMenuItem_Click(object sender, EventArgs e)
            //{

            //}

            //private void planningForLifeToolStripMenuItem_Click(object sender, EventArgs e)
            //{

            //}

            //private void horilo_Click(object sender, EventArgs e)
            //{
            //    TravelTimeTableHelp objttth = new TravelTimeTableHelp();
            //    objttth.ShowDialog();
            //}

            //private void vertlo_Click(object sender, EventArgs e)
            //{

            //}
        }

        private void myClassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void childrenToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Childrens objcdn = new Childrens();
            objcdn.ShowDialog();
        }

        private void shopesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Shop objsp = new Shop();
            objsp.ShowDialog();
        }

        private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void otherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Relatives objrlt = new Relatives();
            objrlt.ShowDialog();
        }

        private void planningForLifeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void horilo_Click(object sender, EventArgs e)
        {
            //TravelPlanningHelp objtph = new TravelPlanningHelp();
            //objtph.ShowDialog();
        }

        private void vertlo_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhota = new HelpOfTheApp();
            objhota.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnmp_Click(object sender, EventArgs e)
        {
            Map objmap = new Map();
            objmap.ShowDialog();
        }

        private void layoutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TravelPlanning_Load(object sender, EventArgs e)
        {
            filePath = "";
            isSaved = true;

            if (reportData != null)
            {
                const string ds1 = "NoticesNEventsDataSet";
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("NoticesNEventsDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {
                this.tblOwnerEventsTableAdapter.Fill(this.timeTableAppDataSet118.tblOwnerEvents);
                this.reportViewer1.RefreshReport();
            }
            // TODO: This line of code loads data into the 'timeTableAppDataSet118.tblOwnerEvents' table. You can move, or remove it, as needed.
            
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
