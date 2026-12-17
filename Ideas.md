# D&D DM Toolkit: CLI Tool Ideas

The best additions solve a real DM chore: remembering what happened, preparing
the next session, answering a question quickly, or keeping the table moving.
Prefer tools that work offline, save campaign data in readable files, and can
print a useful result without an interactive setup.

## Already in this toolkit

- Dice roller and ability-score roller
- Challenge Rating calculator
- Encounter runner with initiative and basic HP tracking
- Enemy generator and enemy database
- Loot generator
- NPC generator

Ideas below avoid simply duplicating those tools. Some are useful expansions to
the existing programs and are marked as such.

## Campaign memory and continuity

1. **Campaign journal** - Save session notes with dates, attendees, events, and
   unresolved threads; search them later. `journal add --session 12`
2. **Session recap builder** - Turn bullet notes into a concise, player-facing
   recap that the DM can edit. `recap --since last-session`
3. **Campaign search** - Search notes, NPCs, places, groups, quests, and items in
   one command. `campaign find "silver key"`
4. **Lore database** - Store people, places, groups, and facts as linked records
   with aliases and source notes. `lore show "The Ashen Bell"`
5. **Continuity checker** - Find conflicting dates, names, locations, and facts
   across campaign files. `campaign check`
6. **NPC relationship tracker** - Record who knows, trusts, owes, or opposes
   whom; show nearby relationships. `relations show "Mira Vale"`
7. **Faction tracker** - Track faction goals, resources, attitudes, and next
   moves between sessions. `faction advance --days 7`
8. **World-event clock** - Advance scheduled events when time passes and warn
   about events that should happen soon. `calendar advance 3 days`
9. **Quest and lead tracker** - Track leads as open, active, blocked, completed,
   or abandoned, with owners and next steps. `quest list --open`
10. **Clue web** - Record clues, where they can be found, and which conclusions
	they support; flag mysteries with too few paths forward. `clue check`
11. **Campaign change log** - Record important world changes and who caused
	them. `world log "The bridge is destroyed"`
12. **Session continuity prompts** - Before play, list dangling promises,
	forgotten NPCs, and consequences ready to surface. `session remind`

## Session preparation

13. **Session packet builder** - Assemble selected locations, NPCs, clues,
	encounters, and reminders into one Markdown or text file. `session pack 13`
14. **Prep checklist** - Create a reusable checklist based on the next session's
	locations and planned scenes. `prep checklist --session 13`
15. **Adventure outline generator** - Make a flexible situation with a goal,
	obstacle, stakes, and several possible approaches instead of a fixed plot.
	`adventure seed --tone eerie --length 1-session`
16. **Scene planner** - Arrange scenes by purpose, likely transitions, and
	information revealed, without forcing a single sequence. `scene plan add`
17. **Opening-scene generator** - Prepare a short, actionable opening that
	reconnects the party to the current situation. `scene opener --location "Old Mill"`
18. **Rumor and lead generator** - Create rumors with truth levels, sources, and
	useful leads. `rumor generate --location "Harbor Ward" --count 8`
19. **Location kit generator** - Generate sensory details, notable features,
	inhabitants, secrets, and things that can change. `location kit --type ruin`
20. **Encounter seed generator** - Suggest a conflict with objectives,
	complications, and stakes beyond defeating every enemy. `encounter seed --goal "steal the ledger"`
21. **Travel-day planner** - Break a journey into choices, discoveries, hazards,
	and rest opportunities. `travel plan --days 4 --terrain forest`
22. **Weather and atmosphere tool** - Generate weather by season and location,
	including practical effects and descriptions. `weather roll --season autumn`
23. **Puzzle and riddle helper** - Generate puzzle concepts with clues, hints,
	alternate solutions, and a fail-forward outcome. `puzzle seed --difficulty medium`
24. **Trap and hazard builder** - Create warning signs, triggers, effects,
	countermeasures, and consequences. `hazard build --tier 2 --theme ancient`
25. **Name and pronunciation index** - Generate or store names with a simple
	pronunciation guide and search aliases. `name generate --culture dwarven`
26. **One-shot builder** - Combine a premise, scenes, cast, clues, and finale
	into a short printable outline. `oneshot build --hours 4`

## At-the-table helpers

27. **Fast rules reference** - Search concise, edition-labeled rules notes and
	local rulings. `rules find "grapple"`
28. **Ruling notebook** - Save a quick ruling with its date and affected
	situation, then retrieve it consistently. `ruling add "..."`
29. **Condition timer** - Track temporary conditions and their end triggers by
	combatant. `condition add "Goblin 2" frightened --until end-of-turn`
30. **Concentration tracker** - Track who is concentrating, what they maintain,
	and when it ends. `concentration set "Ari" "Bless"`
31. **Death-save tracker** - Track successes and failures for downed characters
	and reset them when appropriate. `deathsave roll "Ari"`
32. **Effect and duration tracker** - Track spell, poison, and other timed
	effects outside the initiative order too. `effect add "Bryn" --duration 1-hour`
33. **Initiative and combat upgrades** - Add rounds, turn advancement, status
	reminders, and effect expiration to the existing Encounter Runner.
	`combat next`
34. **Combat log** - Record damage, healing, conditions, and notable events so
	the DM can review a confusing round. `combat log --round 3`
35. **Turn reminder** - Show the current combatant, active effects, and the
	next few turns at a glance. `combat status`
36. **Improvised DC helper** - Suggest a difficulty range from the task,
	circumstances, and character capability; let the DM choose. `dc suggest "climb wet wall"`
