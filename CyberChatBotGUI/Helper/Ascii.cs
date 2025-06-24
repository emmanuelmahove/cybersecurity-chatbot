using System;
using System.IO;

namespace CyberChatbotGUI.Helper
{
    class Ascii
    {
        public static string DisplayLogo()
        {
            /**
             * Get the text file path
             * 
             * Warren, L., 2021. Dynamic Audio file path [Source code]. Available at: <https://stackoverflow.com/a/76240105> [Accessed 18 March 2025]. 
             */
            string filePath = Path.Combine(Environment.CurrentDirectory, "Media", "logo-ascii.txt");

            // Load all the lines from text file
            string[] lines = File.ReadAllLines(filePath);

            string output = "";

            // Loop through each line and output it to console
            foreach (string line in lines)
            {
                output += $"{line}\n";
            }

            return output;
        }
    }
}
