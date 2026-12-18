# Architecture & Technical Decisions

This document captures the layered component structure, Microsoft Access schema, probability calculations, WinForms event-handling details, PokéAPI integration, and known-issues roadmap behind **Shiny Hunter's Companion** (CIS 3309, Fall 2025).

---

## 1. Platform Constraints & Design Choices

| Constraint | Why It Mattered | Engineering Approach |
| :--- | :--- | :--- |
| **Course Stack (.NET Framework 4.7.2 + MS Access)** | Desktop apps in CIS 3309 target WinForms with local `.accdb` databases rather than a hosted SQL Server or web backend. | Built a 4-folder component layout (`Interface`, `Data Classes`, `Data Access Layer`, `API`) using ADO.NET `System.Data.OleDb` (`Microsoft.ACE.OLEDB.12.0`) and `<Prefer32Bit>false</Prefer32Bit>` for 64-bit ACE compatibility. |
| **TLS 1.2 on .NET Framework 4.7.2** | Older .NET Framework defaults can fail HTTPS handshakes against modern public APIs like PokéAPI. | Explicitly configured `ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12` before launching any forms in `Program.cs`. |
| **Many-to-Many Pokémon Availability** | A Pokémon form is only huntable in specific games using specific methods, and modifiers (like Shiny Charm) vary by game and hunt. | Normalized the database into **12 tables** including 4 junction tables (`tblGameMethods`, `tblGameModifiers`, `tblEncounters`, `tblHuntModifiers`) so the UI only offers valid combinations. |
| **WinForms UI Responsiveness** | Loading hundreds of Pokédex cards and remote sprite PNGs synchronously would freeze and flicker the desktop window. | Wrapped card-grid creation in `SuspendLayout()` / `ResumeLayout()`, used `HashSet<int>` for caught lookups, and loaded remote sprites via `PictureBox.LoadAsync(...)` alongside `async`/`await` PokéAPI calls. |

---

## 2. Relational Database Schema (12 Tables)

```mermaid
erDiagram
    tblUsers ||--o{ tblHunts : "starts"
    tblUsers ||--o{ tblUserPokedex : "tracks"
    tblGames ||--o{ tblHunts : "played_in"
    tblGames ||--o{ tblGameMethods : "supports"
    tblGames ||--o{ tblGameModifiers : "allows"
    tblGames ||--o{ tblEncounters : "contains"
    tblMethods ||--o{ tblHunts : "uses"
    tblMethods ||--o{ tblGameMethods : "available_in"
    tblMethods ||--o{ tblEncounters : "enabled_for"
    tblModifiers ||--o{ tblGameModifiers : "available_in"
    tblModifiers ||--o{ tblHuntModifiers : "applied_to"
    tblPokemon ||--o{ tblPokemonForms : "has_form"
    tblPokemonForms ||--o{ tblEncounters : "appears_in"
    tblPokemonForms ||--o{ tblHunts : "targets"
    tblHunts ||--o{ tblHuntModifiers : "includes"
```

### Data Access Layer (7 Classes)
- **`UserDB`:** Registration, lookup, and login verification against `tblUsers`. Uses `OleDbCommandBuilder` with `[` / `]` quote prefixes/suffixes for Microsoft Access reserved-word safety.
- **`GameDB`:** Lists all games ordered by `ReleaseDate` (`tblGames`) and fetches individual game details.
- **`MethodDB`:** Lists all methods and runs a parameterized `INNER JOIN` on `tblGameMethods` (`GetMethodsFromGame`).
- **`ModifierDB`:** Fetches modifiers filtered by game (`tblGameModifiers`) or attached to a hunt (`tblHuntModifiers`) using parameterized queries.
- **`PokemonDB`:** Fetches all forms joined to `tblPokemon` ordered by `PokedexNumber, FormID`, looks up a form by ID, and executes the 3-way parameterized join across `tblPokemonForms`, `tblPokemon`, and `tblEncounters` (`GetFormsByGameAndMethod`).
- **`HuntDB`:** Manages active and completed `tblHunts`, inserts associated `tblHuntModifiers` rows after reading the new `HuntID`, updates encounter counts and elapsed seconds, marks hunts complete with `DateCaught`, deletes child `tblHuntModifiers` rows before deleting a hunt, and aggregates lifetime `GetTotalShinies` / `GetTotalEncounters`.
- **`UserPokedexDB`:** Loads caught IDs into a `HashSet<int>` and inserts/deletes rows in `tblUserPokedex` when a user toggles a checkbox or completes a hunt.

---

## 3. Probability & Pace Engine (`Home.cs`)

Each active hunt computes its live metrics deterministically inside `GetOdds()` and `ProbabilityMath()`:

1. **Effective Single-Encounter Odds (`p`):**
   - Base rolls start at `1.0`. For each attached `PlayerModifier` with `OddsMultiplier > 1.0`, the calculator adds `OddsMultiplier - 1.0` extra rolls.
   - `p = (1.0 + rolls) / methodInfo.BaseOdds`
   - Displayed as `1 / Math.Round(1.0 / p)`.
2. **Cumulative Binomial Probability:**
   - Probability of seeing at least one shiny across `n` independent encounters:
   - `P = 1.0 - Math.Pow(1.0 - p, n)`
   - Clamped to `[0, 100]` for `progProb.Value` and formatted with `:P2`.
