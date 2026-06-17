using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace nonogram
{
    public partial class Form1 : Form
    {
        int gridsize = 5;
        int cellSizee = 30;
        int gridOffsetX = 160;
        int gridOffsetY = 160;
        bool[,] solutionGrid;
        int[,] playerGrid;
        int secondss = 0;
        int bestscore = int.MaxValue;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Paint += new PaintEventHandler(Form1_Paint);
            this.MouseClick += new MouseEventHandler(Form1_MouseClick);
            GenerateNewPuzzle(5);
        }

        private void GenerateNewPuzzle(int size)
        {
            gridSizee = size;
            secondss = 0;
            timer.Stop();
            solutionGrid = new bool[gridSizee, gridSizee];
            playerGrid = new int[gridSizee, gridSizee];

            string fileName = "brojevi.txt";
            if (File.Exists(fileName))
            {
                int r = 0;
                using (StreamReader sr = new StreamReader(fileName))
                {
                    string linija = sr.ReadLine();
                    while (linija != null && r < gridSizee)
                    {
                        string[] celije = linija.Split(',');
                        for (int c = 0; c < gridSizee; c++)
                        {
                            if (c < celije.Length)
                            {
                                solutionGrid[r, c] = (celije[c] == "1");
                            }
                        }
                        r++;
                        linija = sr.ReadLine();
                    }
                }
            }
            string filename2 = "brojevi 10x10.txt";
            if (File.Exists(filename2)) 
            {
                int r = 0;
                using (StreamReader sr = new StreamReader(filename2))
                {
                    string linija = sr.ReadLine() ;
                    while (r < gridSizee && linija != null) 
                    { 

                    }
                }
            }

            int extraPadding = 60;
            this.ClientSize = new Size(gridOffsetX + (gridSizee * cellSize) + extraPadding,
                                       gridOffsetY + (gridSizee * cellSize) + extraPadding);
            Invalidate();
            timer.Start();
        }

        private List<int> GetClues(List<bool> line)
        {
            List<int> clues = new List<int>();
            int count = 0;
            foreach (bool cell in line)
            {
                if (cell) count++;
                else if (count > 0)
                {
                    clues.Add(count);
                    count = 0;
                }
            }
            if (count > 0) clues.Add(count);
            return clues;
        }

        private void ProveriPobedu()
        {
            for (int r = 0; r < gridSizee; r++)
            {
                for (int c = 0; c < gridSizee; c++)
                {
                    if ((solutionGrid[r, c] && playerGrid[r, c] != 1) || (!solutionGrid[r, c] && playerGrid[r, c] == 1))
                    {
                        return;
                    }
                }
            }

            timer.Stop();

            if (secondss < bestscore)
            {
                bestscore = secondss;
                MessageBox.Show($"Novi rekord!");
            }
            else
            {
                MessageBox.Show("Bravo!");
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen gridPen = new Pen(Color.Gray, 1);
            Pen thickPen = new Pen(Color.Black, 3);
            for (int r = 0; r < gridSizee; r++)
            {
                for (int c = 0; c < gridSizee; c++)
                {
                    int x = gridOffsetX + (c * cellSize);
                    int y = gridOffsetY + (r * cellSize);

                    if (playerGrid[r, c] == 1)
                    {
                        g.FillRectangle(Brushes.Black, x + 1, y + 1, cellSize - 1, cellSize - 1);
                    }
                    else if (playerGrid[r, c] == 2)
                    {
                        g.DrawLine(Pens.Red, x + 5, y + 5, x + cellSize - 5, y + cellSize - 5);
                        g.DrawLine(Pens.Red, x + cellSize - 5, y + 5, x + 5, y + cellSize - 5);
                    }
                }
            }

            // 2. Draw Grid Outlines
            for (int i = 0; i <= gridSizee; i++)
            {
                Pen currentPen = (i == 0 || i == gridSizee) ? thickPen : gridPen;

                g.DrawLine(currentPen, gridOffsetX + (i * cellSize), gridOffsetY,
                                       gridOffsetX + (i * cellSize), gridOffsetY + (gridSizee * cellSize));
                g.DrawLine(currentPen, gridOffsetX, gridOffsetY + (i * cellSize),
                                       gridOffsetX + (gridSizee * cellSize), gridOffsetY + (i * cellSize));
            }

            for (int i = 0; i < gridSizee; i++)
            {
                // Row clues
                List<bool> row = new List<bool>();
                for (int c = 0; c < gridSizee; c++) row.Add(solutionGrid[i, c]);
                List<int> rowClues = GetClues(row);
                string rowText = rowClues.Count == 0 ? "0" : string.Join(" ", rowClues);

                int rowBoxX = gridOffsetX - 50;
                int rowBoxY = gridOffsetY + (i * cellSize);

                g.FillRectangle(Brushes.White, rowBoxX, rowBoxY, 50, cellSize);
                g.DrawRectangle(thickPen, rowBoxX, rowBoxY, 50, cellSize);
                g.DrawString(rowText, new Font("Arial", 10, FontStyle.Bold), Brushes.Black, rowBoxX + 6, rowBoxY + 6);

                // Column clues
                List<bool> col = new List<bool>();
                for (int r = 0; r < gridSizee; r++) col.Add(solutionGrid[r, i]);
                List<int> colClues = GetClues(col);
                string colText = colClues.Count == 0 ? "0" : string.Join("\n", colClues);

                int colBoxX = gridOffsetX + (i * cellSize);
                int colBoxY = gridOffsetY - 60;

                g.FillRectangle(Brushes.White, colBoxX, colBoxY, cellSize, 60);
                g.DrawRectangle(thickPen, colBoxX, colBoxY, cellSize, 60);
                g.DrawString(colText, new Font("Arial", 10, FontStyle.Bold), Brushes.Black, colBoxX + 6, colBoxY + 4);
            }

            // 4. Draw Scoreboard
            int minutes = (secondss / 60000);
            int seconds = (secondss / 1000) % 60;
            int fraction = (secondss / 10) % 100;
            string timerText = minutes > 0 ? $"{minutes:D2}:{seconds:D2}.{fraction:D2}" : $"{seconds:D2}.{fraction:D2}";

            g.DrawString($"Time: {timerText}", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, 10, 10);

            string recordText = (bestscore == int.MaxValue) ? "Record: None" : $"Record: {bestscore / 1000.0}s";
            g.DrawString(recordText, new Font("Arial", 12), Brushes.Gray, 10, 35);
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            int clickedCol = (e.X - gridOffsetX) / cellSize;
            int clickedRow = (e.Y - gridOffsetY) / cellSize;

            if (clickedCol >= 0 && clickedCol < gridSizee && clickedRow >= 0 && clickedRow < gridSizee)
            {
                if (e.Button == MouseButtons.Left)
                {
                    playerGrid[clickedRow, clickedCol] = playerGrid[clickedRow, clickedCol] == 1 ? 0 : 1;
                }
                else if (e.Button == MouseButtons.Right)
                {
                    playerGrid[clickedRow, clickedCol] = playerGrid[clickedRow, clickedCol] == 2 ? 0 : 2;
                }

                Invalidate();
                ProveriPobedu();
            }
        }

        private void gridopcija_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gridopcija.Text.Contains("15")) GenerateNewPuzzle(15);
            else if (gridopcija.Text.Contains("10")) GenerateNewPuzzle(10);
            else if (gridopcija.Text.Contains("5")) GenerateNewPuzzle(5);
        }

        private void reset_Click(object sender, EventArgs e)
        {
            GenerateNewPuzzle(gridSizee);
        }

        private void help_Click(object sender, EventArgs e)
        {
            // AI scan hint logic
            for (int r = 0; r < gridSizee; r++)
            {
                for (int c = 0; c < gridSizee; c++)
                {
                    if (solutionGrid[r, c] && playerGrid[r, c] != 1)
                    {
                        playerGrid[r, c] = 1;
                        Invalidate();
                        ProveriPobedu();
                        return;
                    }
                }
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            secondss += 10;
            Invalidate();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}