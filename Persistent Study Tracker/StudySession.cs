using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Study_Session_Package
{
    public record StudySession
    {
        private int _id;
        public int ID { 
            get => _id;
            init {
                if (value <= 0)
                    throw new ArgumentException("The session ID must be a positive number!");

                _id = value;
            } 
        }

        private string _topic;
        public string Topic
        {
            get => _topic;
            init
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("The topic cannot be empty or null!");

                _topic = value.Trim();
            }
        }

        public DateTimeOffset StartedAt { get; init; }

        private uint _duration;
        public uint DurationMinutes
        {
            get => _duration;
            init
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
            init
            {
                if (string.IsNullOrWhiteSpace(value))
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

        public override string ToString()
        {
            return $"{ID}. Topic: {Topic}, Started at: {StartedAt:yyyy-MM-dd HH:mm}, Duration: {DurationMinutes} minutes" + Environment.NewLine + 
                (string.IsNullOrWhiteSpace(Notes) ? "No additional notes" : $"Notes: {Notes}") + Environment.NewLine;
        }
    }
}