3. **Logarithmic Milestone Encounters:**
   - Solves `1 - (1 - p)^n = target` for `n` at `target ∈ {0.50, 0.90, 0.99}`:
   - `n_target = ln(1 - target) / ln(1 - p)`
4. **Hunting Pace & ETA:**
   - `hours = TotalTimeSeconds / 3600.0`; once `hours > 0.01`, `speed = n / hours`.
   - `encountersRemain = (1.0 / p) - n`. Displays `Odds Reached` once `<= 0`, or formats `encountersRemain / speed` in minutes (`< 1 hr`) or hours.
5. **Luck-Status Tiers:**
   - `< 25%` → `EARLY GAME` (green)
   - `25% – < 63%` → `ON PACE` (orange)
   - `63% – < 90%` → `OVER ODDS` (red, with percentile `"Longer than P% of hunts."`)
   - `>= 90%` → `DRY SPELL` (dark red)

---

## 4. WinForms UI & Interaction Details

- **Modal Auth Gate (`Program.cs`):** `LoginForm` runs with `ShowDialog()`. Only when it returns `DialogResult.OK` does `Program` assign `CurrentUser` and call `Application.Run(new Home())`; closing the dialog exits cleanly without instantiating the dashboard.
- **Deferred `CheckedListBox` Recalculation (`NewHunt.cs`):** WinForms raises `ItemCheck` *before* updating `CheckedItems`. `chkModifiers_ItemCheck` calls `this.BeginInvoke(new Action(PreviewOdds))` so the odds preview reads the post-toggle checkbox state.
- **Programmatic Dashboard Layout (`Home.cs`):** `BuildDashboardUI()` constructs the fixed-size (`1084 × 721`) dashboard canvas, active-hunt panel, timer controls, lifetime stats, and nested analysis group boxes in code for consistent positioning alongside the WinForms Designer-generated forms.
- **Non-Flicker Pokédex Grid (`ShinyPokedex.cs`):** Suspends layout while populating one `Panel` card (`110 × 140`) per `PokemonForm`, stashing the `PokemonForm` object in each control's `Tag` property for lightweight event handlers without extra dictionary lookups.

---

## 5. PokéAPI v2 Integration

`PokeApiService` holds a single `private static HttpClient` targeting `https://pokeapi.co/api/v2/` and exposes two typed async methods backed by a shared `GetDataSync<T>` helper:

- `GetPokemonAsync(string pokemonName)` → `/pokemon/{name}` (`PokemonResponse`: ID, uppercase display name, types, `front_shiny`, and `[JsonProperty("official-artwork")]` nested `OfficialArtwork`).
- `GetPokemonSpeciesAsync(string speciesName)` → `/pokemon-species/{name}` (`PokemonSpecies`: `flavor_text_entries`).

`ShinyDexDetails` prefers `Sprites.other.official_artwork.front_shiny` and falls back to `Sprites.front_shiny`. A `Dictionary<string, string>` bound to `cbVersions` maps **32 mainline game versions** (Red through Violet) to PokéAPI version slugs, filtering for `language.name == "en"` and stripping `\n` / `\f` characters before rendering.

---

## 6. Post-Submission Cleanup & Next-Step Roadmap

### Cleaned Up in This Portfolio Release
- Flattened the Visual Studio solution directory structure, added `.gitignore` (excluding `.vs/`, `packages/`, `bin/`, and `obj/`), and added a Windows MSBuild GitHub Actions workflow.
- Fixed active-hunt dashboard issues in `Home.cs` (removed the redundant `HuntID` lookup before `FormID`, restored `progProb.Visible = true` when loading a hunt, reset `activeHunt = null` on completion/empty load, persisted decrements in `btnDecrease_Click`, synced the timer toggle button when auto-starting, removed an unused `PastHunts` field and dead empty `if` blocks, fixed the `"Total Shinies Caught"` typo, and removed a stray `{}` block in `GetOdds`).
- Standardized `HuntDB.cs` to use `|DataDirectory|\ShinyCompanion.accdb;` matching the other 6 DAL classes and `App.config`.
- Added `lstPokemon.SelectedIndex == -1` validation and modifier-preserving `PreviewOdds()` calls in `NewHunt.cs`, restored the blank-field error prompt in `LoginForm.cs`, and moved the `"Pokemon not found!"` branch in `ShinyDexDetails.cs` to `pokemon != null`.

### Remaining Modernization Items
1. **Database Consistency & Query Efficiency:**
   - Standardize all 7 DAL classes to read `ShinyCompanionConn` from `App.config` (`ConfigurationManager.ConnectionStrings`).
   - Replace `SELECT *` + client-side `foreach` filtering and `SELECT MAX(HuntID)` with parameterized `WHERE` queries, `SELECT @@IDENTITY`, and `using` blocks around `OleDbConnection` / `OleDbCommand` / `OleDbDataAdapter`.
2. **Template Database & Password Hashing:**
   - Include a user-stripped template `ShinyCompanion.accdb` configured with `Copy to Output Directory` (omitted from the initial mirror so uninspected local accounts are not committed).
   - Upgrade `UserDB`'s salted SHA-256 hashing to an adaptive KDF such as PBKDF2 (`Rfc2898DeriveBytes`), BCrypt, or Argon2, and compare digests in constant time.
