using System;
using System.Collections.Generic;

namespace statkigra
{
    class Board
    {
        public int[,] Grid = new int[10, 10]; 
        public List<Ship> Ships = new List<Ship>();

        public bool PlaceShip(Ship ship)
        {
            foreach (var p in ship.Positions)
            {
                if (p.x < 0 || p.y < 0 || p.x >= 10 || p.y >= 10)
                    return false;
                if (Grid[p.x, p.y] != 0)
                    return false;
            }

            foreach (var p in ship.Positions)
                Grid[p.x, p.y] = 1;

            Ships.Add(ship);
            return true;
        }

        public bool Shoot(int x, int y)
        {
            if (Grid[x, y] >= 2) return false;

            if (Grid[x, y] == 1)
            {
                Grid[x, y] = 2;
                foreach (var s in Ships)
                {
                    foreach (var p in s.Positions)
                    {
                        if (p.x == x && p.y == y)
                        {
                            s.Hits++;
                            break;
                        }
                    }
                }
                return true;
            }
            else
            {
                Grid[x, y] = 2;
                return false;
            }
        }

        public bool AllShipsSunk()
        {
            foreach (var s in Ships)
                if (!s.IsSunk()) return false;
            return true;
        }
    }
}
