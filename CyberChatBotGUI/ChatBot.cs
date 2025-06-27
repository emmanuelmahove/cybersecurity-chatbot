using System.Collections.Generic;
using CyberChatbotGUI.Helper;

namespace CyberChatbotGUI
{
    class ChatBot
    {
        public string UserName { get; set; }
        private readonly Conversation ConversationHelper = new Conversation();

        public ChatBot()
        {
            // Set initial name for user as 'guest' until we get their inputted name
            UserName = "Guest";
        }

        public string GetAnswer(string query)
        {
            // List of topics as keys and responses as values
            Dictionary<string, string[]> responses = new Dictionary<string, string[]>
            {
                { 
                    "how are you", 
                    new[]{ $"I am a bot and do not have feelings but I hope you are doing well {UserName}?" } 
                },
                {
                    "purpose",
                    new[]{ "I am a cybersecurity chatbot created to educate citizens on identifying and mitigating cyber threats. Ask 'What can I ask you about?' for a list of available topics or tell me your favourite topic." }
                },
                {
                    "ask you about",
                    new[]{ "You can ask me for tips on anything cybersecurity-related including:\n- What is cybersecurity\n- Safe password practices\n- Avoiding phishing scams\n- Safe browsing\n- Malware\n- Ransomware\n- Reporting cyber-crime\n- Social engineering\n- Multi-factor authentication\n- Public Wi-Fi\n\nYou can also manage cybersecurity tasks using the following commands:\n- Add task \"Title...\" with the description \"Description...\"\n- View tasks\n- Complete task \"task number\"\n- Delete task \"task number\"\n- Remind me about task \"task number\" on \"YYYY-MM-DD\"\n\nTo view your recent actions, use the command:\nShow activity log\n\nTo attempt a quiz, use the command:\nStart quiz" }
                },
                {
                    "cybersecurity",
                    new[]{ "Cybersecurity refers to any technologies, practices and policies for preventing cyberattacks or mitigating their impact. Cybersecurity aims to protect computer systems, applications, devices, data, financial assets and people against ransomware and other malware, phishing scams, data theft and other cyberthreats - IBM\n\nLearn more about cybersecurity at https://www.ibm.com/think/topics/cybersecurity" }
                },
                {
                    "password",
                    new[]{ "Password safety is cruical to protect against your accounts being hacked.", "Tip 1 - You should not reuse passwords across websites and apps.", $"Tip 2 - Avoid using personal information in a password such as '{UserName}@2025'.", "Tip 3 - Use a strong password with a combination of letters, numbers and symbols.", "Tip 4 - Enable Two-Factor Authentication (2FA) which requires another form of authentication besides your password such as an One Time Pin (OTP)." }
                },
                {
                    "phishing",
                    new[]{ "Phishing is when a scammer uses a bogus email to convince you to click on a malicious link or attachment.", "Tip 1 - Avoid clicking on links or opening attachments from unknown senders.", $"Tip 2 - Check that the sender's email is spelt correctly (e.g. {UserName}a@gmail.com when it should {UserName}@gmail.com).", "Tip 3 - When in doubt about the legitimacy of the email, contact the sender through a different medium such as a phone call." }
                },
                {
                    "safe browsing",
                    new[]{ "Safe browsing is taking best practices when using the internet to avoid being scammed or hacked.", "Tip 1 - Make sure your connection to the website is secure by checking if the website URL starts with https.", "Tip 2 - Use an ad blocker to block unwanted adverts such as scam pop up adverts.", "Tip 3 - Ensure that your browser is up-to-date and that you have an anti-virus software installed.", "Tip 4 - Beware of bogus websites requesting credit card details or personal information." }
                },
                {
                    "malware",
                    new[]{ "Malware is intrusive software designed to damage and steal data from a device.", "Tip 1 - Double check links before clicking.", "Tip 2 - Ensure your operating system (e.g. Windows) is up to date.", "Tip 3 - Make sure you have an antivirus software installed." }
                },
                {
                    "ransomware",
                    new[]{ "Ransomware is when a hacker encrypts your data and demands payment to get your data back.", "Tip 1 - Regularly back up all your data to a different device or better the cloud.", "Tip 2 - Ensure your operating system (e.g. Windows) is up to date.", "Tip 3 - Avoid visiting and downloading files from untrustworthy websites." }
                },
                {
                    "reporting",
                    new[]{ "The Electronic Communications and Transactions (ECT) Act 25 of 2002 declares cybercrime as a form of criminal offence however most citizens do not know how to report such crimes.", "Tip 1 - Visit your local police station or call 08600 10111.", "Tip 2 - Log a report online at https://cybercrime.org.za/reporting", "Tip 3 - Email the State Security Agency at ecs-csirt@e-comsec.com", "Tip 4 - Email the National Operational Centre at noc@ssa.gov.za" }
                },
                {
                    "social engineering",
                    new[]{ "Social engineering is a technique used by hackers to gain access to your private data or money through impersonation or human error.", "Tip 1 - Avoid oversharing on social media as hackers can use this information to impersonate a trusted source.", "Tip 2 - Verify the source of your emails and phone calls before sharing sensitive information.", $"Tip 3 - Social engineering relies on an element of urgency to manipulate you such as an email like this:\n\n Hi {UserName},\n Your bank account will be closed if payment not received in the next 24 hours\n - Fake Bank\n\nSo if you receive a suspicious request, take your time and make sure you are not being scammed." }
                },
                {
                    "multi-factor authentication",
                    new[]{ "Two-factor authentication (2FA) is security method that requires two forms of identification such as a password and biometrics to access resources. This is beneficial as chances of unauthorized data access are reduced since a hacker would need more than just your password.", "Tip 1 - Setup one-time codes delivered by SMS, email or voice call.", "Tip 2 - Use a pre-generated list of one-time codes.", "Tip 3 - Enable biometrics including fingerprint and face scanning on your device.", "Tip 4 - Use hardware keys." }
                },
                {
                    "public wi-fi",
                    new[]{ "Public Wi-Fi is usually offered for free at malls, hotels and restaurants however this comes at a cost - lack of privacy and security. Hackers can take advantage of this open access to hack you.", "Tip 1 - Use a VPN (virtual private network).", "Tip 2 - Keep your device software up-to-date.", "Tip 3 - Turn off file-sharing capabilities on your device.", "Tip 4 - Avoid signing into accounts that contain personal information, including social media and online banking." }
                }
            };

            // Check if quiz related query and handle response
            string quiz = ConversationHelper.CheckQuiz(query);
            if (!string.IsNullOrEmpty(quiz)) return quiz;

            // Check if task related query and return response
            string handledTask = ConversationHelper.CheckTaskManagement(query);
            if (!string.IsNullOrEmpty(handledTask)) return handledTask;

            // Check if activity log related query and return response
            string logs = ConversationHelper.CheckActivityLog(query);
            if (!string.IsNullOrEmpty(logs)) return logs;

            string taskReminders = ConversationHelper.TaskHelper.CheckReminders();

            // Check if follow up question & update query to previous topic
            query = ConversationHelper.CheckFollowUpQuestion(query);

            // Loop through the available topics
            foreach (string topic in responses.Keys)
            {
                // Check if the user's query matches the current topic
                bool isPossibleResponse = query.ToLower().Contains(topic);

                if (isPossibleResponse)
                {
                    // Check if user mentioning favourite topic & store it
                    if (ConversationHelper.CheckTopicInterest(query, topic))
                    {
                        return $"Great! I'll remember that you're interested in {topic}.{taskReminders}";
                    }

                    // Check for user's sentiment & return empathatic response
                    string response = ConversationHelper.CheckUserSentiment(query, responses[topic]);

                    // If no sentiment detected then return random tip
                    if (string.IsNullOrEmpty(response))
                    {
                        // Return a random tip from the queried topic
                        response = ConversationHelper.GetRandomResponse(query, responses[topic]);
                    }

                    return $"{response}{taskReminders}";
                }
            }

            // If no matches return error response
            return $"I didn't quite understand that. Could you rephrase?{taskReminders}";
        }  

    }
}
