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
    public partial class PrintCustomerTable : IconForm
    {
        private DataTable reportData;
        public PrintCustomerTable()
        {
            InitializeComponent();
        }

        public PrintCustomerTable(DataTable dt) // naya constructor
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

        private void PrintCustomerTable_Load(object sender, EventArgs e)
        {
            if (reportData != null)
            {
                // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource("CustomersDataSet", reportData));
                reportViewer1.RefreshReport();
            }
            else
            {


                // TODO: This line of code loads data into the 'timeTableAppDataSet59.tblCustomers' table. You can move, or remove it, as needed.
                this.tblCustomersTableAdapter.Fill(this.timeTableAppDataSet59.tblCustomers);

                this.reportViewer1.RefreshReport();
            }
        }
    }
}