37. **Cover and visibility helper** - Keep quick notes for common cover,
	obscurity, and visibility rulings by edition. `rules find cover`
38. **Chase tracker** - Track distance, obstacles, complications, and progress
	for a pursuit. `chase start --participants 5`
39. **Skill-challenge tracker** - Track successes, failures, and consequences
	while keeping the fiction in view. `challenge start --successes 6 --failures 3`
40. **Social scene tracker** - Record an NPC's current attitude, leverage,
	requests, and what might change their mind. `social status "Captain Rusk"`
41. **Random table roller** - Roll weighted custom tables from readable YAML or
	JSON files. `table roll encounters --where forest`
42. **Quick reference screen** - Print a compact, configurable terminal view of
	the current combat and session reminders. `dm screen`

## Encounters, creatures, and rewards

43. **Encounter roster** - Save named groups and reuse them in the existing
	Encounter Runner. `encounter save "bridge ambush"`
44. **Encounter balance notes** - Extend existing CR/XP estimates with terrain,
	objectives, escape routes, and party-specific risk notes. `encounter review "bridge ambush"`
45. **Encounter scaling helper** - Adjust a saved encounter for a different
	party size or level and explain what changed. `encounter scale "bridge ambush" --players 5 --level 4`
46. **Monster reskin helper** - Re-theme an existing creature while preserving
	its mechanics and recording the original source. `enemy reskin wolf --theme clockwork`
47. **Monster ability quick cards** - Print only the actions, reactions, and
	traits needed for a planned fight. `enemy card "owlbear"`
48. **Boss phase planner** - Track phase triggers, telegraphs, and battlefield
	changes for a memorable boss encounter. `boss plan show "The Warden"`
49. **Battlefield feature generator** - Suggest hazards, cover, elevation,
	interactable objects, and changing terrain. `battlefield generate --theme flooded-temple`
50. **Treasure parcel planner** - Plan rewards by milestone and party, avoiding
	accidental overload or forgotten rewards. `treasure plan --sessions 3`
51. **Treasure and inventory ledger** - Record found, spent, sold, and party-held
	items with a searchable history. `inventory find "silver ring"`
52. **Loot split calculator** - Divide coin or shared expenses and show who owes
	what. `party split 125 gp --players 4`
53. **Shop stock and price helper** - Create consistent shop inventories and
	track special orders. `shop stock --type alchemist --budget 200gp`
54. **Monster database quality checker** - Check required fields, duplicate
	records, invalid values, and missing references. This complements the
	existing enemy database validator. `enemy validate --strict`

## Party and campaign management

55. **Party roster** - Store character names, player names, level, passive
	scores, goals, and important reminders. `party show`
56. **Spotlight tracker** - Note who has had a meaningful moment recently and
	surface quiet characters as optional prompts. `session spotlight`
57. **Character goal tracker** - Connect each character's personal goals to
	active NPCs, places, and quests. `character goals --open`
58. **Downtime planner** - Track between-session activities, time, costs, and
	outcomes. `downtime plan --days 10`
59. **Rest and recovery checklist** - Remind the DM and players about relevant
	recovery steps for the selected ruleset. `rest long --party`
60. **Level-up checklist** - Make a character-by-character checklist for a
	level-up and record completed choices. `levelup checklist --party`
61. **Attendance and scheduling helper** - Record attendance, session dates,
	and player availability. `session schedule`
62. **Safety and table preference notes** - Store private DM reminders for
	boundaries, preferred themes, and check-ins; avoid printing private notes
	in player-facing exports. `table notes show --private`
63. **Session feedback collector** - Save optional post-session feedback and
	show recurring requests without attributing them publicly. `feedback summary`
64. **Campaign backup and restore** - Archive campaign files with a timestamp
	and verify that an archive can be read. `campaign backup`

## Export and workflow helpers

65. **Player handout builder** - Export selected in-world information without
	DM-only secrets. `handout export "festival notice"`
66. **Secret-aware exporter** - Label campaign records as DM-only or player-
	safe and block accidental secret exports. `campaign export --audience players`
67. **Printable reference sheets** - Export selected NPCs, locations, clues, or
	encounters to plain text or Markdown for printing. `export session --format markdown`
68. **Markdown campaign vault** - Keep campaign records in ordinary Markdown
	files that work with Git and text editors. `campaign init --format markdown`
69. **Campaign data importer** - Import supported JSON and CSV while reporting
	invalid rows instead of silently dropping them. `campaign import data.json --dry-run`
70. **Campaign consistency and backup command** - Run validation, report
	missing links, and create a backup before a session. `campaign doctor`

## Suggested build order

Start with tools that give value immediately and can share simple local data:

1. Campaign journal plus search
2. Session packet builder using journal, NPC, location, and encounter notes
3. Initiative upgrades for conditions, concentration, and timed effects
4. Quest, clue, and faction trackers
5. Player-safe handout and session recap exports

These foundations make later generators more useful because generated content
can be saved, found, connected to the campaign, and brought back during play.

## Design rules for the toolkit

- Every command should have `--help`, clear errors, and a non-interactive mode.
- Keep campaign data local, human-readable, and easy to back up.
- Support JSON for programmatic data and Markdown or text for DM-facing output.
- Keep DM-only secrets separate from player-facing exports.
- Label rules references with their edition and distinguish rules from table
  suggestions; let the DM override a suggestion.
- Avoid requiring an internet connection or account for core features.
- Prefer small commands that compose well, such as piping search results into
  an export, over one giant all-purpose program.
