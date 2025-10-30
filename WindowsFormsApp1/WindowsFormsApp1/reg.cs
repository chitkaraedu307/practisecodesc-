using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class reg : Form
    {
        public reg()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string str = "";
            str = textBox1.Text;
            str += "\n";
            str += textBox2.Text;
            str += "\n";
            if (radioButton1.Checked)
                str += radioButton1.Text;
            else
                str += radioButton2.Text;
            str += "\n";
            str += dateTimePicker1.Text;
            str += "\n";
            str += comboBox1.Text;
            str += "\n";
          
                str += listBox1.Text;
            str += "\n";
            if (checkBox1.Checked)
                str += checkBox1.Text;
             if (checkBox2.Checked)
                str += checkBox2.Text;
            if(checkBox3.Checked)
                str += checkBox3.Text;
            str += "\n";

            label9.Text = str;

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
