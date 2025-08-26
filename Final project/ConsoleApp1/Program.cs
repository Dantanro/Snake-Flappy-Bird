namespace FinalGame
{
    using System.Text;

    internal class Program
    {
        static int x = 60;
        static int y = 14;
        static string userName = "";
        static int score;
        static DateTime gameStartTime;
        static int consoleHeight = 29;
        static int consolelength = 119;
        static int wallSpeed = 40;
        static char[][] colorOfBrickNumber;
        static int[] wallx;
        static bool collided = false;
        static Random rand = new Random();
        static int gameDiff = 6;
        static void Main(string[] args)
        {
            StartScreen();
            Area();
            CreateAllWalls();
            while (!IsGameOver())
            {
                CheckAllCollisions();
                NextTurn();
                CheckAllCollisions();
                Score();
                Thread.Sleep(wallSpeed);
                MoveAndDrawAllWalls();
                DrawCharachter();
                GameWon();
            }
            End();
        }

        static bool IsGameOver()
        {
            if (collided)
            {
                return true;
            }
            if (x > 0 && x < 119 && y > 0 && y < 29)
            {
                return false;
            }
            return true;
        }

        static void Title()
        {
            Console.Title = "Wormzzz";
            CenterSentence("Welcome to the world of Wormzzz", 3);
            CenterSentence("Make your Worm navigate through narrow gaps between pipes", 10);
            CenterSentence("The longer you survive the higher the score", 11);
            CenterSentence("To navigate, utilize the arrow keys for movement", 12);
            CenterSentence("Press ESC to stop", 13);
            CenterSentence("To start enter a valid username that does not start with a number", 14);
            CenterSentence("What is your username?", 15);
        }
        static void CenterSentence(string sentence, int lineNumber)
        {

            int centerX = (Console.WindowWidth - sentence.Length) / 2;
            int centerY = lineNumber;
            Console.SetCursorPosition(centerX, centerY);
            Console.WriteLine(sentence);
        }
        private static string validation()
        {
            string name;
            Console.SetCursorPosition(49, 16);
            name = Console.ReadLine();
            int height = 17;

            while (string.IsNullOrEmpty(name) || char.IsDigit(name[0]))
            {
                Console.SetCursorPosition(49, height++);
                Console.WriteLine("Not a valid username");
                Console.SetCursorPosition(49, height++);
                name = Console.ReadLine();
            }
            return name;
        }
        static void StartScreen()
        {
            Title();
            userName = validation();
            Console.Clear();
            gameStartTime = DateTime.Now;
        }

        static void Area()
        {
            Console.OutputEncoding = Encoding.UTF8;
            for (int row = 0; row < 30; row++)
            {
                for (int column = 0; column < 120; column++)
                {
                    if (row == 0 || row == 29)
                    {
                        Console.Write("■");
                    }
                    else
                    {
                        if (column == 0 || column == 119)
                        {
                            Console.Write("■");
                        }
                        else
                        {
                            Console.Write(" ");
                        }
                    }
                }
            }
            DrawCharachter();
        }

        static void DrawCharachter()
        {
            Console.SetCursorPosition(x, y);
            Console.Write("S");
        }

        static void NextTurn()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.UpArrow)
                {
                    Console.SetCursorPosition(x, y);
                    Console.Write(" ");
                    y--;
                    DrawCharachter();
                }
                else if (k.Key == ConsoleKey.DownArrow)
                {
                    Console.SetCursorPosition(x, y);
                    Console.Write(" ");
                    y++;
                    DrawCharachter();
                }
                else if (k.Key == ConsoleKey.LeftArrow)
                {
                    Console.SetCursorPosition(x, y);
                    Console.Write(" ");
                    x--;
                    DrawCharachter();
                }
                else if (k.Key == ConsoleKey.RightArrow)
                {
                    Console.SetCursorPosition(x, y);
                    Console.Write(" ");
                    x++;
                    DrawCharachter();
                }
                else if (k.Key == ConsoleKey.Escape)
                {
                    collided = true;
                }
            }
        }
        static void CreateAllWalls()
        {
            colorOfBrickNumber = new char[50][];
            wallx = new int[50];
            for (int i = 0; i < 50; i++)
            {
                CreateWall(i);
                wallx[i] = 870 - i * 15;
            }
        }
        static void CreateWall(int wallnum)
        {
            colorOfBrickNumber[wallnum] = new char[consoleHeight];
            int randWall;

            for (int i = 1; i < consoleHeight; i++)
            {
                randWall = rand.Next(1, 10);
                if (randWall <= gameDiff)
                {
                    colorOfBrickNumber[wallnum][i] = '■';
                }
                else
                {
                    colorOfBrickNumber[wallnum][i] = ' ';
                }
            }
        }

        static void DrawWall(int wallnum)
        {
            for (int i = 1; i < consoleHeight; i++)
            {
                if (wallx[wallnum] < 119 && wallx[wallnum] > 0)
                {
                    Console.SetCursorPosition(wallx[wallnum], i);
                    Console.Write(colorOfBrickNumber[wallnum][i]);
                }

            }
        }

        static void CheckAllCollisions()
        {
            for (int i = 0; i < 50; i++)
            {
                checkCollision(i);
            }
        }

        static void checkCollision(int wallnum)
        {
            if (x == wallx[wallnum] && wallx[wallnum] < 119)
            {
                for (int i = 1; i < consoleHeight; i++)
                {
                    if (y == i && colorOfBrickNumber[wallnum][i] == '■')
                    {
                        collided = true;
                        break;
                    }
                }
            }
        }

        static void EraseWall(int wallnum)
        {
            for (int i = 1; i < consoleHeight; i++)
            {
                if (wallx[wallnum] < 119 && wallx[wallnum] > 0)
                {
                    Console.SetCursorPosition(wallx[wallnum], i);
                    if (colorOfBrickNumber[wallnum][i] == '■')
                    {
                        Console.Write(' ');
                    }
                }

            }
        }

        static void MoveAndDrawAllWalls()
        {
            for (int i = 0; i < 50; i++)
            {
                MoveWall(i);
            }
        }

        static void MoveWall(int wallnum)
        {
            EraseWall(wallnum);
            if (wallx[wallnum] > 0)
            {
                wallx[wallnum]--;
            }
            DrawWall(wallnum);
        }

        static double Score()
        {
            double timeElapsed = DateTime.Now.Subtract(gameStartTime).TotalSeconds;
            score = (int)(timeElapsed * 10);
            return score;
        }

        static void End()
        {
            if (score < 700)
            {
                Console.Clear();
                CenterSentence("Thanks for playing " + userName + " you died ", 10);
                CenterSentence("You got a score of " + score, 11);
            }
            else
            {
                Console.Clear();
                CenterSentence("Thanks for playing " + userName + " you Wonnnnnn!!!!! ", 10);
                CenterSentence("You got a Max score of " + score, 11);
            }
            Thread.Sleep(5000);
        }

        static void GameWon()
        {
            if (score > 700)
            {
                collided = true;
            }
        }

    }
}