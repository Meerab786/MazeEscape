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
    // Enemy inherits GameObject (Inheritance)
    // Implements ICollidable - enemy reacts when hit by player bullet
    // Implements IMovable    - enemy patrols left/right every frame
    public class Enemy : GameObject, ICollidable, IMovable
    {
        public int Health { get; private set; } = 3;
        public int MaxHealth { get; private set; } = 3;
        public int Speed { get; set; } = 5;
        public int Type { get; private set; }
        public bool MovingRight { get; private set; } = true;

        public ProgressBar HealthBar { get; private set; }

        public Enemy(Control parent, int x, int y, Image image, int type)
        {
            Type = type;

            Sprite = new PictureBox
            {
                Image = image,
                Size = new Size(41, 45),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = x,
                Top = y,
                Tag = $"enemy{type}"
            };
            parent.Controls.Add(Sprite);

            HealthBar = new ProgressBar
            {
                Minimum = 0,
                Maximum = MaxHealth,
                Value = Health,
                Width = Sprite.Width,
                Height = 8,
                Left = x,
                Top = y - 12
            };
            parent.Controls.Add(HealthBar);
        }

        // Polymorphism: Enemy.Update() patrols automatically each game tick
        // (different from Player.Update() which does nothing - player moves via input)
        public override void Update()
        {
            Move();
            UpdateHealthBar();
        }

        // IMovable: enemy moves left or right, bouncing off walls (handled by Game)
        public void Move()
        {
            if (MovingRight)
                X += Speed;
            else
                X -= Speed;
        }

        public void ToggleDirection() => MovingRight = !MovingRight;

        // ICollidable: enemy dies when hit by a player bullet
        public void OnCollision(GameObject other)
        {
            if (other is Bullet)
                TakeDamage(1);
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (HealthBar != null)
                HealthBar.Value = System.Math.Max(0, Health);

            if (Health <= 0)
                Destroy();
        }

        public void UpdateHealthBar()
        {
            if (HealthBar != null && IsAlive)
            {
                HealthBar.Left = X;
                HealthBar.Top = Y - 12;
                HealthBar.Value = System.Math.Max(0, Health);
            }
        }

        // Override Destroy to also remove the HealthBar (extra cleanup beyond base)
        // (this is Overriding a virtual method - OOP polymorphism)
        public override void Destroy()
        {
            base.Destroy();   // calls GameObject.Destroy() → removes Sprite
            if (HealthBar?.Parent != null)
                HealthBar.Parent.Controls.Remove(HealthBar);
        }
    }
}
