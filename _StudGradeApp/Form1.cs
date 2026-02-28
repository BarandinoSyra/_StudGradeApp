using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _StudGradeApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double eng, m, sci, fil, his;

            if (txtName.Text == "" ||
                !double.TryParse(English.Text, out eng) ||
                !double.TryParse(Math.Text, out m) ||
                !double.TryParse(Science.Text, out sci) ||
                !double.TryParse(Filipino.Text, out fil) ||
                !double.TryParse(History.Text, out his))
            {
                MessageBox.Show("Please enter a valid input.");
                return;
            }

            double average = (eng + m + sci + fil + his) / 5;
            string result = (average >= 75) ? "The student passed." : "The student failed.";

            label8.Text = result + Environment.NewLine + "The average of " + txtName.Text + " is " + average.ToString("F2") + ".";

            }
    }
}
