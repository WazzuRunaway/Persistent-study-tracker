using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Study_Session_Package
{
    internal class StudySessionManager
    {
        private int _nextId;
        private string _usedJson;

        private Dictionary<int, StudySession> _studySessions;

        public event Action OnStudySessionsChange;

        public StudySessionManager(string jsonPath)
        {
            _usedJson = jsonPath;

            _studySessions = new();

            LoadPreviousSessions();


            OnStudySessionsChange += () => SaveCurrentSessions();
            OnStudySessionsChange += AdjustNextId;
        }

        private void LoadPreviousSessions()
        {
            try
            {
                using StreamReader document = new StreamReader(_usedJson);
                _studySessions = JsonSerializer.Deserialize<Dictionary<int, StudySession>>(document.ReadToEnd())
                    ?? throw new NullReferenceException("Json deserialization returned null!");
            }

            catch (FileNotFoundException e) { }

            finally
            {
                AdjustNextId();
            }
        }

        private void SaveCurrentSessions()
        {
            string toWrite = JsonSerializer.Serialize<Dictionary<int, StudySession>>(_studySessions);

            using StreamWriter document = new StreamWriter(_usedJson, append: false);
            document.WriteLine(toWrite);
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

            _studySessions.Add(_nextId, newSession);

            OnStudySessionsChange?.Invoke();
        }

        public void ReplaceExistingSession(StudySession newSession)
        {
            if (!_studySessions.ContainsKey(newSession.ID))
                throw new ArgumentException("Corresponding session was not found!");

            _studySessions[newSession.ID] = newSession with { };
            OnStudySessionsChange?.Invoke();
        }

        public void DeleteExistingSession(int id)
        {
            _studySessions.Remove(id);
            OnStudySessionsChange?.Invoke();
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
                return _studySessions[id] with { };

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
                result.Add(entry.Key, entry.Value with { } );
            }

            return result;
        }
    }
}
