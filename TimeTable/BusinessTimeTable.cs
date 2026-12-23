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
    public partial class BusinessTimeTable : IconForm
    {
        private DataTable reportData;
        public BusinessTimeTable()
        {
            InitializeComponent();
        }
        public BusinessTimeTable(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }

        private void buisnessToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void empToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void BusinessTimeTable_Load(object sender, EventArgs e)
        {
            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("ShopDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {

                // TODO: This line of code loads data into the 'timeTableAppDataSet54.tblShop' table. You can move, or remove it, as needed.
                this.tblShopTableAdapter.Fill(this.timeTableAppDataSet54.tblShop);

                this.reportViewer1.RefreshReport();
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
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
    }
}
