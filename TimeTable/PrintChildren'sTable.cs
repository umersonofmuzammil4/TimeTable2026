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
    public partial class PrintChildren_sTable : IconForm
    {
        private DataTable reportData;
        public PrintChildren_sTable()
        {
            InitializeComponent();
        }

        public PrintChildren_sTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }
        private void PrintChildren_sTable_Load(object sender, EventArgs e)
        {
            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {

                // TODO: This line of code loads data into the 'timeTableAppDataSet49.tblChildrens' table. You can move, or remove it, as needed.
                this.tblChildrensTableAdapter.Fill(this.timeTableAppDataSet49.tblChildrens);

                this.reportViewer1.RefreshReport();
                //this.reportViewer2.RefreshReport();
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
