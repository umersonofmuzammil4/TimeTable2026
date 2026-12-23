namespace TimeTable
{
    public partial class Form1 : Form
    {
        private string filePath = "";
        private bool isSaved = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Form2 obj = new Form2();
            //obj.ShowDialog();
        }
        private void start_Click(object sender, EventArgs e)
        {
            //Form2 obj = new Form2();
            //obj.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 obj = new Form2();
            obj.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            //MainMDI Mnd = new MainMDI();
            //Mnd.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void newToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Form2 n = new Form2();
            n.ShowDialog();
        }

        private void accountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Login l = new Login();
            //l.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //Books objbk = new Books();
            //objbk.ShowDialog();
        }


        private void button2_Click_2(object sender, EventArgs e)
        {
            Books objbk = new Books();
            objbk.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void newToolStripMenuItem3_Click_1(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void newToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void timeTableInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TimeTableInfo objttb = new TimeTableInfo();
            objttb.ShowDialog();
        }

        private void MenuItemhtuta_Click(object sender, EventArgs e)
        {
            HelpOfTheApp objhtuta = new HelpOfTheApp();
            objhtuta.ShowDialog();
        }

        private void infoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void MenuItemcomp_Click(object sender, EventArgs e)
        {
            Company objcomp = new Company();
            objcomp.ShowDialog();
        }

        private void MenuItemext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnctt_Click(object sender, EventArgs e)
        {
            Form2 objfrm2 = new Form2();
            objfrm2.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void MenuItemopn_Click(object sender, EventArgs e)
        {
            
        }

        private void MenuItempray_Click(object sender, EventArgs e)
        {
            Pray objpray = new Pray();
            objpray.ShowDialog();
        }

        private void MenuItemfme_Click(object sender, EventArgs e)
        {
            TableForMe objfme = new TableForMe();
            objfme.ShowDialog();
        }

        private void MenuItemtrv_Click(object sender, EventArgs e)
        {
            Travel objtrv = new Travel();
            objtrv.ShowDialog();
        }

        private void MenuItemcdr_Click(object sender, EventArgs e)
        {
            Childrens objcdr = new Childrens();
            objcdr.ShowDialog();
        }

        private void shopsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shop objshp = new Shop(); 
            objshp.ShowDialog();
        }

        private void MenuItembus_Click(object sender, EventArgs e)
        {
            Business objbus = new Business();
            objbus.ShowDialog();
        }

        private void MenuItemmyc_Click(object sender, EventArgs e)
        {
            MyClass objmyc = new MyClass();
            objmyc.ShowDialog();
        }

        private void MenuItempfl_Click(object sender, EventArgs e)
        {
            PlanningForLife objpfl = new PlanningForLife();
            objpfl.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //Planning_For_LIfe objpfl = new Planning_For_LIfe();
            //objpfl.ShowDialog();
        }
    }
}
