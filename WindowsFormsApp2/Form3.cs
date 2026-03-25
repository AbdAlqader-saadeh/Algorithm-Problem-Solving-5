using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2.Properties;

namespace WindowsFormsApp2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Change_Content(object sender, EventArgs e)
        {
            if (rdBoy.Checked)
            {
                pictureBox1.Image = Resources.Boy;
                label1.Text = rdBoy.Text;
            }
            if (rbGirl.Checked)
            {
                pictureBox1.Image = Resources.Girl;
                label1.Text = rbGirl.Text;
            }
            if (rbBook.Checked)
            {
                pictureBox1.Image = Resources.Book;
                label1.Text = rbBook.Text;
            }
            if (rbPen.Checked)
            {
                pictureBox1.Image = Resources.Pen;
                label1.Text = rbPen.Text;
            }
        }
    }
}
