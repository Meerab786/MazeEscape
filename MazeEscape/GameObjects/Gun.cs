using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MazeEscape.Enums;

namespace MazeEscape.GameObjects
{
    // Gun inherits GameObject (Inheritance)
    // Stationary turret - fires bullets at the player automatically
    public class Gun : GameObject
    {
        public bool IsActive { get; set; } = true;
        public int FireRate { get; set; } = 7;
        public int FireCooldown { get; private set; } = 0;

        public Gun(Control parent, int x, int y, Image image)
        {
            Sprite = new PictureBox
            {
                Image = image,
                SizeMode = PictureBoxSizeMode.AutoSize,
                BackColor = Color.Transparent,
                Left = x,
                Top = y
            };
            parent.Controls.Add(Sprite);
        }

        // Polymorphism: Gun.Update() ticks its own cooldown timer
        public override void Update()
        {
            if (FireCooldown > 0)
                FireCooldown--;
        }

        public bool CanShoot()
        {
            return IsActive && FireCooldown <= 0;
        }

        public void ResetCooldown()
        {
             FireCooldown = FireRate;
        }

        // Factory method: creates and returns a bullet aimed left at the player
        public Bullet Shoot(Control parent, Image bulletImage)
        {
            if (!CanShoot()) return null;

            ResetCooldown();
            return new Bullet(parent,
                X - 20,
                Y + Height / 2,
                bulletImage,
                BulletDirection.Left);
        }

        public void Deactivate()
        {
            IsActive = false;
            if (Sprite != null)
            {
                Sprite.Visible = false;
            }
        }

        public void Activate()
        {
            IsActive = true;
            if (Sprite != null)
            {
                Sprite.Visible = true;
            }
        }
    }
}
