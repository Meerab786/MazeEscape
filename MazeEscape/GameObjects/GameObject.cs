using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazeEscape.GameObjects
{
    // Abstract base class - same pattern as Space Shooter's GameObject
    // All game objects share: Sprite, position, bounds, IsAlive, Destroy
    public abstract class GameObject
    {
        public PictureBox Sprite { get; set; }

        public bool IsAlive { get; set; } = true;

        public int X
        {
            get { return Sprite.Left; }
            set { Sprite.Left = value; }
        }

        public int Y
        {
            get { return Sprite.Top; }
            set { Sprite.Top = value;}
        }

        public int Width
        {
            get { return Sprite.Width; }
        }
        public int Height
        {
            get { return Sprite.Height; }
        }

        public Rectangle Bounds
        {
            get { return Sprite.Bounds; }
        }

        // Abstract method - every subclass MUST implement its own update logic
        // (Polymorphism: Player.Update moves on input, Enemy.Update patrols, Bullet.Update flies)
        public abstract void Update();

        // Virtual Destroy - subclasses can override to add extra cleanup
        // (e.g. Enemy overrides to also remove its HealthBar)
        public virtual void Destroy()
        {
            IsAlive = false;
            if (Sprite?.Parent != null)
            {
                Sprite.Parent.Controls.Remove(Sprite);
            }
        }

        public void BringToFront()
        {
            Sprite.BringToFront();
        }
    }
}
