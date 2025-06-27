using System;
using System.Collections.Generic;
using CyberChatBotGUI.Helper;

namespace CyberChatbotGUI.Helper
{
    class Conversation
    {
        private string PrevTopic;

        private string FavTopic;

        private readonly Random Rand = new Random();

        public readonly TaskManager TaskHelper = new TaskManager();

        private readonly QuizManager QuizHelper = new QuizManager();

        public string GetRandomResponse(string query, string[] responses)
        {
            bool needsTip = query.ToLower().Contains("tip");

            // If user was asking for a tip and tips available for topic then return a random response
            if (needsTip && responses.Length > 1)
            {
                /**
                 * Get random index of list
                 * 
                 * Afshari, M., 2023. Access random item in list [Source code]. Available at: <https://stackoverflow.com/a/2019432> [Accessed 20 May 2025]. 
                 */
                int index = Rand.Next(1, responses.Length);

                // If response topic is user's favourite then append personalised text
                if (!string.IsNullOrEmpty(FavTopic) && query.ToLower().Contains(FavTopic))
                {
                    return $"As someone interested in {FavTopic} here is an interesting tip:\n{responses[index]}";
                }
                else
                {
                    return responses[index];
                }
            }
            else
            {
                return responses[0];
            }
        }

        public string CheckFollowUpQuestion(string query)
        {
            string[] followUpKeywords = { "more", "confused", "elaborate" };

            foreach (var keyword in followUpKeywords)
            {
                // If its a follow up question set query to previous topic
                if (query.ToLower().Contains(keyword) && !string.IsNullOrEmpty(PrevTopic))
                {
                    return $"{PrevTopic} tip"; // Add tip for random response
                }
            }

            // If not follow up question then save current query & return original query
            PrevTopic = query;

            return query;
        }

        public bool CheckTopicInterest(string query, string topic)
        {
            string[] interestKeywords = { "interested", "favourite", "favorite", "like", "love", "curious", "passionate" };

            foreach (string keyword in interestKeywords)
            {
                // If the interest keywords are dectected then store current topic as user's favourite
                if (query.ToLower().Contains(keyword))
                {
                    FavTopic = topic; // Store the user's favourite topic for use later

                    LogManager.LogFavouriteTopic(FavTopic);

                    return true;
                }
            }

            return false;
        }
        
        public string CheckUserSentiment(string query, string[] responses)
        {
            Dictionary<string, string> sentiments = new Dictionary<string, string>()
            {
                { "worried", "I completely understand the source of your worry, here is a helpful tip" },
                { "curious", $"This is a very interesting topic and I have the perfect tip for you" },
                { "frustrated", "I am too, the digital world can sometimes be unpleaseant but I do however have tip to help" }
            };

            foreach (var keyword in sentiments.Keys)
            {
                // Detect if user's query contained a sentiment and adjust response
                if (query.ToLower().Contains(keyword))
                {
                    string empathy = sentiments[keyword];
                    string tip = GetRandomResponse("tip", responses);

                    LogManager.LogSentiment(keyword);

                    // Respond with empathy and a tip to help the user
                    return $"{empathy}:\n{tip}";
                }
            }

            // If no sentiment detected return null
            return null;
        }

        public string CheckTaskManagement(string query)
        {
            query = query.ToLower();
            if (!query.Contains("task")) return null;

            string action = query.Split(null)[0];
            string response = null;

            switch (action)
            {
                case "add":
                    response = TaskHelper.AddTask(query);
                    break;
                case "view":
                    response = TaskHelper.ViewTasks();
                    break;
                case "complete":
                    response = TaskHelper.CompleteTask(query);
                    break;
                case "delete":
                    response = TaskHelper.DeleteTask(query);
                    break;
                case "remind":
                    response = TaskHelper.SetTaskReminder(query);
                    break;
            }

            return response;
        }
    
        public string CheckActivityLog(string query)
        {
            string[] logPhrases = { "show activity log", "what have you done for me", "show actions", "list activity log", "view activity log" };

            foreach (string phrase in logPhrases)
            {
                // If the phrases are dectected then return list of activity log
                if (query.ToLower().Contains(phrase))
                {
                    return LogManager.Review();
                }
            }

            return null;
        }
    
        public string CheckQuiz(string query)
        {
            if (QuizHelper.AttemptingQuiz)
            {
                return QuizHelper.CheckAnswer(query);
            }
            else if (query.ToLower().Contains("start quiz") || query.ToLower().Contains("start test"))
            {
                return QuizHelper.StartQuiz();
            }

            return null;
        }
    }
}
