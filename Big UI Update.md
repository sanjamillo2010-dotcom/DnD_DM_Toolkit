# Big UI Update — Plan

**Goal.** One app named **DnD_DM_Toolkit**: a single MonoGame (DesktopGL)
window that hosts every tool as a UI screen.

**Architecture (one project, not six).** Instead of six separate console
csproj files, there is **one** root csproj that compiles all tool code.
Tool code lives in its own folder (`Dice_Roller/`, …) but has **no**
per-tool csproj. There is a single `conf/` at the root. The app is the
only entry point — the six `Program.Main` methods are dropped; each tool's
logic becomes a module/screen inside the GUI.

**Style.** D&D rule book: parchment panels, dark ink text, gold/red accents,
serif-feel headings, ornate border frames. The UI library ships this theme as
the default so every screen looks consistent without per-screen work.

---

## 1. Tools to convert

| # | Tool | Entry | Logic (reusable) | Console-coupled part | Difficulty |
|---|------|-------|------------------|----------------------|------------|
| 1 | Dice_Roller | `Program.cs` | `Dice.cs` (`Roll_Dice`, `Roll_Carac`) | `Console.WriteLine` inside `Dice` + arg parsing in `Program` | Easy |
| 2 | CR_Calculator | `Program.cs` | `Calculator.cs`, `tables.cs` | output formatting, arg parsing | Easy |
| 3 | Loot_Generator | `Program.cs` | `LootGenerator.cs` | output text, `Options.cs` | Easy |
| 4 | NPC_Generator | `Program.cs` | `JsonFileReader.cs`, `Export.cs`/`Inport.cs`, `NPC_Options.cs` | `UI.cs` printing, prompts | Medium |
| 5 | Enemy_Generator | `Program.cs` | `HumanoidGenerator.cs`, `search.cs`, `JsonReader.cs`, `Export.cs`, `Dice.cs` | interactive `Console.ReadLine` prompts | Hard |
| 6 | Encouter_runner | `Program.cs` | `Combat.cs`, `Difficulty.cs`, `EncounterCalculator.cs`, `EnemyLoader.cs`, `Thresholds.cs` | interactive combat loop reads keys/lines | Hard |

`RPG_Game/` is a "Hello, World!" skeleton — not a tool. Either delete it or
leave it out of the GUI. (Not counted above.)

The `Program.cs`/`UI.cs` (Entry + Console-coupled part) are the pieces that
get deleted in the restructure; the `Logic` column is what survives.

**Coupling pattern found in every tool.** Logic classes call
`Console.WriteLine` directly and read static `Options` classes
(e.g. `Dice.Roll_Dice()` prints its own result and reads
`Program.options`). The conversion rule for all six:

1. **Extract the decision, inject the report.** Each method that today
   computes-and-prints becomes a method that *returns data*
   (a result record) and never touches `Console`.
2. **Drop the console front-end.** `Program.cs`/`UI.cs` are removed (the
   six `Main` methods go away — one assembly can hold only one `Main`).
   The logic classes are the survivors; they now only return data.
3. **The GUI is the only front-end.** A screen calls the same logic and
   renders the result with the UI library. There is a single app binary.

This is a refactor, not a rewrite: tool code stays in its folder, one root
project compiles it all, no new repo. The cost: no more terminal access —
everything is reached through the app.

## 2. How we convert (order + steps)

Phase order = ship value early. Each phase ends with a working app.

- **Phase 0 — Root project + shell.** One root csproj `DnD_DM_Toolkit.csproj`
  (MonoGame DesktopGL, net10.0, same pattern as `RPG_Game_UI/RPGGame.csproj`).
  Implemented as a **shell-only compile**: the root csproj has a
  `<Compile Remove>` per tool folder, because tool sources still reference
  their deleted `Program.*` members (`Program.options`, `ParseEnemyRequest`)
  until their phase de-tangles them. Each phase adds its tool folder back
  with a `<Compile Include>`. No per-tool csproj. Single `conf/` at root,
  namespaced as `conf/<Tool>/`.
  Window 1280×720, Main Menu with 6 entries + Quit. Screen = class with
  `Update(input)` / `Draw(ui)`; a tiny `ScreenManager` stack handles
  Esc = back. The 6 `Program.Main` methods are dropped — the app `Main`
  is the only entry point. Per-tool `publish.sh` and `ToolkitUI/` are
  removed; the root has one publish.
