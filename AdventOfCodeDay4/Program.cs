using System;
using System.IO;

class Program
{
    static void Main()
    {
        // Eingabedatei einlesen
        string[] lines = File.ReadAllLines("InputDay4.txt");

        int rows = lines.Length;
        int cols = lines[0].Length;

        // 2D-Array für das Raster anlegen
        char[,] grid = new char[rows, cols];

        // Array befüllen
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                grid[r, c] = lines[r][c];
            }
        }

        // Zähler für zugängliche Rollen
        int accessibleCount = 0;

        // Über alle Zellen iterieren
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (IsAccessible(grid, r, c))
                {
                    accessibleCount++;
                }
            }
        }

        Console.WriteLine($"Zugängliche Rollen: {accessibleCount}");

        // -------------------------------
        // Part2
        // -------------------------------
        int totalRemoved = 0;

        // NEU: Wiederholen, bis keine Rollen mehr entfernt werden können
        while (true)
        {
            int removedThisRound = RemoveAccessibleRolls(grid); // NEU
            if (removedThisRound == 0)
                break; // NEU: keine weiteren Rollen zugänglich
            totalRemoved += removedThisRound; // NEU: aufsummieren
        }

        // NEU: Ausgabe der Gesamtsumme
        Console.WriteLine($"Gesamt entfernte Rollen: {totalRemoved}");


    }

    // Prüft, ob eine Position im Raster liegt
    static bool InBounds(char[,] grid, int r, int c)
    {
        return r >= 0 && r < grid.GetLength(0) &&
               c >= 0 && c < grid.GetLength(1);
    }

    // Zählt die Nachbarn einer Rolle
    static int CountNeighbors(char[,] grid, int r, int c)
    {
        int[,] offsets = {
            {-1,-1}, {-1,0}, {-1,1},
            {0,-1},          {0,1},
            {1,-1}, {1,0}, {1,1}
        };

        int count = 0;

        for (int i = 0; i < offsets.GetLength(0); i++)
        {
            int nr = r + offsets[i, 0];
            int nc = c + offsets[i, 1];

            if (InBounds(grid, nr, nc) && grid[nr, nc] == '@')
            {
                count++;
            }
        }

        return count;
    }

    // Prüft, ob eine Rolle zugänglich ist
    static bool IsAccessible(char[,] grid, int r, int c)
    {
        if (grid[r, c] != '@') return false; // nur Rollen prüfen
        int neighbors = CountNeighbors(grid, r, c);
        return neighbors < 4;
    }
    // -------------------------------
    // Part2 Entfernt alle aktuell zugänglichen Rollen
    // -------------------------------
    static int RemoveAccessibleRolls(char[,] grid)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        // Zwischenspeicher für zu entfernende Rollen
        bool[,] toRemove = new bool[rows, cols];
        int count = 0;

        // Schritt 1: markieren
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (IsAccessible(grid, r, c))
                {
                    toRemove[r, c] = true;
                    count++;
                }
            }
        }

        // Schritt 2: entfernen
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (toRemove[r, c])
                {
                    grid[r, c] = '.'; // Rolle entfernen
                }
            }
        }

        return count; // Anzahl der entfernten Rollen zurückgeben

    }
}