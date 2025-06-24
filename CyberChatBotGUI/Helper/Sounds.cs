using System;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;

namespace CyberChatbotGUI.Helper
{
    /**
     * Helper class for playing sound files
     */
    class Sounds
    {
        private static void PlaySound(string fileName)
        {
            try
            {
                /**
                 * Get the sound file path
                 * 
                 * Warren, L., 2021. Dynamic Audio file path [Source code]. Available at: <https://stackoverflow.com/a/76240105> [Accessed 18 March 2025]. 
                 */
                string audioPath = Path.Combine(Environment.CurrentDirectory, "Media", fileName);

                // Only run sound player code if on Windows
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    /**
                     * Load sound file
                     * 
                     * Geekpedia, 2023. Play WAV files using SoundPlayer [Source code]. Available at: <https://geekpedia.com/play-wav-files-using-soundplayer/> [Accessed 18 March 2025].
                     */
                    SoundPlayer soundPlayer = new SoundPlayer(audioPath);

                    // Play sound
                    soundPlayer.Play();
                }
            }
            catch (Exception e)
            {
                // Handle the sound file not being found
                Console.WriteLine($"Failed to play {fileName} ({e.Message})");
            }
        }

        public static void PlayWelcomeSound()
        {
            PlaySound("welcome-greeting.wav");
        }

        public static void PlayMessageSound()
        {
            PlaySound("message-receive.wav");
        }
    }
}
