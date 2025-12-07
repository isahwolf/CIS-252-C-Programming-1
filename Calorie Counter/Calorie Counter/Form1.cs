using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Calorie_Counter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Calorie Counter, By Isaiah Wolf
        private void calculateButton_Click(object sender, EventArgs e)
        {
            InputGrams();

            if (TestGrams())
            {
                double total = FindCalories(double.Parse(carbTextBox.Text), double.Parse(fatTextBox.Text));
                outputLabel.Text = total.ToString();
            }
            else
            {
                MessageBox.Show("Gram Values must be positive");
            }
        }

        void InputGrams()
        {
            double carbGrams = double.Parse(carbTextBox.Text);
            double fatGrams = double.Parse(fatTextBox.Text);
        }

        double FindCalories(double carbGrams, double fatGrams)
        {
            double calories;

            calories = (carbGrams * 4) + (fatGrams * 9);

            return calories;
        }

        bool TestGrams()
        {
            int carbGrams = int.Parse(carbTextBox.Text);
            int fatGrams = int.Parse(fatTextBox.Text);

            return (carbGrams > 0 && fatGrams > 0);
        }

        private void carbTextBox_TextChanged(object sender, EventArgs e)
        {
            outputLabel.Text = "";
        }

        private void fatTextBox_TextChanged(object sender, EventArgs e)
        {
            outputLabel.Text = "";
        }
    }
}
