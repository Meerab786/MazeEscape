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
    // Player inherits from GameObject (Inheritance)
    // Implements ICollidable - player reacts when hit by enemy/bullet/bomb (Polymorphism via interface)
    public class Player : GameObject, ICollidable
    {
        public int Health { get; private set; } = 100;
        public int MaxHealth { get; private set; } = 100;
        public int Speed { get; set; } = 5;
        public int BulletCount { get; set; } = 0;
        public int Score { get; set; } = 0;

        public Player(Control parent, int x, int y, Image image)
        {
            Sprite = new PictureBox
            {
                Image = image,
                Size = new Size(49, 47),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = x,
                Top = y
            };
            parent.Controls.Add(Sprite);
        }

        // Polymorphism: Player's Update is empty - movement is handled by Game via InputManager
        // (same design as Space Shooter's Player.update())
        public override void Update() { }

        // ICollidable: called by CollisionManager when player touches enemy
        public void OnCollision(GameObject other)
        {
            if (other is Enemy)
                TakeDamage(30);
            else if (other is Bullet bullet && bullet.Direction == Enums.BulletDirection.Down)
                TakeDamage(20);
            else if (other is Bomb)
                TakeDamage(25);
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        public void Heal(int amount)
        {
            Health += amount;
            if (Health > MaxHealth) Health = MaxHealth;
        }

        public void AddBullets(int count)
        {
            BulletCount += count;
        }
        public void UseBullet()
        {
            BulletCount--;
        }
        public bool CanShoot()
        {
          return   BulletCount > 0;
        }
        public void AddScore(int points)
        {
            Score += points;
        }
    }
}
