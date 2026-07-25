using MazeEscape.Managers;
using MazeEscape.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazeEscape
{
    public partial class GameForm : Form
    {
        Game.Game game;
        Timer gameTimer;
        public GameForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            SetBackgroundForLevel(1);

            gameTimer = new Timer();
            gameTimer.Interval = 20;
            gameTimer.Tick += GameLoop_Tick;

            game = new Game.Game(this, gameTimer);
            game.Start();
        }
        public void SetBackgroundForLevel(int level)
        {
            if (level == 1)
            {
                this.BackgroundImage = Resources.back;
                this.BackgroundImageLayout = ImageLayout.Stretch;
                this.Text = "Maze Escape - Level 1";
            }
            else if (level == 2)
            {
                this.BackgroundImage = Resources.back2;
                this.BackgroundImageLayout = ImageLayout.Stretch;
                this.Text = "Maze Escape - Level 2";
            }
        }
        private void GameLoop_Tick(object sender, System.EventArgs e)
        {
            game.Update();
        }
    }
}
    

