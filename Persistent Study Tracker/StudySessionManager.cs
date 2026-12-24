using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Json_Handler;

namespace Study_Session_Package
{
    internal class StudySessionManager
    {
        private int _nextId;
        private string _usedJson;

        private Dictionary<int, StudySession> _studySessions;

        public StudySessionManager(string jsonPath)
        {
            _usedJson = jsonPath;

            _studySessions = new();

            LoadPreviousSessions();
            AdjustNextId();
        }

        private void LoadPreviousSessions()
        {
            try
            {
                _studySessions = JsonHandler.ReadFrom(_usedJson, out int corruptedEntries);
            }
            catch (FileNotFoundException)
            {
                _studySessions = new();
            }
            catch (JsonException)
            {
                throw new JsonException("The JSON file is corrupted!");
            }
        }

        public void SaveCurrentSessions(Dictionary<int, StudySession> candidate)
        {
            try
            {
                JsonHandler.SaveTo(_usedJson, candidate);
                _studySessions = candidate;
                AdjustNextId();
            } catch (Exception e)
            {
                Console.WriteLine("Unable to save! Exception occured. Press any key to continue.");
                Console.ReadKey();
            }
        }

        private void AdjustNextId()
        {
            if (_studySessions.Count == 0)
                _nextId = 1;
            else
                _nextId = _studySessions.Keys.Max() + 1;
        }

        public void RecordNewSession(string topic, DateTimeOffset atStarted, uint durationMinutes, string? notes = null)
        {
            StudySession newSession = new(_nextId, topic, atStarted, durationMinutes, notes);

            var candidate = new Dictionary<int, StudySession>(_studySessions)
            {
                { _nextId, newSession }
            };

            SaveCurrentSessions(candidate);
        }

        public void ReplaceExistingSession(StudySession newSession)
        {
            if (!_studySessions.ContainsKey(newSession.ID))
                throw new ArgumentException("Corresponding session was not found!");

            var candidate = new Dictionary<int, StudySession>(_studySessions);

            candidate[newSession.ID] = newSession;
            SaveCurrentSessions(candidate);
        }

        public void DeleteExistingSession(int id)
        {
            var candidate = new Dictionary<int, StudySession>(_studySessions);
            candidate.Remove(id);

            SaveCurrentSessions(candidate);
        } 

        public bool TryDeleteExistingSession(int id)
        {
            if (_studySessions.ContainsKey(id))
            {
                DeleteExistingSession(id);
                return true;
            }

            return false;
        }

        public StudySession GetSingleSession(int id)
        {
            if (_studySessions.ContainsKey(id))
                return _studySessions[id];

            throw new ArgumentException("Session with such ID was not found");
        }

        public bool TryGetSingleSession(int id, out StudySession? result)
        {
            if (!_studySessions.ContainsKey(id))
            {
                result = null;
                return false;
            }

            result = GetSingleSession(id);
            return true;
        }

        public Dictionary<int, StudySession> GetSessionsDictionaryCopy()
        {
            Dictionary<int, StudySession> result = new();

            foreach(var entry in _studySessions)
            {
                result.Add(entry.Key, entry.Value);
            }

            return result;
        }
    }
}
