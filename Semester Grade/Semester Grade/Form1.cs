using System.Runtime.ExceptionServices;
using static System.Formats.Asn1.AsnWriter;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Semester_Grade
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Semester Grade, By Isaiah Wolf
        private void calculateButton_Click(object sender, EventArgs e)
        {
            double first = double.Parse(firstTextBox.Text);
            double second = double.Parse(secondTextBox.Text);
            double third = double.Parse(thirdTextBox.Text);

            double avrge = Average(first, second, third);

            char grade = LetterGrade(avrge);

            DisplayResults(nameTextBox.Text, grade);

        }
        double Average(double grade1, double grade2, double grade3)
        {
            double lowestGrade = Math.Min(grade1, Math.Min(grade2, grade3));
            double a;
            a = (grade1 + grade2 + grade3 - lowestGrade) / 2.0;
            return a;
        }
        char LetterGrade(double numericAverage)
        {
            char letterGrade;

            if (numericAverage >= 90)
            {
                letterGrade = 'A';
            }
            else if (numericAverage >= 80)
            {
                letterGrade = 'B';
            }
            else if (numericAverage >= 70)
            {
                letterGrade = 'C';
            }
            else if (numericAverage >= 60)
            {
                letterGrade = 'D';
            }
            else
            {
                letterGrade = 'F';
            }
            return letterGrade;
        }
        void DisplayResults(string name, char letter)
        {
            outputLabel.Text = $"{name}: {letter}";
        }



    }
}
