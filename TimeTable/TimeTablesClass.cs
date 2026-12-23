using Microsoft.Reporting.WinForms;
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
    public partial class TimeTablesClass : IconForm
    {
        private DataTable reportData;
        //private string filePath = "";
        //private bool isSaved = true;

        public TimeTablesClass()
        {
            InitializeComponent();
        }
        public TimeTablesClass(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        private void btnsubbk_Click(object sender, EventArgs e)
        {
            Books objbk = new Books();
            objbk.ShowDialog();
        }

        private void btncrt_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void btnpln_Click(object sender, EventArgs e)
        {

        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TimeTablesClass_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'timeTableAppDataSet141.tblPrinciple' table. You can move, or remove it, as needed.
            // TODO: This line of code loads data into the 'timeTableAppDataSet140.tblPrinciple' table. You can move, or remove it, as needed.



            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                //const string ds1 = "PrincipleVCDS";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new ReportDataSource("PrincipleVCDS", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {
                this.tblPrincipleTableAdapter.Fill(this.timeTableAppDataSet84.tblPrinciple);
                this.tblPrincipleTableAdapter1.Fill(this.timeTableAppDataSet140.tblPrinciple);
                this.tblPrincipleTableAdapter2.Fill(this.timeTableAppDataSet141.tblPrinciple);

                this.reportViewer1.RefreshReport();
                //this.reportViewer1.RefreshReport();


            }
            //this.reportViewer1.RefreshReport();
        }
    }
}
