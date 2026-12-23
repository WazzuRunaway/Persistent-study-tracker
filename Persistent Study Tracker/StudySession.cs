using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Study_Session_Creation
{
    public record StudySession
    {
        public int ID { get; init; }

        private string _topic;
        public string Topic
        {
            get => _topic;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("The topic cannot be empty or null!");

                _topic = value.Trim();
            }
        }

        [JsonInclude]
        public DateTimeOffset StartedAt;

        private uint _duration;
        public uint DurationMinutes
        {
            get => _duration;
            set
            {
                if (value == 0)
                    throw new ArgumentException("The session duration must be a positive number!");

                if (value > 1440u)
                    throw new ArgumentException("The session duration cannot be longer than 24 hours!");
                
                _duration = value;
            }
        }

        private string _notes;
        public string Notes
        {
            get => _notes;
            set
            {
                if (value is null)
                    _notes = "";
                else
                    _notes = value;
            }
        }

        [JsonConstructor]
        internal StudySession(int id, string topic, DateTimeOffset startedAt, uint durationMinutes, string? notes = "")
        {
            ID = id;
            Topic = topic;
            StartedAt = startedAt;
            DurationMinutes = durationMinutes;
            Notes = notes;
        }
    }
}
