using System;


namespace Cli
{
    class Greeting
    {
        private static void PrintDate()
        {
            DateTime date = DateTime.Now;
            Console.WriteLine($"Hello, today is {date}");
        }

        private static void PrintLoading()
        {
            Console.Write("Running app:");

            int Column = Console.CursorLeft;
            int Row = Console.CursorTop;

            for (int i = 0; i < 110; i += 10)
            {
                Console.SetCursorPosition(Column, Row);
                Console.Write($" {i}%");
                System.Threading.Thread.Sleep(100);
            }
        }

        private static void PrintFinish()
        {
            Console.WriteLine("\nLet's go!");
        }

        public static void Run()
        {
            PrintDate();
            PrintLoading();
            PrintFinish();
        }
    }
}