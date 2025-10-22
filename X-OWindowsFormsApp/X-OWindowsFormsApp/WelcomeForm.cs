using System;
using System.Collections.Generic;
using System.Windows.Forms;
using X_OClassLibrary;

namespace X_OWindowsFormsApp
{
    public partial class WelcomeForm : Form
    {
        public List<User> Users = new List<User>();
        bool IsX;
        int playerNumber = 0;


        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            nextButton.Enabled = false;
                playerNumber++;
                userNumberLabel.Text = playerNumber.ToString();

                IsX = IsRadioButtonClick();
                var user1 = new User(userNameTextBox.Text, IsX);
                Users.Add(user1);

                if (IsX)
                {
                    xRadioButton.Enabled = false;
                    xRadioButton.Checked = false;
                }
                else
                {
                    oRadioButton.Enabled = false;
                    oRadioButton.Checked = false;
                }

                nextButton.Text = "Играть";

                userNameTextBox.Clear();

            if(Users.Count == 2)
            {
                this.Close();
            }
        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {
            playerNumber++;
            userNumberLabel.Text = playerNumber.ToString();
            nextButton.Enabled = false;
        }

        private void userNameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (userNameTextBox.Text != "")
            {
                nextButton.Enabled = true;
            }
        }

        private bool IsRadioButtonClick()
        {
            if (xRadioButton.Checked == false && oRadioButton.Checked == false && xRadioButton.Enabled==true && oRadioButton.Enabled==true)
            {
                return true;
            }

            return xRadioButton.Checked;
        }
    }
}
