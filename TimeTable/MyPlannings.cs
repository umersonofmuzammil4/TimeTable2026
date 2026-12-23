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
    public partial class MyPlannings : IconForm
    {
        private string filePath = "";
        private bool isSaved = true;

        private DataTable reportData;
        private DataTable OwnersBI = new DataTable();

        public MyPlannings()
        {
            InitializeComponent();
        }

        public MyPlannings(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        private void btncrt_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void btntt_Click(object sender, EventArgs e)
        {
            //TimeTablesClass objttc = new TimeTablesClass();
            //objttc.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //Books objbk = new Books();
            //objbk.ShowDialog();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MyPlannings_Load(object sender, EventArgs e)
        {
            filePath = "";
            isSaved = true;

            if (reportData != null)
            {
                const string ds1 = "InstitutionSummaryDataSet";
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("InstitutionSummaryDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {
                this.tblOwnerTotalDtlTableAdapter.Fill(this.timeTableAppDataSet115.tblOwnerTotalDtl);

                this.reportViewer1.RefreshReport();

                // TODO: This line of code loads data into the 'timeTableAppDataSet115.tblOwnerTotalDtl' table. You can move, or remove it, as needed.
            }
        }        }
}
