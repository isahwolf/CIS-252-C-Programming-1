using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Circles
{       //Circles, By Isaiah Wolf
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Circle myCircle = new Circle(5);
        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayCircle();
        }
        
        void DisplayCircle()
        {
            radiusLabel.Text = myCircle.Radius.ToString("n");
            diameterLabel.Text = myCircle.Diameter.ToString("n");
            areaLabel.Text = myCircle.Area.ToString("n");
            circumferenceLabel.Text = myCircle.Circumference.ToString("n");
        }

        private void changeButton_Click(object sender, EventArgs e)
        {
            myCircle.Radius = double.Parse(radiusTextBox.Text);
            DisplayCircle();
            radiusTextBox.Focus();
            radiusTextBox.Clear();
        }
    }
}
