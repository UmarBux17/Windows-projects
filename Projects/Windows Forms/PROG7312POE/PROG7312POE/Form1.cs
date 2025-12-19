using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROG7312POE
{
    public partial class Form1 : MaterialForm
    {
        public Form1()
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
            var reportIssuesForm = new ReportIssue();
            reportIssuesForm.ShowDialog();
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {
            var localEventsForm = new LocalEventsForm();
            localEventsForm.ShowDialog();
        }

        private void materialButton3_Click(object sender, EventArgs e)
        {
           var ServiceRequestStatusForm = new ServiceRequestStatusForm();
            ServiceRequestStatusForm.ShowDialog();
        }
    }
}
