using System.Collections.Generic;
using System.Data;
using System.Linq;

internal class Program
{
    static HashSet<(int, int)> visitedPositions = new();
    static HashSet<(int, int)> coinPositions = new();
    static List<(string name, int score)> highScores = new();
    static int Points = 0;
    static int WinAmount = 5;
    static string name;
    static int AllEarnedPoints;
    static int playerX = 10;
    static int playerY = 10;
    static int width = Console.WindowWidth;
    static int height = Console.WindowHeight;
    static Random rand = new Random();
    static string shotSide = "";
    static string bulletDirection = "";
    static int shotX, shotY;
    static bool bulletActive = false;
    static bool gameOver = false;
    private static void Main(string[] args)
    {
        if (args.Length > 0 && int.TryParse(args[0], out int parsedWinAmount))
        {
            WinAmount = parsedWinAmount;
        }
        else
        {
            WinAmount = 5;
        }
        if (args.Length > 1 && int.TryParse(args[1], out int parsedScore))
        {
            AllEarnedPoints = parsedScore;
        }
        else
        {
            AllEarnedPoints = 0;
        }
        if (File.Exists("highscores.txt"))
        {
            var lines = File.ReadAllLines("highscores.txt");
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 2 && int.TryParse(parts[1], out int score))
                {
                    highScores.Add((parts[0], score));
                }
            }
        }


        visitedPositions.Add((playerX, playerY));
        Console.ForegroundColor = ConsoleColor.Yellow;

        for (int i = 0; i < WinAmount; i++)
        {
            int coinX = rand.Next(0, width);
            int coinY = rand.Next(0, height);

            Console.SetCursorPosition(coinX, coinY);
            coinPositions.Add((coinX, coinY));

            Console.Write("O");

        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.SetCursorPosition(playerX, playerY);
        Console.Write("x");

        while (true)
        {
            UpdateTime();
            UpdateBullet();
            bool flowControl = UpdatePlayer();
            if (!flowControl)
            {
                break;
            }
            Thread.Sleep(10);
        }
    }

    private static bool UpdatePlayer()
    {
        if (Console.KeyAvailable && gameOver == false)
        {
            var info = Console.ReadKey(true);

            if (info.KeyChar == 'b')
            {
                return false;
            }

            if (info.KeyChar == 'w')
            {
                playerY = playerY - 1;
                shotSide = "W";
                Update("Red");
            }

            if (info.KeyChar == 'a')
            {
                playerX = playerX - 1;
                shotSide = "A";
                Update("Magenta");
            }

            if (info.KeyChar == 's')
            {
                playerY = playerY + 1;
                shotSide = "S";
                Update("Blue");
            }

            if (info.KeyChar == 'd')
            {
                playerX = playerX + 1;
                shotSide = "D";
                Update("Green");
            }

            if (info.KeyChar == ' ')
            {
                Bullet();
            }
        }

        if (Points == WinAmount)
        {
            Console.SetCursorPosition(45, 15);
            Console.WriteLine("YOU WIN, press r to restart!");
            if (Console.ReadKey(true).KeyChar == 'r')
            {
                Console.Clear();

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName,
                    Arguments = $"{WinAmount + 5} {AllEarnedPoints}",
                    UseShellExecute = false
                });

                Environment.Exit(0);
            }

            return false;
        }

        return true;
    }

    static void Update(string color)
    {
        if (visitedPositions.Contains((playerX, playerY)) || visitedPositions.Contains((shotX, shotY)) || playerX > 119 || playerX < 0 || playerY < 0 || playerY > 29)
        {
            gameOver = true;
            Console.SetCursorPosition(45, 6);
            Console.WriteLine("GAME OVER, press r to restart!");
            askForName();
            if (Console.ReadKey(true).KeyChar == 'r')
            {
                Console.Clear();
                System.Diagnostics.Process.Start(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
                Environment.Exit(0);

            }
        }
        if (coinPositions.Contains((playerX, playerY)) || coinPositions.Contains((shotX, shotY)))
        {
            Points += 1;
            AllEarnedPoints += 1;
            coinPositions.Remove((playerX, playerY));

            Console.SetCursorPosition(playerX, playerY);
        }
            visitedPositions.Add((playerX, playerY));

        Console.SetCursorPosition(playerX, playerY);
        Console.ForegroundColor = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), color);
        Console.Write("x");
    }

    static void UpdateTime()
    {
        Console.SetCursorPosition(110, 0);

        string currentTime = DateTime.Now.ToLongTimeString();
        Console.Write(currentTime);

        Console.SetCursorPosition(110, 1);
        Console.Write(AllEarnedPoints);
    }

    static void Bullet()
    {
        if (!bulletActive)
        {
            bulletDirection = shotSide;
            bulletActive = true;
            shotX = playerX;
            shotY = playerY;

            if (shotSide == "W")
            {
                shotY -= 1;
            }
            else if (shotSide == "A")
            {
                shotX -= 1;
            }
            else if (shotSide == "S")
            {
                shotY += 1;
            }
            else if (shotSide == "D")
            {
                shotX += 1;
            }

            Console.SetCursorPosition(shotX, shotY);
            Console.Write(".");
        }
    }

    static void UpdateBullet()
    {
        if (!bulletActive) return;

        Console.SetCursorPosition(shotX, shotY);  
        Console.Write(" ");

        if (bulletDirection == "W")
        {
            shotY -= 1;
        }
        else if (bulletDirection == "A")
        {
            shotX -= 1;
        }
        else if (bulletDirection == "S")
        {
            shotY += 1;
        }
        else if (bulletDirection == "D")
        {
            shotX += 1;
        }

        if (shotX < 0 || shotX >= width || shotY < 0 || shotY >= height)
        {
            bulletActive = false;
            return;
        }

        if (visitedPositions.Contains((shotX, shotY)))
        {
            gameOver = true;
            Console.SetCursorPosition(45, 6);
            Console.WriteLine("GAME OVER, press r to restart!");
            askForName();
            if (Console.ReadKey(true).KeyChar == 'r')
            {
                Console.Clear();
                System.Diagnostics.Process.Start(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
                Environment.Exit(0);

            }

        } else if (coinPositions.Contains((shotX, shotY)))
        {
            Points += 1;
            AllEarnedPoints += 1;
            coinPositions.Remove((shotX, shotY));

            Console.SetCursorPosition(shotX, shotY);
        }

        Console.SetCursorPosition(shotX, shotY);
        Console.Write(".");
    }

    static void UpdateAndAddToList()
    {
        highScores.Add((name, AllEarnedPoints));
        highScores = highScores
        .OrderByDescending(s => s.score)
        .Take(10)
        .ToList();

        File.WriteAllLines("highscores.txt", highScores.Select(s => $"{s.name},{s.score}"));
    }

    static void askForName()
    {
        Console.SetCursorPosition(45, 8);
        Console.WriteLine("What is your name? (press enter): ");
        Console.SetCursorPosition(45, 10);
        name = Console.ReadLine();

        UpdateAndAddToList();
        displayHighScoreList();
    }

    static void displayHighScoreList()
    {
        Console.Clear();
        Console.SetCursorPosition(45, 6);
        Console.WriteLine("GAME OVER, press r to restart!");
        Console.SetCursorPosition(45, 13);
        Console.Write("-----------------------------");
        for (int i = 0; i < 14; i += 2)
        {
            Console.SetCursorPosition(45, 14 + i);
            Console.Write("(");
            Console.SetCursorPosition(45, 15 + i);
            Console.Write(")");
            Console.SetCursorPosition(73, 14 + i);
            Console.Write(")");
            Console.SetCursorPosition(73, 15 + i);
            Console.Write("(");
        }
        Console.SetCursorPosition(45, 27);
        Console.Write("-----------------------------");

        Console.SetCursorPosition(47, 14);
        Console.Write("Name:");
        Console.SetCursorPosition(60, 14);
        Console.Write("Score:");

        for (int i = 1; i < 11; i++)
        {
            Console.SetCursorPosition(47, 15 + i);
            Console.Write($"{i}. ");
        }
    }
}