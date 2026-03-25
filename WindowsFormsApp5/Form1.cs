using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void UpdateTotalPrice()
        {
            int total = 0;


            if (radioButton1.Checked) total += 5;       // Small
            else if (radioButton2.Checked) total += 15; // Medium (عدلتها لـ 15 لتكون منطقية كزيادة، أو اجعلها 10 حسب رغبتك)
            else if (radioButton3.Checked) total += 20; // Large

       
            if (checkBox1.Checked) total += 3;
            if (checkBox3.Checked) total += 4;
            if (checkBox4.Checked) total += 7;
            if (checkBox2.Checked) total += 9;
            if (checkBox5.Checked) total += 10;
            if (checkBox6.Checked) total += 13;

  
            if (radioButton7.Checked) total += 6;

            if (radioButton6.Checked) total += 10;
            else if (radioButton5.Checked) total += 14;

            
            total *= Convert.ToInt32(numericUpDown1.Value);
            label7.Text = total.ToString() + "$";
        }

        private void UserPizzaToppings()
        {
            string Topping = "";

            if (checkBox1.Checked) Topping += "Extra Chees, ";
            if (checkBox2.Checked) Topping += "Olives, ";
            if (checkBox3.Checked) Topping += "Green Peppers, ";
            if (checkBox4.Checked) Topping += "Mushrooms, ";
            if (checkBox5.Checked) Topping += "Tomatoes, ";
            if (checkBox6.Checked) Topping += "Onion, ";

            textBox1.Text = Topping;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked) 
            {
                label3.Text = radioButton1.Text;
                UpdateTotalPrice();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                label3.Text = radioButton2.Text;
                UpdateTotalPrice();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                label3.Text = radioButton3.Text;
                UpdateTotalPrice();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            UserPizzaToppings();
            UpdateTotalPrice();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            UserPizzaToppings();

            UpdateTotalPrice();
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            UserPizzaToppings();

            UpdateTotalPrice();
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            UserPizzaToppings();

            UpdateTotalPrice();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            UserPizzaToppings();

            UpdateTotalPrice();
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton6.Checked)
            {
                label5.Text = radioButton6.Text;
                UpdateTotalPrice();
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked)
            {
                label5.Text = radioButton5.Text;
                UpdateTotalPrice();
            }
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton7.Checked)
            {
                label6.Text = radioButton7.Text;
                UpdateTotalPrice();
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                label6.Text = radioButton4.Text;
                UpdateTotalPrice(); 
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.Enabled = false;

            if (MessageBox.Show("Are You Sure Confirm Order?", "Confirm",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                MessageBox.Show("Order Done", "Order Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                groupBox1.Enabled = true ;

                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
                checkBox5.Checked = false;
                checkBox6.Checked = false;

                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton3.Checked = false;
                radioButton4.Checked = false;
                radioButton5.Checked = false;
                radioButton6.Checked = false;
                radioButton7.Checked = false;

                numericUpDown1.Value = 0;
                label7.Text = "0$";
                label6.Text = "";
                textBox1.Text = "";
                label3.Text = "";
                label5.Text = "";
            }
            else
            {
                MessageBox.Show("The order has been cancelled", "Order Status" , MessageBoxButtons.OK , MessageBoxIcon.Information);
                groupBox1.Enabled = true;


            }

        }

        
        private void label6_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void Text_Changed(object sender, EventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            UserPizzaToppings();
            UpdateTotalPrice();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            groupBox1.Enabled = true;

            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            radioButton7.Checked = false;
            numericUpDown1.Value = 0;

            label7.Text = "0$";
            label6.Text = "";
            textBox1.Text = "";
            label3.Text = "";
            label5.Text = "";

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice(); 
        }
    }
}