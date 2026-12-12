# Sudoku — .NET MAUI

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![MAUI](https://img.shields.io/badge/.NET-MAUI-512BD4)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=flat&logo=sqlite&logoColor=white)
![Status](https://img.shields.io/badge/Status-Completed-purple)

## Overview

Sudoku is a cross-platform puzzle game developed using C# and .NET MAUI. The application combines classic Sudoku gameplay with an interactive user interface, real-time input validation, and local database management.

The project focuses on implementing game logic, dynamic UI components, asynchronous database operations, and persistent data storage within a cross-platform application.


## Features

- Interactive 9×9 Sudoku board
- Three difficulty options: Easy, Medium, and Hard
- Dynamically generated game board and numeric keypad
- Real-time answer validation
- Row and column highlighting
- Automatic mistake tracking
- Three-mistake game-over system
- Hint and erase functionality
- Real-time gameplay timer
- Automatic puzzle completion detection
- Random puzzle selection from a local SQLite database
- Offline gameplay
- Dark-themed user interface

<img width="390" height="895" alt="image" src="https://github.com/user-attachments/assets/d825f4f0-1fa6-49cb-94b8-6b8c10fc40e8" />
<img width="390" height="895" alt="image" src="https://github.com/user-attachments/assets/8f05e1b9-d32f-4435-b16a-3e5eb802e824" />
<img width="390" height="895" alt="image" src="https://github.com/user-attachments/assets/f910e0c2-e687-4305-8c30-a75ddb1896ad" />
<img width="390" height="895" alt="image" src="https://github.com/user-attachments/assets/42151693-8947-4a4a-80f0-287a3e3eded6" />
<img width="386" height="782" alt="image" src="https://github.com/user-attachments/assets/b740357b-888a-4a0f-b7cf-48bd55bed197" />


## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application and game logic |
| .NET 10 | Application framework |
| .NET MAUI | Cross-platform development |
| XAML | User interface design |
| SQLite | Local database storage |
| sqlite-net-pcl | Asynchronous database operations |

## Application Structure

- **Models** — Data models representing Sudoku puzzles and game results.
- **Services** — Database initialization, puzzle retrieval, and status management.
- **Views** — Difficulty selection, gameplay, and results screens.
- **Resources** — Application assets, fonts, and styling.

## Game Logic

The Sudoku board is represented using two-dimensional arrays that store the current game state, the correct solution, and predefined cells.

Player inputs are validated against the stored solution. Incorrect entries increase the mistake counter and are visually highlighted. The game ends after three mistakes or when the puzzle is successfully completed.

## Database Management

The application uses SQLite for local puzzle storage and retrieval.

The database service handles:

- Asynchronous database initialization
- Automatic database seeding
- Difficulty-based puzzle filtering
- Random puzzle selection
- Puzzle status management
- Game results database schema

Thread-safe database initialization is implemented using SemaphoreSlim.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio with the .NET MAUI workload
- Android emulator, physical device, or compatible desktop environment

### Installation

Clone the repository:

```bash
git clone https://github.com/berina-majdancic/Sudoku.git
```

Open `Sudoku.slnx` in Visual Studio, restore the required NuGet packages, select the target platform, and run the application.

## Target Platforms

- Android
- Windows
- iOS
- macOS (Mac Catalyst)
