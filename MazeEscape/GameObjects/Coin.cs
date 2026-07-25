using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazeEscape.GameObjects
{

    // Coin inherits GameObject (Inheritance)
    // Static pickup - no movement, just sits there until collected
    public class Coin : GameObject
    {
        public int Value { get; set; } = 10;

        public Coin(Control parent, int x, int y, Image image)
        {
            Sprite = new PictureBox
            {
                Image = image,
                Size = new Size(10, 10),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = x,
                Top = y
            };
            parent.Controls.Add(Sprite);
        }

        // Polymorphism: Coin.Update() does nothing - coins are static
        public override void Update() { }
    }
}
