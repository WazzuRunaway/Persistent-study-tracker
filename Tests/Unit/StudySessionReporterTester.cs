using Xunit;
using Study_Session_Package;

namespace Tests.Unit
{
    public class StudySessionReporterTester
    {
        #region Data
        public static Dictionary<int, StudySession> TestDictionary => new Dictionary<int, StudySession>()
        {
            { 1, new StudySession(1,  "agla",                    DateTimeOffset.Parse("2026-12-12 12:00"), 40u, "Vectors"                   )},
            { 2, new StudySession(2,  "mathematical analysis",   DateTimeOffset.Parse("2026-12-10 12:20"), 90u                                 )},
            { 3, new StudySession(3,  "AGLA",                    DateTimeOffset.Parse("2026-12-11 11:00"), 20u, "matrix multiplication"     )},
            { 4, new StudySession(4,  "MathAn",                  DateTimeOffset.Parse("2026-12-12 18:00"), 13u                              )},
            { 5, new StudySession(5,  "c# programming",          DateTimeOffset.Parse("2026-12-13 12:40"), 123u, "iterators"                )},
            { 6, new StudySession(6,  "C# programming",          DateTimeOffset.Parse("2026-12-11 8:00"),  8u, "     "                      )},
            { 7, new StudySession(7,  "agla",                    DateTimeOffset.Parse("2026-12-11 19:35"), 20u, "Vector fields"             )},
            { 8, new StudySession(8,  "agla",                    DateTimeOffset.Parse("2026-12-13 8:00"),  35u, null                        )},
            { 9, new StudySession(9,  "neuroscience",            DateTimeOffset.Parse("2026-12-11 00:00"), 40u, "Intro to human brain"      )},
            { 10, new StudySession(10, "Quantum mechanics",       DateTimeOffset.Parse("2026-12-12 00:00"), 80u, "Superposition definition"  )},
        };

        #endregion

        #region StudySessionReporter tests

        #region Listings
        [Fact]
        public static void StudySessionReporter_ListsAllSessionsCorrectlyForTestDictionary()
        {
            var dictionary = TestDictionary;
            string expected =
                "2. Topic: mathematical analysis, Started at: 2026-12-10 12:20, Duration: 90 minutes" + Environment.NewLine +
                "No additional notes" + Environment.NewLine + Environment.NewLine +
                "9. Topic: neuroscience, Started at: 2026-12-11 00:00, Duration: 40 minutes" + Environment.NewLine +
                "Notes: Intro to human brain" + Environment.NewLine + Environment.NewLine +
                "6. Topic: C# programming, Started at: 2026-12-11 08:00, Duration: 8 minutes" + Environment.NewLine +
                "No additional notes" + Environment.NewLine + Environment.NewLine +
                "3. Topic: AGLA, Started at: 2026-12-11 11:00, Duration: 20 minutes" + Environment.NewLine +
                "Notes: matrix multiplication" + Environment.NewLine + Environment.NewLine +
                "7. Topic: agla, Started at: 2026-12-11 19:35, Duration: 20 minutes" + Environment.NewLine +
                "Notes: Vector fields" + Environment.NewLine + Environment.NewLine +
                "10. Topic: Quantum mechanics, Started at: 2026-12-12 00:00, Duration: 80 minutes" + Environment.NewLine +
                "Notes: Superposition definition" + Environment.NewLine + Environment.NewLine +
                "1. Topic: agla, Started at: 2026-12-12 12:00, Duration: 40 minutes" + Environment.NewLine +
                "Notes: Vectors" + Environment.NewLine + Environment.NewLine +
                "4. Topic: MathAn, Started at: 2026-12-12 18:00, Duration: 13 minutes" + Environment.NewLine +
                "No additional notes" + Environment.NewLine + Environment.NewLine +
                "8. Topic: agla, Started at: 2026-12-13 08:00, Duration: 35 minutes" + Environment.NewLine +
                "No additional notes" + Environment.NewLine + Environment.NewLine +
                "5. Topic: c# programming, Started at: 2026-12-13 12:40, Duration: 123 minutes" + Environment.NewLine +
                "Notes: iterators" + Environment.NewLine
            ;
            string listed = StudySessionReporter.ListSessions(dictionary, (_) => true);
            Assert.Equal(expected, listed);
        }

        [Fact]
        public static void StudySessionReporter_ListsFilteredBySingleTopicSessionsCorrectlyForTestDictionary()
        {
            var dictionary = TestDictionary;

            string expected = "3. Topic: AGLA, Started at: 2026-12-11 11:00, Duration: 20 minutes" + Environment.NewLine +
                "Notes: matrix multiplication" + Environment.NewLine + Environment.NewLine + 
                "7. Topic: agla, Started at: 2026-12-11 19:35, Duration: 20 minutes" + Environment.NewLine +
                "Notes: Vector fields" + Environment.NewLine + Environment.NewLine +
                "1. Topic: agla, Started at: 2026-12-12 12:00, Duration: 40 minutes" + Environment.NewLine +
                "Notes: Vectors" + Environment.NewLine + Environment.NewLine +
                "8. Topic: agla, Started at: 2026-12-13 08:00, Duration: 35 minutes" + Environment.NewLine +
                "No additional notes" + Environment.NewLine
            ;
            string listed = StudySessionReporter.ListFilteredByTopicSessions(dictionary, "agla");
            Assert.Equal(expected, listed);
        }

