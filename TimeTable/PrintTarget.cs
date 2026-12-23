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
    public partial class PrintTarget : IconForm
    {
        private DataTable reportData;
        public PrintTarget()
        {
            InitializeComponent();
        }

        public PrintTarget(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }
        private void PrintTarget_Load(object sender, EventArgs e)
        {
            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("TargetDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {

                // TODO: This line of code loads data into the 'timeTableAppDataSet19.tblMyTargets' table. You can move, or remove it, as needed.
                this.tblMyTargetsTableAdapter.Fill(this.timeTableAppDataSet19.tblMyTargets);

                this.reportViewer1.RefreshReport();
            }
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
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
