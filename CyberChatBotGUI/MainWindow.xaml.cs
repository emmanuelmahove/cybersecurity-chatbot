using System.ComponentModel;
using System.Runtime.Remoting.Messaging;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using CyberChatbotGUI;
using CyberChatbotGUI.Helper;

namespace CyberChatBotGUI
{
    // Ref: https://daedtech.com/wpf-and-notifying-property-change/
    class ChatMessage : INotifyPropertyChanged
    {
        public string SenderName { get; set; }

        private string _messageContent;

        public string MessageContent
        {
            get => _messageContent;
            set
            {
                _messageContent = value;
                OnPropertyChanged(nameof(MessageContent));
            }
        }

        public string SenderColor { get; set; }

        public string SenderBkColor { get; set; }

        public ChatMessage(string senderName, string messageContent) 
        { 
            SenderName = senderName;
            MessageContent = messageContent;
            SenderColor = senderName == "Maximus" ? "#FF2E3DA4" : "#FF0DAF40";
            SenderBkColor = senderName == "Maximus" ? "Transparent" : "#FFEDEDED";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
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

            // Prompt user for their name to be used for personalized responses
            SendMessage("Hi, I'm Maximus (you can call me Max) a cybersecurity awareness chatbot. What's your name?");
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

        private async void SendMessage(string message)
        {
            //ChatMessage msg = new ChatMessage(includeSenderName ? "Maximus" : "", message);
            //txtMessages.Items.Add(msg);

            await TypewriterAddMessage(message, 20);

            Sounds.PlayMessageSound();
        }

        private async Task TypewriterAddMessage(string message, int delay)
        {
            string currentText = "";

            ChatMessage msg = new ChatMessage("Maximus", currentText);
            txtMessages.Items.Add(msg);

            int index = txtMessages.Items.Count - 1;

            /**
             * Split string into list of words and keep spaces
             * 
             * Dasari, S., 2017. Regex Split String but Keep Delimiter in C# [Source code]. Available at: <https://www.aspdotnet-suresh.com/2017/02/regex-split-string-but-keep-delimiter-in-csharp-vbnet.html> [Accessed 21 May 2025]. 
             */
            string[] words = Regex.Split(message, @"([\s])");

            foreach (string word in words)
            {
                currentText += word;
                ((ChatMessage) txtMessages.Items[index]).MessageContent = currentText;

                // Ref: https://stackoverflow.com/questions/2337822/wpf-listbox-scroll-to-end-automatically
                txtMessages.Items.MoveCurrentToLast();
                txtMessages.ScrollIntoView(txtMessages.Items.CurrentItem);

                await Task.Delay(delay);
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
