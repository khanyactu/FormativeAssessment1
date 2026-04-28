using System;
using System.Windows.Forms;

namespace ProLanguage
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // adding my default languages to the list when the form opens
            lstLanguages.Items.Add("C#");
            lstLanguages.Items.Add("Python");
            lstLanguages.Items.Add("Java");
            lstLanguages.Items.Add("JavaScript");
            lstLanguages.Items.Add("Go");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // get what the user typed
            string lang = txtLanguage.Text.Trim();

            // check if the textbox is empty
            if (lang == "" || lang == "Enter programming language")
            {
                MessageBox.Show("you need to type something first!");
                return;
            }

            // check if language is already in the list
            if (lstLanguages.Items.Contains(lang))
            {
                MessageBox.Show("that language is already in the list!");
                return;
            }

            // if all checks pass, add it
            lstLanguages.Items.Add(lang);

            // show when it was added
            lblStatus.Text = "Added '" + lang + "' at " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");

            // clear the textbox after adding
            txtLanguage.Text = "";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // make sure user selected something before removing
            if (lstLanguages.SelectedItem == null)
            {
                MessageBox.Show("please click on a language first before removing");
                return;
            }

            // save the name so i can display it in the status
            string removedLang = lstLanguages.SelectedItem.ToString();

            // remove it from the list
            lstLanguages.Items.Remove(lstLanguages.SelectedItem);

            // show when it was removed
            lblStatus.Text = "Removed '" + removedLang + "' at " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");
        }
    }
}