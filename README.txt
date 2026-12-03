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
  New tabs in the Builder: Face, Hair and Eyes, Face Shape, Body. Every box is one byte (0-255) of a FaceParam row, shown under the
  game's own field name (skin_color_R, hair_partsId, faceGeoData00, chrBodyScaleHead ...). Blank = keep the base face's value.
  Colours have a swatch that opens a colour picker. Look preset: Marika, Miquella, Kratos, Joker, Blank. Clear look removes everything.
  Fill from game reads the real values of the face the build starts from. Base face row = start from another FaceParam row.
  How: a spare FaceParam row (highest row no game NPC uses) is filled, and the build's spare CharaInit row is pointed at it with
  npcPlayerFaceGenId (+A4). Restore game rows / closing Summoner puts everything back. Saved in custom_npc.json as "face" / "faceBase".
  Files and Debug tab > Look debug: Check face table, Face rows, Values in use (real hair/beard/decal numbers, normal body scale),
  Dump row, Last apply log, Save log to file (summoner_look_debug.txt), verbose field log, fresh spare row per summon, typed spare row.
  NOT tested in the live game by the author: if a face does not change, follow the hints on the Debug tab.

BOSS HEALTH BAR (v1.4)
  Summon tab > Options > "Show boss health bar on summons" (remembered). When ticked, each new summon (not its companions) gets an event
  entity id of its own (9990000 + n) and, half a second after it appears, Summoner calls the game's own "display boss health bar"
  function (the same one the table's DisplayBossHPBar script calls, found by the same byte patterns). One bar at a time (slot 1): the
  newest summon takes it. Removing / killing and clearing summons hides it. Untick the box to summon without a bar.
  Files and Debug tab > "Boss bar check" shows whether both functions were found and checked as real function starts, and the last call.
  Not tested in the live game by the author. If the check says "refused", send that text; Summoner never calls an address it could not verify.
