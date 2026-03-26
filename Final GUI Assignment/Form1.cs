using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_GUI_Assignment
{
    public partial class HighLow : Form
    {
        private bool button1Clicked = false;
        private bool button2Clicked = false;
        int bet, dice1, dice2, money, guess, tickCount, total;
        Random dice = new Random();


        private void btnChoice_Click(object sender, EventArgs e)
        {
            btnChoice.Enabled = false;
            button2Clicked = true;
            BothButtonsClicked();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            btnQuit.Enabled = false;
            Application.Exit();
        }

        private void HighLow_Load(object sender, EventArgs e)
        {
            money = 100;
        }

        private void btnResult_Click(object sender, EventArgs e)
        {

            if (money == 0)
                money = 100;
            imgDie1.Visible = false;
            imgDie2.Visible = false;
            btnResult.Visible = false;
            btnChoice.Enabled = true;
            btnBet.Enabled = true;
            lblRules.Visible = true;
            btnStart.Visible = true;
            tickCount = 0;
            button1Clicked = false;
            button2Clicked = false;
            lblValue.Text = "Bank: " + money;
            upDownBet.Maximum = money;
        }

        private void btnBet_Click(object sender, EventArgs e)
        {
            btnBet.Enabled = false;
            button1Clicked = true;
            BothButtonsClicked();
        }
        private void BothButtonsClicked()
        {
            if (button1Clicked && button2Clicked)
            {
                bet = (int)upDownBet.Value;
                imgDie1.Visible = true;
                imgDie2.Visible = true;
                tmr.Enabled = true;
                lblValue.Visible = false;
                lblBet.Visible = false;
                lblGuess.Visible = false;
                btnBet.Visible = false;
                btnChoice.Visible = false;
                boxGuess.Visible = false;
                upDownBet.Visible = false;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Visible = false;
            lblValue.Visible = true;
            lblBet.Visible = true;
            lblGuess.Visible = true;
            lblRules.Visible = false;
            btnBet.Visible = true;
            btnChoice.Visible = true;
            boxGuess.Visible = true;
            upDownBet.Visible = true;
            lblValue.Text = "Bank: " + Convert.ToString(money);
            upDownBet.Maximum = money;
        }


        private void tmr_Tick(object sender, EventArgs e)
        {
            tickCount += 1;
            dice1 = dice.Next(1, 7);
            imgDie1.Image = Properties.Resources.Roll;
            imgDie2.Image = Properties.Resources.Roll;
            if (tickCount == 10)
            {
                tmr.Enabled = false;
                if (dice1 == 1)
                    imgDie1.Image = Properties.Resources.Dice1;
                else if (dice1 == 2)
                    imgDie1.Image = Properties.Resources.Dice2;
                else if (dice1 == 3)
                    imgDie1.Image = Properties.Resources.Dice3;
                else if (dice1 == 4)
                    imgDie1.Image = Properties.Resources.Dice4;
                else if (dice1 == 5)
                    imgDie1.Image = Properties.Resources.Dice5;
                else if (dice1 == 6)
                    imgDie1.Image = Properties.Resources.Dice6;
                dice2 = dice.Next(1, 7);
                if (dice2 == 1)
                    imgDie2.Image = Properties.Resources.Dice1;
                else if (dice2 == 2)
                    imgDie2.Image = Properties.Resources.Dice2;
                else if (dice2 == 3)
                    imgDie2.Image = Properties.Resources.Dice3;
                else if (dice2 == 4)
                    imgDie2.Image = Properties.Resources.Dice4;
                else if (dice2 == 5)
                    imgDie2.Image = Properties.Resources.Dice5;
                else if (dice2 == 6)
                    imgDie2.Image = Properties.Resources.Dice6;
                btnResult.Visible = true;
                total = dice1 + dice2;
                guess = boxGuess.SelectedIndex;
                if (guess == 0 && total > 7)
                {
                    money = money + bet;
                    btnResult.Text = "You Win!!!! Click to guess again";
                    btnResult.BackColor = Color.Green;
                }
                else if (guess == 0 && total < 7)
                {
                    money = money - bet;
                    btnResult.Text = "You Lose!!!! Click to guess again";
                    btnResult.BackColor = Color.Crimson;
                }
                else if (guess == 0 && total == 7)
                {
                    money = money - bet;
                    btnResult.Text = "It was 7 looks like you lose!!!! Click to guess again";
                    btnResult.BackColor = Color.Crimson;
                }
                else if (guess == 1 && total > 7)
                {
                    money = money - bet;
                    btnResult.Text = "You Lose!!!! Click to guess again";
                    btnResult.BackColor = Color.Crimson;
                }
                else if (guess == 1 && total < 7)
                {
                    money = money - bet;
                    btnResult.Text = "You Lose!!!! Click to guess again";
                    btnResult.BackColor = Color.Crimson;
                }
                else if (guess == 1 && total == 7)
                {
                    money = money + (bet * 2);
                    btnResult.Text = "Wow You Actually Won!!!! Click to guess again";
                    btnResult.BackColor = Color.Green;
                }
                else if (guess == 2 && total > 7)
                {
                    money = money - bet;
                    btnResult.Text = "You Lose!!!! Click to guess again";
                    btnResult.BackColor = Color.Crimson;
                }
                else if (guess == 2 && total < 7)
                {
                    money = money + bet;
                    btnResult.Text = "You Win!!!! Click to guess again";
                    btnResult.BackColor = Color.Green;
                }
                else if (guess == 2 && total == 7)
                {
                    money = money - bet;
                    btnResult.Text = "It was 7 you lose!!!! Click to guess again";
                    btnResult.BackColor = Color.Crimson;
                }
                if (money == 0)
                {
                    btnResult.Text = "Uh oh! You're out of money! Please click the quit button in the top left to quit, or this button to play again.";
                    btnResult.BackColor = Color.Crimson;
                    
                }
            }
        }

        public HighLow()
        {
            InitializeComponent();
        }
    }
}
