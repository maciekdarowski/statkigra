using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;


namespace statkigra
{
    public partial class Form1 : Form
    {
        const int size = 10;
        Button[,] playerButtons = new Button[size, size];
        Button[,] enemyButtons = new Button[size, size];

        Board playerBoard = new Board();
        Board enemyBoard = new Board();

        bool placingShips = true;
        int shipsPlaced = 0;
        int[] shipsToPlace = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
        bool horizontal = true; 
        bool playerTurn = true;

        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
            CreateBoards();
            PlaceEnemyShips();
        }

        void CreateBoards()
        {
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    Button p = new Button();
                    p.Size = new Size(25, 25);
                    p.Location = new Point(x * 25, y * 25);
                    p.Tag = (x, y);
                    p.Click += PlayerPlaceShip;
                    panelPlayer.Controls.Add(p);
                    playerButtons[x, y] = p;

                    Button e = new Button();
                    e.Size = new Size(25, 25);
                    e.Location = new Point(x * 25, y * 25);
                    e.Tag = (x, y);
                    e.Click += PlayerShoot;
                    panelEnemy.Controls.Add(e);
                    enemyButtons[x, y] = e;
                }
            }
        }

        private void ButtonOrientation_Click(object sender, EventArgs e)
        {
            horizontal = !horizontal;
            buttonOrientation.Text = horizontal ? "Poziomo" : "Pionowo";
        }

        void PlayerPlaceShip(object sender, EventArgs e)
        {
            if (!placingShips) return;

            Button b = sender as Button;
            var pos = ((int x, int y))b.Tag;
            int len = shipsToPlace[shipsPlaced];
            Ship ship = new Ship();

            for (int i = 0; i < len; i++)
            {
                int dx = horizontal ? i : 0;
                int dy = horizontal ? 0 : i;
                ship.Positions.Add((pos.x + dx, pos.y + dy));
            }

            if (playerBoard.PlaceShip(ship))
            {
                foreach (var p in ship.Positions)
                    playerButtons[p.x, p.y].BackColor = Color.Gray;

                shipsPlaced++;

                if (shipsPlaced == shipsToPlace.Length)
                {
                    placingShips = false;
                    labelTurn.Text = "Twoja tura";
                    MessageBox.Show("Statki ustawione, zaczynamy grę");
                }
            }
        }

        void PlayerShoot(object sender, EventArgs e)
        {
            if (placingShips || !playerTurn) return;

            Button b = sender as Button;
            var pos = ((int x, int y))b.Tag;

            bool hit = enemyBoard.Shoot(pos.x, pos.y);
            b.BackColor = hit ? Color.Red : Color.Blue;
            b.Enabled = false;

            if (enemyBoard.AllShipsSunk())
            {
                MessageBox.Show("WYGRAŁEŚ!");
                Application.Exit();
            }

            playerTurn = false;
            labelTurn.Text = "Tura komputera...";
            Application.DoEvents();
            Thread.Sleep(500);
            ComputerShoot();
            playerTurn = true;
            labelTurn.Text = "Twoja tura!";
        }

        void ComputerShoot()
        {
            int x, y;
            do
            {
                x = rand.Next(size);
                y = rand.Next(size);
            } while (playerBoard.Grid[x, y] >= 2);

            bool hit = playerBoard.Shoot(x, y);
            playerButtons[x, y].BackColor = hit ? Color.Red : Color.Blue;

            if (playerBoard.AllShipsSunk())
            {
                MessageBox.Show("KOMPUTER WYGRAŁ!");
                Application.Exit();
            }
        }

        void PlaceEnemyShips()
        {
            foreach (int len in shipsToPlace)
            {
                bool placed = false;
                while (!placed)
                {
                    int x = rand.Next(size);
                    int y = rand.Next(size);

                    Ship ship = new Ship();
                    for (int i = 0; i < len; i++)
                        ship.Positions.Add((x + i, y));

                    placed = enemyBoard.PlaceShip(ship);
                }
            }
        }
    }
}
