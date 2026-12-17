# Big UI Update — Plan

**Goal.** One app named **DnD_DM_Toolkit**: a single MonoGame (DesktopGL) window
that hosts every existing console tool as a UI screen. The console programs
keep working unchanged; the GUI reuses the same logic code.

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

**Coupling pattern found in every tool.** Logic classes call
`Console.WriteLine` directly and read static `Options` classes
(e.g. `Dice.Roll_Dice()` prints its own result and reads
`Program.options`). The conversion rule for all six:

1. **Extract the decision, inject the report.** Each method that today
   computes-and-prints becomes a method that *returns data*
   (a result record) and never touches `Console`.
2. **Keep the console app working.** `Program.cs`/`UI.cs` keep their
   behavior; they just consume the returned data now. CLI flags
   (`--help`, `-d`, `--carac`, …) and French output stay identical.
3. **The GUI consumes the same data.** A screen calls the same logic
   and renders the result with the UI library.

This is a refactor, not a rewrite: no new repo, same folder per tool,
no behavior change for the console build.

## 2. How we convert (order + steps)

Phase order = ship value early. Each phase ends with a working app.

- **Phase 0 — Shell.** New project `DnD_DM_Toolkit` (MonoGame DesktopGL,
  net10.0, same csproj pattern as `RPG_Game_UI/RPGGame.csproj`).
  Window 1280×720, Main Menu with 6 entries + Quit. Screen = class with
  `Update(input)` / `Draw(ui)`; a tiny `ScreenManager` stack handles
  Esc = back. Console tools still build/publish as before.
- **Phase 1 — UI library** (section 3). No tool logic yet.
- **Phase 2 — Easy tools.** Dice, CR, Loot: refactor logic to return
  data (§1 rule), add `src/Modules/DiceModule.cs` etc. in the GUI project
  that call it. Result panels, re-roll buttons.
- **Phase 3 — NPC.** Generator forms (race/class pickers), fields for
  apparence/personnalité/motivation/intro, save/load JSON, export txt/pdf.
- **Phase 4 — Enemy.** Search-by-CR/type browser + humanoid generator
  form. Port the interactive prompts to form fields with validation.
- **Phase 5 — Encouter_runner.** Biggest: initiative table, HP editing,
  combat controls (next turn, damage/heal), save state.
  Reuse `Combat.cs` turn engine + `EnemyLoader`.
- **Phase 6 — Polish.** Theme pass, keyboard-only nav audit,
  `publish.sh` for the GUI app, add executables to releases.

### Project layout (kept organized)

```
DnD_DM_Toolkit/
  CR_Calculator/ … Loot_Generator/   # console tools, unchanged layout
  PublishProfiles/                   # shared publish script
  ToolkitUI/                         # NEW: the GUI app
    ToolkitUI.csproj
    Program.cs                       # Game entry
    src/
      Core/         ScreenManager.cs, Screen.cs, Input.cs, Theme.cs
      Ui/           UiCanvas.cs (DrawText/DrawOptions/...), Widgets.cs
      Screens/      MainMenuScreen.cs, DiceScreen.cs, ...
      Modules/      DiceModule.cs, CrModule.cs, ...   # glue: logic -> UI data
  Ideas.md, Big UI Update.md, README.md
```

`ToolkitUI` references the tool projects via `<ProjectReference>` so logic
refactors land once and both front-ends use them. Tools keep their own
`Program` classes as entry points (multiple `Main`: disable with
`<GenerateProgramFile>false</GenerateProgramFile>` or keep tools as
libraries — decision in Phase 0: add
`<OutputType>Library</OutputType>`-friendly split or reference source files
directly; simplest robust route is `ProjectReference` + renaming each
tool's `Main` or using an `InternalsVisibleTo`-free shared source link).

**Chosen approach (simple + no new repo):** each console csproj gains
nothing; the GUI csproj includes the tool logic files with
`<Compile Include="..\Tool\src\Logic.cs" />` links, or — cleaner — each
tool csproj adds a second target framework? **No.** Final call:
`ToolkitUI.csproj` uses `<Compile Include="..">` links to the exact logic
files listed in §1 (`Dice.cs`, `Calculator.cs`, `tables.cs`,
`LootGenerator.cs`, `JsonFileReader.cs`, `HumanoidGenerator.cs`,
`search.cs`, `JsonReader.cs`, `Enemy/*.cs`, `Combat.cs`, ...). Tools stay
standalone console exes; GUI compiles the same sources. No csproj surgery
on the tools.

### Git / releases

- Branch per phase (`ui/phase-0-shell`, …), PR into `main`, merge when the
  phase's tools work in the GUI.
- Repo: `https://github.com/sanjamillo2010-dotcom/DnD_DM_Toolkit`
- v1.0 release ships console executables (already done).
- Each phase merge can cut a release; GUI builds join releases from
  Phase 6.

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
- No replacing the console tools; both front-ends coexist.
- No content rewrite of the French strings (UI labels may be English;
  tool output stays French until Phase 6 i18n decision).
