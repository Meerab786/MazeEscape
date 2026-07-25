using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MazeEscape.GameObjects;

namespace MazeEscape.Interfaces
{
    public interface ICollidable
    {
        void OnCollision(GameObject other);  
    }
}