- **Phase 1 — UI library** (section 3). No tool logic yet.
- **Phase 2 — Easy tools.** Dice, CR, Loot: refactor logic to return
  data (§1 rule); add `Modules/DiceModule.cs` etc. that call it.
  Delete their `Program.cs`/`UI.cs` (console front-end gone).
  Result panels, re-roll buttons.
- **Phase 3 — NPC.** Generator forms (race/class pickers), fields for
  apparence/personnalité/motivation/intro, save/load JSON, export txt/pdf.
- **Phase 4 — Enemy.** Search-by-CR/type browser + humanoid generator
  form. Port the interactive prompts to form fields with validation.
- **Phase 5 — Encouter_runner.** Biggest: initiative table, HP editing,
  combat controls (next turn, damage/heal), save state.
  Reuse `Combat.cs` turn engine + `EnemyLoader`.
- **Phase 6 — Polish.** Theme pass, keyboard-only nav audit,
  root `publish.sh`, add the app executable to releases.

### Project layout (one project, tool folders as source roots)

```
DnD_DM_Toolkit/
  DnD_DM_Toolkit.csproj      # the ONLY project; globs every tool folder
  conf/                      # single shared config
  Program.cs                 # app entry (Game.Main)
  Dice_Roller/               # tool code, NO csproj inside
    src/Dice.cs
    ...
  CR_Calculator/
    src/Calculator.cs
    ...
  (Loot_Generator/, NPC_Generator/, Enemy_Generator/, Encouter_runner/)
  Core/                      # app infrastructure
    ScreenManager.cs  Screen.cs  Input.cs  Theme.cs
  Ui/                        # the UI library (section 3)
    UiCanvas.cs  Widgets.cs
  Screens/                   # MainMenuScreen.cs, DiceScreen.cs, ...
  Modules/                   # glue: tool logic -> UI data
  PublishProfiles/           # single publish script (root level)
  Ideas.md, Big UI Update.md, README.md
```

