using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MazeEscape.Enums;
using MazeEscape.Interfaces;

namespace MazeEscape.GameObjects
{
    // Bullet inherits GameObject (Inheritance)
    // Implements ICollidable - bullet destroys itself on impact
    // Implements IMovable    - bullet flies in its direction every frame
    public class Bullet : GameObject, ICollidable, IMovable
    {
        public BulletDirection Direction { get; private set; }
        public int Speed { get; set; } = 8;
        public int Damage { get; set; } = 1;

        public Bullet(Control parent, int x, int y, Image image, BulletDirection direction)
        {
            Direction = direction;

            Sprite = new PictureBox
            {
                Image = image,
                Size = new Size(40, 25),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = x,
                Top = y
            };
            parent.Controls.Add(Sprite);
        }

        // Polymorphism: Bullet.Update() moves automatically every tick
        public override void Update()
        {
            Move();
        }

        // IMovable
        public void Move()
        {
            switch (Direction)
            {
                case BulletDirection.Up: Y -= Speed; break;
                case BulletDirection.Down: Y += Speed; break;
                case BulletDirection.Left: X -= Speed; break;
            }
        }

        // ICollidable: bullet destroys itself when it hits anything
        public void OnCollision(GameObject other)
        {
            Destroy();
        }

        public bool IsOffScreen(int formWidth, int formHeight)
        {
           return  X < 0 || X > formWidth || Y < 0 || Y > formHeight;
        }
    }
}
