using System;
using System.Collections.Generic;
using System.Text;
using Study_Session_Package;

namespace Persistent_Study_Tracker
{
    internal static class MenuDisplayer
    {
        public static void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("Persistent Study Tracker");
            Console.WriteLine("------------------------");
            Console.WriteLine("1. Record a new study session");
            Console.WriteLine("2. View all study sessions");
            Console.WriteLine("3. View study sessions summary");
            Console.WriteLine("4. Edit a study session");
            Console.WriteLine("5. Delete a study session");
            Console.WriteLine("6. Exit");
            Console.WriteLine();
        }

        public static void DisplayEditMenu()
        {
            Console.Clear();
            Console.WriteLine("Edit Study Session");
            Console.WriteLine("------------------");
            Console.WriteLine("1. Edit topic");
            Console.WriteLine("2. Edit start time");
            Console.WriteLine("3. Edit duration");
            Console.WriteLine("4. Edit notes");
            Console.WriteLine("5. Return to main menu");
            Console.WriteLine();
        }

        public static void DisplayFilteringOptions()
        {
            Console.WriteLine("Choose filtering option:");
            Console.WriteLine("1. No Filters");
            Console.WriteLine("2. By topic");
            Console.WriteLine("3. By date range");
        }

        public static List<string> DisplayTopics(Dictionary<int, StudySession> sessions)
        {
            Console.Clear();

            HashSet<string> topics = new(StringComparer.OrdinalIgnoreCase);
            foreach(var session in sessions.Values)
                topics.Add(session.Topic);

            Console.WriteLine("Available topics:");
            
            var sortedTopics = topics.OrderBy(topic => topic, StringComparer.OrdinalIgnoreCase).Select(topic => topic.ToLowerInvariant()).ToList();

            for(int i = 0; i < sortedTopics.Count; i++)
                Console.WriteLine($"{i + 1}. {sortedTopics[i]}");

            Console.WriteLine();

            return sortedTopics;
        }
    }
}
