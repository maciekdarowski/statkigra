using System;
using System.Collections.Generic;

namespace statkigra
{
    class Ship
    {
        public List<(int x, int y)> Positions = new List<(int x, int y)>();
        public int Hits = 0;

        public bool IsSunk()
        {
            return Hits >= Positions.Count;
        }
    }
}
