using System;
using System.Collections.Generic;
using System.Text;

namespace Study_Session_Package
{
    public static class StudySessionReporter
    {
        public static string ListSessions(Dictionary<int, StudySession> sessions, Predicate<StudySession> filter)
        {
            var result = (from session in sessions.Values
                         where filter(session)
                         orderby session.StartedAt, session.ID
                         select session.ToString()).ToList();
            
            if(result.Count == 0)
                return "No sessions recorded yet.";

            return string.Join(Environment.NewLine, result);
        }

        public static string ListFilteredByTopicSessions(Dictionary<int, StudySession> sessions, params string[] topics)
        {
            Predicate<StudySession> filter = (session) => topics.Length == 0 || topics.Contains(session.Topic, StringComparer.OrdinalIgnoreCase);

            return ListSessions(sessions, filter);
        }

        public static string ListFilteredByDateSessions(Dictionary<int, StudySession> sessions, DateTimeOffset? startDate = null, DateTimeOffset? endDate = null)
        {
            if (startDate is not null && endDate is not null && startDate >= endDate)
                throw new ArgumentException("The start date cannot be later than the end date!");

            Predicate<StudySession> filter = (session) =>
            {
                bool isAfterStart = startDate is null || session.StartedAt >= startDate;
                bool isBeforeEnd = endDate is null || session.StartedAt < endDate;
                return isAfterStart && isBeforeEnd;
            };

            return ListSessions(sessions, filter);
        }

        public static string GetSummaryString(Dictionary<int, StudySession> sessions)
        {
            if (sessions.Count == 0)
                return "No study sessions have been recorded yet." + Environment.NewLine +
                    "Total sessions: 0" + Environment.NewLine +
                    "Total study minutes: 0" + Environment.NewLine;

            StringBuilder summary = new StringBuilder(capacity: 200);

            summary.Append("Study summary:" + Environment.NewLine);
            summary.Append($"Total sessions: {sessions.Count}" + Environment.NewLine);
            summary.Append($"Total study minutes: {sessions.Values.Sum(session => session.DurationMinutes)}" + Environment.NewLine);
            summary.Append("Total duration for each topic:" + Environment.NewLine);

            var topicGroups = sessions.Values
                .GroupBy(session => session.Topic, StringComparer.OrdinalIgnoreCase)
                .Select(group => new { Topic = group.Key.ToLowerInvariant(), TotalDuration = group.Sum(session => session.DurationMinutes) })
                .OrderByDescending(group => group.TotalDuration)
                .ThenBy(group => group.Topic, StringComparer.OrdinalIgnoreCase);

            foreach(var group in topicGroups)
            {
                summary.Append($" - {group.Topic}: {group.TotalDuration} minutes" + Environment.NewLine);
            }

            return summary.ToString();
        }
    }
}
