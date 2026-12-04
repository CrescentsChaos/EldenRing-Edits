Summoner (ERNPCedits) - standalone version of summoner.lua
===========================================================
A normal Windows program with the same window, tabs, buttons and features as summoner.lua had inside Cheat Engine.
No Cheat Engine, no cheat table, no command prompt.

BUILD   install the .NET SDK, run build.bat  ->  publish\Summoner.exe  (single file, no runtime needed)
        (build.bat needs internet the first time so dotnet can fetch the Windows runtime pack)
RUN     start Elden Ring OFFLINE with EasyAntiCheat off, run Summoner.exe (it asks for administrator rights), load into the
        world. The title bar shows the game state; when it says "in the world - ready" use the SUMMON buttons.

WHAT IS IN THE WINDOW (all of summoner.lua v1.3)
  Summon tab    search / character / live NpcParam row / custom text, count, distance, HP x, team id, invincible,
                allies teleport to me, SUMMON ALLY / ENEMY / INDEPENDENT, locked-on target buttons (Ally / Enemy /
                Independent), saved custom NPC builds with the Builder window
  Batch tab     one summon per line, save / load squad files
  Manage tab    side, heal, revive, bring, kill, invincible, HP multiplier, team id, play / release animation, animation log,
                everyone buttons (heal / revive / bring / provoke / kill / release), remove selected / clear fallen /
                kill and clear all, auto-revive, phase 2 chaining, independents ignore me, ally / enemy / independent team
                numbers, npc.json path with Browse / Reload
  List          summoned characters with HP, team (now / orig), distance, state and current animation
  Builder       weapons, shields, armor, talismans, spells, items, stats, level, team, name, Ash of War and unique skills,
                AI profile / NPC id, save to custom_npc.json, game rows are restored on Restore / exit

HOW IT TALKS TO THE GAME
  The table's records are replaced by plain memory reads / writes from this program: the global pointers are found by
  signature (the table's own patterns), the spawn one-shot and the lock-on hook do the same thing the table's scripts did.
  Struct offsets default to summoner.lua's (game 1.17.1). If an update moves one, put only that field in data\offsets.json
  (decimal numbers), e.g.  { "SpawnStruct": 124488 }  - no rebuild needed.

FILES
  A data folder is created next to the exe (README, examples). npc.json, weapons.json, custom_npc.json ... are found in
  data\, next to the exe, or wherever the boxes point. The last npc.json path and builder folder are remembered in summoner.cfg.

NOTE  The window is laid out in fixed pixels like the Cheat Engine one; on a scaled (high DPI) display Windows enlarges it.

WORLD CONNECTION (fix)
  - If more than one eldenring.exe is running, Summoner now attaches to the one with a window / the biggest memory use, and
    if that one has no world after 8 s it checks the other eldenring.exe processes and switches to the one that is in the world.
  - summoner_debug.txt now lists every eldenring.exe process (pid, window title, memory, start time) and marks the attached one.

CUSTOM NPC SPEED (fix)
  - Giving a custom NPC its name needs a search of the game's memory (seconds). It now runs in the background, so the window
    no longer freezes / shows "Not Responding". The first summon of a new name may show the old name for a few seconds; Save in
    the Builder starts the search early. A search that finds nothing is not repeated for 2 minutes (it used to repeat on every summon).

LOOK: FACE AND BODY (v1.4)
  New tabs in the Builder: Face, Hair and Eyes, Face Shape, Body. Every box is one byte (0-255) of a FaceParam row, shown under a
  straightforward name (Skin Color Red, Hair Style, Brow Ridge Height, Head Size ...); the game's own field name (skin_color_R,
  hair_partsId, faceGeoData00, chrBodyScaleHead ...) is in the tooltip. Blank = keep the base face's value.
  Colours have a swatch that opens a colour picker. Look preset: Marika, Miquella, Kratos, Joker, Blank. Clear look removes everything.
  Fill from game reads the real values of the face the build starts from. Base face row = start from another FaceParam row.
  How: a spare FaceParam row (highest row no game NPC uses) is filled, and the build's spare CharaInit row is pointed at it with
  npcPlayerFaceGenId (+A4). Restore game rows / closing Summoner puts everything back. Saved in custom_npc.json as "face" / "faceBase".
  Files and Debug tab > Look debug: Check face table, Face rows, Values in use (real hair/beard/decal numbers, normal body scale),
  Dump row, Last apply log, Save log to file (summoner_look_debug.txt), verbose field log, fresh spare row per summon, typed spare row.
  NOT tested in the live game by the author: if a face does not change, follow the hints on the Debug tab.

FACE DATA IN custom_npc.json (full face for every NPC, straightforward names)
  - Every value is saved under its straightforward name, grouped like the builder's tabs and sections:
        "face": { "Face": { "Skin": { "Skin Color Red": 158, ... }, ... }, "Hair and Eyes": { ... }, "Face Shape": { ... }, "Body": { ... } }
    Hand-editing works with the grouped layout, with one flat list of names, and with the old game names (skin_color_R, faceGeoData00 ...):
    all of them load. The next Save rewrites the file in the grouped layout. A name that matches no field is ignored (Load shows a note
    with the first one) and is gone from the file after the next Save.
  - Save writes the COMPLETE face of every NPC in the file, not only the edited one: each of the 234 face values an NPC has no value for
    is read from the face it starts from in the game (its Base face row, else its AI profile's face) and stored. Values an NPC already
    has are never changed. This needs the game attached, so press Save while loaded into the world; with no game the file keeps what it
    has and the status line says how many NPCs still lack their full face.
  - Not stored: the 6 bytes at FaceParam +0x6B to +0x70, which the table does not name.
