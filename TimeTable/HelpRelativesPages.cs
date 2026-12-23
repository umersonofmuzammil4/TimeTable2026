//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace TimeTable
{
    public partial class HelpRelativesPages : IconForm
    {
        private string filePath = "";
        private bool isSaved = true;

        private DataTable reportData;
        private DataTable Class = new DataTable();
        public HelpRelativesPages()
        {
            InitializeComponent();
        }

        public HelpRelativesPages(DataTable dt) // naya constructor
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void HelpRelativesPages_Load(object sender, EventArgs e)
        {
            filePath = "";
            isSaved = true;
            // If a DataTable was passed in, use it as the report data source.
            if (reportData != null)
            {
                // The RDLC defines two DataSet names: "ClassDataSet" and "MyClassDS".
                // The tablix in the RDLC uses "MyClassDS", but the designer also created a
                // data source named "ClassDataSet". Add both so either dataset referenced
                // by the report will receive the same table.
                const string ds1 = "MyClassDS";
                const string ds2 = "ClassDataSet";

                // Clear existing data sources and add the passed table for both names.
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource(ds1, reportData.DefaultView));
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource(ds2, reportData.DefaultView));

                // Force the report to refresh and re-render
                reportViewer1.RefreshReport();
            }
            else
            {
                // Fallback: load from the TableAdapter (existing behavior)
                this.tblMyClassTableAdapter.Fill(this.timeTableAppDataSet78.tblMyClass);
                reportViewer1.RefreshReport();
            }
            //    reportViewer1.LocalReport.DataSources.Clear();

            //    // IMPORTANT: "ClassDataSet" must match the DataSet name configured in the .rdlc file.
            //    reportViewer1.LocalReport.DataSources.Add(
            //        new ReportDataSource("MyClassDS", reportData));

            //    reportViewer1.RefreshReport();
            //}
            //else
            //{
            
        }
    }
}
