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
    public partial class Planning_For_LIfe : IconForm
    {
        public Planning_For_LIfe()
        {
            InitializeComponent();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Planning_For_LIfe objpfl = new Planning_For_LIfe();
            objpfl.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnsas_Click(object sender, EventArgs e)
        {

        }

        private void btnsv_Click(object sender, EventArgs e)
        {
            //rtbpfl.SaveFile(filePath, RichTextBoxStreamType.RichText);
        }

        private void btnopn_Click(object sender, EventArgs e)
        {
            //rtbpfl.LoadFile(filePath, RichTextBoxStreamType.RichText);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void btntrt_Click(object sender, EventArgs e)
        {
            //rtbpfl.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void btntct_Click(object sender, EventArgs e)
        {
            //rtbpfl.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void btntlf_Click(object sender, EventArgs e)
        {
            //rtbpfl.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void rtbpfl_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBoxF_SelectedIndexChanged(object sender, EventArgs e)
        {
            //rtbpfl.SelectionFont = new Font
            //(

            //    "Arial",
            //    14,
            //    FontStyle.Bold
            //);
        }

        private void comboBoxS_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btnclor_Click(object sender, EventArgs e)
        {
            //rtbpfl.SelectionColor = Color.Blue;
        }

        private void Planning_For_LIfe_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
