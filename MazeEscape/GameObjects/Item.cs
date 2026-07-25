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
    // Item inherits GameObject (Inheritance)
    // Interactive story items - picked up or triggered by the player
    public class Item : GameObject
    {
        public ItemType Type { get; private set; }
        public bool IsCollected { get; private set; } = false;

        public Item(Control parent, int x, int y, Image image, ItemType type)
        {
            Type = type;

            Sprite = new PictureBox
            {
                Image = image,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Left = x,
                Top = y
            };

            switch (type)
            {
                case ItemType.Key:
                    Sprite.Size = new Size(37, 21);
                    break;
                case ItemType.Locker:
                    Sprite.Size = new Size(39, 37);
                    break;
                case ItemType.Flag:
                    Sprite.Size = new Size(40, 50);
                    Sprite.Visible = false;
                    break;
                case ItemType.Button:
                    Sprite.Size = new Size(63, 37);
                    Sprite.Visible = false;
                    break;
            }

            parent.Controls.Add(Sprite);
        }

        // Polymorphism: Item.Update() does nothing - items are passive
        public override void Update() { }

        public void Collect()
        {
            IsCollected = true;
            Destroy();
        }

        public void Reveal()
        {
            Sprite.Visible = true;
        }
    }
}
