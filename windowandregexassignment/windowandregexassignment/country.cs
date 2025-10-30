using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace windowandregexassignment
{



    public partial class country : Form
    {
        List<string> allCountries = new List<string>();
        public country()
        {
            InitializeComponent();
        }

        private void country_Load(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void button3_Click(object sender, EventArgs e)
        {

            List<object> itemsToRemove = new List<object>();

            foreach (var item in listBox1.SelectedItems)
            {
                listBox2.Items.Add(item);
                itemsToRemove.Add(item);
            }

            // Remove items from listBox1 after moving
            foreach (var item in itemsToRemove)
            {
                listBox1.Items.Remove(item);
            }
        }




        private void button1_Click(object sender, EventArgs e)
        {

            List<object> itemsToRemove = new List<object>();

            foreach (var item in listBox2.SelectedItems)
            {
                listBox1.Items.Add(item);
                itemsToRemove.Add(item);
            }

            // Remove items from listBox2 after moving
            foreach (var item in itemsToRemove)
            {
                listBox2.Items.Remove(item);
            }


            string countryName = textBox1.Text.Trim();
            if (!string.IsNullOrEmpty(countryName))
            {
                allCountries.Add(countryName);
                listBox1.Items.Add(countryName);
                textBox1.Clear();
            }


        }



        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            string searchTerm = textBox1.Text.Trim().ToLower();
            listBox3.Items.Clear();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                foreach (string country in allCountries)
                {
                    if (country.ToLower().StartsWith(searchTerm))
                    {
                        listBox3.Items.Add(country);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            string searchTerm = textBox1.Text.Trim().ToLower();
            listBox3.Items.Clear();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                foreach (string country in allCountries)
                {
                    if (country.ToLower().StartsWith(searchTerm))
                    {
                        listBox3.Items.Add(country);
                    }
                }
            }

        }
    }
}

