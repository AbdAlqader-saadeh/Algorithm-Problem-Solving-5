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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            //Color Black = Color.FromArgb(255 , 0 , 0);
            //Pen Pen = new Pen(Black);
            //Pen.Width = 10;

            ////Pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            //Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            //Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;


            //e.Graphics.DrawLine(Pen, 100, 100, 300, 200);
            //e.Graphics.DrawRectangle(Pen ,200, 200, 300, 300);
            //e.Graphics.DrawEllipse(Pen,200, 50, 100, 120);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionColor = Color.Black;
            richTextBox1.Focus();

            ColorChecked = Color.Black;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionColor = Color.Red;
            richTextBox1.Focus();

            ColorChecked = Color.Red;

        }
        Color ColorChecked;
        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionColor = Color.Yellow;
            richTextBox1.Focus();

            ColorChecked = Color.Yellow;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionColor = Color.Green;
            richTextBox1.Focus();

            ColorChecked = Color.Green;

        }

        bool isDrawing = false;
        Point lastPoint;
        private void Mourse_Down(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            lastPoint = e.Location;
        }

        private void Mouse_Move(object sender, MouseEventArgs e)
        {
            if (isDrawing == true)
            {
                Graphics g = richTextBox1.CreateGraphics();

                if (radioButton1.Checked)
                {

                    SolidBrush penBrush = new SolidBrush(ColorChecked);
                    g.FillEllipse(penBrush, e.X, e.Y, 4, 4); // حجم صغير 4
                }

                else if (radioButton2.Checked)
                {
                    SolidBrush myBrush = new SolidBrush(ColorChecked);
                    int brushThickness = 30;

                    g.FillEllipse(myBrush, e.X - (brushThickness / 2), e.Y - (brushThickness / 2), brushThickness, brushThickness);
                }
                lastPoint = e.Location;
                g.Dispose(); 
            }

        }

        private void Mouse_Hover(object sender, EventArgs e)
        {

        }

        private void Mouse_Up(object sender, MouseEventArgs e)
        {
            isDrawing = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            richTextBox1.ClearUndo();
        }
    }
}
