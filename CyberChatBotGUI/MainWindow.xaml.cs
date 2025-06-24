using System.Windows;
using CyberChatbotGUI;
using CyberChatbotGUI.Helper;

namespace CyberChatBotGUI
{
    class ChatMessage
    {
        public string SenderName { get; set; }
        public string MessageContent { get; set; }

        public string SenderColor { get; set; }

        public ChatMessage(string senderName, string messageContent) 
        { 
            SenderName = senderName;
            MessageContent = messageContent;
            SenderColor = senderName == "Maximus" ? "Red" : "Green";
        }
    }

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ChatBot bot = new ChatBot();

        bool welcomeResponse = true;

        public MainWindow()
        {
            InitializeComponent();

            SetupControls();

            // Play welcome greeting 
            Sounds.PlayWelcomeSound();

            // Display Logo
            // TODO: Change to image
            SendMessage(Ascii.DisplayLogo(), false);

            // Prompt user for their name to be used for personalized responses
            SendMessage("Hi, I'm Maximus (you can call me Max) a cybersecurity awareness chatbot. What's your name");
        }

        private void SetupControls()
        {
            inputUserMessage.Clear();
            txtMessages.Items.Clear();
        }

        private void ExitApp()
        {
            MessageBox.Show($"Thank you {bot.UserName} for your time. Have a great rest of your day and remember to stay safe online.", "Exit Chat Bot", MessageBoxButton.OK);
            Close();
        }

        private void SendMessage(string message, bool includeSenderName = true)
        {
            ChatMessage msg = new ChatMessage(includeSenderName ? "Maximus" : "", message);
            txtMessages.Items.Add(msg);

            // Ref: https://stackoverflow.com/questions/2337822/wpf-listbox-scroll-to-end-automatically
            txtMessages.Items.MoveCurrentToLast();
            txtMessages.ScrollIntoView(txtMessages.Items.CurrentItem);

            if (includeSenderName)
            {
                Sounds.PlayMessageSound();
            }
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            string question = inputUserMessage.Text;

            if (string.IsNullOrEmpty(question)) 
            {
                return;
            }

            ChatMessage msg = new ChatMessage(bot.UserName, question);
            txtMessages.Items.Add(msg);

            if (welcomeResponse)
            {
                welcomeResponse = false;

                bot.UserName = question;
                SendMessage($"Welcome to the chatbot, {bot.UserName}. I'm here to assist you with anything cybersecurity-related. If you get stuck just ask 'What can I ask you about?' and when you are done just send 'bye'");
            } 
            else
            {
                if (question.ToLower().Equals("bye"))
                {
                    ExitApp();
                    return;
                }

                string response = bot.GetAnswer(question);
                SendMessage(response);
            }

            inputUserMessage.Clear();
        }
    }
}
