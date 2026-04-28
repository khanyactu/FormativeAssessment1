using System;
using System.Windows.Forms;

namespace HomeAffairsDigitalIdentityProcessor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // add citizenship options to the dropdown
            cmbCitizen.Items.Add("South African");
            cmbCitizen.Items.Add("Permanent Resident");
            cmbCitizen.Items.Add("Visitor");
            cmbCitizen.SelectedIndex = 0;

            // load the coat of arms image from folder
            try
            {
                picCoatOfArms.Image = System.Drawing.Image.FromFile(
                    @"C:\Users\khany\OneDrive\Desktop\3RD YEAR\Assesments\Software Design and Testing - SDT 621\FA 1\Q5\coatofarms.png");
            }
            catch
            {
                // if image doesnt load just carry on without it
            }
        }

        // validate ID button clicked
        private void btnValidate_Click(object sender, EventArgs e)
        {
            // get what the user typed
            string name = txtName.Text.Trim();
            string idNumber = txtID.Text.Trim();
            string citizenship = cmbCitizen.SelectedItem.ToString();

            // check fields are not empty
            if (name == "" || idNumber == "")
            {
                MessageBox.Show("please fill in all fields first!");
                return;
            }

            // create the citizen profile and validate
            CitizenProfile profile = new CitizenProfile(name, idNumber, citizenship);
            lblValidation.Text = profile.ValidateID();
        }

        // generate profile button clicked
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // get what the user typed
            string name = txtName.Text.Trim();
            string idNumber = txtID.Text.Trim();
            string citizenship = cmbCitizen.SelectedItem.ToString();

            // check fields are not empty
            if (name == "" || idNumber == "")
            {
                MessageBox.Show("please fill in all fields first!");
                return;
            }

            // create profile object
            CitizenProfile profile = new CitizenProfile(name, idNumber, citizenship);

            // build the summary
            string summary = "==== DIGITAL CITIZEN SUMMARY ====" + "\r\n";
            summary += "Name: " + profile.FullName + "\r\n";
            summary += "ID Number: " + profile.IDNumber + "\r\n";
            summary += "Age: " + profile.Age + "\r\n";
            summary += "Citizenship: " + profile.CitizenshipStatus + "\r\n";
            summary += "Validation: " + profile.ValidateID() + "\r\n";
            summary += "Processed at: Home Affairs Digital Desk" + "\r\n";
            summary += "Timestamp: " + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            // show the summary
            txtResults.Text = summary;
        }

        private void picCoatOfArms_Click(object sender, EventArgs e)
        {

        }
    }
}