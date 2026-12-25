using Study_Session_Package;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Tests.Integration
{
    public class StudySessionManagerTests
    {
        #region Data

        public static string JsonTestData =>
            """
                {
                    "1": {
                        "ID": 1,
                        "Topic": "Test Topic",
                        "StartedAt": "2023-01-01T00:00:00+00:00",
                        "DurationMinutes": 60,
                        "Notes": "Test notes"
                    },
                    "2": {
                        "ID": 2,
                        "Topic": "Another Topic",
                        "StartedAt": "2023-01-02T00:00:00+00:00",
                        "DurationMinutes": 30,
                        "Notes": ""
                    }
                }
                """;

        #endregion

        #region Tests

        #region Initialization tests
        [Fact]
        public static void StudySessionManager_Constructor_LoadsPreviousSession()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "test.json");

            File.WriteAllText(path, JsonTestData);

            var manager = new StudySessionManager(path);

            var managerData = manager.GetSessionsDictionaryCopy();

            StudySession[] expectedSessions = new StudySession[]
            {
                new StudySession(1, "Test Topic", new DateTimeOffset(2023, 1, 1, 0, 0, 0, TimeSpan.Zero), 60u, "Test notes"),
                new StudySession(2, "Another Topic", new DateTimeOffset(2023, 1, 2, 0, 0, 0, TimeSpan.Zero), 30u, ""),
            };

            Assert.Equal(2, managerData.Count);
            Assert.Equal(expectedSessions[0], managerData[1]);
            Assert.Equal(expectedSessions[1], managerData[2]);
        }

        [Fact]
        public static void StudySessionManager_Constructor_InitializesNonExistentPath()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "non-existent.json");

            StudySessionManager manager = new StudySessionManager(path);

            var managerData = manager.GetSessionsDictionaryCopy();

            Assert.Empty(managerData);
        }

        [Fact]
        public static void StudySessionManager_Constructor_ThrowsOnCorruptedJson()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "broken.json");

            File.WriteAllText(path, "This json is malformed!");

            Assert.Throws<JsonException>(() => new StudySessionManager(path));

        }

        #endregion

        #region Operations tests

        [Fact]
        public static void StudySessionManager_RecordsAndPersistsSession()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "test.json");

            File.WriteAllText(path, JsonTestData);

            var manager = new StudySessionManager(path);

            manager.RecordNewSession(
                topic: "Recorded session",
                startedAt: new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero),
                durationMinutes: 60u,
                notes: "test");

            var managerData = manager.GetSessionsDictionaryCopy();
            StudySession expectedNewSession = new StudySession(
                id: 3,
                topic: "Recorded session",
                startedAt: new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero),
                durationMinutes: 60u,
                notes: "test"); 

            Assert.Equal(3, managerData.Count);
            Assert.Equal(expectedNewSession, managerData[3]);

            string expectedJson =
                """
                {
                    "1": {
                        "ID": 1,
                        "Topic": "Test Topic",
                        "StartedAt": "2023-01-01T00:00:00+00:00",
                        "DurationMinutes": 60,
                        "Notes": "Test notes"
                    },
                    "2": {
                        "ID": 2,
                        "Topic": "Another Topic",
                        "StartedAt": "2023-01-02T00:00:00+00:00",
                        "DurationMinutes": 30,
                        "Notes": ""
                    },
                    "3": {
                        "ID": 3,
                        "Topic": "Recorded session",
                        "StartedAt": "2026-12-12T12:00:00+00:00",
                        "DurationMinutes": 60,
                        "Notes": "test"
                    }
                }
                """;

            string actualJson = File.ReadAllText(path);

            Assert.Equal(expectedJson, actualJson, ignoreAllWhiteSpace: true);
        }

        [Fact]
        public static void StudySessionManager_EditsAndPersistsSession()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "test.json");

            File.WriteAllText(path, JsonTestData);

            var manager = new StudySessionManager(path);

            StudySession editedFirstSession = new StudySession(
                id: 1, 
                topic: "Edited Topic",
                startedAt: new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero),
                durationMinutes: 25u
                );

            manager.ReplaceExistingSession(editedFirstSession);

            var managerData = manager.GetSessionsDictionaryCopy();

            Assert.Equal(2, managerData.Count);
            Assert.Equal(editedFirstSession, managerData[1]);

            string expectedJson = 
                """
                {
                    "1": {
                        "ID": 1,
                        "Topic": "Edited Topic",
                        "StartedAt": "2026-12-12T12:00:00+00:00",
                        "DurationMinutes": 25,
                        "Notes": ""
                    },
                    "2": {
                        "ID": 2,
                        "Topic": "Another Topic",
                        "StartedAt": "2023-01-02T00:00:00+00:00",
                        "DurationMinutes": 30,
                        "Notes": ""
                    }
                }
                """;

            string actualJson = File.ReadAllText(path);

            Assert.Equal(expectedJson, actualJson, ignoreAllWhiteSpace: true);
        }

        [Fact]
        public static void StudySessionManager_DeletesAndPersistsSession()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "test.json");

            File.WriteAllText(path, JsonTestData);

            var manager = new StudySessionManager(path);

            manager.DeleteExistingSession(1);

            var managerData = manager.GetSessionsDictionaryCopy();

            Assert.Equal(1, managerData.Count);

            string expectedJson =
                """
                {
                    "2": {
                        "ID": 2,
                        "Topic": "Another Topic",
                        "StartedAt": "2023-01-02T00:00:00+00:00",
                        "DurationMinutes": 30,
                        "Notes": ""
                    }
                }
                """;

            string actualJson = File.ReadAllText(path);

            Assert.Equal(expectedJson, actualJson, ignoreAllWhiteSpace: true);
        }

        #endregion

        #region Invalid IDs tests

        [Fact]
        public static void StudySessionManager_ThrowsOnInvalidIDGetAttempt()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "test.json");

            File.WriteAllText(path, JsonTestData);

            var manager = new StudySessionManager(path);

            Assert.Throws<ArgumentException>(() => manager.GetSingleSession(5));
        }

        [Fact]
        public static void StudySessionManager_ThrowsOnTryingToReplaceNonExistentStudySession()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "test.json");

            File.WriteAllText(path, JsonTestData);

            var manager = new StudySessionManager(path);

            StudySession toInsert = new StudySession(
                id: 3,
                topic: "Test topic",
                startedAt: new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero),
                durationMinutes: 20u
                );

            Assert.Throws<ArgumentException>(() => manager.ReplaceExistingSession(toInsert));
        }

        [Fact]
        public static void StudySessionManager_ThrowsOnAttemptToDeleteSessionByNonexistentID()
        {
            using var dir = new TemporaryDirectory();

            string path = Path.Combine(dir.FullPath, "test.json");

            File.WriteAllText(path, JsonTestData);

            var manager = new StudySessionManager(path);

            Assert.Throws<ArgumentException>(() => manager.DeleteExistingSession(5));
        }

        #endregion

        #region Saving reliability tests

        [Fact]
        public static void StudySessionManager_DoesNotDeleteJsonContentsOnUnsuccessfulSave()
        {
            using var dir = new TemporaryDirectory();

            string storage = Path.Combine(dir.FullPath, "Storage");
            Directory.CreateDirectory(storage);

            string path = Path.Combine(storage, "test.json");
            File.WriteAllText(path, JsonTestData);

            var manager = new StudySessionManager(path);

            var previousState = manager.GetSessionsDictionaryCopy();

            // Make the original storage path unavailable.
            Directory.Move(storage, Path.Combine(dir.FullPath, "Backup"));

            Assert.Throws<DirectoryNotFoundException>(
                () => manager.RecordNewSession(
                    topic: "New topic",
                    startedAt: new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero),
                    durationMinutes: 60u
                    )
                );

            var managerData = manager.GetSessionsDictionaryCopy();

            StudySession[] expectedSessions = new StudySession[]
            {
                new StudySession(1, "Test Topic", new DateTimeOffset(2023, 1, 1, 0, 0, 0, TimeSpan.Zero), 60u, "Test notes"),
                new StudySession(2, "Another Topic", new DateTimeOffset(2023, 1, 2, 0, 0, 0, TimeSpan.Zero), 30u, ""),
            };

            Assert.Equal(2, managerData.Count);
            Assert.Equal(expectedSessions[0], managerData[1]);
            Assert.Equal(expectedSessions[1], managerData[2]);
            Assert.False(manager.TryGetSingleSession(3, out StudySession result));

            string newPath = Path.Combine(dir.FullPath, "Backup", "test.json");

            Assert.Equal(JsonTestData, File.ReadAllText(newPath));
        }

        #endregion

        #endregion

    }
}
