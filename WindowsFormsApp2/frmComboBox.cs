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
    public partial class frmComboBox : Form
    {
        public frmComboBox()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private Image GetImageByIndex(int Index)
        {
            switch (Index)
            {
                case 0:
                    return Resources.Book;
                    break;
                case 1:
                    return Resources.Boy;
                    break;
                case 2:
                    return Resources.Girl;
                    break;
                case 3:
                    return Resources.Pen;
                    break;
                default:
                    return null;
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = GetImageByIndex(comboBox1.SelectedIndex);
            label2.Text = comboBox1.Text;
        }

        private void frmComboBox_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }
    }
}
