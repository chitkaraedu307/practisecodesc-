using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;


namespace WindowsFormsApp1
{
    public partial class regexdem_ : Form
    {
        public regexdem_()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {//only alphabets
            //Regex.IsMatch,Regex.Matches,Regex.Match
          if(  Regex.IsMatch(textBox1.Text , "^[a-zA-Z]+$")){
                label1.Text="valid";

            }
            else
            {
                label1.Text = "Invalid";
            }

        }
        private void button2_Click_1(object sender, EventArgs e)
        {//only alphabets
         //Regex.IsMatch,Regex.Matches,Regex.Match
            if (Regex.IsMatch(textBox1.Text, "^[0-9]+$"))
            {
                label1.Text = "valid";

            }
            else
            {
                label1.Text = "Invalid";
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {//only alphabets
         //Regex.IsMatch,Regex.Matches,Regex.Match
            if (Regex.IsMatch(textBox1.Text, "^[a-zA-z]{1,5}$"))
            {
                label1.Text = "valid";

            }
            else
            {
                label1.Text = "Invalid";
            }

        }
        private void button4_Click(object sender, EventArgs e)
        {//only alphabets
         //Regex.IsMatch,Regex.Matches,Regex.Match
            if (Regex.IsMatch(textBox1.Text, "^[a-zA-z]{3}_[0-9]{4}$"))
            {
                label1.Text = "valid";

            }
            else
            {
                label1.Text = "Invalid";
            }

        }
        private void button5_Click(object sender, EventArgs e)
        {//only alphabets
         //Regex.IsMatch,Regex.Matches,Regex.Match
            if (Regex.IsMatch(textBox1.Text, "^[A-Za-z0-9_.]+@[a-z]+.[a-z]+$"))
            {
                label1.Text = "valid";

            }
            else
            {
                label1.Text = "Invalid";
            }

        }
        private void button6_Click(object sender, EventArgs e)
        {//only alphabets
         //Regex.IsMatch,Regex.Matches,Regex.Match
            if (Regex.IsMatch(textBox1.Text, "^(https?:\\/\\/)?([\\w\\-]+\\.)+[\\w\\-]+(\\/[\\w\\-._~:/?#[\\]@!$&'()*+,;=]*)?$"))
            {
                label1.Text = "valid";

            }
            else
            {
                label1.Text = "Invalid";
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Match m = Regex.Match(textBox1.Text, @"\d+");
            if (m.Success)
            {
                label1.Text=m.Value;
            }
            else
            {
                label1.Text = "no such data";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Match m = Regex.Match(textBox1.Text, @"\w+");
            if (m.Success)
            {
                label1.Text = m.Value;
            }
            else
            {
                label1.Text = "no such data";
            }

        }

        private void button9_Click(object sender, EventArgs e)
        {
            MatchCollection matches = Regex.Matches(textBox1.Text, @"\d+");
            if (matches.Count > 0)
            {
                label1.Text = string.Join(", ", matches.Cast<Match>().Select(m => m.Value));
            }
            else
            {
                label1.Text = "no such data";
            }
        }


        private void button10_Click(object sender, EventArgs e)
        {
            MatchCollection matches = Regex.Matches(textBox1.Text, @"\w+");
            if (matches.Count > 0)
            {
                label1.Text = string.Join(", ", matches.Cast<Match>().Select(m => m.Value));
            }
            else
            {
                label1.Text = "no such data";
            }
        }

    }
}
