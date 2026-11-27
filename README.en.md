# Império Imobiliário Portugal
[Versão portuguesa](README.md)
A Windows desktop board game inspired by property trading games, developed in C# using Windows Forms.
Originally created as an academic project, the application was subsequently restored, modernised and subjected to automated testing.
Its main goal is to provide an inclusive gaming experience, with particular attention to blind and low-vision users.
## Features
- A 30-square board inspired by Portugal.
- Human player and computer-controlled opponents.
- Conservative and aggressive computer strategies.
- Property purchases and rent collection.
- House and hotel construction and sales.
- Mortgage management.
- Loans, interest and repayments.
- Limited or unlimited bank configuration.
- Chance and community chest cards.
- Jail and release cards.
- Classic, quick and net-worth victory modes.
- Debt and bankruptcy management.
- Saving and loading games.
- Game history and technical logging.
- Built-in user manual.
## Accessibility
- Keyboard navigation.
- Keyboard shortcuts for major operations.
- Accessible control names and descriptions.
- Text-based game status information.
- Windows speech synthesis.
- Functional compatibility tested with NVDA.
- Attention to visual contrast and readability.
- An accessible loan management dialog.
NVDA is not required to play the game.
## Technologies
- C#
- .NET 8
- Windows Forms
- System.Speech
- JSON
- PowerShell
- Git and GitHub
## Architecture
| Directory | Responsibility |
| --- | --- |
| Core | Models, rules and game engine |
| Services | Persistence, narration and technical logging |
| UI | Graphical interface and accessibility |
| Data | Public resources and local data |
| Assets | Graphical resources |
| Tests | Automated tests |
## Requirements
- Windows.
- .NET 8 SDK or a compatible later version.
- .NET Desktop 8 Runtime.
- PowerShell for automated testing.
Visual Studio is optional.
## Installation and execution
After downloading or cloning the repository, open PowerShell in the project root.
Build:
    dotnet build MonopolioPortugalFuncional.csproj
Run:
    dotnet run --project MonopolioPortugalFuncional.csproj
## Automated testing
| Area | Scenarios |
| --- | ---: |
| Victory modes | 25 |
| Jail | 24 |
| Cards | 25 |
| Jail release | 38 |
| Computer player behaviour | 41 |
| Construction | 26 |
| Persistence | 25 |
| Simultaneous save and logging failure | 1 |
| Computer player debt | 16 |
| Additional debt scenarios | 12 |
| Turn integration | 8 |
| Loans and interest | 20 |
| Main financial operations | 30 |
| Additional financial operations | 16 |
| Total | 307 |
### Regression results, 27 November 2026
- 14 out of 14 test suites passed.
- 307 out of 307 scenarios passed.
- 320 out of 320 assertions passed.
- 100% success rate.
- Zero compilation errors.
- Zero compilation warnings.
- Observed execution time: 37.29 seconds.
The simultaneous failure scenario contains 14 individual assertions.
Run all tests:
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tests\Executar-Testes.ps1
The runner builds and executes the tests in an isolated temporary workspace without copying personal profiles or saved games.
Reports are stored in Tests/Execucoes/ by default.
The exit code is zero when all suites pass and temporary workspace cleanup succeeds.
## Privacy
Personal profiles, saved games, local reports, logs and build outputs are excluded from version control.
Persistence uses local JSON files.
Game saving uses temporary files and replacement mechanisms designed to preserve the previous save if an operation fails.
## Known limitations
- Windows-only application.
- The rules are a custom adaptation rather than a complete reproduction of any commercial game's official rules.
- Accessibility testing with NVDA does not constitute formal certification.
- Not all combinations of screen readers, display resolutions and high-contrast themes have been tested.
- Extreme numeric boundary protection does not cover every possible operation.
## Author
Ana Rita Saraiva
GitHub: [anasaraiva92](https://github.com/anasaraiva92)
Academic and professional portfolio project focused on software development, software quality and digital accessibility.
## Independence notice
This is an independent project and is not officially affiliated with Hasbro or the owners of the Monopoly trademark.
References to the commercial game are used solely to identify the project's inspiration.