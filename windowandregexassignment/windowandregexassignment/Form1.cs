using System;
using System.Collections.Specialized;
using System.Text.RegularExpressions;

namespace windowandregexassignment
{
    public partial class Form1 : Form
    {
        int count;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

         


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (count < 3)
            {
                if(textBox1.Text == "Administrator" && textBox2.Text == "India*123")
                {
                    
                        MessageBox.Show("valid user");
                    }
                    else
                    {
                        MessageBox.Show("invalid user credentials");
                    count++;
                    }

            
                


            }
            else
            {
                Application.Exit();
            }


        }

    }
}


