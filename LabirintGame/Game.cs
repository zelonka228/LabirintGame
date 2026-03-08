using System;
using System.Numerics;

class Game
{
    Map map;
    Player player;

    int enemies;
    int level = 1;

    public void Start()
    {
        Console.CursorVisible = false;

        player = new Player();
        map = new Map();

        StartLevel1();

        while (true)
        {
            Console.Clear();

            UI.DrawStats(player, enemies, level);
            UI.DrawMap(map, player);

            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.I)
            {
                UI.ShowHelp();
                continue;
            }

            if (key == ConsoleKey.H)
            {
                player.Heal();
                continue;
            }

            MovePlayer(key);

            if (player.HP <= 0)
            {
                Console.Clear();
                Console.WriteLine("GAME OVER");
                Console.ReadKey();
                break;
            }

            if (enemies == 0)
            {
                level++;

                if (level == 2)
                    StartLevel2();
                else
                {
                    Console.Clear();
                    Console.WriteLine("YOU WIN");
                    Console.ReadKey();
                    break;
                }
            }
        }
    }

    void MovePlayer(ConsoleKey key)
    {
        int newX = player.X;
        int newY = player.Y;

        if (key == ConsoleKey.W) newY--;
        if (key == ConsoleKey.S) newY++;
        if (key == ConsoleKey.A) newX--;
        if (key == ConsoleKey.D) newX++;

        if (!map.IsWalkable(newX, newY))
            return;

        char tile = map.GetTile(newX, newY);

        if (tile == 'E')
            Fight();

        if (tile == 'P')
        {
            player.Potions++;
            UI.Message("Potion collected");
        }

        if (tile == 'G')
        {
            player.Gold++;
            UI.Message("Gold collected");
        }

        map.ClearTile(newX, newY);

        player.X = newX;
        player.Y = newY;
    }

    void Fight()
    {
        Enemy enemy = new Enemy(player.HP, player.Damage);
        Random r = new Random();

        while (enemy.HP > 0 && player.HP > 0)
        {
            Console.Clear();

            Console.WriteLine("============== BATTLE ==============");
            Console.WriteLine("Player HP: " + player.HP + "/" + player.MaxHP);
            Console.WriteLine("Enemy  HP: " + enemy.HP);
            Console.WriteLine("------------------------------------");
            Console.WriteLine("SPACE - attack");

            if (Console.ReadKey(true).Key == ConsoleKey.Spacebar)
            {
                int damage = player.Damage;

                if (r.Next(100) < player.CritChance)
                {
                    damage *= 2;
                    Console.WriteLine("CRITICAL HIT!");
                }

                enemy.HP -= damage;

                if (enemy.HP > 0)
                    player.HP -= enemy.Damage;
            }
        }

        if (player.HP > 0)
        {
            enemies--;
            UI.Message("Enemy defeated");
        }
    }
    void StartLevel1()
    {
        enemies = 3;

        map.GenerateEmpty();
        map.PlaceObjects('E', enemies);
        map.PlaceObjects('P', 3);
        map.PlaceObjects('G', 5);

        player.Reset();
    }

    void StartLevel2()
    {
        enemies = 5;

        map.GenerateMaze();
        map.PlaceObjects('E', enemies);
        map.PlaceObjects('P', 4);
        map.PlaceObjects('G', 6);

        player.X = 1;
        player.Y = 1;
    }


}
