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
    public partial class frmTimer : Form
    {
        public frmTimer()
        {
            InitializeComponent();
        }
        private int CounterSeconds = 0 , CounterMinutes = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer2.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            timer2.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CounterSeconds++;
            label4.Text = (CounterSeconds < 10) ? $"0 {CounterSeconds.ToString()}" : CounterSeconds.ToString();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                while (CounterMinutes != 5)
                {
                    if (CounterSeconds == 60)
                    {
                        CounterSeconds = 0;
                        CounterMinutes++;

                        label1.Text = (CounterMinutes < 10) ? $"0 {CounterMinutes.ToString()}" : CounterMinutes.ToString();
                    }
                }
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                while (CounterMinutes != 10)
                {
                    if (CounterSeconds == 60)
                    {
                        CounterSeconds = 0;
                        CounterMinutes++;

                        label1.Text = (CounterMinutes < 10) ? $"0 {CounterMinutes.ToString()}" : CounterMinutes.ToString();
                    }
                }
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                while (CounterMinutes != 20)
                {
                    if (CounterSeconds == 60)
                    {
                        CounterSeconds = 0;
                        CounterMinutes++;

                        label1.Text = (CounterMinutes < 10) ? $"0 {CounterMinutes.ToString()}" : CounterMinutes.ToString();
                    }
                }
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                while (CounterMinutes != 30)
                {
                    if (CounterSeconds == 60)
                    {
                        CounterSeconds = 0;
                        CounterMinutes++;

                        label1.Text = (CounterMinutes < 10) ? $"0 {CounterMinutes.ToString()}" : CounterMinutes.ToString();
                    }
                }
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                while (CounterMinutes != 45)
                {
                    if (CounterSeconds == 60)
                    {
                        CounterSeconds = 0;
                        CounterMinutes++;

                        label1.Text = (CounterMinutes < 10) ? $"0 {CounterMinutes.ToString()}" : CounterMinutes.ToString();
                    }
                }
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                while (CounterMinutes != 60)
                {
                    if (CounterSeconds == 60)
                    {
                        CounterSeconds = 0;
                        CounterMinutes++;

                        label1.Text = (CounterMinutes < 10) ? $"0 {CounterMinutes.ToString()}" : CounterMinutes.ToString();
                    }
                }
            }

            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                label1.Text = "";
            }
        }
    }
}
