using System.Collections.Generic;
using System.Linq;

namespace CyberChatBotGUI.Helper
{
    enum ActivityType
    {
        Task,
        Quiz,
        NPL,
    }

    class ActivityLog
    {
        public ActivityType Activity { get; set; }
        public string Description { get; set; }

        public ActivityLog(ActivityType activity, string description)
        {
            Activity = activity;
            Description = description;
        }
    }

    class LogManager
    {
        private static readonly List<ActivityLog> ActivityLogs = new List<ActivityLog>();

        public static void LogTaskAdded(Task task)
        {
            ActivityType activity = ActivityType.Task;
            string desc = $"Task #{task.ID} added: \"{task.Title}\"";

            ActivityLogs.Add(new ActivityLog(activity, desc));
        }

        public static void LogTaskReminderSet(Task task)
        {
            ActivityType activity = ActivityType.Task;
            string desc = $"Task #{task.ID} reminder set: \"{task.Title}\" on {task.Reminder}";

            ActivityLogs.Add(new ActivityLog(activity, desc));
        }

        public static void LogTaskCompleted(Task task)
        {
            ActivityType activity = ActivityType.Task;
            string desc = $"Task #{task.ID} completed: \"{task.Title}\"";

            ActivityLogs.Add(new ActivityLog(activity, desc));
        }

        public static void LogTaskDeleted(Task task)
        {
            ActivityType activity = ActivityType.Task;
            string desc = $"Task #{task.ID} deleted: \"{task.Title}\"";

            ActivityLogs.Add(new ActivityLog(activity, desc));
        }

        public static void LogFavouriteTopic(string topic)
        {
            ActivityType activity = ActivityType.NPL;
            string desc = $"Favourite topic saved: \"{topic}\"";

            ActivityLogs.Add(new ActivityLog(activity, desc));
        }

        public static void LogSentiment(string sentiment)
        {
            ActivityType activity = ActivityType.NPL;
            string desc = $"User sentiment saved: \"{sentiment}\"";

            ActivityLogs.Add(new ActivityLog(activity, desc));
        }

        public static void LogQuizResult(int score, int maxScore)
        {
            ActivityType activity = ActivityType.Quiz;
            string desc = $"Quiz attempted: Scored {score}/{maxScore}";

            ActivityLogs.Add(new ActivityLog(activity, desc));
        }

        public static string Review(int logCount = 5) 
        {
            if (ActivityLogs.Count == 0) 
            {
                return "No user activity logged yet.";
            }

            // ref: https://www.tutorialspoint.com/chash-program-to-display-the-last-three-elements-from-a-list-in-reverse-order
            var logs = ActivityLogs.Reverse<ActivityLog>().Take(logCount);

            string response = "Here's a summary of recent actions:\n\n";

            int activityIndex = 1;

            foreach (ActivityLog activityLog in logs)
            {
                response += $"{activityIndex}. {activityLog.Description}\n";
                activityIndex++;
            }

            return response;
        }
    }
}
