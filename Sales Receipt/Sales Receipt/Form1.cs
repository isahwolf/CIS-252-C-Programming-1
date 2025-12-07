using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sales_Receipt
{
    public partial class Form1 : Form
    {
        //Sales Receipt, By Isaiah Wolf
        public Form1()
        {
            InitializeComponent();
        }
        List<string> itemList = new List<string>();
        List<double> amountList = new List<double>();
        double taxRate = 0.07;
        private void saleButton_Click(object sender, EventArgs e)
        {
            itemList.Add(itemTextBox.Text);
            amountList.Add(double.Parse(amountTextBox.Text));


            itemTextBox.Clear();
            amountTextBox.Clear();


            UpdateSalesReceipt();
        }
        private void UpdateSalesReceipt()
        {

            salesListBox.Items.Clear();

            salesListBox.Items.Add("Sales Receipt");
            salesListBox.Items.Add(new string('-', 30));


            for (int i = 0; i < itemList.Count; i++)
            {
                string item = itemList[i];
                double amount = amountList[i];
                salesListBox.Items.Add($"{item.PadRight(20)} {amount.ToString("C").PadLeft(10)}");
            }


            double subtotal = CalculateSubtotal();
            double salesTax = subtotal * taxRate;
            double totalSale = subtotal + salesTax;


            salesListBox.Items.Add(new string('-', 30));
            salesListBox.Items.Add($"Subtotal:".PadRight(20) + $"{subtotal.ToString("C").PadLeft(10)}");
            salesListBox.Items.Add($"Sales Tax:".PadRight(20) + $"{salesTax.ToString("C").PadLeft(10)}");
            salesListBox.Items.Add($"Total Sale:".PadRight(20) + $"{totalSale.ToString("C").PadLeft(10)}");
        }
        private double CalculateSubtotal()
        {
            double subtotal = 0;
            foreach (double amount in amountList)
            {
                subtotal += amount;
            }
            return subtotal;
        }

        private void salesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
