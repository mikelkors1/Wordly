using System;
using System.IO;
using System.Collections.Generic;


namespace Parser
{
    class FileParser
    {
        public static Dictionary<int, string> Parse(string file_name, int word_length)
        {
            var data = new Dictionary<int, string>();
            string[] lines = File.ReadAllLines(file_name);

            for (int i = 0; i < lines.Length; ++i)
            {
                if (lines[i].Length == word_length)
                {
                    data[i] = lines[i];
                }
            }

            return data;
        }  
    }
}