using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace CyberChatbotGUI.Helper
{
    internal class InputOutput
    {
        static readonly string botName = "Maximus";

        // Helper function to prompt user for string value
        public static string PromptString(string userName, string promptMsg, string errorMsg)
        {
            PrintMessage(promptMsg);
            PrintColor($"{userName}: ", ConsoleColor.Cyan);

            string input = Console.ReadLine();

            // As long as user input is invalid keep prompting
            while (string.IsNullOrEmpty(input))
            {
                PrintMessage(errorMsg);
                PrintColor($"{userName}: ", ConsoleColor.Cyan);

                input = Console.ReadLine();
            }

            // Return what the user typed in
            return input;
        }

        // Helper function to output a message from the chatbot
        public static void PrintMessage(string msg)
        {
            // Split message by newline character for formatting later
            string[] lines = msg.Split('\n');

            /**
             * Get longest line length for formatting borders
             * 
             * Moretz, B., 2022. Find the longest string using LINQ [Source code]. Available at: <https://stackoverflow.com/a/6524471> [Accessed 21 May 2025]. 
             */
            int maxWidth = lines.OrderByDescending(s => s.Length).First().Length;

            // Generate divider and message spacers based on bot name length
            string divider = $"{new String('~', botName.Length + 1 + maxWidth)}\n";
            string msgSpacer = new String(' ', botName.Length + 1);


            PrintColor($"\n{divider}", ConsoleColor.Green); // Output divider in green

            for (int i = 0; i < lines.Length; i++)
            {
                if (i == 0)
                {
                    // If first line then output bot name as well (e.g. Bot: Hi, there)
                    PrintColor($"{botName}", ConsoleColor.Black, ConsoleColor.White);
                    OutputDelayed($" {lines[i]}\n"); // Output with typing effect
                }
                else
                {
                    // Else output spacer first so that line starts at same point as first line
                    OutputDelayed($"{msgSpacer}{lines[i]}\n");
                }
            }

            PrintColor($"{divider}\n", ConsoleColor.Green); // Output divider in green
        }

        // Helper function to print to console with color
        public static void PrintColor(string msg, ConsoleColor foregroundColor, ConsoleColor backgroundColor = ConsoleColor.Black)
        {
            /**
             * Function to output to console with custom foreground & background colors
             * 
             * Byers, M., 2016. Writing to the console in colour in .NET [Source code]. Available at: <https://stackoverflow.com/a/2743268> [Accessed 2 April 2025]. 
             */
            Console.ForegroundColor = foregroundColor;
            Console.BackgroundColor = backgroundColor;

            // Output the message with colors applied
            Console.Write(msg);

            // Reset foreground and background color to defaults
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
        }

        // Helper function to output to console with a delayed typing effect
        private static void OutputDelayed(string msg)
        {
            /**
             * Split string into list of words and keep spaces
             * 
             * Dasari, S., 2017. Regex Split String but Keep Delimiter in C# [Source code]. Available at: <https://www.aspdotnet-suresh.com/2017/02/regex-split-string-but-keep-delimiter-in-csharp-vbnet.html> [Accessed 21 May 2025]. 
             */
            string[] words = Regex.Split(msg, @"([\s])");

            foreach (var word in words)
            {
                // If not a spacer then wait 20 milliseconds before printing next word
                if (!string.IsNullOrWhiteSpace(word))
                {
                    // TODO: FIX Thread.Sleep(20);
                }

                // Output char
                Console.Write(word);
            }
        }
    }
}
