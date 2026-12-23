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
    public partial class Planning : IconForm
    {
        private DataTable reportData;
        private string filePath = "";
        private bool isSaved = true;

        public Planning()
        {
            InitializeComponent();
        }
        public Planning(DataTable dt) // naya constructor
        {
            InitializeComponent();
            reportData = dt;
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (listBox1.SelectedIndex == 0)
            //{
            //    TextBox txt = new TextBox();
            //    txt.Location = new Point(50, 50);
            //    txt.Size = new Size(200, 30);
            //    this.Controls.Add(txt);
            //}
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Planning_Load(object sender, EventArgs e)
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
                const string ds1 = "TeacherDataSet";


                // Clear existing data sources and add the passed table for both names.
                reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("TeacherDataSet", reportData));
            
                // Force the report to refresh and re-render
                reportViewer1.RefreshReport();
            }
            else
            {
                // Fallback: load from the TableAdapter (existing behavior)
                this.tblPrincipleITeacherTableAdapter.Fill(this.timeTableAppDataSet109.tblPrincipleITeacher);

                this.reportViewer1.RefreshReport();
            }


            //if (reportData != null)
            //{
            //    // TableAdapter.Fill() ki jagah is data ko report ke DataSource mein set karo
            //reportViewer1.RefreshReport();
            //}
            //else
            //{

            //    //this.reportViewer1.RefreshReport();
            //    // purana fallback: SQL se fill (agar zaroorat ho)
            //}



        }
    }
}
