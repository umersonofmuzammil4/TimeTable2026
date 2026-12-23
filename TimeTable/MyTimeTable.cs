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
    public partial class MyTimeTable : IconForm
    {
        private DataTable reportData;
        public MyTimeTable()
        {
            InitializeComponent();
        }
        public MyTimeTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void MyTimeTable_Load(object sender, EventArgs e)
        {
            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("TableDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {
                this.tblMyTableTableAdapter.Fill(this.timeTableAppDataSet20.tblMyTable);

                this.reportViewer1.RefreshReport();
                this.reportViewer1.RefreshReport();
                // purana fallback: SQL se fill (agar zaroorat ho)
            }
            ////// TODO: This line of code loads data into the 'timeTableAppDataSet20.tblMyTable' table. You can move, or remove it, as needed.
            
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            //this.Close();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
