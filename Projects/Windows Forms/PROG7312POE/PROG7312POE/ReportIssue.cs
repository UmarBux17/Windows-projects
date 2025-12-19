using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PROG7312POE
{
    public partial class ReportIssue : MaterialForm
    {
        private List<Issues> issues = new List<Issues>();
        public ReportIssue()
        {
            InitializeComponent();
            //Initialize MaterialSkin Manager
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;

            //customize color scheme
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Green900,        // Dark green as the primary color
                Primary.Green700,        // Slightly lighter dark green
                Primary.Green500,        // Lighter green
                Accent.Lime200,          // Lime green accent color
                TextShade.WHITE          // White text color for contrast
            );

            // Apply styles to the buttons
            materialButton1.BackColor = Color.FromArgb(46, 125, 50);  // Dark green
            materialButton1.ForeColor = Color.White;
            materialButton2.BackColor = Color.FromArgb(46, 125, 50);  // Same dark green
            materialButton2.ForeColor = Color.White;
            materialButton3.BackColor = Color.FromArgb(46, 125, 50);  // Same dark green
            materialButton3.ForeColor = Color.White;
        }

        private void materialButton1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Multiselect = false;
                openFileDialog.Filter = "Images|*.jpg;*.jpeg;*.png|Documents|*.pdf;*.docx";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox2.Text = openFileDialog.FileName;
                }
            }
        }

        private void materialButton3_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                var issue = new Issues
                {
                    Location = textBox1.Text,
                    Category = listBox1.SelectedItem.ToString(),
                    Description = richTextBox1.Text
                };

                string filePath = textBox2.Text;
                string fileExtension = Path.GetExtension(filePath).ToLower();

                // Handle file based on type
                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                {
                    // Load and store image
                    Image img = Image.FromFile(filePath);
                    issue.SetImage(img);  // Convert image to byte[] and store
                    issue.FileType = "Image";
                }
                else
                {
                    // Load other document types as byte array
                    issue.Attachment = File.ReadAllBytes(filePath);
                    issue.FileType = "Document";
                }

                issues.Add(issue);
                MessageBox.Show("Issue reported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();

                // Update progress bar
                materialProgressBar1.Value = 100;
            }
            else
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            return !string.IsNullOrEmpty(textBox1.Text) && listBox1.SelectedItem != null && !string.IsNullOrEmpty(richTextBox1.Text) && !string.IsNullOrEmpty(textBox2.Text);
        }

        private void ClearForm()
        {
            textBox1.Clear();
            listBox1.SelectedIndex = -1;
            richTextBox1.Clear();
            textBox2.Text = string.Empty;
            materialProgressBar1.Value = 0;
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
