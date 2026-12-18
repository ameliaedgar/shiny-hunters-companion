# Shiny Hunter's Companion

> Multi-user **C# / .NET Framework 4.7.2 Windows Forms** desktop companion for tracking Pokémon shiny hunts — featuring a **real-time cumulative binomial probability engine**, **12-table Microsoft Access relational database** (ADO.NET `OleDb`), **cascading game/method/encounter filtering**, an **interactive Shiny Pokédex**, and live **PokéAPI v2** lookups across 32 mainline game versions.

[![CI](https://img.shields.io/badge/CI-GitHub%20Actions-2088FF?logo=githubactions&logoColor=white)](.github/workflows/ci.yml)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)](docs/ARCHITECTURE.md)
[![C#](https://img.shields.io/badge/C%23-WinForms-239120?logo=csharp&logoColor=white)](#repository-layout)
[![Database](https://img.shields.io/badge/MS%20Access-OleDb%20(12%20Tables)-A4373A)](docs/ARCHITECTURE.md)
[![PokéAPI](https://img.shields.io/badge/API-Pok%C3%A9API%20v2-EF5350)](https://pokeapi.co/)
[![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)](#quick-start-windows)
[![License: MIT](https://img.shields.io/badge/License-MIT-A41E35.svg)](LICENSE)

![Shiny Hunter's Companion banner](docs/assets/philly-banner.png)

---

## Why This Exists

Built as a solo final project for **CIS 3309 — Component-Based Software Design** at Temple University (Fall 2025), **Shiny Hunter's Companion** replaces scratchpad tally counters and scattered spreadsheet calculators with a single offline-first desktop application.

Beyond counting encounters, the application organizes each player's active hunts, lifetime stats, completed hunt history, and personal Shiny Pokédex under separate local accounts — combining relational filtering (so only Pokémon legitimately huntable in the chosen game and method appear), live odds and pace math, and on-demand sprite and flavor-text lookups from **PokéAPI v2**.

### Core Design Principles

1. **Layered Component Architecture:** Separates the app into four clean responsibilities — **Interface** (6 WinForms dialogs), **Data Classes** (7 domain models), **Data Access Layer** (7 `OleDb` repository classes), and **API** (`PokeApiService` + typed deserialization models).
2. **Valid-Only Hunt Configuration:** Cascading selectors backed by relational junction tables (`tblGameMethods`, `tblGameModifiers`, and the 3-way `tblEncounters` table) prevent users from starting invalid game/method/form combinations.
3. **Live Probability & Pace Feedback:** Every encounter increment recalculates stacked odds, cumulative binomial probability, logarithmic 50% / 90% / 99% milestones, encounters per hour, estimated time to odds, and luck-status tier — while persisting progress straight to disk.
4. **Salted Local Authentication:** Each account stores a unique 32-byte cryptographically random salt alongside its SHA-256 password hash, gating access to the main dashboard through a modal `LoginForm`.

---

## System Architecture

```mermaid
flowchart LR
    subgraph UI["Presentation Layer (WinForms — 6 Forms)"]
        Login["LoginForm\n(Auth Gate)"]
        Home["Home\n(Active Hunt, Timer & Stats)"]
        New["NewHunt\n(Cascading Picker)"]
        Past["PastHunts\n(Completed Cards)"]
        Dex["ShinyPokedex\n(Card Grid)"]
        Detail["ShinyDexDetails\n(Version Lore & Art)"]
    end

    subgraph Logic["Domain & API Layers"]
        Models["Data Classes (7)\nUser, Game, Method, PlayerModifier,\nPokemon, PokemonForm, Hunt"]
        API["PokeApiService\n(Static HttpClient + Newtonsoft.Json)"]
        Math["Probability Engine\n(Binomial, Milestones, Pace)"]
    end

    subgraph DAL["Data Access Layer (ADO.NET OleDb — 7 Classes)"]
        Repos["UserDB · GameDB · MethodDB\nModifierDB · PokemonDB\nHuntDB · UserPokedexDB"]
    end

    subgraph External["Storage & External API"]
        DB["ShinyCompanion.accdb\n(12 Relational Tables)"]
        PokeAPI["PokéAPI v2\n(/pokemon, /pokemon-species)"]
    end

    Login --> Repos
    Home --> Math
    Home --> Repos
    New --> Repos
    Past --> Repos
    Dex --> Repos
    Dex --> Detail
    Detail --> API --> PokeAPI
    UI --> Models
    Repos --> DB
```

For a deeper technical breakdown (database schema & junction tables, probability formulas, WinForms event-ordering details, and PokéAPI deserialization), see [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

---

## Repository Layout

| Path | Layer | Description |
| :--- | :--- | :--- |
| `Shiny_Hunters_Companion/Interface/` | WinForms UI | 6 forms: `LoginForm`, `Home` (programmatically built dashboard + live probability panel), `NewHunt`, `PastHunts`, `ShinyPokedex`, and `ShinyDexDetails`. |
| `Shiny_Hunters_Companion/Data Classes/` | Domain Models | `User`, `Game`, `Method`, `PlayerModifier`, `Pokemon`, `PokemonForm` (wrapping `BasePokemon` + computed `PokedexNumber`), and `Hunt` (wrapping `ActiveModifiers` + `TotalTime`). |
| `Shiny_Hunters_Companion/Data Access Layer/` | Persistence | 7 ADO.NET `OleDb` classes (`UserDB`, `GameDB`, `MethodDB`, `ModifierDB`, `PokemonDB`, `HuntDB`, `UserPokedexDB`) backed by `ShinyCompanion.accdb`. |
| `Shiny_Hunters_Companion/API/` | External API | `PokeApiService` (shared static `HttpClient`, generic `GetDataSync<T>`) and `PokeApiModels` (`PokemonResponse`, `PokemonSpecies`, `OfficialArtwork`, `FlavorTextEntry`, etc.). |
| `Shiny_Hunters_Companion/Program.cs` | Entry Point | Enables TLS 1.2 (`ServicePointManager.SecurityProtocol`), runs the modal `LoginForm`, stores `Program.CurrentUser`, and launches `Home`. |
| `Shiny_Hunters_Companion/App.config` | Configuration | Declares the `ShinyCompanionConn` `Microsoft.ACE.OLEDB.12.0` connection string pointing to `|DataDirectory|\ShinyCompanion.accdb`. |
| `Shiny_Hunters_Companion/Resources/` | Assets | Custom Philadelphia-skyline banner (`phillyLogo2.png`) and transparent logo (`LogoWithoutBackground.png`). |
| [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) | Documentation | Database ER diagram, probability math, API integration, and known-issues roadmap. |

---

## Key Features & Engineering Highlights

- **Active Hunt Dashboard & Probability Engine (`Home.cs`):**
  - Increment/decrement encounter controls paired with a 1-second `Timer` that auto-starts on the first encounter, tracking both **total hunt duration** (`hh:mm:ss`) and **per-encounter lap time** (`mm:ss`).
  - **Stacked Odds:** Combines a method's `BaseOdds` with extra rolls from each selected `PlayerModifier` (`OddsMultiplier > 1.0`) via `p = (1 + rolls) / BaseOdds`.
  - **Cumulative Binomial Probability:** Evaluates `1 - (1 - p)^n` on every encounter to drive the live percentage readout and `ProgressBar`.
  - **Logarithmic Milestones:** Computes remaining encounters for 50%, 90%, and 99% cumulative chance via `ln(1 - target) / ln(1 - p)`, flipping each row to green `Reached` once passed.
  - **Pace, ETA & Luck Status:** Calculates encounters/hour (once elapsed time passes 0.01 hours), estimates time remaining to reach base odds, and classifies the hunt as `EARLY GAME` (`< 25%`), `ON PACE` (`25%–63%`), `OVER ODDS` (`63%–90%` with percentile), or `DRY SPELL` (`≥ 90%`).
  - **Completion & Cancellation:** Marking a hunt **Caught!** stops the timer, marks the species caught in `tblUserPokedex`, saves final totals, stamps `DateCaught` in `tblHunts`, and refreshes lifetime stats. Cancelling prompts for confirmation and deletes child `tblHuntModifiers` rows before removing the hunt.
- **Cascading New Hunt Picker (`NewHunt.cs`):**
  - Selecting a **Game** loads only its valid hunting **Methods** (`tblGameMethods`) and **Modifiers** (`tblGameModifiers`).
  - Selecting a **Method** queries a 3-way join across `tblPokemonForms`, `tblPokemon`, and `tblEncounters` so only eligible Pokémon forms are listed.
  - Includes live case-insensitive search filtering, async sprite previews (`PictureBox.LoadAsync`), and modifier-checked odds previews using `BeginInvoke` so recalculation runs *after* WinForms updates `CheckedItems`.
- **Interactive Shiny Pokédex (`ShinyPokedex.cs`):**
  - Builds a scrollable `FlowLayoutPanel` card grid wrapped in `SuspendLayout()` / `ResumeLayout()` to eliminate layout flicker.
  - Loads the signed-in user's caught entries into a `HashSet<int>` for `O(1)` membership checks per card.
  - Supports a **Show All** toggle, instant checkbox persistence to `tblUserPokedex`, visual caught/uncaught states (white card + async sprite vs. grayed placeholder), and click-through to the PokéAPI detail dialog.
- **PokéAPI v2 Detail Viewer (`ShinyDexDetails.cs` & `PokeApiService.cs`):**
  - Reuses a single `static HttpClient` with generic `Newtonsoft.Json` deserialization, mapping hyphenated JSON fields like `official-artwork` via `[JsonProperty("official-artwork")]`.
  - Prefers shiny official artwork with fallback to `front_shiny`, fetches `/pokemon-species/{name}`, strips `\n` and `\f` control characters from flavor text, and lets users browse **32 mainline game versions** (Red through Violet).
- **Past Hunts History (`PastHunts.cs`):**
  - Renders scrollable summary cards for completed hunts showing the sprite, display name, game, cleaned method name, encounter count, and catch date.
- **Salted Local Authentication (`LoginForm.cs` & `UserDB.cs`):**
  - Generates a unique **32-byte cryptographically random salt** via `RandomNumberGenerator.Create()` per user and stores the Base64-encoded **SHA-256** hash of `password + salt` alongside the salt and join date in `tblUsers`.

> **100% deterministic (no AI):** All authentication, relational filtering, probability math, Pokédex tracking, and PokéAPI lookups run deterministically in C# and Microsoft Access.

---

## Quick Start (Windows)

### Prerequisites
- Windows with **Visual Studio** (`.NET desktop development` workload) and **.NET Framework 4.7.2** Developer Pack
- **Microsoft Access Database Engine 2016 Redistributable** (64-bit, matching the `Microsoft.ACE.OLEDB.12.0` provider and `<Prefer32Bit>false</Prefer32Bit>` debug config)
- `ShinyCompanion.accdb` placed in the application output directory (`bin\Debug\` or `bin\Release\`)

### Build & Run

1. Open `Shiny_Hunters_Companion.sln` in Visual Studio.
2. Restore NuGet packages (`Newtonsoft.Json` `13.0.4`, `System.Data.OleDb` `10.0.0`).
3. Confirm `ShinyCompanion.accdb` sits alongside the compiled executable (so `|DataDirectory|\ShinyCompanion.accdb` resolves).
4. Press **F5** to build and launch — register a new local account on the login screen to start your first hunt.

*(No API keys are required; PokéAPI v2 is public and unauthenticated.)*

---

## Notes & Attribution

- Built as a solo final project for **CIS 3309 — Component-Based Software Design** at Temple University (Fall 2025).
- Pokémon names, sprites, and flavor text are served from [PokéAPI](https://pokeapi.co/). Pokémon is a trademark of Nintendo, Game Freak, and Creatures Inc.; this is a non-commercial educational project.

---

## License

Released under the [MIT License](LICENSE).
