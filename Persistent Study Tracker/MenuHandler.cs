using Study_Session_Package;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistent_Study_Tracker
{
    public class MenuHandler
    {
        private StudySessionManager _manager;

        public MenuHandler(string path)
        {
            _manager = new StudySessionManager(path);
        }

        public void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                MenuDisplayer.DisplayMainMenu();
                int option = GetNumberInRange();

                switch (option)
                {
                    case 1:
                        RecordNewSession();
                        break;

                    case 2:
                        ViewSessions();
                        break;
                    case 3:
                        ViewSessionsSummary();
                        break;

                    case 4:
                        EditSession();
                        break;

                    case 5:
                        DeleteSession();
                        break;

                    case 6:
                        ExitApp();
                        return;
                }
            }
        }

        private void RecordNewSession()
        {
            Console.Clear();

            string topic;
            DateTimeOffset startTime;
            uint duration;
            string notes;


            Console.WriteLine("New session record: ");

            topic = ReadTopic();
            startTime = ReadDateTime();
            duration = ReadSessionDuration();
            notes = ReadSessionNotes();

            try {
                _manager.RecordNewSession(topic, startTime, duration, notes);
                Console.WriteLine("New session was successfully recorded!");
            } 
            catch (Exception e)
            {
                Console.WriteLine("Error occured while saving the session!" + Environment.NewLine + 
                    e.Message);
            }

            MainMenuReturnRequest();
        }

        public void ViewSessions()
        {
            Console.Clear();

            MenuDisplayer.DisplayFilteringOptions();

            int option = GetNumberInRange(max: 3);

            string result;

            if (option == 1)
                result = GetAllSessions();
            else if (option == 2)
                result = GetSessionsFilteredByTopic();
            else
                result = GetSessionsFilteredByDate();

            Console.Clear();

            Console.WriteLine(result);

            MainMenuReturnRequest();
        }

        private string GetAllSessions()
        {
            return StudySessionReporter.ListSessions(_manager.GetSessionsDictionaryCopy(), session => true);
        }

        private string GetSessionsFilteredByTopic()
        {
            var filters = MenuDisplayer.DisplayTopics(_manager.GetSessionsDictionaryCopy());

            Console.Write("Enter desired filters ids separated with whitespace. Empty or invalid input will display all the topics: ");
            string input = Console.ReadLine() ?? string.Empty;

            var filterIds = input.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(idStr => int.TryParse(idStr, out int id) ? id : -1)
                .Where(id => id > 0 && id <= filters.Count)
                .ToList();

            var selectedTopics = filterIds.Select(id => filters[id - 1]).ToList();

            string result = StudySessionReporter.ListFilteredByTopicSessions(_manager.GetSessionsDictionaryCopy(), selectedTopics.ToArray());

            return result;
        }

        private string GetSessionsFilteredByDate()
        {
            DateTimeOffset start = ReadDateTime(message: "Enter filter start date and time (yyyy-MM-dd HH:mm): ");
            DateTimeOffset end = ReadDateTime(message: "Enter filter end date and time (yyyy-MM-dd HH:mm): ");

            while (start >= end)
            {
                Console.WriteLine("Filter start should be strictly less than the end. Try again.");
                start = ReadDateTime(message: "Enter filter start date and time (yyyy-MM-dd HH:mm): ");
                end = ReadDateTime(message: "Enter filter end date and time (yyyy-MM-dd HH:mm): ");
            }

            string result = StudySessionReporter.ListFilteredByDateSessions(_manager.GetSessionsDictionaryCopy(), start, end);
            return result;
        }

        public void ViewSessionsSummary()
        {
            Console.Clear();

            string result = StudySessionReporter.GetSummaryString(_manager.GetSessionsDictionaryCopy());

            Console.WriteLine(result);
            Console.WriteLine();

            MainMenuReturnRequest();
        }

        public void EditSession()
        {
            Console.Clear();

            StudySession? session = ChooseSession();

            if (session is null)
                return;

            Console.Clear();
            Console.WriteLine(session);
            MenuDisplayer.DisplayEditMenu();

            int option = GetNumberInRange(max: 5);

            if (option == 5)
            {
                return;
            }

            session = PerformChange(session, option);

            try
            {
                _manager.ReplaceExistingSession(session);
                Console.WriteLine($"Session {session.ID} was edited successfully!");
            } 
            catch (Exception e)
            {
                Console.WriteLine("Error occured while editing session!" + Environment.NewLine + 
                    e.Message);
            }

            MainMenuReturnRequest();
        }
        public void DeleteSession()
        {
            Console.Clear();

            StudySession? session = ChooseSession();

            if (session is null)
                return;

            try
            {
                _manager.DeleteExistingSession(session.ID);
                Console.WriteLine($"The session {session.ID} was deleted!");
            }
            catch (Exception e)
            {
                Console.WriteLine("Excpetion occured during session deletion!" + Environment.NewLine +
                    e.Message);
            }
            MainMenuReturnRequest();
        }   

        private StudySession? ChooseSession()
        {
            int id;
            StudySession? session = null;

            Console.WriteLine(GetAllSessions());

            Console.WriteLine();
            Console.Write("Enter ID of the session you would like to change or 0 to return to the Main Menu: ");
            string input = Console.ReadLine() ?? string.Empty;
            while (!int.TryParse(input, out id) || (id != 0 && !_manager.TryGetSingleSession(id, out session)))
            {
                Console.Write("Invalid input. Please enter a valid session ID or 0 to return to the Main Menu: ");
                input = Console.ReadLine() ?? string.Empty;
            }

            if (id == 0 || session is null)
                return null;

            return session;
        }

        public void ExitApp()
        {
            Console.WriteLine("Exiting the application...");
        }

        private StudySession PerformChange(StudySession session, int option) => option switch
        {
            1 => session with { Topic = ReadTopic() },
            2 => session with { StartedAt = ReadDateTime() },
            3 => session with { DurationMinutes = ReadSessionDuration() },
            4 => session with { Notes = ReadSessionNotes() },
            _ => session
        };

        private string ReadTopic()
        {
            Console.Write("Enter new session topic: ");
            string topic = Console.ReadLine() ?? string.Empty;
            while (string.IsNullOrWhiteSpace(topic))
            {
                Console.Write("Topic cannot be empty. Please enter a valid topic: ");
                topic = Console.ReadLine() ?? string.Empty;
            }

            return topic;
        }

        private DateTimeOffset ReadDateTime(
            string message = "Enter session start time (yyyy-MM-dd HH:mm): ", 
            string errMessage = "Invalid date format. Please enter a valid date (yyyy-MM-dd HH:mm): ")
        {
            DateTimeOffset startTime;
            Console.Write(message);
            string dateInput = Console.ReadLine() ?? string.Empty;
            while (!DateTimeOffset.TryParseExact(dateInput, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out startTime))
            {
                Console.Write(errMessage);
                dateInput = Console.ReadLine() ?? string.Empty;
            }

            return startTime;
        }

        private uint ReadSessionDuration()
        {
            uint duration;
            Console.Write("Enter session duration in minutes: ");
            string durationInput = Console.ReadLine() ?? string.Empty;
            while (!uint.TryParse(durationInput, out duration) || duration == 0 || duration > 1440)
            {
                Console.Write("Invalid duration. Please enter a valid duration in minutes (1-1440): ");
                durationInput = Console.ReadLine() ?? string.Empty;
            }

            return duration;
        }

        private string ReadSessionNotes()
        {
            Console.Write("Enter any notes for the session (optional): ");
            string notes = Console.ReadLine() ?? string.Empty;
            return notes;
        }


        private static void MainMenuReturnRequest()
        {
            Console.WriteLine("Press any key to return to the Main Menu...");
            Console.ReadKey();
        }

        private static int GetNumberInRange(int min = 1, int max = 6)
        {
            while(true)
            {
                Console.Write($"Enter a number between {min} and {max}: ");
                string input = Console.ReadLine() ?? string.Empty;
                if (int.TryParse(input, out int result) && result >= min && result <= max)
                    return result;
                Console.WriteLine("Invalid input. Please try again.");
            }
        }
    }
}
