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
    public partial class MoreStudents : IconForm
    {
        private string filePath = "";
        private bool isSaved = true;

        private DataTable reportData;
        private DataTable Principles = new DataTable();


        public MoreStudents()
        {
            InitializeComponent();
        }
        public MoreStudents(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            MoreStudents objmors = new MoreStudents();
            objmors.ShowDialog();
        }

        private void btncrt_Click(object sender, EventArgs e)
        {
            MyClass objcrt = new MyClass();
            objcrt.ShowDialog();
        }

        private void btntt_Click(object sender, EventArgs e)
        {
            StudentTimeTable objstt = new StudentTimeTable();
            objstt.ShowDialog();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MoreStudents_Load(object sender, EventArgs e)
        {
            filePath = "";
            isSaved = true;

            if (reportData != null)
            {
                const string ds1 = "BIDataSet";
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("BIDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {
                this.tblPrincipleBInfoTableAdapter.Fill(this.timeTableAppDataSet101.tblPrincipleBInfo);

                this.reportViewer1.RefreshReport();
                //this.reportViewer1.RefreshReport();
                // purana fallback: SQL se fill (agar zaroorat ho)
            }


            // TODO: This line of code loads data into the 'timeTableAppDataSet101.tblPrincipleBInfo' table. You can move, or remove it, as needed.


            //this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
