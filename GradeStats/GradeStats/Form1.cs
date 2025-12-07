using System.Windows.Forms;

namespace GradeStats
{
    public partial class Form1 : Form
    {
        //GradeStats, By Isaiah Wolf
        public Form1()
        {
            InitializeComponent();
        }
        string[] names = new string[10];
        int nameIndex = 0;
        double[] scores = new double[10];
        int scoreIndex = 0;
        private void scoreButton_Click(object sender, EventArgs e)
        {

            if (nameIndex < names.Length)
            {
                names[nameIndex] = studentTextBox.Text;
                nameIndex++;


                studentTextBox.Clear();


                UpdateListBox();
            }
            else
            {
                MessageBox.Show("Array is full. You cannot add more values.");
            }
            if (scoreIndex < scores.Length)
            {
                scores[scoreIndex] = double.Parse(scoreTextBox.Text);
                scoreIndex++;


                scoreTextBox.Clear();


                UpdateListBox();
                UpdateStats();
            }
            else
            {
                MessageBox.Show("Array is full. You cannot add more values.");
            }
        }
        void UpdateListBox()
        {

            studentListBox.Items.Clear();


            for (int i = 0; i < Math.Min(nameIndex, scoreIndex); i++)
            {
                studentListBox.Items.Add($"{names[i]} - {scores[i]}");
            }
        }
        void UpdateStats()
        {
            if (scoreIndex > 0)
            {
                double averageScore = scores.Take(scoreIndex).Average();
                double highestScore = scores.Take(scoreIndex).Max();
                double lowestScore = scores.Take(scoreIndex).Min();

                averageLabel.Text = averageScore.ToString("0.0");
                highLabel.Text = highestScore.ToString("0.0");
                lowLabel.Text = lowestScore.ToString("0.0");
            }
            else
            {
                averageLabel.Text = "-";
                highLabel.Text = "-";
                lowLabel.Text = "-";
            }
        }

        private void startOverButton_Click(object sender, EventArgs e)
        {
            studentListBox.Items.Clear();
            averageLabel.Text = "";
            highLabel.Text = "";
            lowLabel.Text = "";
        }
    }
}
