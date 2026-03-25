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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void btnshowpart1_Click(object sender, EventArgs e)
        {
            Form frm = new Form1();
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm = new Form1();
            frm.ShowDialog();
        }

        private void btnMassageBox_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmMassageBox();
            frm1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form frm2 = new From2();
            frm2.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form frm3 = new Form3();
            frm3.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form frm4 = new Form4();
            frm4.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form frm5 = new frmMaskTB();
            frm5.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form frm6 = new frmComboBox();
            frm6.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form frm7 = new frmLinkLabel();
            frm7.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form frm8 = new frmCheckedListBox();
            frm8.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form frm9 = new frmToDoList();
            frm9.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form frm10 = new frmCalculateAge();
            frm10.ShowDialog();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form frm10 = new frmMonthsCalender();
            frm10.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form frm10 = new frmTimer();
            frm10.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Form frm10 = new frmCalculateAge();
            frm10.ShowDialog();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Form frm11 = new frmNotifyIcon();
            frm11.ShowDialog();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Form frm12 = new frmTreeView();
            frm12.ShowDialog();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Form frm13 = new frmProgressBar();
            frm13.ShowDialog();
        }

        private void button17_Click_1(object sender, EventArgs e)
        {
            Form frm13 = new frmProgressBar();
            frm13.ShowDialog();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Form frm14 = new frmListView();
            frm14.ShowDialog();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            Form frm15 = new frmErrorProvider();
            frm15.ShowDialog();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            Form frm16 = new frmTrackBar();
            frm16.ShowDialog();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Form frm17 = new NumericUpDown();
            frm17.ShowDialog();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            Form frm18 = new frmTabsControls();
            frm18.ShowDialog();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            Form frm19 = new frmGroupPanel();
            frm19.ShowDialog();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            Form frm20 = new frmDialog();
            frm20.ShowDialog(); 
        }

        private void button25_Click(object sender, EventArgs e)
        {
            Form frm21 = new frmMDIContainer();
            frm21.ShowDialog();
        }
    }
}
