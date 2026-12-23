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
    public partial class PlanningForLife : IconForm
    {
        private string filePath = "";
        private bool isSaved = true;
        public PlanningForLife()
        {
            InitializeComponent();
        }
        
        private void PlanningForLife_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                comboBoxF.Items.Add(font.Name);
            }

            // Font sizes
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 32, 36, 40, 48, 56, 72 };

            foreach (int size in sizes)
            {
                comboBoxS.Items.Add(size);
            }

            comboBoxF.SelectedItem = "Arial";
            comboBoxS.SelectedItem = 12;

            rtbpfl.Font = new Font("Arial", 12);
        
    }

        private void comboBoxF_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rtbpfl.SelectionLength > 0)
            {
                rtbpfl.SelectionFont = new Font(
                    comboBoxF.SelectedItem.ToString(),
                    rtbpfl.SelectionFont?.Size ?? 12,
                    rtbpfl.SelectionFont?.Style ?? FontStyle.Regular
                );
            }
        }

        private void comboBoxS_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rtbpfl.SelectionLength > 0)
            {
                float size = Convert.ToSingle(comboBoxS.SelectedItem);

                Font currentFont = rtbpfl.SelectionFont;

                if (currentFont != null)
                {
                    rtbpfl.SelectionFont = new Font(
                        currentFont.FontFamily,
                        size,
                        currentFont.Style
                    );
                }
            }
        }

        private void btnclor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    rtbpfl.SelectionColor = colorDialog.Color;
                }
            }
        }

        private void btntlf_Click(object sender, EventArgs e)
        {
            rtbpfl.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void btntct_Click(object sender, EventArgs e)
        {
            rtbpfl.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void btntrt_Click(object sender, EventArgs e)
        {
            rtbpfl .SelectionAlignment = HorizontalAlignment.Right;
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Do you want to create a new Life Planning document?",
       "New Document",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (result == DialogResult.Yes)
            {
                rtbpfl.Clear();

                filePath = "";
                isSaved = true;

                rtbpfl.Font = new Font("Arial", 12);
            }
        }

        private void btnopn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Open Life Planning File";
                openFileDialog.Filter = "Time Table (*.tete)|*.tete|All Files (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        rtbpfl.LoadFile(
                            openFileDialog.FileName,
                            RichTextBoxStreamType.RichText
                        );

                        filePath = openFileDialog.FileName;
                        isSaved = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Unable to open file.\n\n" + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void btnsas_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Save Planning As";
                saveFileDialog.Filter = "Time Table (*.tete)|*.tete";
                saveFileDialog.DefaultExt = "tete";
                saveFileDialog.AddExtension = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        rtbpfl.SaveFile(
                            saveFileDialog.FileName,
                            RichTextBoxStreamType.RichText
                        );

                        filePath = saveFileDialog.FileName;
                        isSaved = true;

                        MessageBox.Show(
                            "Planning saved successfully.",
                            "Saved",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Unable to save file.\n\n" + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void btnsv_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                btnsas_Click(sender, e);
            }
            else
            {
                try
                {
                    rtbpfl.SaveFile(
                        filePath,
                        RichTextBoxStreamType.RichText
                    );

                    isSaved = true;

                    MessageBox.Show(
                        "Life Planning saved successfully.",
                        "Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to save file.\n\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void rtbpfl_TextChanged(object sender, EventArgs e)
        {
            isSaved = false;
        }

        private void btnsvg_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                btnsas_Click(sender, e);
            }
            else
            {
                try
                {
                    rtbpfl.SaveFile(
                        filePath,
                        RichTextBoxStreamType.RichText
                    );

                    isSaved = true;

                    MessageBox.Show(
                        "Planning saved.",
                        "Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to save file.\n\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnnwg_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Do you want to create a new Life Planning document?",
       "New Document",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (result == DialogResult.Yes)
            {
                rtbpfl.Clear();

                filePath = "";
                isSaved = true;

                rtbpfl.Font = new Font("Arial", 12);
            }
        }

        private void btnbck_Click(object sender, EventArgs e)
        {
            Form2 objfrm
                = new Form2();
            objfrm.ShowDialog();
        }

        private void btncls_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnext_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnhm_Click(object sender, EventArgs e)
        {
            Form1 objfrm1 = new Form1();
            objfrm1.ShowDialog();
        }
    }
}