        [Fact]
        public static void StudySessionReporter_ListsFilteredByMultipleTopicsSessionsCorrectlyForTestDictionary()
        {
            var dictionary = TestDictionary;
            string expected = "2. Topic: mathematical analysis, Started at: 2026-12-10 12:20, Duration: 90 minutes" + Environment.NewLine +
                "No additional notes" + Environment.NewLine + Environment.NewLine +
                "6. Topic: C# programming, Started at: 2026-12-11 08:00, Duration: 8 minutes" + Environment.NewLine +
                "No additional notes" + Environment.NewLine + Environment.NewLine +
                "5. Topic: c# programming, Started at: 2026-12-13 12:40, Duration: 123 minutes" + Environment.NewLine +
                "Notes: iterators" + Environment.NewLine
            ;
            string listed = StudySessionReporter.ListFilteredByTopicSessions(dictionary, "mathematical analysis", "c# programming");
            Assert.Equal(expected, listed);
        }

        [Fact]
        public static void StudySessionReporter_ListsFilteredByDateSessionsCorrectlyForTestDictionary()
        {
            var dictionary = TestDictionary;
            string expected =
                "9. Topic: neuroscience, Started at: 2026-12-11 00:00, Duration: 40 minutes" + Environment.NewLine +
                "Notes: Intro to human brain" + Environment.NewLine + Environment.NewLine +
                "6. Topic: C# programming, Started at: 2026-12-11 08:00, Duration: 8 minutes" + Environment.NewLine +
                "No additional notes" + Environment.NewLine + Environment.NewLine +
                "3. Topic: AGLA, Started at: 2026-12-11 11:00, Duration: 20 minutes" + Environment.NewLine +
                "Notes: matrix multiplication" + Environment.NewLine + Environment.NewLine +
                "7. Topic: agla, Started at: 2026-12-11 19:35, Duration: 20 minutes" + Environment.NewLine +
                "Notes: Vector fields" + Environment.NewLine
            ;
            string listed = StudySessionReporter.ListFilteredByDateSessions(
                dictionary,
                DateTimeOffset.Parse("2026-12-11 00:00"),
                DateTimeOffset.Parse("2026-12-12 00:00"));

            Assert.Equal(expected.Trim(), listed.Trim());
        }

        [Fact]
        public static void StudySessionReporter_ListsEmptyDictionaryCorrectly()
        {
            var dictionary = new Dictionary<int, StudySession>();

            string expected = "No sessions recorded yet.";

            string listed = StudySessionReporter.ListSessions(dictionary, (_) => true);

            Assert.Equal(expected, listed);
        }

        [Fact]
        public static void StudySessionReporter_ListsUnrelatedDateTimeRangeCorrectly()
        {
            var dictionary = TestDictionary;

            string expected = "No sessions recorded yet.";

            string listed = StudySessionReporter.ListFilteredByDateSessions(
                dictionary,
                DateTimeOffset.Parse("2000-12-12 12:00"),
                DateTimeOffset.Parse("2000-12-12 18:00"));

            Assert.Equal(expected, listed);
        }

        [Fact]
        public static void StudySessionReporter_ThrowsForStartMoreThanEndDateRange()
        {
            DateTimeOffset start = DateTimeOffset.Parse("2026-12-12 12:00");
            DateTimeOffset end = DateTimeOffset.Parse("2026-12-11 12:00");

            Assert.Throws<ArgumentException>(
                () => StudySessionReporter.ListFilteredByDateSessions(TestDictionary, start, end)
            );
        }

        #endregion

        #region Summaries
        [Fact]
        public static void StudySessionReporter_ReturnsEmptySummaryForTheEmptyDictionary()
        {
            var dictionary = new Dictionary<int, StudySession>();

            string expected = "No study sessions have been recorded yet." + Environment.NewLine +
                "Total sessions: 0" + Environment.NewLine +
                "Total study minutes: 0" + Environment.NewLine;

            string summary = StudySessionReporter.GetSummaryString(dictionary);

            Assert.Equal(expected, summary);
        }

        [Fact]
        public static void StudySessionReporter_ReturnsValidSummaryForTestDictionary()
        {
            var dictionary = TestDictionary;

            string expected = "Study summary:" + Environment.NewLine +
                "Total sessions: 10" + Environment.NewLine +
                "Total study minutes: 469" + Environment.NewLine +
                "Total duration for each topic:" + Environment.NewLine +
                " - c# programming: 131 minutes" + Environment.NewLine +
                " - agla: 115 minutes" + Environment.NewLine +
                " - mathematical analysis: 90 minutes" + Environment.NewLine +
                " - quantum mechanics: 80 minutes" + Environment.NewLine +
                " - neuroscience: 40 minutes" + Environment.NewLine +
                " - mathan: 13 minutes" + Environment.NewLine;

            string summary = StudySessionReporter.GetSummaryString(dictionary);

            Assert.Equal(expected, summary);
        }

        #endregion

        #endregion

    }
}
