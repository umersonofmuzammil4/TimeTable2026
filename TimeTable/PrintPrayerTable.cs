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
    public partial class PrintPrayerTable : IconForm
    {
        private DataTable reportData;
        public PrintPrayerTable()
        {
            InitializeComponent();
        }

        public PrintPrayerTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        private void PrintPrayerTable_Load(object sender, EventArgs e)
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
                this.tblPrayerTableAdapter.Fill(this.timeTableAppDataSet26.tblPrayer);

                this.reportViewer1.RefreshReport();
                // purana fallback: SQL se fill (agar zaroorat ho)
            }

            // TODO: This line of code loads data into the 'timeTableAppDataSet26.tblPrayer' table. You can move, or remove it, as needed.
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click_1(object sender, EventArgs e)
        {

        }

        private void groupBoxtbt_Enter(object sender, EventArgs e)
        {

        }

        private void btnnew_Click(object sender, EventArgs e)
        {

        }

        private void btnsv_Click(object sender, EventArgs e)
        {

        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
