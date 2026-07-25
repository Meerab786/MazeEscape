using MazeEscape.GameObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MazeEscape.Managers
{
    public class LevelManager
    {
        public bool RiddlePassed { get; set; } = false;
        public bool KeyPickedUp { get; set; } = false;
        public bool LockerOpened { get; set; } = false;
        public int CorrectCount { get; set; } = 0;
        public int CurrentLevel { get; set; } = 1;
        public string[] CurrentQuestions { get; private set; } = new string[3];
        public string[,] CurrentOptions { get; private set; } = new string[3, 3];
        public int[] CurrentAnswers { get; private set; } = new int[3];
        private string[] allQuestions = new string[]
        {
            "I am not alive, but I grow. I don’t have lungs, but I need air.",
            "What has keys but no locks?",
            "I speak without mouth, heard without ears?",
            "What runs but never walks?",
            "What has a head and tail but no body?",
            "The more you take, the more you leave behind?",
            "What can fill a room but takes no space?",
            "I have cities but no houses. What am I?",
            "What gets wetter as it dries?",
            "What has hands but cannot clap?",
            "What has teeth but cannot bite?",
            "What goes up but never comes down?",
            "What has one eye but cannot see?",
            "What can you catch but not throw?",
            "What has legs but cannot walk?",
            "What is full of holes but holds water?",
            "What breaks but never falls, and what falls but never breaks?",
            "I can be cracked, made, told, and played."
        };
        private string[,] allOptions = new string[,]
        {
            {"Fire", "Shadow" , "Water" },
            { "Piano", "Map", "River" },           // Q1 answer: Piano (1)
            { "Wind", "Echo", "Shadow" },          // Q2 answer: Echo (2)
            { "River", "Dog", "Car" },             // Q3 answer: River (1)
            { "Coin", "Snake", "Rope" },           // Q4 answer: Coin (1)
            { "Footsteps", "Money", "Breath" },    // Q5 answer: Footsteps (1)
            { "Air", "Light", "Smoke" },           // Q6 answer: Light (2)
            { "Map", "Dream", "Desert" },          // Q7 answer: Map (1)
            { "Towel", "Soap", "Water" },          // Q8 answer: Towel (1)
            { "Clock", "Gloves", "Ring" },         // Q9 answer: Clock (1)
            { "Comb", "Fork", "Saw" },             // Q10 answer: Comb (1)
            { "Age", "Balloon", "Smoke" },         // Q11 answer: Age (1)
            { "Needle", "Button", "Coin" },        // Q12 answer: Needle (1)
            { "Cold", "Fish", "Ball" },            // Q13 answer: Cold (1)
            { "Table", "Snake", "River" },         // Q14 answer: Table (1)
            { "Sponge", "Net", "Bucket" },          // Q15 answer: Sponge (1)
            { "Day/Night","Glass/Stone","Rain/Wind" },
            {"Bottle","Song","Joke" }
        };
        private int[] allAnswers = new int[]
        {
            1,
            1,  // Q1: Piano
            2,  // Q2: Echo
            1,  // Q3: River
            1,  // Q4: Coin
            1,  // Q5: Footsteps
            2,  // Q6: Light
            1,  // Q7: Map
            1,  // Q8: Towel
            1,  // Q9: Clock
            1,  // Q10: Comb
            1,  // Q11: Age
            1,  // Q12: Needle
            1,  // Q13: Cold
            1,  // Q14: Table
            1,   // Q15: Sponge
            1,
            3
        };

        public LevelManager()
        {
            SelectRandomRiddles();  
        }
        public void SelectRandomRiddles()
        {
            System.Random rnd = new System.Random();
            List<int> usedIndex = new List<int>();
            for (int i = 0; i < 3; i++)
            {
                int idx;
                do
                {
                    idx = rnd.Next(0, allQuestions.Length);
                } while (usedIndex.Contains(idx));

                usedIndex.Add(idx);
                CurrentQuestions[i] = allQuestions[idx];
                CurrentOptions[i, 0] = allOptions[idx, 0];
                CurrentOptions[i, 1] = allOptions[idx, 1];
                CurrentOptions[i, 2] = allOptions[idx, 2];
                CurrentAnswers[i] = allAnswers[idx];
            }
        }
        public bool CanOpenLocker(List<Enemy> enemies)
        {
            foreach (Enemy enemy in enemies)
            {
                if (enemy.IsAlive)
                    return false;
            }
            return KeyPickedUp && !LockerOpened;
        }

        public void ResetForNewGame()
        {
            RiddlePassed = false;
            KeyPickedUp = false;
            LockerOpened = false;
            CorrectCount = 0;
            SelectRandomRiddles();  
        }
    }
}
