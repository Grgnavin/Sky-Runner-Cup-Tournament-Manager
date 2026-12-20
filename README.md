# Indie Studio Game Library & Player Stats Manager (CET2007)

Reference implementation for **University of Sunderland — CET2007: Functional Application Design and Development (Scenario 1: Game Library & Player Stats Manager)**.

> **Important Note for Students:** Treat this repository as a **learning reference**. Understand every class, pattern, and algorithm, rebuild your own version with **incremental Git commits**, capture your own **Visual Studio debugging and Test Explorer screenshots**, and follow your lecturer's rules and Canvas **Academic Declaration Form** requirements.

---

## 1. System Purpose & Features

A modular **.NET 9.0 C# console application** built for an indie game studio to manage its game catalogue, track players across three competitive tiers, log gameplay sessions, persist state safely, analyse performance, and export analytical reports.

### Key Capabilities
- **OOP Architecture:** Abstract `Player` base class extended by `CasualPlayer`, `RankedPlayer`, and `EsportsPlayer`, with polymorphic `CalculatePerformanceIndex()`, `GetTierDetails()`, and `RecordSession()` behaviour.
- **Minimal Composition Root:** `Program.cs` only wires dependencies, seeds initial data if missing, and starts `ConsoleMenu.Run()`.
- **Full CRUD Management:** Add, view, update, and delete players and games with unique ID and unique username enforcement.
- **Session Tracking:** Record gameplay sessions (game, hours, score, win/loss) with automatic stats recalculation and ELO rating updates for `RankedPlayer`.
- **Search Algorithms:**
  - **Binary Search (by ID)** — O(log n), auto-sorting a working copy to enforce its sorted precondition.
  - **Linear Search (by ID)** — O(n), compared side-by-side via comparison counts.
  - **Linear Search (by Username)** — O(n), case-insensitive partial matching.
- **Sorting Algorithms (Strategy Pattern):**
  - **Manual Merge Sort** (`MergeSortStrategy<T>`) — O(n log n) guaranteed, O(n) space, **stable**.
  - **Built-in `List<T>.Sort()`** (`BuiltInSortStrategy<T>`) — IntroSort, O(n log n) average/worst, O(log n) space, unstable.
  - Both report **exact comparison count** and **`Stopwatch` elapsed time (ms)** on live player data.
- **Robust File Persistence & Auditing:**
  - **JSON persistence** (`players.json`, `games.json`) using `.NET 9` built-in `System.Text.Json` with `[JsonPolymorphic]` type discriminators so subclass properties survive round-trips.
  - **Atomic writes** (`.tmp` → `File.Move(..., overwrite: true)`) to prevent half-written files.
  - **Corruption recovery:** malformed JSON is automatically backed up to `*.corrupt_<timestamp>.bak` before starting cleanly.
  - **TXT audit logging** (`activity_log.txt`) recording startup, CRUD operations, sessions, searches, sorts, CSV exports, warnings, and errors.
  - **RFC-4180 CSV reports** exported to `Data/Reports/`:
    - `top_scores_report.csv`
    - `most_active_players_report.csv`
    - `game_library_summary_report.csv`
- **Custom Exception Hierarchy & Input Validation:** `DomainException` base with `DuplicateEntityException`, `EntityNotFoundException`, and `DataPersistenceException`, plus `InputValidator` using compiled regexes.

---

## 2. Solution Structure

```text
CET-2007/
├── CET2007.sln
├── README.md
├── .gitignore
├── src/
│   └── CET2007.App/
│       ├── CET2007.App.csproj
│       ├── Program.cs                        # Minimal composition root
│       ├── Models/                           # Player hierarchy, Game, GameSession, enums
│       ├── Interfaces/                       # IIdentifiable, IRepository<T>, ISortStrategy<T>, ILogger, IReportExporter
│       ├── Exceptions/                       # DomainException hierarchy
│       ├── Patterns/                         # PlayerFactory, JsonRepository<T>, MergeSortStrategy<T>, BuiltInSortStrategy<T>
│       ├── Algorithms/                       # PlayerSearchAlgorithms (Linear & Binary Search)
│       ├── Services/                         # GameLibraryService, FileLogger, CsvReportExporter, InputValidator, SampleDataSeeder
│       ├── UI/                               # ConsoleMenu, ConsoleTablePrinter
│       └── Data/                             # Generated JSON, TXT log, and CSV reports
└── tests/
    └── CET2007.Tests/
        ├── CET2007.Tests.csproj              # xUnit test project
        ├── PlayerModelTests.cs
        ├── PlayerFactoryTests.cs
        ├── SearchAndSortTests.cs
        ├── JsonPersistenceTests.cs
        └── GameLibraryServiceTests.cs
```

