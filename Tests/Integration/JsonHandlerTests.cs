using Study_Session_Package;
using System;
using System.Collections.Generic;
using System.Text.Json;
using Xunit;

namespace Tests.Integration
{
    public class JsonHandlerTests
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

        #region Tests

        #region Combined tests

        [Fact]
        public static void JsonHandler_SaveToAndReadFrom_WorksCorrectly()
        {
            var dir = Directory.CreateDirectory("TestData");

            string testPath = Path.Combine(dir.FullName, "TestData");

            Json_Handler.JsonHandler.SaveTo(testPath, TestDictionary);

            var readDictionary = Json_Handler.JsonHandler.ReadFrom(testPath, out int corruptedEntries);

            Assert.Equal(TestDictionary.Count, readDictionary.Count);
            Assert.Equal(0, corruptedEntries);

            foreach (var key in TestDictionary.Keys)
            {
                Assert.True(readDictionary.ContainsKey(key));
                Assert.Equal(TestDictionary[key], readDictionary[key]);
            }

            Directory.Delete(dir.FullName, recursive: true);
        }

        #endregion

        #region ReadFrom tests

        [Fact]
        public static void JsonHandler_ReadFrom_ThrowsOnCorruptedJson()
        {
            var dir = Directory.CreateDirectory("TestData");
            string testPath = Path.Combine(dir.FullName, "TestData");

            File.WriteAllText(testPath, "This is not a valid JSON!");

            Assert.Throws<JsonException>(() => Json_Handler.JsonHandler.ReadFrom(testPath, out int corruptedEntries));
            
            Directory.Delete(dir.FullName, recursive: true);
        }

        [Fact]
        public static void JsonHandler_ReadFrom_HandlesCorruptedEntries()
        {
            var dir = Directory.CreateDirectory("TestData");
            string testPath = Path.Combine(dir.FullName, "TestData");

            var corruptedDictionary = new Dictionary<int, StudySession>(TestDictionary);

            corruptedDictionary[1] = new StudySession(
                id: 2,
                topic: "agla",
                startedAt: new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero),
                durationMinutes: 40u,
                notes: "Vectors"
            );

            corruptedDictionary[2] = new StudySession(
                id: 3,
                topic: "mathematical analysis",
                startedAt: new DateTimeOffset(2026, 12, 10, 12, 20, 0, TimeSpan.Zero),
                durationMinutes: 90u,
                notes: ""
            );

            Json_Handler.JsonHandler.SaveTo(testPath, corruptedDictionary);
            var readDictionary = Json_Handler.JsonHandler.ReadFrom(testPath, out int corruptedEntries);

            Assert.Equal(TestDictionary.Count - 2, readDictionary.Count);
            Assert.Equal(2, corruptedEntries);

            foreach (var key in TestDictionary.Keys)
            {
                if (key == 1 || key == 2) continue;
                Assert.True(readDictionary.ContainsKey(key));
                Assert.Equal(TestDictionary[key], readDictionary[key]);
            }
            Directory.Delete(dir.FullName, recursive: true);
        }

        #endregion

        #region SaveTo tests

        [Fact]
        public static void JsonHandler_SaveTo_OverwritesExistingFile()
        {
            var dir = Directory.CreateDirectory("TestData");
            string testPath = Path.Combine(dir.FullName, "TestData");
            Json_Handler.JsonHandler.SaveTo(testPath, TestDictionary);

            var modifiedDictionary = new Dictionary<int, StudySession>(TestDictionary);

            modifiedDictionary.Add(
                12, new StudySession(
                    id: 12, 
                    topic: "New topic", 
                    startedAt: new DateTimeOffset(2026, 12, 12, 14, 0, 0, TimeSpan.Zero), 
                    durationMinutes: 50u, 
                    notes: "New notes"
                )
            );
            modifiedDictionary[1] = new StudySession(
                id: 1, 
                topic: "Modified Topic", 
                startedAt: new DateTimeOffset(2026, 12, 12, 12, 0, 0, TimeSpan.Zero), 
                durationMinutes: 40u, 
                notes: "Vectors"
            );

            Json_Handler.JsonHandler.SaveTo(testPath, modifiedDictionary);

            var readDictionary = Json_Handler.JsonHandler.ReadFrom(testPath, out int corruptedEntries);

            Assert.Equal(modifiedDictionary.Count, readDictionary.Count);
            Assert.Equal(0, corruptedEntries);
            foreach (var key in modifiedDictionary.Keys)
            {
                Assert.True(readDictionary.ContainsKey(key));
                Assert.Equal(modifiedDictionary[key], readDictionary[key]);
            }
            Directory.Delete(dir.FullName, recursive: true);
        }

        [Fact]
        public static void JsonHandler_SaveTo_ThrowsOnInvalidPath()
        {
            var invalidPath = Path.Combine("TestData", "NonExistentDirectory", "TestData");
            Assert.Throws<DirectoryNotFoundException>(() => Json_Handler.JsonHandler.SaveTo(invalidPath, TestDictionary));
        }   

        #endregion

        #endregion
    
    }
}
