namespace SumOfFive
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //SumOfFive, By Isaiah Wolf
        int[] numbers = new int[5];
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void sumButton_Click(object sender, EventArgs e)
        {
            int sum = 0;
            string output = "";

            numbers[0] = int.Parse(textBox1.Text);
            numbers[1] = int.Parse(textBox2.Text);
            numbers[2] = int.Parse(textBox3.Text);
            numbers[3] = int.Parse(textBox4.Text);
            numbers[4] = int.Parse(textBox5.Text);

            //calculates the sum of the numbers 
            foreach (int num in numbers)
            {
                sum += num;
            }

            //displays the all the numbers and sum
            for (int i = 0; i < numbers.Length; i++)
            {
                output += numbers[i];
                if (i < numbers.Length - 1)
                {
                    output += " + ";
                }
            }

            output += " = " + sum;

            outputLabel.Text = output;
        }
    }
}
