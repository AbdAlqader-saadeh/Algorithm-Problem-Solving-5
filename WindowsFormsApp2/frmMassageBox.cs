using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class frmMassageBox : Form
    {
        public frmMassageBox()
        {
            InitializeComponent();
        }

        private void btnMassageBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("this is a New Massage!");
        }

        private void btnMassageBoxTitle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("this is a New Massage!" , "This is a Title");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure!","Confirm" , MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                MessageBox.Show("User Enter Ok");
            }
            else
            {
                MessageBox.Show("User Enter Cancel");

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure!", "Confirm", MessageBoxButtons.OKCancel , MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("User Enter Ok");
            }
            else
            {
                MessageBox.Show("User Enter Cancel");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure!", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question , MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                MessageBox.Show("User Enter Ok");
            }
            else
            {
                MessageBox.Show("User Enter Cancel");
            }
        }
    }
}
