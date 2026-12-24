using Study_Session_Package;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace Tests.Unit
{
    public class StudySessionTests
    {
        #region Data
        public static DateTimeOffset StandardDateTime => new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);

        public static TheoryData<int, string, DateTimeOffset, uint, string?> ValidSessionCases() => new TheoryData<int, string, DateTimeOffset, uint, string?>
        {
            // Ordinary session test
            (1, "Test", StandardDateTime, 10u, "Test session"),

            // Topic name trimming test
            (1, "   Test      ", StandardDateTime, 10u, "Test session"),

            // 24 hours duration test
            (1, "Test", StandardDateTime, 1440u, "Test session"),

            // Null notes test
            (1, "Test", StandardDateTime, 10u, null),

            // Whitespace notes test
            (1, "Test", StandardDateTime, 10u, "    "),

            // One-minute duration test
            (1, "Test", StandardDateTime, 1u, "    "),
        };

        public static TheoryData<int, string?, DateTimeOffset, uint, string> InvalidSessionCases() => new TheoryData<int, string?, DateTimeOffset, uint, string>
        {
            // Negative ID test
            (-1, "Test", StandardDateTime, 10u, "Test session"),

            // Zero ID test
            (0, "Test", StandardDateTime, 10u, "Test session"),

            // Null topic name test
            (1, null, StandardDateTime, 10u, "Test session"),

            // Empty topic name test
            (1, "", StandardDateTime, 10u, "Test session"),

            // Whitespace topic name test
            (1, "    ", StandardDateTime, 10u, "Test session"),

            // Zero duration test
            (1, "Test", StandardDateTime, 0u, "Test session"),

            // Over 24 hours duration test
            (1, "Test", StandardDateTime, 1441u, "Test session")
        };

        #endregion

        #region Tests

        [Theory]
        [MemberData(nameof(ValidSessionCases))]
        public static void StudySession_Constructor_AcceptsValidInputs
            (int id, string topic, DateTimeOffset startedAt, uint duration, string? notes)
        {

            var testSession = new StudySession(id, topic, startedAt, duration, notes);

            Assert.Equal(id, testSession.ID);
            Assert.Equal(topic.Trim(), testSession.Topic);
            Assert.Equal(startedAt, testSession.StartedAt);
            Assert.Equal(duration, testSession.DurationMinutes);
            Assert.Equal(string.IsNullOrWhiteSpace(notes) ? "" : notes, testSession.Notes);
        }

        [Fact]
        public static void StudySession_Constructor_WorksWithoutNotes()
        {
            int id = 1;
            string topic = "Test";
            DateTimeOffset startedAt = StandardDateTime;
            uint duration = 10u;

            var testSession = new StudySession(id, topic, startedAt, duration);

            Assert.Equal(id, testSession.ID);
            Assert.Equal(topic, testSession.Topic);
            Assert.Equal(startedAt, testSession.StartedAt);
            Assert.Equal(duration, testSession.DurationMinutes);
            Assert.Equal("", testSession.Notes);
        }

        [Theory]
        [MemberData(nameof(InvalidSessionCases))]
        public static void StudySession_Constructor_ThrowsOnRestrictedInput
            (int id, string? topic, DateTimeOffset startedAt, uint duration, string notes)
        {
            Assert.Throws<ArgumentException>(() => new StudySession(id, topic!, startedAt, duration, notes));
        }

        #endregion

    }
}
