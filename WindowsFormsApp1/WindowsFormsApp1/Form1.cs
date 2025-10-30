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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           DialogResult dr = MessageBox.Show("HAPPY DUSHERA !!!!!","MY GREAT STUDENTS",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2);
      if(dr == DialogResult.Yes)
            {
                button1.BackColor = Color.SeaGreen;

            }
            else if(dr == DialogResult.No)
            {
                button1.BackColor = Color.Yellow;
            }
            else
            {
                button1.BackColor = Color.GreenYellow;
            }
        
        
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox1.Text);
            int b= int.Parse(textBox2.Text);
            textBox3.Text= (a+b).ToString();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