---

## 3. How to Build, Run, and Test

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (`9.0.x`)
- Optional (recommended for screenshots/debugging): **Visual Studio 2022 17.12+**

### CLI Commands
```powershell
# Restore and build the full solution
dotnet build CET2007.sln

# Run the console application
dotnet run --project src/CET2007.App/CET2007.App.csproj

# Run the xUnit unit test suite (25 tests verified passing)
dotnet test CET2007.sln
```

### Visual Studio
1. Open `CET2007.sln`.
2. Set `CET2007.App` as the Startup Project and press **F5** to run/debug.
3. Open **Test → Test Explorer** to run all unit tests and capture screenshots.

---

## 4. Design Patterns & Justifications

| Pattern | Implementation | Why Chosen | Alternative Rejected / Limitation |
|---|---|---|---|
| **Repository Pattern** | `IRepository<T>` + `JsonRepository<T>` | Decouples `GameLibraryService` from file I/O, enables generic reuse across `Player` and `Game`, and supports atomic JSON writes and corruption backup in one place. | Direct `File.ReadAllText` calls in services would duplicate error handling and tightly couple logic to JSON. JSON files don't scale to concurrent multi-user writes like a relational DB (e.g. SQLite/PostgreSQL). |
| **Factory Pattern** | `PlayerFactory.CreatePlayer(...)` | Centralises polymorphic subclass instantiation (`CasualPlayer`, `RankedPlayer`, `EsportsPlayer`) and default-value assignment behind one method, keeping UI decoupled from concrete constructors. | Scattering `new CasualPlayer(...)` / `switch` statements in `ConsoleMenu` violates Open/Closed and Single Responsibility principles. |
| **Strategy Pattern** | `ISortStrategy<T>` with `MergeSortStrategy<T>` and `BuiltInSortStrategy<T>` | Lets the service swap sorting algorithms at runtime without modifying callers and directly benchmark manual Merge Sort against built-in IntroSort on real data. | Hardcoding a single sort method prevents runtime algorithm selection and forces duplicate telemetry code. |
| **Dependency Inversion (DI via Constructors)** | `ILogger`, `IRepository<T>`, `IReportExporter` injected into `GameLibraryService` | Improves testability (tests inject `NullLogger` or temp-folder repositories without touching production data). | Static singletons (e.g. global `Logger.Instance`) make parallel unit tests harder to isolate due to shared file handles. |

---

## 5. Algorithm Complexity Comparison

| Operation | Algorithm | Best | Average | Worst | Space | Stable | Notes |
|---|---|---|---|---|---|---|---|
| Search by ID | **Binary Search** | O(1) | O(log n) | O(log n) | O(n)* | — | *Creates a sorted copy in this helper to guarantee the sorted precondition |
| Search by ID | **Linear Search** | O(1) | O(n) | O(n) | O(1) | — | No sorting precondition required |
| Search by Username | **Linear Search** | O(n) | O(n) | O(n) | O(k) | — | Supports partial case-insensitive match |
| Sort Players | **Manual Merge Sort** | O(n log n) | O(n log n) | O(n log n) | O(n) | Yes | Predictable worst-case; preserves relative order of ties |
| Sort Players | **Built-in `List<T>.Sort()` (IntroSort)** | O(n log n) | O(n log n) | O(n log n) | O(log n) | No | Hybrid QuickSort + HeapSort + InsertionSort; lower memory overhead |

---

## 6. UML Class Diagram (Mermaid)

