# Persistent Study Tracker

An interactive C# console application for recording, managing, and analyzing study sessions with persistent JSON storage.

Built as assignment A05 while studying file I/O, serialization, exception handling, resource management, LINQ, and automated testing.

## Features

- Create, view, edit, and delete study sessions.
- Automatic JSON persistence.
- Support for custom JSON storage paths.
- Case-insensitive filtering by one or multiple topics.
- Filtering by date range.
- Chronological session listings.
- Overall and topic-specific study statistics.
- Study session validation and normalization.
- Temporary-file-based saving to reduce the risk of data corruption.
- Unit and integration tests using xUnit.

## Requirements

- .NET 11 SDK.

## Build and Run

Clone the repository:

```bash
git clone https://github.com/WazzuRunaway/Persistent-study-tracker.git
cd Persistent-study-tracker
```

Build the solution:

```bash
dotnet build -c Release
```

Run the application:

```bash
dotnet run -c Release --project "Persistent Study Tracker/Persistent Study Tracker.csproj"
```

## Usage

At startup, the application asks for a JSON storage file path.

Leave the input empty to use the default storage location:

```text
Data/study_sessions.json
```

The default path is resolved relative to the compiled application's directory using `AppContext.BaseDirectory`.

Alternatively, provide an absolute path to an existing or new JSON file.

Existing sessions are loaded automatically. If the file does not exist, the application starts with an empty collection.

### Main Menu

```text
Persistent Study Tracker
------------------------
1. Record a new study session
2. View all study sessions
3. View study sessions summary
4. Edit a study session
5. Delete a study session
6. Exit
```

### Study Sessions

Each study session contains the following fields:

| Field | Description |
|---|---|
| ID | Automatically assigned positive integer identifier |
| Topic | Study topic |
| StartedAt | Session start date and time |
| DurationMinutes | Session duration in minutes |
| Notes | Optional additional information |

Session topics must not be null, empty, or whitespace.

Duration must be between 1 and 1440 minutes, inclusive.

Dates entered through the console must follow this format:

```text
yyyy-MM-dd HH:mm
```

## Filtering and Statistics

Sessions can be displayed using three filtering options:

- All sessions.
- One or multiple topics.
- A specified date range.

Topic comparisons are case-insensitive.

Date ranges include the start instant and exclude the end instant.

Sessions are ordered chronologically, with their IDs used to resolve equal timestamps.

The study summary includes:

- Total number of study sessions.
- Total study duration in minutes.
- Total duration for each topic.

Topics in the summary are ordered by total duration in descending order, followed by topic name in ascending order.

## JSON Storage Format

Study sessions are stored as a dictionary whose keys correspond to session IDs.

Example:

```json
{
  "1": {
    "ID": 1,
    "Topic": "C# Programming",
    "StartedAt": "2026-12-25T12:00:00+08:00",
    "DurationMinutes": 90,
    "Notes": "Integration testing"
  },
  "2": {
    "ID": 2,
    "Topic": "Databases",
    "StartedAt": "2026-12-25T15:00:00+08:00",
    "DurationMinutes": 60,
    "Notes": ""
  }
}
```

The application uses `System.Text.Json` for serialization and deserialization.

External JSON files must follow the same structure and validation rules.

Entries whose dictionary keys do not match their session IDs are excluded during loading.

### Persistence Strategy

Each modification creates a candidate dictionary containing the updated sessions.

The candidate is serialized into a temporary file located in the destination directory. The temporary file then replaces the original JSON file.

The in-memory dictionary is updated only after the save operation succeeds.

This approach reduces the risk of partially written files and inconsistent application state when saving fails.

## Project Structure

```text
Persistent-study-tracker/
├── Persistent Study Tracker/
│   ├── StudySession.cs
│   ├── StudySessionManager.cs
│   ├── StudySessionReporter.cs
│   ├── JsonHandler.cs
│   ├── MenuHandler.cs
│   ├── MenuDisplayer.cs
│   └── Program.cs
├── Tests/
│   ├── Unit/
│   │   ├── StudySessionTests.cs
│   │   └── StudySessionReporterTests.cs
│   ├── Integration/
│   │   ├── JsonHandlerTests.cs
│   │   └── StudySessionManagerTests.cs
│   └── TemporaryDirectory.cs
├── Persistent Study Tracker.slnx
├── global.json
└── README.md
```

## Implementation

| Component | Responsibility |
|---|---|
| `StudySession` | Immutable record representing a validated study session |
| `StudySessionManager` | Session management, ID generation, and persistence coordination |
| `StudySessionReporter` | Filtering, sorting, formatting, and statistics |
| `JsonHandler` | JSON serialization, deserialization, and file operations |
| `MenuHandler` | User input and application workflow |
| `MenuDisplayer` | Console menu presentation |
| `TemporaryDirectory` | Isolated temporary storage and automatic cleanup for tests |

The application separates data management, persistence, reporting, and user interaction.

## Testing

The project uses xUnit v3 for automated testing.

Run all tests from the repository root:

```bash
dotnet test
```

### Unit Tests

- Study session validation.
- Topic and notes normalization.
- Duration boundary conditions.
- Chronological ordering.
- Topic and date filtering.
- Study summary calculations.
- Empty collection handling.

### Integration Tests

- JSON serialization and deserialization.
- Existing file replacement.
- Malformed JSON handling.
- Mismatched session ID handling.
- Loading previously recorded sessions.
- Initialization without an existing storage file.
- Persistent creation, editing, and deletion.
- Invalid session identifiers.
- Unsuccessfull json saving.

Integration tests use isolated temporary directories and automatic resource cleanup through `IDisposable`.

The interactive console interface is verified manually.

## Current Limitations

- The application is designed for single-user, single-process operation.
- All sessions are loaded into memory, and the complete JSON file is rewritten after each modification.
- Recovery from structurally invalid JSON files is limited.
- The console interface does not have automated end-to-end tests.

## Technologies and Concepts

- C# and .NET 11
- Records and init-only properties
- LINQ
- Collections and generics
- `System.Text.Json`
- File I/O
- Exception handling
- `IDisposable` and `using`
- Unit and integration testing
- xUnit v3
- Separation of responsibilities
- Git and GitHub