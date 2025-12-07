namespace Present_Value
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Present Value, By Isaiah Wolf
        private void calculateButton_Click(object sender, EventArgs e)
        {
                double presentValue;

                double r = double.Parse(interestTextBox.Text);
                double f = double.Parse(futureTextBox.Text);
                double n = double.Parse(yearTextBox.Text);

                presentValue = Present(f, r, n);
                
                outputLabel.Text = "The Amount to Deposit Today is " + presentValue.ToString("c");
            
            
            double Present(double f, double r, double n)
            {
                presentValue = (f / (Math.Pow(1 + (r/100), n)));
                return presentValue;
            }
        }
    }
}
