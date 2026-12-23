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
    public partial class PrintTravelNotes : IconForm
    {
        private DataTable reportData;
        public PrintTravelNotes()
        {
            InitializeComponent();
        }

        public PrintTravelNotes(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        private void PrintTravelNotes_Load(object sender, EventArgs e)
        {
            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("TravelNotesDS", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {


                // TODO: This line of code loads data into the 'timeTableAppDataSet35.tblTravelNts' table. You can move, or remove it, as needed.
                this.tblTravelNtsTableAdapter.Fill(this.timeTableAppDataSet35.tblTravelNts);

                this.reportViewer1.RefreshReport();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
