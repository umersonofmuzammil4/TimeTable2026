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
    public partial class FuturePlanning : IconForm
    {
        private DataTable reportData;
        public FuturePlanning()
        {
            InitializeComponent();
        }
        public FuturePlanning(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FuturePlanning_Load(object sender, EventArgs e)
        {
            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("BusinessDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {
                this.tblBusinessTableAdapter.Fill(this.timeTableAppDataSet71.tblBusiness);

                this.reportViewer1.RefreshReport();
                //this.reportViewer1.RefreshReport();
                // purana fallback: SQL se fill (agar zaroorat ho)
            }
            // TODO: This line of code loads data into the 'timeTableAppDataSet71.tblBusiness' table. You can move, or remove it, as needed.
            

            //this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
