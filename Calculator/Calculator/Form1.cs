namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void addButton_Click(object sender, EventArgs e)
        {
            //Calculator, by Isaiah Wolf
            int first;
            int second;
            int total;


            first = int.Parse(firstTextBox.Text);
            second = int.Parse(secondTextBox.Text);

            total = first + second;

            totalLabel.Text = ((first.ToString()) + " + " + (second.ToString()) + " = " + (total.ToString()));

        }

        private void subButton_Click(object sender, EventArgs e)
        {
            int first;
            int second;
            int total;


            first = int.Parse(firstTextBox.Text);
            second = int.Parse(secondTextBox.Text);

            total = first - second;

            totalLabel.Text = ((first.ToString()) + " - " + (second.ToString()) + " = " + (total.ToString()));
        }

        private void multipleButton_Click(object sender, EventArgs e)
        {
            int first;
            int second;
            int total;


            first = int.Parse(firstTextBox.Text);
            second = int.Parse(secondTextBox.Text);

            total = first * second;

            totalLabel.Text = ((first.ToString()) + " x " + (second.ToString()) + " = " + (total.ToString()));
        }

        private void firstTextBox_TextChanged(object sender, EventArgs e)
        {
            totalLabel.Text = "";
        }

        private void secondTextBox_TextChanged(object sender, EventArgs e)
        {
            totalLabel.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
