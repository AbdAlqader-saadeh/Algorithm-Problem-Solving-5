using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Game_Result()
        {

        }
        private void Form_Paint(object sender, PaintEventArgs e)
        {
            Pen Pen = new Pen(Color.White, 10);

            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(Pen, 400, 100, 400, 400);
            e.Graphics.DrawLine(Pen, 600, 100, 600, 400);
            e.Graphics.DrawLine(Pen, 300, 300, 700, 300);
            e.Graphics.DrawLine(Pen, 300, 180, 700, 180);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);


                pictureBox1.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox1.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);


            }
        }

        private void pb2(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox5.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result();

            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox5.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);


            }
        }

        private void pb2_click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox4.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result_O(sender, e);


            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox4.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);


            }
        }

        private void pb4_click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox6.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result();

            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox6.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);


            }
        }

        private void pb5_click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox2.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result();

            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox2.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);


            }
        }

        private void pb6_click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox3.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result();

            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox3.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);


            }
        }

        private void pb7_click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox8.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result();

            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox8.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);


            }
        }

        private void pb8_click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox7.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result();

            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox7.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);


            }
        }

        private void pb9_click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox9.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result();


            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox9.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);

            }
        }

        private void pb_click(object sender, EventArgs e)
        {
            if (Game_Status.Text == "Player 1")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.x_5982;
                pic.Tag = "X";
                Game_Result_X(sender, e);

                pictureBox9.Image = Resources.x_5982;
                Game_Status.Text = "Player 2";
                Game_Result();


            }
            else if (Game_Status.Text == "Player 2")
            {
                PictureBox pic = (PictureBox)sender;
                pic.Image = Properties.Resources.Letter_O_icon_34802;
                pic.Tag = "O";

                pictureBox9.Image = Resources.Letter_O_icon_34802;
                Game_Status.Text = "Player 1";
                Game_Result_O(sender, e);

            }
        }


        void Reset_Game()
        {
            Result_Game.Text = "In Progress";
            Game_Status.Text = "Player 1";

            pictureBox1.Image = Resources.help_question_15583;
            pictureBox2.Image = Resources.help_question_15583;
            pictureBox3.Image = Resources.help_question_15583;
            pictureBox4.Image = Resources.help_question_15583;
            pictureBox5.Image = Resources.help_question_15583;
            pictureBox6.Image = Resources.help_question_15583;
            pictureBox6.Image = Resources.help_question_15583;
            pictureBox7.Image = Resources.help_question_15583;
            pictureBox8.Image = Resources.help_question_15583;
            pictureBox9.Image = Resources.help_question_15583;

            pictureBox1.Tag = "";
            pictureBox2.Tag = "";
            pictureBox3.Tag = "";
            pictureBox4.Tag = "";
            pictureBox5.Tag = "";
            pictureBox6.Tag = "";
            pictureBox7.Tag = "";
            pictureBox8.Tag = "";
            pictureBox9.Tag = "";

            pictureBox1.BackColor = Color.Black;
            pictureBox2.BackColor = Color.Black;
            pictureBox3.BackColor = Color.Black;
            pictureBox4.BackColor = Color.Black;
            pictureBox5.BackColor = Color.Black;
            pictureBox6.BackColor = Color.Black;
            pictureBox7.BackColor = Color.Black;
            pictureBox8.BackColor = Color.Black;
            pictureBox9.BackColor = Color.Black;

        }

        bool IsX(PictureBox pb)
        {
            return pb.Tag != null && pb.Tag.ToString() == "X";
        }

        bool IsO(PictureBox pb)
        {
            return pb.Tag != null && pb.Tag.ToString() == "O";
        }

        private void Game_Result_X(object sender, EventArgs e)
        {
            if (IsX(pictureBox1) && IsX(pictureBox6) && IsX(pictureBox8))
            {
                pictureBox1.BackColor = Color.Green;
                pictureBox6.BackColor = Color.Green;
                pictureBox8.BackColor = Color.Green;
                Result_Game.Text = "Player 1";

                MessageBox.Show("Player 1 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsX(pictureBox1) && IsX(pictureBox4) && IsX(pictureBox5))
            {
                pictureBox1.BackColor = Color.Green;
                pictureBox5.BackColor = Color.Green;
                pictureBox4.BackColor = Color.Green;
                Result_Game.Text = "Player 1";

                MessageBox.Show("Player 1 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsX(pictureBox5) && IsX(pictureBox2) && IsX(pictureBox7))
            {
                pictureBox5.BackColor = Color.Green;
                pictureBox2.BackColor = Color.Green;
                pictureBox7.BackColor = Color.Green;
                Result_Game.Text = "Player 1";

                MessageBox.Show("Game Over", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsX(pictureBox4) && IsX(pictureBox3) && IsX(pictureBox9 ))
            {
                pictureBox4.BackColor = Color.Green;
                pictureBox3.BackColor = Color.Green;
                pictureBox9.BackColor = Color.Green;
                Result_Game.Text = "Player 1";

                MessageBox.Show("Player 1 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsX(pictureBox6) && IsX(pictureBox2) && IsX(pictureBox3))
            {
                pictureBox2.BackColor = Color.Green;
                pictureBox6.BackColor = Color.Green;
                pictureBox3.BackColor = Color.Green;

                Result_Game.Text = "Player 1";
                MessageBox.Show("Game Over", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsX(pictureBox7) && IsX(pictureBox8) && IsX(pictureBox9))
            {
                pictureBox7.BackColor = Color.Green;
                pictureBox9.BackColor = Color.Green;
                pictureBox8.BackColor = Color.Green;
                Result_Game.Text = "Player 1";

                MessageBox.Show("Player 1 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (IsX(pictureBox1) && IsX(pictureBox2) && IsX(pictureBox9))
            {
                pictureBox1.BackColor = Color.Green;
                pictureBox2.BackColor = Color.Green;
                pictureBox9.BackColor = Color.Green;
                Result_Game.Text = "Player 1";

                MessageBox.Show("Player 1 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (IsX(pictureBox4) && IsX(pictureBox2) && IsX(pictureBox8))
            {
                pictureBox4.BackColor = Color.Green;
                pictureBox2.BackColor = Color.Green;
                pictureBox8.BackColor = Color.Green;
                Result_Game.Text = "Player 1";

                MessageBox.Show("Player 1 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void Game_Result_O(object sender, EventArgs e)
        {
            if (IsO(pictureBox1) && IsO(pictureBox6) && IsO(pictureBox8))
            {
                pictureBox1.BackColor = Color.Green;
                pictureBox6.BackColor = Color.Green;
                pictureBox8.BackColor = Color.Green;
                Result_Game.Text = "Player 2";

                MessageBox.Show("Player 2 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsO(pictureBox1) && IsO(pictureBox4) && IsO(pictureBox5))
            {
                pictureBox1.BackColor = Color.Green;
                pictureBox5.BackColor = Color.Green;
                pictureBox4.BackColor = Color.Green;
                Result_Game.Text = "Player 2";

                MessageBox.Show("Player 2 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsO(pictureBox5) && IsO(pictureBox2) && IsO(pictureBox7))
            {
                pictureBox5.BackColor = Color.Green;
                pictureBox2.BackColor = Color.Green;
                pictureBox7.BackColor = Color.Green;
                Result_Game.Text = "Player 2";

                MessageBox.Show("Player 2 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsO(pictureBox4) && IsO(pictureBox3) && IsO(pictureBox9 ))
            {
                pictureBox4.BackColor = Color.Green;
                pictureBox3.BackColor = Color.Green;
                pictureBox9.BackColor = Color.Green;
                Result_Game.Text = "Player 2";

                MessageBox.Show("Player 2 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsO(pictureBox6) && IsO(pictureBox2) && IsO(pictureBox3))
            {
                pictureBox2.BackColor = Color.Green;
                pictureBox6.BackColor = Color.Green;
                pictureBox3.BackColor = Color.Green;

                Result_Game.Text = "Player 2";
                MessageBox.Show("Player 2 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (IsO(pictureBox7) && IsO(pictureBox8) && IsO(pictureBox9))
            {
                pictureBox7.BackColor = Color.Green;
                pictureBox9.BackColor = Color.Green;
                pictureBox8.BackColor = Color.Green;
                Result_Game.Text = "Player 2";

                MessageBox.Show("Player 2 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (IsO(pictureBox1) && IsO(pictureBox2) && IsO(pictureBox9))
            {
                pictureBox1.BackColor = Color.Green;
                pictureBox2.BackColor = Color.Green;
                pictureBox9.BackColor = Color.Green;
                Result_Game.Text = "Player 2";

                MessageBox.Show("Player 2 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (IsO(pictureBox4) && IsO(pictureBox2) && IsO(pictureBox8))
            {
                pictureBox4.BackColor = Color.Green;
                pictureBox2.BackColor = Color.Green;
                pictureBox8.BackColor = Color.Green;
                Result_Game.Text = "Player 2";

                MessageBox.Show("Player 2 Is Win", "Game Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reset_Game();
        }
    }
}
