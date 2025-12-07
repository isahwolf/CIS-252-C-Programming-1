namespace Car_Loan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        //Car Loan, By Isaiah Wolf
        private void analyzeButton_Click(object sender, EventArgs e)
        {
            double annualInterestRate;    //interest rate
            double loanAmount;       //amount of loan
            double monthlylInterestRate;       // monthly interest rate
            double duration;       //duration of the loan in months
            double monthlyPay;  //monthly payment
            double total;


            if (double.TryParse(loanTextBox.Text, out loanAmount))
            {


                loanAmount = double.Parse(loanTextBox.Text);
                annualInterestRate = double.Parse(interestTextBox.Text);
                duration = double.Parse(durationTextBox.Text);
                monthlylInterestRate = (annualInterestRate / 100) / 12;

                double balance = loanAmount;
                int monthsPassed = 0;

                if (annualInterestRate >= 0 && annualInterestRate <= 100)
                {
                    monthlyPay = (loanAmount * monthlylInterestRate) / (1 - Math.Pow(1 + monthlylInterestRate, -duration));
                    total = duration * monthlyPay - loanAmount;

                    while (monthsPassed < 9 && balance > 0)
                    {
                        double interest = balance + total;
                        double principal = monthlyPay;
                        balance -= principal;

                        balanceListBox.Items.Add($"{monthsPassed}                   ${(interest -= principal).ToString("0.00")}");

                        monthsPassed++;
                    }

                    monthlyLabel.Text = monthlyPay.ToString("c");
                    totalInterestLabel.Text = total.ToString("c");
                }
                else
                {
                    MessageBox.Show("Interest Rate must be between 0 and 100.");
                }
            }
            else
            {
                MessageBox.Show("Numeric input required.");
            }
        }

        private void loanTextBox_TextChanged(object sender, EventArgs e)
        {
            monthlyLabel.Text = "";
            totalInterestLabel.Text = "";
            balanceListBox.Items.Clear();
        }

        private void interestTextBox_TextChanged(object sender, EventArgs e)
        {
            monthlyLabel.Text = "";
            totalInterestLabel.Text = "";
            balanceListBox.Items.Clear();
        }

        private void durationTextBox_TextChanged(object sender, EventArgs e)
        {
            monthlyLabel.Text = "";
            totalInterestLabel.Text = "";
            balanceListBox.Items.Clear();
        }

        private void balanceListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
