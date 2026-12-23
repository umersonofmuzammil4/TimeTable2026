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
    public partial class PrintOwnerTable : IconForm
    {
        private string filePath = "";
        private bool isSaved = true;

        private DataTable reportData;
        private DataTable OwnersD = new DataTable();

        public PrintOwnerTable()
        {
            InitializeComponent();
        }
        public PrintOwnerTable(DataTable dt) // naya constructor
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

        private void PrintOwnerTable_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'timeTableAppDataSet138.tblOwner' table. You can move, or remove it, as needed.
            
            filePath = "";
            isSaved = true;

            if (reportData != null)
            {
                const string ds1 = "OwnerDataSet";
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("OwnerDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {
                this.tblOwnerTableAdapter1.Fill(this.timeTableAppDataSet138.tblOwner);

                this.reportViewer1.RefreshReport();

                //// TODO: This line of code loads data into the 'timeTableAppDataSet124.tblOwner' table. You can move, or remove it, as needed.
            }
        }
    }
}
