using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoSales
{
    //AutoSales, By Isaiah Wolf
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Auto aut;
        int a;

        List<Auto> automobiles = new List<Auto>() 
        { 
            new Auto("2011 Toyota Camry", 8000),
            new Auto("2010 Ford Mustang", 15000),
            new Auto("2009 Honda Civic", 7000),
            new Auto("2010 Chevrolet Silverado", 12000),
            new Auto("2011 Jeep Wrangler", 16000),
            new Auto("2010 Subaru Outback", 9000)
        };
        private void Form1_Load(object sender, EventArgs e)
        {
            a = 0;
            DisplayAuto();
        }

        void DisplayAuto()
        {
            aut = automobiles[a];
            numberLabel.Text = (a+1).ToString();
            descripLabel.Text = aut.Description;
            listPriceLabel.Text = aut.ListPrice.ToString("c");
            profitLabel.Text = aut.Profit.ToString("c");

            if (a >= automobiles.Count() - 1)
            {
                nextButton.Enabled = false;
                lastButton.Enabled = false;
            }
            else
            {
                nextButton.Enabled = true;
                lastButton.Enabled = true;
            }

            if (a <= 0)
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
            a = 0;
            DisplayAuto();
        }

        private void previousButton_Click(object sender, EventArgs e)
        {
            a -= 1;
            DisplayAuto();
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            a += 1;
            DisplayAuto();
        }

        private void lastButton_Click(object sender, EventArgs e)
        {
            a = automobiles.Count() - 1;
            DisplayAuto();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            descripListBox.Items.Clear();

            for (int i = 0; i < automobiles.Count(); i++)
            {
                if (automobiles[i].Cost < double.Parse(priceTextBox.Text))
                {
                    DisplayAuto();
                    descripListBox.Items.Add(automobiles[i].Description);
                }
            }
        }

        private void descripListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (descripListBox.SelectedIndex != -1)
            {
                string selectedDescription = descripListBox.SelectedItem.ToString();

                for (int i = 0; i < automobiles.Count; i++)
                {
                    if (automobiles[i].Description == selectedDescription)
                    {
                        a = i;
                        break;
                    }
                }

                DisplayAuto();
            }
        }
    }
}