The root csproj starts shell-only: `Compile Remove` for each of the six
tool folders (their sources still reference deleted `Program.*` members).
Phases 2–5 flip each folder back on with a `<Compile Include>` once its
console coupling is removed. `bin/`/`obj/` are already outside the SDK
glob at the root level (each tool's stale `obj/` was deleted in Phase 0).
Each tool folder keeps its layout but loses its `*.csproj`, `publish.sh`,
`Program.cs`, and `UI.cs` (done in Phase 0).

**Chosen approach (simple + no new repo):** one csproj at root, tool
folders are source-only. No `<ProjectReference>`, no `ToolkitUI/`, no
per-tool build. Logic refactors land once and the single app uses them.
Console front-ends are gone by design (user's call), so the multiple-`Main`
problem vanishes — the app `Main` is the only entry point.

### Git / releases

- Branch per phase (`ui/phase-0-root`, …), PR into `main`, merge when the
  phase's tools work in the GUI.
- Repo: `https://github.com/sanjamillo2010-dotcom/DnD_DM_Toolkit`
- v1.0 release ships the old 6 console executables (already done).
- From Phase 0 the release is a **single** app binary per platform.

## 3. In-app UI library — required functions

Goal: "easy to use" like the existing `GameUI` from RPG_Game_UI, extended
into a small widget set. One class, `UiCanvas`, wraps `SpriteBatch`, owns
the 1280×720 virtual canvas + scaling, and the D&D rule-book theme.

### Core drawing

| Function | Purpose |
| --- | --- |
| `Begin()` / `End()` | frame brackets; applies canvas scaling + clears background |
| `Fill(Rectangle, Color)` | solid rectangle (pixel texture) |
| `DrawPanel(Rectangle, panel?, border?)` | parchment panel with ornate border |
| `DrawFrame(Rectangle, title?)` | ruled section box, optional title tab |
| `DrawDivider(x, y, width)` | horizontal rule (rule-book line) |
| `DrawText(text, x, y, size?, color?, align?)` | text; align = left/center/right, x = anchor per align |
| `DrawTextWrapped(text, Rectangle, size?, color?)` | word-wrapped paragraph |
| `DrawHeading(text, x, y, size?)` | chapter-style heading (ink + gold underline) |
| `DrawTitle(text)` | screen title bar with ornaments |
| `DrawOptions(string[] options, int selectedIndex, ...)` | menu list (as in RPG_Game_UI), themed |
| `DrawButton(label, Rectangle, bool selected)` | selectable button |
| `DrawCheckbox(label, x, y, bool checked, bool selected)` | toggle |
| `DrawSlider(label, Rectangle, float value)` | for numeric inputs (dice count, HP) |
| `DrawNumberBox(label, Rectangle, int value)` | +/- stepper |
| `DrawTextField(label, Rectangle, string value, bool focused, char mask='\\0')` | text entry (uses `Window.TextInput`) |
| `DrawTable(string[] headers, string[][] rows, Rectangle, int selectedRow?)` | initiative list / enemy browser |
| `DrawMeter(label, Rectangle, int current, int max, Color?)` | HP bar |
| `DrawBadge(text, x, y, Color?)` | small tag (CR, condition) |
| `DrawIcon(name, x, y, scale?)` | built-in glyph set: d20, sword, shield, coin, scroll, skull |
| `DrawDiceIcon(int sides, x, y, scale?)` | d4/d6/d8/d10/d12/d20 shapes |
| `DrawScrollbar(...)` | for long lists (enemy database) |
| `DrawToast(text)` | transient message ("Saved", "Exported") |

### Theme (D&D rule book)

`Theme` static class, colors as `Color` fields:

| Token | Value (start) |
| --- | --- |
| `Parchment` | `#F3E9D2` |
| `ParchmentDark` | `#E8DAB5` |
| `Ink` | `#2B2118` |
| `InkSoft` | `#4A3B2A` |
| `Gold` | `#C9A227` |
| `BloodRed` | `#8B1E1E` |
| `Shadow` | `#1A140E` |
| `Success` | `#3F6B3F` |
| `Danger` | `#8B1E1E` |
| `Panel border` | double-line gold + ink |

### Fonts

Pixel font like RPG_Game_UI (no assets) for v1. Lowercase glyphs +
accents (é, è, à, ç — tools print French) added to the glyph table.
Phase 6 option: load a real serif TTF via `SpriteFont` through the Content
Pipeline for the rule-book feel.

### Input helpers

| Function | Purpose |
| --- | --- |
| `UiCanvas.Pressed(key, prev)` | edge-triggered key (exists in GameUI) |
| `InputState` struct | keyboard + mouse position/clicks per frame |
| Widget hit-testing | each widget returns its rect; `ScreenManager` maps clicks to `selected` |
| `Screen.HandleInput(InputState)` | every screen implements |
| Mouse support | hover + click on options/buttons/table rows (MonoGame `Mouse.GetState()`) |

### Screen contract

```csharp
public interface IScreen
{
    void Update(InputState input);   // nav + edit state
    void Draw(UiCanvas ui);          // pure draw, no logic
}
```

`ScreenManager` keeps a stack: `Push(screen)` on open, `Pop()` on Esc,
`MainMenu` at the bottom. Each tool screen is one class in `Screens/`;
`Modules/` glue converts tool logic output into display strings.

## 4. Acceptance per tool (GUI parity)

- Dice: sides, count, modifier, times, verbose, ability scores; result panel
  with per-die breakdown; keyboard + mouse.
- CR Calculator: party table edit, encounter list edit, result panel with
  thresholds, difficulty badge.
- Loot: location type + tier pickers, table browsing, result panel, export.
- NPC: full form, generate, save/load JSON, export txt/pdf.
- Enemy: search by name/CR/type, list + detail view, generate humanoid form,
  export.
- Encounter runner: party edit, enemy pick from database, initiative order,
  HP meters, turn controls, save/load state.

## 5. Non-goals

- No network / online features.
- The console tools are **retired** in the restructure (single app is the
  only front-end). v1.0's released console binaries remain downloadable.
- No content rewrite of the French strings.

## 6. Naming policy

- **Technical = English.** Commands, files, classes, project names:
  `DiceRoller`, `CRCalculator`, `LootGenerator`, `NPCGenerator`,
  `EnemyGenerator`, `EncounterRunner` (assembly names + CLI commands).
- **In-app + console UI = French.** Every user-facing string, label,
  prompt, and result text stays French (e.g. "Lanceur de dés").
- **Later:** auto-translation layer (i18n) added in a future phase, so
  the French-first UI can ship in more languages without touching logic.
