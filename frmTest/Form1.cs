using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tbMessage.Focus();

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            tbMessage.Font = new Font(tbMessage.Font, tbMessage.Font.Style ^ FontStyle.Italic); 

        }

        private void button2_Click(object sender, EventArgs e)
        {
            tbMessage.Font = new Font(tbMessage.Font, tbMessage.Font.Style ^ FontStyle.Underline); 

        }

        private void Changed_Text(object sender, EventArgs e)
        {
            tbMessage.Font = new Font(tbMessage.Font, tbMessage.Font.Style ^ FontStyle.Bold); 
                
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            tbMessage.TextAlign = HorizontalAlignment.Right;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tbMessage.TextAlign = HorizontalAlignment.Center;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            tbMessage.TextAlign = HorizontalAlignment.Left;

        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"To : {textBox1.Text} \n\n{tbMessage.Text}", $"{textBox2.Text}", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
        }
    }
}