```mermaid
classDiagram
    class IIdentifiable {
        <<interface>>
        +string Id
    }

    class IRepository~T~ {
        <<interface>>
        +GetAll() IReadOnlyList~T~
        +GetById(string id) T?
        +Add(T entity) void
        +Update(T entity) void
        +Delete(string id) bool
        +SaveChanges() void
        +Reload() void
    }

    class ISortStrategy~T~ {
        <<interface>>
        +string Name
        +Sort(items, comparison) SortResult~T~
    }

    class ILogger {
        <<interface>>
        +Info(string message) void
        +Warning(string message) void
        +Error(string message, Exception? ex) void
    }

    class IReportExporter {
        <<interface>>
        +ExportTopScoresCsv(players, path) string
        +ExportMostActivePlayersCsv(players, path) string
        +ExportGameLibrarySummaryCsv(games, players, path) string
    }

    class Player {
        <<abstract>>
        +string Id
        +string Username
        +string Email
        +double TotalHoursPlayed
        +int HighScore
        +int TotalWins
        +RecordSession(GameSession) void
        +CalculatePerformanceIndex()* double
        +GetTierDetails()* string
    }

    class CasualPlayer {
        +string FavouriteGenre
        +CalculatePerformanceIndex() double
        +GetTierDetails() string
    }

    class RankedPlayer {
        +int Rating
        +RecordSession(GameSession) void
        +GetDivision() string
        +CalculatePerformanceIndex() double
        +GetTierDetails() string
    }

    class EsportsPlayer {
        +string TeamName
        +int TournamentWins
        +RecordTournamentWin() void
        +CalculatePerformanceIndex() double
        +GetTierDetails() string
    }

    class Game {
        +string Id
        +string Title
        +GameGenre Genre
        +int ReleaseYear
        +double MaxPossibleScore
    }

    class GameSession {
        +string SessionId
        +string GameId
        +string GameTitle
        +double HoursPlayed
        +int Score
        +bool Won
        +DateTime PlayedAtUtc
    }

    class PlayerFactory {
        <<static>>
        +CreatePlayer(...) Player
    }

    class JsonRepository~T~ {
        -string _filePath
        -List~T~ _items
        +SaveChanges() void
        +Reload() void
    }

    class MergeSortStrategy~T~
    class BuiltInSortStrategy~T~
    class FileLogger
    class CsvReportExporter
    class GameLibraryService
    class ConsoleMenu

    IIdentifiable <|.. Player
    IIdentifiable <|.. Game
    Player <|-- CasualPlayer
    Player <|-- RankedPlayer
    Player <|-- EsportsPlayer
    Player "1" *-- "*" GameSession : contains

    IRepository <|.. JsonRepository
    ISortStrategy <|.. MergeSortStrategy
    ISortStrategy <|.. BuiltInSortStrategy
    ILogger <|.. FileLogger
    IReportExporter <|.. CsvReportExporter

    PlayerFactory ..> Player : creates
    GameLibraryService --> IRepository : uses
    GameLibraryService --> ILogger : logs
    GameLibraryService --> IReportExporter : exports
    GameLibraryService ..> ISortStrategy : applies
    ConsoleMenu --> GameLibraryService : delegates
```

---

## 7. Core Sequence Diagram: Recording a Gameplay Session

```mermaid
sequenceDiagram
    actor User
    participant Menu as ConsoleMenu
    participant Service as GameLibraryService
    participant PlayerRepo as JsonRepository<Player>
    participant GameRepo as JsonRepository<Game>
    participant Player as Player (e.g. RankedPlayer)
    participant Logger as FileLogger

    User->>Menu: Select "5. Record Gameplay Session"
    Menu->>Service: RecordGameplaySession(playerId, gameId, hours, score, won)
    Service->>PlayerRepo: GetById(playerId)
    PlayerRepo-->>Service: RankedPlayer
    Service->>GameRepo: GetById(gameId)
    GameRepo-->>Service: Game
    Service->>Service: GameSession.Create(...)
    Service->>Player: RecordSession(session)
    Note over Player: Updates TotalHoursPlayed, HighScore, TotalWins & ELO Rating
    Service->>PlayerRepo: Update(player)
    Service->>PlayerRepo: SaveChanges()
    PlayerRepo->>Logger: Info("Saved N Player record(s)...")
    Service->>Logger: Info("Recorded session SES-... for PL-...")
    Service-->>Menu: GameSession
    Menu-->>User: Display confirmation & updated stats
```

---

## 8. Key References (Harvard Style)

- Cormen, T.H., Leiserson, C.E., Rivest, R.L. and Stein, C. (2022) *Introduction to Algorithms*. 4th edn. Cambridge, MA: MIT Press.
- Gamma, E., Helm, R., Johnson, R. and Vlissides, J. (1994) *Design Patterns: Elements of Reusable Object-Oriented Software*. Boston, MA: Addison-Wesley.
- Martin, R.C. (2008) *Clean Code: A Handbook of Agile Software Craftsmanship*. Upper Saddle River, NJ: Prentice Hall.
- Microsoft (2024) *System.Text.Json — Polymorphic Serialization*. Available at: https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/polymorphism (Accessed: 20 December 2026).
- Microsoft (2024) *List&lt;T&gt;.Sort Method*. Available at: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.sort (Accessed: 20 December 2026).
