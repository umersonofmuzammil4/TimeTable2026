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
    public partial class PrintTravelTable : IconForm
    {
        private DataTable reportData;
        public PrintTravelTable()
        {
            InitializeComponent();
        }

        public PrintTravelTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }
        private void PrintTravelTable_Load(object sender, EventArgs e)
        {
            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("TravelDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {


                // TODO: This line of code loads data into the 'timeTableAppDataSet29.tblTravelInfo' table. You can move, or remove it, as needed.
                this.tblTravelInfoTableAdapter.Fill(this.timeTableAppDataSet29.tblTravelInfo);

                this.reportViewer1.RefreshReport();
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
    }
}
