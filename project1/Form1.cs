using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        { //A simple program that calculates net scores for selected subjects with a single button click
            double mathTrue,biologyTrue;
            double mathFalse, biologyFalse;
            double mathNet, biologyNet;
            mathTrue = Convert.ToDouble(textBox1.Text);
            mathFalse = Convert.ToDouble(textBox2.Text);
            mathNet = (mathTrue - (mathFalse / 4));
            textBox3.Text = mathNet.ToString();
            biologyTrue = Convert.ToDouble(textBox4.Text);
            biologyFalse = Convert.ToDouble(textBox5.Text);
            biologyNet = (biologyTrue - (biologyFalse / 4));
            textBox6.Text = biologyNet.ToString();
            if (mathTrue + mathFalse > 40 || biologyTrue + biologyFalse > 40)
            {
                MessageBox.Show("The total number of questions cannot exceed 40!", "Question Limit Error");
                textBox3.Clear();
                textBox6.Clear();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
