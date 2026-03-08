using System;

class Map
{
    public int Width = 10;
    public int Height = 10;

    public char[,] grid;

    Random rand = new Random();

    public Map()
    {
        grid = new char[Height, Width];
    }

    public void GenerateEmpty()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                grid[y, x] = '.';
    }

    public void GenerateMaze()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                grid[y, x] = '#';

        Generate(1, 1);

        grid[1, 1] = '.';
    }

    void Generate(int x, int y)
    {
        grid[y, x] = '.';

        int[] dirs = { 0, 1, 2, 3 };

        Shuffle(dirs);

        foreach (int dir in dirs)
        {
            int dx = 0;
            int dy = 0;

            if (dir == 0) dx = 2;
            if (dir == 1) dx = -2;
            if (dir == 2) dy = 2;
            if (dir == 3) dy = -2;

            int nx = x + dx;
            int ny = y + dy;

            if (nx > 0 && ny > 0 && nx < Width - 1 && ny < Height - 1 && grid[ny, nx] == '#')
            {
                grid[y + dy / 2, x + dx / 2] = '.';
                Generate(nx, ny);
            }
        }
    }

    void Shuffle(int[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = rand.Next(i + 1);

            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

    public void PlaceObjects(char symbol, int count)
    {
        for (int i = 0; i < count; i++)
        {
            int x, y;

            do
            {
                x = rand.Next(1, Width - 1);
                y = rand.Next(1, Height - 1);
            }
            while (grid[y, x] != '.');

            grid[y, x] = symbol;
        }
    }

    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return false;

        if (grid[y, x] == '#')
            return false;

        return true;
    }

    public char GetTile(int x, int y)
    {
        return grid[y, x];
    }

    public void ClearTile(int x, int y)
    {
        grid[y, x] = '.';
    }
}