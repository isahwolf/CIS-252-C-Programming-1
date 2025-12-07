using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chocolates
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Chocolates, by Isaiah Wolf
        private void enterButton_Click(object sender, EventArgs e)
        {
            double dozen;
            double number;
            double costWithoutDiscount;
            double costPerDozen = 3.75;
            double costOfPack = 2.50;
            double discount = 3.00;

            dozen = double.Parse(chocPerBoxTextBox.Text);

            if (!double.TryParse(chocPerBoxTextBox.Text, out dozen) || dozen < 1 || dozen > 4)
            {
                MessageBox.Show("Please enter a valid number of dozens per box (1-4).");
            }


            for (number = 1; number <= 10; number++)
            {
                costWithoutDiscount = number * (dozen * costPerDozen + costOfPack);

                double cost;
                if (number >= 8)
                {
                    cost = costWithoutDiscount - discount;
                }
                else
                {
                    cost = costWithoutDiscount;
                }
                chocListBox.Items.Add($"{number} box for ${(cost).ToString("0.00")}");
            }
        }

        private void chocPerBoxTextBox_TextChanged(object sender, EventArgs e)
        {
            chocListBox.Items.Clear();
        }
    }
}
