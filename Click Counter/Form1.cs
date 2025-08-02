using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Click_Counter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int currentCount = int.Parse(lblCount.Text); // Use lblCount if you renamed
            currentCount++;
            lblCount.Text = currentCount.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lblCount.Text = "0";
        }

        private void btnSetStart_Click(object sender, EventArgs e)
        {
            int value;
            if (int.TryParse(txtStartValue.Text, out value))
            {
                lblCount.Text = value.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }