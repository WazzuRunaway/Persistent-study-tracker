using Study_Session_Package;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Json_Handler
{
    internal class JsonHandler
    {
        public static Dictionary<int, StudySession> ReadFrom(string path, out int corruptedEntries)
        {
            Dictionary<int, StudySession> result = new Dictionary<int, StudySession>();

            using (StreamReader document = new StreamReader(path))
            {
                result = JsonSerializer.Deserialize<Dictionary<int, StudySession>>(document.ReadToEnd())
                    ?? throw new NullReferenceException("Json deserialization returned null!");
            }

            List<int> toDelete = new List<int>();

            foreach (var entry in result)
            {
                if (entry.Key != entry.Value.ID)
                    toDelete.Add(entry.Key);
            }

            foreach(int id in toDelete)
                result.Remove(id);

            corruptedEntries = toDelete.Count;

            return result;
        }

        public static void SaveTo(string path, Dictionary<int, StudySession> studySessions)
        {
            string rollback = File.ReadAllText(path);

            try
            {
                string toSave = JsonSerializer.Serialize<Dictionary<int, StudySession>>(studySessions);
                File.WriteAllText(path, toSave);
            }
            catch
            {
                File.WriteAllText(path, rollback);
                throw;
            }
        }
    }
}
