internal class Program
{
    static void Main()
    {
        var board = new GameBoard(50, 20);
        var painter = new ConsolePainter();

        painter.BorderColor = ConsoleColor.DarkGreen;
        painter.DrawChars[0] = '█';
        painter.DrawColors[0] = ConsoleColor.Cyan;
        painter.DrawChars[1] = '█';
        painter.DrawColors[1] = ConsoleColor.Green;
        painter.DrawChars[2] = '█';
        painter.DrawColors[2] = ConsoleColor.DarkYellow;

        var rng = new Random();
        int gapHeight = 6;
        int minGapTopY = 2;
        int maxGapTopY = Math.Max(minGapTopY, board.Height - gapHeight - 2);

        bool exitApp = false;

        while (!exitApp)
        {
            var bird = new Bird(8, 10, 2);
            var pairs = new List<BlockPair>();

            int prevGapTopY = rng.Next(minGapTopY, maxGapTopY + 1);
            int nextSpacing = 10;
            int score = 0;
            bool isGameOver = false;

            pairs.Add(new BlockPair(board.Width - 2, 2, prevGapTopY, gapHeight, board.Height, 1));

            while (!isGameOver)
            {
                int spacePresses = 0;

                while (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(intercept: true).Key;

                    if (key == ConsoleKey.Q)
                    {
                        isGameOver = true;
                        exitApp = true;
                        break;
                    }

                    if (key == ConsoleKey.Spacebar)
                    {
                        spacePresses++;
                    }
                }

                if (spacePresses > 0)
                {
                    bird.Jump(spacePresses);
                }

                bird.OneTick(board);
                // автоспавн
                if (pairs.Count == 0 || pairs[^1].X <= board.Width - nextSpacing)
                {
                    int newGapTopY = rng.Next(minGapTopY, maxGapTopY + 1);
                    int heightDelta = Math.Abs(newGapTopY - prevGapTopY);

                    nextSpacing = Math.Clamp(8 + heightDelta, 8, 16);

                    pairs.Add(new BlockPair(board.Width - 2, 2, newGapTopY, gapHeight, board.Height, 1));
                    prevGapTopY = newGapTopY;
                }

                for (int i = pairs.Count - 1; i >= 0; i--)
                {
                    var p = pairs[i];
                    p.Move(-1);

                    if (p.X + p.Width == bird.X)
                    {
                        score++;
                    }

                    if (p.IsCollidingWith(bird))
                    {
                        isGameOver = true;
                    }

                    if (p.X + p.Width < 0)
                    {
                        pairs.RemoveAt(i);
                    }
                }
                //
                // просто складний код
                board.ClearMatrix();

                foreach (var p in pairs)
                {
                    p.DrawOnGameBoard(board);
                }

                if (bird.X >= 0 && bird.X < board.Width && bird.Y >= 0 && bird.Y < board.Height)
                {
                    board.Matrix[bird.Y, bird.X] = 2;
                }
                painter.DrawByteMatrixToConsole(board.Matrix, true);

                Console.SetCursorPosition(0, board.Height + 2);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"Score: {score}   ");
                Console.ResetColor();

                Thread.Sleep(80);
            }
            //

            painter.EndDrawing();
            Console.SetCursorPosition(0, board.Height + 2);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Score: {score}   ");

            Console.SetCursorPosition(0, board.Height + 4);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("GAME OVER");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("[1] Грати знову   [2] Вийти");
            Console.ResetColor();

            while (true)
            {
                var choice = Console.ReadKey(intercept: true).Key;
                if (choice == ConsoleKey.D1 || choice == ConsoleKey.NumPad1)
                {
                    Console.Clear();
                    break;
                }

                if (choice == ConsoleKey.D2 || choice == ConsoleKey.NumPad2 || choice == ConsoleKey.Q)
                {
                    exitApp = true;
                    break;
                }
            }
        }
    }
}