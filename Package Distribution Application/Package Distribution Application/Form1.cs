using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Package_Distribution_Application
{
    //Package Distribution Application, By Isaiah Wolf
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Package pac;
        int p;

        List<Package> packages = new List<Package>()
        {
           new Package("Z111", "Edwardsville", "IL"),
           new Package("Z112", "Glen Carbon", "IL"),
           new Package("Z113", "St. Louis", "MO"),
           new Package("Z114", "Jefferson City", "MO"),
           new Package("Z115", "Milwaukee", "WI"),
           new Package("Z116", "Madison", "WI"), 
           new Package("Z117", "Denver", "CO")
        };
        private void Form1_Load(object sender, EventArgs e)
        {
            p = 0;
            DisplayPackage();
            idListBox.SelectedIndexChanged += idListBox_SelectedIndexChanged;
        }

        void DisplayPackage()
        {
            pac = packages[p];
            numberLabel.Text = (p+1).ToString();
            idLabel.Text = pac.PackageID;
            cityLabel.Text = pac.DestinationCity;
            stateLabel.Text = pac.DestinationState;

            if (p >= packages.Count() - 1)
            {
                nextButton.Enabled = false;
                lastButton.Enabled = false;
            }
            else
            {
                nextButton.Enabled = true;
                lastButton.Enabled = true;
            }

            if (p <= 0)
            {
                firstButton.Enabled = false;
                previousButton.Enabled = false;
            }
            else
            {
                firstButton.Enabled = true;
                previousButton.Enabled = true;
            }
        }

        private void firstButton_Click(object sender, EventArgs e)
        {
            p = 0;
            DisplayPackage();
        }

        private void previousButton_Click(object sender, EventArgs e)
        {
            p -= 1;
            DisplayPackage();
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            p += 1;
            DisplayPackage();
        }

        private void lastButton_Click(object sender, EventArgs e)
        {
            p = packages.Count() - 1;
            DisplayPackage();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            idListBox.Items.Clear();

            for (int i = 0; i < packages.Count(); i++)
            {
                if (packages[i].DestinationState.Contains(stateTextBox.Text))
                {
                    DisplayPackage();
                    idListBox.Items.Add(packages[i].PackageID);
                }
            }


        }

        private void idListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (idListBox.SelectedIndex != -1)
            {
                string selectedPackageID = idListBox.SelectedItem.ToString();

                for (int i = 0; i < packages.Count; i++)
                {
                    if (packages[i].PackageID == selectedPackageID)
                    {
                        DisplayPackage();
                        break;
                    }
                }
            }
        }
    }
}
