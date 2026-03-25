using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class frmToDoList : Form
    {
        public frmToDoList()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Add(textBox1.Text);
            textBox1.Text = "";

            int UnCheckedItems = checkedListBox1.Items.Count - checkedListBox1.CheckedItems.Count;

            label4.Text = UnCheckedItems.ToString();
            label5.Text = checkedListBox1.CheckedItems.Count.ToString();
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int UnCheckedItems = checkedListBox1.Items.Count - checkedListBox1.CheckedItems.Count;

            label4.Text = UnCheckedItems.ToString();
            label5.Text = checkedListBox1.CheckedItems.Count.ToString();


            if (progressBar1.Value < progressBar1.Maximum)
            {
                Thread.Sleep(300); // 1 / 2 second for increase the value
                progressBar1.Value = Convert.ToInt32((((float)checkedListBox1.CheckedItems.Count / checkedListBox1.Items.Count) * 100 ));
                label6.Text = (((float)checkedListBox1.CheckedItems.Count / checkedListBox1.Items.Count) * 100) + "%";
                progressBar1.Refresh();
                label6.Refresh();
            }
            

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }

            int UnCheckedItems = checkedListBox1.Items.Count - checkedListBox1.CheckedItems.Count;

            label4.Text = UnCheckedItems.ToString();
            label5.Text = checkedListBox1.CheckedItems.Count.ToString();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, true);
            }

            int UnCheckedItems = checkedListBox1.Items.Count - checkedListBox1.CheckedItems.Count;

            label4.Text = UnCheckedItems.ToString();
            label5.Text = checkedListBox1.CheckedItems.Count.ToString();
        }
    }
}
