using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using X_OClassLibrary;

namespace X_OWindowsFormsApp
{
    public partial class MainForm : Form
    {
        public List<User> Players = new List<User>();
        public int size = 80;
        int choice = 9;
        int countX = 0;
        int countO = 0;
        bool winnerX=false;

        public MainForm()
        {
            InitializeComponent();
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            GetVoice((PictureBox)sender);
        }

        private void GetVoice(PictureBox clickedPictureBox)
        {
            if (clickedPictureBox.Image != null)
            {
                MessageBox.Show("Вы не можете совершить ход на эту клетку!", "Ошибка!");
            }
            else
            {
                if (choice % 2 != 0)
                {
                    clickedPictureBox.Image = Image.FromFile("C:\\Users\\Dacha\\source\\repos\\Dashok-Inflow\\X-O\\X-OWindowsFormsApp\\X-OWindowsFormsApp\\Resources\\крестик.png");
                    clickedPictureBox.Image.Tag = "крестик";
                    choice--;
                    countX++;
                }
                else
                {
                    clickedPictureBox.Image = Image.FromFile("C:\\Users\\Dacha\\source\\repos\\Dashok-Inflow\\X-O\\X-OWindowsFormsApp\\X-OWindowsFormsApp\\Resources\\нолик.png");
                    clickedPictureBox.Image.Tag = "нолик";
                    choice--;
                    countO++;
                }

                if (EndGame() && countX > countO)
                {
                    winnerX = true;
                    WinnerOfGame(winnerX);
                    
                }
                else if (EndGame())
                {
                    WinnerOfGame(winnerX);
                }
                else if (NotWinner())
                {
                    MessageBox.Show("Победителя нет", "Ничья!");
                    GameOver();
                }
            }
        }

        private bool EndGame()
        {
            return CompareImage(pictureBox1, pictureBox2) && CompareImage(pictureBox2, pictureBox3) ||
                CompareImage(pictureBox4, pictureBox5) && CompareImage(pictureBox5, pictureBox6) ||
                CompareImage(pictureBox5, pictureBox6) && CompareImage(pictureBox7, pictureBox8) ||
                CompareImage(pictureBox1, pictureBox6) && CompareImage(pictureBox6, pictureBox9) ||
                CompareImage(pictureBox2, pictureBox5) && CompareImage(pictureBox5, pictureBox8) ||
                CompareImage(pictureBox3, pictureBox4) && CompareImage(pictureBox4, pictureBox7) ||
                CompareImage(pictureBox1, pictureBox5) && CompareImage(pictureBox5, pictureBox7) ||
                CompareImage(pictureBox3, pictureBox5) && CompareImage(pictureBox5, pictureBox9);
        }

        private bool NotWinner()
        {
            return pictureBox1.Image != null && pictureBox2.Image != null && pictureBox3.Image != null &&
                pictureBox4.Image != null && pictureBox5.Image != null && pictureBox6.Image != null &&
                pictureBox7.Image != null && pictureBox8.Image != null && pictureBox9.Image != null;
        }

        private bool CompareImage(PictureBox pic1, PictureBox pic2)
        {

            if (pic1.Image != null && pic2.Image != null)
            {
                using (Bitmap bmp1 = new Bitmap(pic1.Image))
                using (Bitmap bmp2 = new Bitmap(pic2.Image))
                {
                    for (int k = 0; k < size; k++)
                    {
                        for (int i = 0; i < size; i++)
                        {
                            if (bmp1.GetPixel(k, i) == bmp2.GetPixel(k, i)) return true;
                        }
                    }
                }
            }

            return false;
        }

        private void repeatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            WelcomeForm welcomeForm = new WelcomeForm();
            welcomeForm.ShowDialog();
            Players=welcomeForm.Users;
        }

        private void GameOver()
        {
            pictureBox1.Enabled = false;
            pictureBox2.Enabled = false;
            pictureBox3.Enabled = false;
            pictureBox4.Enabled = false;
            pictureBox5.Enabled = false;
            pictureBox6.Enabled = false;
            pictureBox7.Enabled = false;
            pictureBox8.Enabled = false;
            pictureBox9.Enabled = false;
        }

        private void WinnerOfGame(bool winX)
        {
            User winner;

            try
            {
                if (winX)
                {
                    winner = Players.Single(player => player.XorO == true);
                }
                else
                {
                    winner = Players.Single(player => player.XorO == false);
                }
                winner.GameResult = "Победитель";
                MessageBox.Show($"Игрок {winner.Name} победил!", "Победа!");
                GameOver();
            }
            catch
            {
                MessageBox.Show("Вы не ввели имя! Победителя выявить невозможно! Начните игру заново","Ошибка", MessageBoxButtons.OK,MessageBoxIcon.Error);
                GameOver();
            }
        }

        private void showRoolsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RoolsForm rools=new RoolsForm();
            rools.ShowDialog();
        }
    }
}
