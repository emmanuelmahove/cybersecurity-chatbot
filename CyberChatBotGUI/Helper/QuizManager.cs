using System.Collections.Generic;

namespace CyberChatBotGUI.Helper
{
    enum QuestionType
    {
        ChoiceQuestion,
        BooleanQuestion
    }

    class Question
    {
        public QuestionType Type { get; set; }
        public string Text { get; set; }
        public List<string> Choices { get; set; }
        public int CorrectIndex { get; set; }

        public string CorrectText { get; set; }

        public Question(QuestionType type, string text, List<string> choices, int correctIndex, string correctText)
        {
            Type = type;
            Text = text;
            Choices = choices;
            CorrectIndex = correctIndex;
            CorrectText = correctText;
        }
    }

    class QuizManager
    {
        public bool AttemptingQuiz = false;

        private int score = 0;
        private int round = 0;

        private readonly List<Question> questions = new List<Question>
        {
            new Question(
                QuestionType.ChoiceQuestion, 
                "What is phishing?", 
                new List<string> { "A firewall setting", "A scam where attackers trick you into giving personal info", "A type of website" }, 
                1,
                "Phishing is when a scammer uses a bogus email to convince you to give out personal info such as your passwords."
            ),
            new Question(
                QuestionType.BooleanQuestion,
                "A strong password should contain a mix of letters, numbers, and special characters.",
                new List<string> { "true", "false" },
                0,
                "Using a strong password with a combination of letters, numbers and symbols is recommended."
            ),
            new Question(
                QuestionType.ChoiceQuestion,
                "What is two-factor authentication (2FA)?",
                new List<string> { "Logging in with two passwords", "Using your fingerprint and a PIN", "Adding a second step to verify your identity when logging in" },
                2,
                "Two-factor authentication (2FA) is security method that requires two forms of identification to access resources."
            ),
            new Question(
                QuestionType.BooleanQuestion,
                "Using the same password for multiple accounts reduces your risk if one account is hacked.",
                new List<string> { "true", "false" },
                1,
                "Reusing passwords increases the risk of your other accounts being compromised if one is hacked."
            ),
            new Question(
                QuestionType.ChoiceQuestion,
                "What should you do if a website's address starts with \"http://\" instead of \"https://\"?",
                new List<string> { "Avoid entering sensitive info", "Enter your information as usual" },
                0,
                "When a website address contains \"https\" it means the connection is secure and your information can not be intercepted by a third-party."
            ),
            new Question(
                QuestionType.BooleanQuestion,
                "You should avoid logging into sensitive accounts over public Wi-Fi.",
                new List<string> { "true", "false" },
                0,
                "Public Wi-Fi often lacks privacy and security which hackers take advantage off to steal information."
            ),
            new Question(
                QuestionType.ChoiceQuestion,
                "If you believe your device is infected with malware, what should you do first?",
                new List<string> { "Ignore it and continue using your device", "Run antivirus software", "Unplug the monitor" },
                1,
                "While not full proof, antivirus software assists in detecting and removing most types of malware."
            ),
            new Question(
                QuestionType.BooleanQuestion,
                "You should pay a ransomware attacker to get your files back.",
                new List<string> { "true", "false" },
                1,
                "There is no guarantee that you will get your files back and paying incentivizes an attacker to continue their activities."
            ),
            new Question(
                QuestionType.ChoiceQuestion,
                "Ransomware typically demands payment to:",
                new List<string> { "Install updates", "Unlock your infected files or system", "Improve your PC performance" },
                1, 
                "Ransomware locks or deletes your files in exchange for payment usually in cryptocurrency."
            ),
            new Question(
                QuestionType.BooleanQuestion,
                "You should report suspicious emails and websites to your IT or security team.",
                new List<string> { "true", "false" },
                0,
                "Reporting scams helps prevent the next person from being scammed or hacked."
            ),
        };

        private Question currentQuestion;

        public string StartQuiz()
        {
            AttemptingQuiz = true;
            score = 0;
            round = 0;

            string response = "Quiz started, all the best. First question coming up:\n\n";

            response += GiveQuestion();

            return response;
        }

        private string GiveQuestion()
        {
            currentQuestion = questions[round];

            string response = $"Question {round + 1}: {currentQuestion.Text}";

            if (currentQuestion.Type == QuestionType.ChoiceQuestion) 
            {
                for (int i = 0; i < currentQuestion.Choices.Count; i++)
                {
                    response += $"\n({i + 1}) {currentQuestion.Choices[i]}";
                }
            } 
            else
            {
                response += " (True or False)";
            }

            return response;
        }

        public string CheckAnswer(string query)
        {
            string response = HandleAnswer(query);
            round++;

            if (round < questions.Count)
            {
                response += $"\n\n{GiveQuestion()}";
            } 
            else
            {
                response += $"\n\n{CompleteQuiz()}";
            }

            return response;
        }

        private string HandleAnswer(string query)
        {
            if (currentQuestion == null)
            {
                AttemptingQuiz = false;
                return "Oops, something went wrong. Please restart the quiz.";
            }
            else if (currentQuestion.Type == QuestionType.ChoiceQuestion)
            {
                int correctAnswer = currentQuestion.CorrectIndex + 1;
                string response = currentQuestion.CorrectText;

                if (int.TryParse(query, out int userAnswer))
                {
                    if (userAnswer == correctAnswer)
                    {
                        score++;
                        response = "Correct! " + response;
                    }
                    else
                    {
                        response = "Incorrect. " + response;
                    }

                    return response;
                }

                return $"Invalid choice selected. The answer should have been ({correctAnswer})";
            }
            else
            {
                string correctAnswer = currentQuestion.Choices[currentQuestion.CorrectIndex];
                string response = currentQuestion.CorrectText;

                if (query.ToLower().Equals(correctAnswer))
                {
                    score++;
                    response = "Correct! " + response;
                }
                else
                {
                    response = "Incorrect. " + response;
                }

                return response;
            }
        }

        private string CompleteQuiz()
        {
            AttemptingQuiz = false;
            LogManager.LogQuizResult(score, questions.Count);

            string response = $"\n\nQuiz completed, you got {score}/{questions.Count}. ";

            if (score <= (double)(questions.Count / 2)) 
            {
                response += "Keep learning to stay safe online!";
            } 
            else
            {
                response += "Great job! You're a cybersecurity pro!";
            }

            return response;
        }
    }
}
