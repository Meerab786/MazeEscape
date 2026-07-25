using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MazeEscape.Interfaces;

namespace MazeEscape.GameObjects
{
    // Bomb inherits GameObject (Inheritance)
    // Implements IMovable - falls downward every tick
    public class Bomb : GameObject, IMovable
    {
        public int Damage { get; set; } = 25;
        public int Speed { get; set; } = 5;

        public Bomb(Control parent, int x, int y, Image image)
        {
            Sprite = new PictureBox
            {
                Image = image,
                Size = new Size(20, 20),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = x,
                Top = y
            };
            parent.Controls.Add(Sprite);
        }

        // Polymorphism: Bomb.Update() falls downward automatically
        public override void Update()
        {
            Move();
        }

        // IMovable: bombs always fall down
        public void Move()
        {
            Y += Speed;
        }
    }
}
