using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazeEscape.GameObjects
{
    public class AmmoCrate : GameObject
    {
        public int BulletAmount { get; set; } = 5;

        public AmmoCrate(Control parent, int x, int y, Image image)
        {
            Sprite = new PictureBox
            {
                Image = image,
                Size = new Size(40, 40),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = x,
                Top = y
            };
            parent.Controls.Add(Sprite);
        }

        // Polymorphism: AmmoCrate.Update() does nothing - static pickup
        public override void Update() { }
    }
}
