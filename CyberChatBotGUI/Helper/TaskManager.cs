using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CyberChatBotGUI.Helper
{
    class Task
    {
        public int ID { get; set; }
        public bool Completed { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime Reminder {  get; set; }

        public bool ReminderSet { get; set; }

        public Task(int id, string title, string description = "")
        {
            ID = id;
            Title = title;
            Description = description;
        }

        public override string ToString()
        {
            /*
             * Sample output:
             * 
             * ===============
             * Task #1 Completed - Enable 2FA
             * > Should enable for both Google and Apple accounts.
             * Reminder: Fri, 27 Jun @ 9:00 AM
             * 
             */

            // ref: https://stackoverflow.com/a/24728080
            string reminderDate = $"{Reminder:ddd, d MMM @ hh:mm tt}";

            string output = $"===============\n";

            output += $"Task #{ID} {(Completed ? "Completed" : "Pending")} - {Title}\n";
            output += string.IsNullOrEmpty(Description) ? "> No Description\n" : $"> {Description}\n";
            output += ReminderSet ? $"Reminder: {reminderDate}\n" : "Reminder: None\n";

            return output;
        }
    }

    class TaskManager
    {
        private int prevTaskID = 1;
        private readonly List<Task> Tasks = new List<Task>();

        private string[] ExtractInformation(string query)
        {
            List<string> information = new List<string>();

            // ref: https://stackoverflow.com/a/13024094
            foreach (Match match in Regex.Matches(query, "\"([^\"]*)\""))
            {
                information.Add(match.Value.Trim('"'));
            }

            return information.ToArray();
        }

        private int FindTaskIndex(string id)
        {
            if (int.TryParse(id, out int lookupID))
            {
                for (int i = 0; i < Tasks.Count; i++)
                {
                    if (Tasks[i].ID == lookupID)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        public string AddTask(string query)
        {
            string[] info = ExtractInformation(query);

            if (info.Length == 0)
            {
                return "Failed to add task, please make sure to use the format:\n\nAdd task \"Title...\" with description \"Description...\"";
            }

            int taskID = prevTaskID++;

            Task newTask = new Task(taskID, info[0]);

            string taskTitle = $"\"{newTask.Title}\"";

            if (info.Length == 2) 
            { 
                newTask.Description = info[1];
                taskTitle += $" with description \"{newTask.Description}\"";
            }

            Tasks.Add(newTask);
            LogManager.LogTaskAdded(newTask);

            return $"Task #{newTask.ID} {taskTitle} added. Use the following command to set a reminder:\n\nRemind me about task \"{newTask.ID}\" on \"YYYY-MM-DD HH:mm\"";
        }

        public string SetTaskReminder(string query) 
        {
            string[] info = ExtractInformation(query);

            if (info.Length < 2)
            {
                return "Failed to set reminder for task, please make sure to use the format:\n\nRemind me about task \"task number\" on \"YYYY-MM-DD HH:mm\"";
            }

            int taskIndex = FindTaskIndex(info[0]);

            if (taskIndex == -1)
            {
                return $"Failed to find task number #{info[0]}";
            }
            else
            {
                if (DateTime.TryParse(info[1], out DateTime reminderDate))
                {
                    Tasks[taskIndex].Reminder = reminderDate;
                    Tasks[taskIndex].ReminderSet = true;

                    LogManager.LogTaskReminderSet(Tasks[taskIndex]);

                    return $"Set reminder for task #{info[0]} \"{Tasks[taskIndex].Title}\" on the {info[1]}";
                }
                else
                {
                    return "Invalid date format for reminder, please ensure to use YYYY-MM-DD HH:mm, e.g. 2025-06-27 15:30";
                }
            }
        }

        public string ViewTasks()
        {
            if (Tasks.Count == 0)
            {
                return "You have not asked me to keep track on any tasks yet. Use the following command to add a task:\n\nAdd task \"Title...\" with description \"Description...\"";
            }

            string response = "Here are all the tasks you have asked me to keep track of:\n\n";

            foreach (Task task in Tasks)
            {
                response += task.ToString();
            }

            return response;
        }

        public string CheckReminders()
        {
            if (Tasks.Count == 0)
            {
                return "";
            }

            bool tasksDue = false;
            string response = "\n\nOn another note, here are uncompleted tasks that are due:\n\n";

            DateTime timeNow = DateTime.Now;

            foreach (Task task in Tasks)
            {
                if (!task.Completed && task.ReminderSet && task.Reminder <= timeNow)
                {
                    tasksDue = true;
                    response += task.ToString();
                }
            }

            if (tasksDue) return response;

            return "";
        }

        public string CompleteTask(string query) 
        {
            string[] info = ExtractInformation(query);

            if (info.Length == 0)
            {
                return "Failed to mark task as completed, please make sure to use the format:\n\nComplete task \"task number\"";
            }

            int taskIndex = FindTaskIndex(info[0]);

            if (taskIndex == -1) 
            {
                return $"Failed to find task number #{info[0]}";
            } 
            else
            {
                Tasks[taskIndex].Completed = true;

                LogManager.LogTaskCompleted(Tasks[taskIndex]);
            }

            return $"Marked task #{info[0]} \"{Tasks[taskIndex].Title}\" as completed.";
        }

        public string DeleteTask(string query) 
        {
            string[] info = ExtractInformation(query);

            if (info.Length == 0)
            {
                return "Failed to delete task, please make sure to use the format:\n\nDelete task \"task number\"";
            }

            int taskIndex = FindTaskIndex(info[0]);

            if (taskIndex == -1)
            {
                return $"Failed to find task number #{info[0]}";
            }
            else
            {
                Task deletedTask = Tasks[taskIndex];
                Tasks.RemoveAt(taskIndex);

                LogManager.LogTaskDeleted(deletedTask);

                return $"Deleted task #{info[0]} \"{deletedTask.Title}\".";
            }
        }
    }
}
