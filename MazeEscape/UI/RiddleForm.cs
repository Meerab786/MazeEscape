using MazeEscape.Managers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazeEscape.UI
{
    public partial class RiddleForm : Form
    {
        private LevelManager levelManager;
        private Timer riddleTimer;
        private int timeLeft = 10;
        private int currentRiddle = 0;
        private bool timerDone = false;
        public RiddleForm(LevelManager manager)
        {
            InitializeComponent();
            levelManager = manager;
            riddleTimer = new Timer();
            riddleTimer.Interval = 1000;
            riddleTimer.Tick += RiddleTimer_Tick;

            rb1.Checked = false;
            rb2.Checked = false;
            rb3.Checked = false;
            LoadRiddle();
            riddleTimer.Start();
        }

        private void LoadRiddle()
        {
            timeLeft = 10;
            lblTimer.Text = "Time: 10";

            // Get current riddle from LevelManager
            lblQuestion.Text = levelManager.CurrentQuestions[currentRiddle];

            rb1.Text = levelManager.CurrentOptions[currentRiddle, 0];
            rb2.Text = levelManager.CurrentOptions[currentRiddle, 1];
            rb3.Text = levelManager.CurrentOptions[currentRiddle, 2];

            // Clear selections
            rb1.Checked = false;
            rb2.Checked = false;
            rb3.Checked = false;

            // Force refresh
            rb1.AutoCheck = true;
            rb2.AutoCheck = true;
            rb3.AutoCheck = true;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            riddleTimer.Stop();
            timerDone = true;
            if (!rb1.Checked && !rb2.Checked && !rb3.Checked)
            {
                MessageBox.Show("Please select an option first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                riddleTimer.Start();
                timerDone = false;
                return;
            }
            int selected = 0;
            if (rb1.Checked) selected = 1;
            if (rb2.Checked) selected = 2;
            if (rb3.Checked) selected = 3;
            if (selected == levelManager.CurrentAnswers[currentRiddle])
            {
                levelManager.CorrectCount++;
                MessageBox.Show("Correct Answer! ✓", "Good Job",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Wrong Answer! ✗\nCorrect answer was: {GetCorrectAnswerText()}",
                    "Incorrect", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            currentRiddle++;
            if (currentRiddle >= 3)
            {
                riddleTimer.Stop();

                // Pass if at least 2 correct (same as original)
                levelManager.RiddlePassed = levelManager.CorrectCount >= 2;

                string message = levelManager.RiddlePassed ?
                    $"Riddle Passed! 🎉\n{levelManager.CorrectCount}/3 correct!" :
                    $"Riddle Failed! 💀\nOnly {levelManager.CorrectCount}/3 correct!\nNeed at least 2 correct.";

                MessageBox.Show(message, "Riddle Result",
                    MessageBoxButtons.OK,
                    levelManager.RiddlePassed ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                this.Close();
                return;
            }

            // Load next riddle
            timerDone = false;
            riddleTimer.Start();
            LoadRiddle();
        }

        private string GetCorrectAnswerText()
        {
            int riddleIndex = currentRiddle ;
            int correctIndex = levelManager.CurrentAnswers[riddleIndex];
            switch (correctIndex)
            {
                case 1: return levelManager.CurrentOptions[riddleIndex, 0];
                case 2: return levelManager.CurrentOptions[riddleIndex, 1];
                case 3: return levelManager.CurrentOptions[riddleIndex, 2];
                default: return "Unknown";
            }
        }

        private void RiddleTimer_Tick(object sender, EventArgs e)
        {
            if (timerDone) return;

            timeLeft--;
            lblTimer.Text = $"Time: {timeLeft}";

            if (timeLeft <= 0)
            {
                timerDone = true;
                riddleTimer.Stop();
                MessageBox.Show("Time is over! Riddle Failed! ⏰", "Time's Up",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                levelManager.RiddlePassed = false;
                this.Close();
            }
        }
    }
}
