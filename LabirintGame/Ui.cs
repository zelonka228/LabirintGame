using System;

class UI
{
    public static void DrawStats(Player p, int enemies, int level)
    {
        
        int width = 36;
        PrintTop(width);

        PrintLine(" DUNGEON GAME ", width);
        PrintLine("", width);

        PrintLine($" Level: {level}   Enemies: {enemies}", width);

        string hpBar = HPBar(p.HP, p.MaxHP, 20);
        PrintLine($" HP  [{hpBar}] {p.HP}/{p.MaxHP}", width);

        PrintLine($" Damage: {p.Damage}   Crit: {p.CritChance}%", width);

        PrintSeparator(width);

        PrintLine($" Potions: {p.Potions}   Gold: {p.Gold}", width);

        PrintSeparator(width);

        PrintLine(" Controls: W A S D move", width);
        PrintLine(" H - heal potion", width);
        PrintLine(" I - help", width);

        PrintBottom(width);
    }
    public static void DrawMap(Map map, Player player)
    {
        Console.WriteLine("+" + new string('-', map.Width * 2) + "+");

        for (int y = 0; y < map.Height; y++)
        {
            Console.Write("|");

            for (int x = 0; x < map.Width; x++)
            {
                if (x == player.X && y == player.Y)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("@ ");
                    Console.ResetColor();
                }
                else
                {
                    char c = map.grid[y, x];

                    if (c == '#')
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("█ ");
                    }
                    else if (c == 'E')
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("E ");
                    }
                    else if (c == 'P')
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("+ ");
                    }
                    else if (c == 'G')
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("$ ");
                    }
                    else
                        Console.Write(". ");

                    Console.ResetColor();
                }
            }

            Console.WriteLine("|");
        }

        Console.WriteLine("+" + new string('-', map.Width * 2) + "+");
    }

    public static void ShowHelp()
    {
        Console.Clear();

        Console.WriteLine("SYMBOLS");
        Console.WriteLine("@  player");
        Console.WriteLine("E  enemy");
        Console.WriteLine("+  potion");
        Console.WriteLine("$  gold");
        Console.WriteLine("█  wall");
        Console.WriteLine(".  empty");

        Console.WriteLine();
        Console.WriteLine("CONTROLS");
        Console.WriteLine("W A S D  move");
        Console.WriteLine("H        use potion");
        Console.WriteLine("I        show help");

        Console.ReadKey();
    }

    public static void Message(string text)
    {
        Console.WriteLine();
        Console.WriteLine(text);
        Console.ReadKey();
    }

    static string HPBar(int hp, int maxHp, int size)
    {
        int filled = (hp * size) / maxHp;

        string bar = "";

        for (int i = 0; i < size; i++)
        {
            if (i < filled)
                bar += "█";
            else
                bar += " ";
        }

        return bar;
    }
    static void PrintLine(string text, int width)
    {
        Console.WriteLine("║" + text.PadRight(width) + "║");
    }

    static void PrintSeparator(int width)
    {
        Console.WriteLine("╠" + new string('═', width) + "╣");
    }

    static void PrintBottom(int width)
    {
        Console.WriteLine("╚" + new string('═', width) + "╝");
    }

    static void PrintTop(int width)
    {
        Console.WriteLine("╔" + new string('═', width) + "╗");
    }
}