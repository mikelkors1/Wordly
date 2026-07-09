using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cli;
using Parser;


namespace Logic
{
    class Runner
    {
        //you can write your path here
        private static string file_name = @"D:\VScode\Wordly\data.txt";

        private static int GetWordLength()
        {
            Console.Write("(You have 6 tries to guess the word) write a word length(0-10): ");
            int word_length;

            if (!int.TryParse(Console.ReadLine(), out word_length))
            {
                Console.WriteLine("Это не число, ставлю длину 5.");
                word_length = 5;
            }
            return word_length;
        }

        private static string RandomizeWord(Dictionary<int, string> data)
        {
            var keys = data.Keys.ToList();
            Random rnd = new Random();
            int random_num = rnd.Next(0, keys.Count);

            string target_word = data[keys[random_num]];

            return target_word;
        }

        public static void Run()
        {
            Greeting.Run();

            var word_length = GetWordLength();
            var data = FileParser.Parse(file_name, word_length);

            string target_word = RandomizeWord(data);

            for (int i = 0; i < 6; ++i)
            {
                string user_word = Console.ReadLine() ?? "0";
                var temp_str = new StringBuilder();
                for (int j = 0; j < word_length; ++j)
                {
                    if (user_word[j] == target_word[j])
                    {
                        temp_str.Append('+');
                    }
                    else
                    {
                        temp_str.Append('=');
                    }
                }

                Console.WriteLine(temp_str.ToString());

                if (temp_str.ToString().Count('+') == word_length)
                {
                    Console.WriteLine("You have won!!!!!");
                    return;
                }
            }

            Console.WriteLine("You Lose((");
        }
    }
}