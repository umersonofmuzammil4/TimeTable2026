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
    public partial class Map : IconForm
    {
        public Map()
        {
            InitializeComponent();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objf2 = new Form2();
            objf2.ShowDialog();
        }

        private void btnnew_Click_1(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void btncls_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnmap_Click(object sender, EventArgs e)
        {

        }

        private void btncrt_Click(object sender, EventArgs e)
        {

        }

        private void btnpln_Click(object sender, EventArgs e)
        {

        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }

        private void Map_Load(object sender, EventArgs e)
        {

        }

        private void btnnew_Click_2(object sender, EventArgs e)
        {
            Map objmp = new Map();
            objmp.ShowDialog();
        }

        private void btnsv_Click(object sender, EventArgs e)
        {

        }

        private void btnmpg_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void btntvn_Click(object sender, EventArgs e)
        {

        }
    }
}
