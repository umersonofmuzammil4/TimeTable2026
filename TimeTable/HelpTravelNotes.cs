using Microsoft.Reporting.WinForms;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeTable
{
    public partial class HelpTravelNotes : IconForm
    {
        private string filePath = "";
        private bool isSaved = true;

        private DataTable ClassDnB = new DataTable();
        private DataTable reportData;
        public HelpTravelNotes()
        {
            InitializeComponent();
        }

        public HelpTravelNotes(DataTable dt) // naya constructor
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

        private void HelpTravelNotes_Load(object sender, EventArgs e)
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
                const string ds1 = "ClassInfoDataSet";


                // Clear existing data sources and add the passed table for both names.
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource(ds1, reportData.DefaultView));


                // Force the report to refresh and re-render
                reportViewer1.RefreshReport();
            }
            else
            {
                // Fallback: load from the TableAdapter (existing behavior)
                this.tblClassDnBTableAdapter1.Fill(this.timeTableAppDataSet132.tblClassDnB);

                this.reportViewer1.RefreshReport();
            }

            // TODO: This line of code loads data into the 'timeTableAppDataSet132.tblClassDnB' table. You can move, or remove it, as needed.

            //if (reportData != null)
            //{
            //    // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
            //    reportViewer1.LocalReport.DataSources.Clear();
            //    reportViewer1.LocalReport.DataSources.Add(
            //        new Microsoft.Reporting.WinForms.ReportDataSource("ClassInfoDataSet", reportData));
            //this.reportViewer1.RefreshReport();
            //}
            //else
            //{

            //    //this.reportViewer1.RefreshReport();
            //    // purana fallback: SQL se fill (agar zaroorat ho)
            //}

            // TODO: This line of code loads data into the 'timeTableAppDataSet95.tblClassDnB' table. You can move, or remove it, as needed.



        }
    }
}
