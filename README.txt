ERedits (formerly Summoner / ERNPCedits) - standalone version of summoner.lua, plus tool tabs from the Hexinton table
===========================================================
A normal Windows program with the same window, tabs, buttons and features as summoner.lua had inside Cheat Engine.
No Cheat Engine, no cheat table, no command prompt.

BUILD   install the .NET SDK, run build.bat  ->  publish\ERedits.exe  (single file, no runtime needed)
        (build.bat needs internet the first time so dotnet can fetch the Windows runtime pack)
RUN     start Elden Ring OFFLINE with EasyAntiCheat off, run ERedits.exe (it asks for administrator rights), load into the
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

STATS TAB (new)
  Main window > "Stats": open the stats editor (one page per group). Tick only the stats you want; everything else keeps the game's values.
    Health and resources | Attack power | Defense | Damage negation | Poise and stance | Status resistance | Body parts and parry | Scaling
  - "Use these stats for new summons": every summon you queue afterwards (character list, saved custom NPCs, batch) gets them.
  - "Read from selected summon" fills the editor with what that character has now; "Apply to selected summon" gives it the editor's stats.
  - Profiles are saved in data\stat_profiles.json (Save / Delete in the editor). "Restore game rows" puts every edited param row back.
  How it is applied: NpcParam fields are written right before the spawn (backed up, restored on exit); attack power / poise damage use a
  spare SpEffectParam row attached to a free spEffectID slot of the NPC; HP, poise, stance, FP, stamina and status build-up are written into
  the character itself right after it appears and re-asserted for a few seconds. Two summons of the SAME normal NPC share its param row
  (custom NPC builds have their own row).

NO HARD-CODED CHARACTERS / ROWS (changed)
  The program no longer contains any character list, AI profile, spare row or blocked id. Everything comes from json files in the
  data folder (or next to the exe):  npc.json (who can be summoned), ai_profiles.json, custom_slots.json (spare CharaInit /
  NpcParam rows the Custom NPC builder borrows), blocked.json (characters that crash the game: [2070]).
  The files in "data" were made from the lists that used to be built in; your own versions of the same files win if they are
  in a folder that is searched first (the npc.json box, then next to the exe).

BOSSES HELD AT 1 HP / MORE PHASES / HP MULTIPLIER (fixes)
  - Many bosses are kept at 1 HP, unkillable, until a phase script in their arena runs. Summoned elsewhere that never happens.
    Option "Finish bosses held at 1 HP" (on by default): after 2 s at 1 HP the boss is finished, and its next phase from npc.json starts.
  - Any number of phases: "phase2": {..}, "phase3": {..}, "phase4": {..} (top level, or phase3 inside the phase2 object), or
    "phases": [ {phase 2}, {phase 3}, ... ]. Each phase object takes the same keys as an npc.json entry ("param", "think", "chr", "hp" ...).
  - HP multiplier: the character's other max-HP fields are now scaled by the same factor instead of being overwritten with the new
    max HP (that made the game recompute a much bigger max HP, worst with fractions like 0.5). Repeating a multiplier never compounds.

USER INTERFACE (v1.4 redesign)
==============================
The window was redesigned; every feature, button and workflow is unchanged.

  Layout     Left sidebar with the pages (Summon, Batch, Manage, Stats) and the Custom NPC builder; a page header; cards inside
             each page; the summoned-characters table underneath with a draggable divider (drag it to give the table more or less
             room); a status bar. On a narrow window the sidebar shrinks to icons and cards wrap to one column.
  Look       Dark theme with one gold accent. Ally / enemy / independent always use the same green / red / amber. Text, spacing and
             corner radius come from one place (Theme.cs), so every window, dialog, menu and tooltip matches.
  Feedback   The sidebar card shows the connection to the game; toasts confirm or report each action (and the status bar keeps the last
             message); a spinner shows while Summoner waits for the game or a summon; the table shows an empty state that tells you
             what to do next.
  Table      Columns are drawn with a side dot, an HP bar and a state indicator. Right-click a row for the actions, Del removes it.
  Keyboard   Ctrl+1..4 switch pages, Ctrl+B opens the builder, Tab / Shift+Tab move through every control with a visible focus ring,
             arrow keys work on sliders and tabs, Esc closes report windows.
  Builder    Resizable. Identity and look on top, tabs (Equipment, Face, Hair and Eyes, Face Shape, Body, Files and Debug); sliders
             that are not set are shown greyed until you give them a value.
  Display    Text and controls are DPI aware (crisp at 125%, 150%, 200%).

Source layout of the UI:  Theme.cs (colours, type, spacing)  Icons.cs  UiInputs.cs (button, check, field frame, drop-down, slider, number)
UiLayout.cs (stack, flow row, grid, cards, navigation, empty state)  UiOverlay.cs (table, toast, menu, text viewer)  Kit.cs (helpers that
build a card / field / button with the standard spacing)  MainForm.cs  BuilderForm.cs  BuilderLook.cs  StatsForm.cs


ERedits 2.0 - PART 1: TOOL TABS AND THE PLAYER TAB
  The sidebar has a new TOOLS section. Part 1 adds the Player tab (more tabs follow in later parts).
  Player tab   No Death, 1 HP, Max HP, Inf Stam, Inf FP, Inf Consum., Inf Poise, Rune Arc, One-Shot, Spawn Items, Edit Stats,
               Add 1M Runes, Set HP, Die. Ticks show the real state of the game (read back twice a second).
  Spawn Items  uses weapons.json, shields.json, armors.json, talismans.json, items.json, spells.json, incantations.json and
               ashes_of_war.json from your data folder, or any id typed by hand. Weapon levels the game does not have are refused.
  Edit Stats   level (worked out from the attributes), 8 attributes, runes, NG+, death count, Scadutree / Spirit Ash levels,
               and the level-up cap (99 -> 1000).
  Player tab > Diagnostics > Show addresses lists every game address found for the tools (send it if something does not work).
  The old summoner.cfg is read once; settings are now kept in ERedits.cfg.

ERedits 2.0 - PART 2: TORRENT AND ENEMIES TABS
  Torrent   No Death (PlayerHorseNoDead flag), Torrent Anywhere (the table's Ride Anywhere code patch, switched back on exit of the
            tick), No Gravity and No Map Collision (applied to the horse's own character; mount or summon Torrent first).
  Enemies   No Death (All No Dead flag), Disable AI (All No Update AI flag).
  Not included: "Repeat Last Action" and "No Rykard Mega Attack" - the Hexinton table has nothing for them.

ERedits 2.0 - PART 3: MOVEMENT AND TELEPORT TABS (+ unique Ash of War weaponID fix)
  Movement  No Gravity, No Map Collision (both read back from the game), No Clip (the table's two code hooks; W A S D, Space up,
            Ctrl down, steered by the camera, only while the game window is in front; speed box), Forward and +X -X +Y -Y +Z -Z
            nudges (Ctrl x5, Shift x20, Alt x100). Free Camera and Player control are not in yet.
  Teleport  your world coordinates, Teleport to typed coordinates, Use current position, 5 saved slots (kept in ERedits.cfg).
            Uses the table's own conversion from world to local coordinates.
  Ash of War debug now also prints what was read from unique_ash_of_war.json (entries, how many had a weaponID, keys found).

ERedits 2.0 - unique Ash of War fix 2
  unique_ash_of_war.json: "weaponID" is now the weapon that OWNS the skill. The picker shows that weapon's name, and the skill (art id)
  and the behaviour set are both taken from it. Entries without weaponID (or with 0) still use their "id" weapon.

ERedits 2.0 - PART 4: HITBOXES AND MESH VIEWERS TABS
  Hitboxes       View A, View B (the table's "Damage management by inuNorii": Debug sphere display / Debug sphere display 2, DamageCtrl +A0 / +A1).
                 More hit draws from the table: Attack Info (DamageCtrl +A2), Farthest Attack Point (+A3), Head Hitbox (CHR_DBG +67), Head Draw (CHR_DBG +100).
  Mesh Viewers   Character Mesh (ChrDbg > All Draw Hit, CHR_DBG +66).
                 Collision Mesh A / Collision Mesh B / Change Colours: the table's "Hit Collision Display" code patch, ported like Torrent Anywhere.
                 A = blue (patched byte 01), B = green (02); the game shows one at a time, Change Colours flips between them. The patch is put back
                 when unticked and when ERedits closes. It is only applied when the code after the instruction matches too (see below).
                 Hide Models: writes 0 to the table's draw-group bytes Show Map, Show Geom Lv1 - Lv11, Show Chr and Show Grass (GroupMask/Hitbox by Pavuk)
                 and puts the old values back. Draw groups: all 18 of Pavuk's bytes as switches (ticked = byte is not 0).
  All switches are single bytes, read back twice a second like the Player tab's. Signatures are the table's own (DamageCtrl, CHR_DBG, GroupMask).

  NOT included (the Hexinton table has no record for them): Poise view, Sound view, Events view, Targeting view and the Reduced Targeting slider.
  The only things in the table with those words are an external overlay program (Display Target's Status / ciui.exe) and the unrelated
  Omission switches; neither is a game debug-draw flag. If you have the address or signature from another tool, they can be added the same way.

  The table lists "Hit Collision Display" under "WIP and Outdated". The table's signature is only 7 bytes, so ERedits also requires the 13 bytes
  of code that follow the instruction (from the table's own listing). If your game build changed that code, Collision Mesh says the display
  code was not found and nothing is written. Player tab > Show addresses lists what was found.
  NOT tested in the live game by the author: which byte draws what can differ between game builds; the tick always shows the real byte.


ERedits 2.1 - STAT EDITOR SIZING, CUSTOM TAB, APP ICON, CUSTOM NAMES, WORLD CONNECTION
  Stat editor   Rows are as tall as their name and hint need: long stat names wrap instead of ending in "...", the grey hint is never
                cut (on a narrow window it moves under the controls), and the group list on the left widens to fit its longest name.
                Builder tabs squeeze their padding on a narrow window so every tab stays visible.
  Custom tab    New sidebar page. Add your own Button, Toggle, Number box, Live value or Note. Each one reads / writes a game address:
                  eldenring.exe+3D5DF38,10,20   (hex; the commas after the first part are pointer offsets, like Cheat Engine)
                Value types: byte, short, int, float, long. Elements are saved in data\custom_ui.json (edit it by hand if you like,
                then "Reload from file"). Toggles show the real value in the game. Buttons need your character in the world.
  App icon      Custom tab > App icon: choose an .ico or .png (remembered in ERedits.cfg), or drop icon.ico / icon.png into data\.
                The icon of ERedits.exe itself comes from ERedits.ico in the project (ApplicationIcon in the .csproj): replace that
                file with your own .ico and run build.bat.
  Custom names  The name is now written into the game's texts BEFORE the character is created (the summon waits a few seconds the first
                time a name is used), and it is checked about once a second: when the game puts its own text back (teleport, grace,
                loading screen) the custom name is written again; if the memory was reused the name is searched for again.
                A name longer than the spare row's text is still cut to that length (the game's text cannot grow).
  World         Teleporting, sitting at a grace and loading screens no longer count as "not in the world". The connection is kept,
                the window says "Game: loading - reconnects by itself", summons are not judged dead and queued spawns wait, and nothing is
                written into the player while the game is tearing it down. ERedits never switches to another eldenring.exe once it
                has been in the world.
  NOT TESTED in the live game by the author of this change (no compiler / game available): build.bat, then try Stats, Custom, a teleport
  and a grace. If something is off, send ERedits_debug.txt.


ERedits 2.2 - BOSSES TAB (boss revival)
  Bosses tab   Bring defeated bosses back, or mark them defeated again. Made from the Hexinton table: World / Npc Flags > Revive Bosses (one
               flag per boss) and Revive/Kill ALL Bosses / Revive/Kill all in Area (bulk writes). 204 bosses: 167 base game (Malenia included, with her own flags),
               37 Shadow of the Erdtree.
  How it works Every boss has a defeated flag in the game's event-flag memory: one bit of the byte at [[EventFlagMan]+28] + offset
               (EventFlagMan is found by the table's own signature). 0 = alive, 1 = defeated. Revive clears the bit and the table's child flags
               for that boss (the DLC bosses have several); Mark defeated sets them again. Each write is checked by reading it back.
               Malenia: Revive clears all five of her flags (killed, encountered, first encounter x2, cocoon); Mark defeated only sets "killed".
  The list     Search box, Area box and Alive / Defeated filter. The State column is read from the game twice a second (only while the tab is
               shown). Select one or more bosses, then Revive selected / Mark defeated.
  Many at once Revive area / Mark area defeated (uses the Area box), and whole-game buttons for the base game and for the DLC. They ask for
               confirmation, like the table's warning. "Table bulk method" (off by default) makes the base-game area and whole-game buttons use
               the table's own scripts instead: one 4-byte write per boss (0 = revive, 255 = defeated), which also changes the flags next to the
               boss flag. The table has no bulk scripts for the DLC, so those buttons always change the exact flag bits.
  Data file    data\bosses.json (found in data\ or next to the exe). Offsets are hex strings, bit is 0-7. "also" lists a boss's child flags
               ("onKill": false = only cleared when reviving). "bulk" / "all" are the table's bulk offsets. Edit it and press Reload.
  Notes        A revived boss comes back when its area loads again: rest at a grace, or travel away and back. Load into the world first (flags
               written on the title screen are replaced by the save). The table itself gives three pairs of bosses the same flag (Alabaster Lord =
               Onyx Lord (Royal Grave Evergaol), Night's Cavalry (Liurnia North) = Rennala, Godskin Apostle (Dominula) = Wormface); the tab lists
               them under the list. If you know the right flag for one of them, fix its offset in bosses.json.
  NOT TESTED in the live game by the author of this change (no compiler / game available): build.bat, then try Revive on one boss, rest at a
  grace, and check the State column. If the tab says EventFlagMan was not found, Player tab > Show addresses lists the signatures.


ERedits - SUMMON LIMITS, CUSTOM NAMES AND BUILDER WINDOW
  Summon count   One request now takes up to 40 copies (was 10); press Summon again for more, there is no limit on the total. Copies stand on
                 rings about 2.6 m apart (a ring that would be more crowded is split into outer rings), so a large group no longer stands inside
                 each other. The follow ring around you spreads the same way.
  Finding the    The new character used to be looked for in the first 64 entries of the game's character array only, and any unclaimed character
  new character  near the expected spot could be taken for it (a world enemy then ended up as your "summon"). Now the array is read in full, the
                 characters that exist are noted just before the spawn request, and only a NEW character near the spot is accepted. The old rule is
                 used only for the second half of the wait, as a fallback. The wait for one spawn is 12 s (was 8 s).
  Table quirk    The table's spawn script writes a flag into the character array at a wrong place from the third spawn on (it adds the old index to
                 the new one); that could land on a living character's entry. ERedits now writes it only into the right slot and only when empty.
  Spare rows     Spare CharaInit and NPC rows used to be handed out once per build for the whole session, so after as many different builds as there
                 were rows the next ones got the AI's name (no spare NPC row) or, worse, shared the FIRST CharaInit row (two builds overwrote each
                 other's equipment). Now a row stays with its build only while a character of that build is alive or queued; after that the row
                 goes to the next build. Copies of one build always share one row. What stays limited is the number of DIFFERENT custom builds
                 alive at the same time: it equals the number of rows in custom_slots.json ("charaInit" / "npcSlots"). If you need more at once,
                 add rows that exist in your game there. When none is free the status line now says so (and which builds hold them) instead of
                 silently showing the AI's name.
  Custom names   The status line says why a custom NPC shows the AI's name: no "npcSlots" in custom_slots.json, none of the listed rows exist,
                 all rows busy, or the row could not be written. A name longer than the spare row's text is still cut (the game's text cannot
                 grow) and the status says to what length. Two rows with the same name text are no longer both kept (the second one would
                 have silently got the first one's name). Giving a spare row to another build re-uses the memory places found before instead of
                 searching the game's memory again (the first name still needs the search; later ones are instant).
  Builder window The window size is now the OUTER size and is chosen on the screen of the main window (it was the client size on the primary
                 screen, so the bottom could be off screen). The tab strip below the top card is repositioned whenever that card changes height
                 (before only when the window was resized, so tabs stayed under it until you reshaped the window), and the layout is run again
                 once the window is shown. The Equipment page cannot scroll, so the window's minimum height is raised to what it needs; on a
                 screen too small for that the builder opens maximized.
  NOT TESTED in the live game by the author of this change (no compiler / game available): build.bat first. Then summon 12-20 copies of one
  NPC, then several different custom builds one after another, and open the builder on a small or scaled screen. If a spawn still fails, send
  ERedits_debug.txt and the status text.


ERedits - NAMED ANIMATIONS IN npc.json, AND "HIDE MY CHARACTER ONLY"
=====================================================================
  Animations in npc.json   Every animation a summon plays can be kept inside npc.json, in the entry of the character that played it, so
                           the ids are there to use later (play them again, put them in "play" / "stuck", look them up) instead of being
                           guessed or kept in another document. It is added to the same "anim" object the entry already has:

      "Messmer the Impaler": {
        "param": 53100000, "think": 53100000, "chr": "c5310",
        "phase2": {
          "param": 53101000, "think": 53101000, "chr": "c5310",
          "anim": { "stuck": [], "play": [], "delay": 2,
                    "saved": [ { "id": 4000, "name": "Phase 2 fire" } ] },
          "with": [ { "name": "Messmer's Serpent", "param": 54100000, "chr": "c5410",
                      "anim": { "stuck": [], "play": [], "saved": [ { "id": 7000, "name": "Serpent bite" } ] } } ]
        },
        "anim": { "stuck": [], "play": [], "delay": 2,
                  "saved": [ { "id": 3000, "name": "Spawn" }, { "id": 20010, "name": "Thrust" }, { "id": 20011, "name": "" } ] }
      }

    - Each phase ("phase2", "phase3" ...) and each companion ("with") keeps its own list, because they are other characters.
    - "saved" is only a library: it never changes how the character is summoned. "stuck", "play" and "delay" work as before.
    - The name can be empty; fill it in by hand or from the Manage tab. Names are not case sensitive.
    - A character that is not in npc.json yet (a typed cNNNN:param) gets a new entry. Custom NPC builds and locked-on characters have no
      npc.json entry, so nothing is saved for them (the status line says so).
    - Written to the npc.json in the Manage tab's box (else the first one found, else data\npc.json next to the exe, i.e. publish\data\npc.json).
      The first time ERedits changes a file it keeps the original as npc.json.bak. Entries keep their keys and order; an entry written as
      [param, think, chr] becomes the object form { "param": .., "think": .., "chr": .. } when it gets animations.

  Manage tab > Selected character (pick a row in the table first)
    Animation ID or name   a number (20010, a000_020010) or a name you saved; Play on selected understands both.
    Name + Save anim       keeps that id (and the name) in the character's entry.
    Save seen anims        keeps every animation the character played so far (names empty).
    Saved anims            lists what npc.json holds for the character, and what was seen but is not saved yet.
    Anim log               the animations seen, with their saved names in brackets.
  Manage tab > Behaviour > "Record animations in npc.json while summons fight"   (off by default)
    On: every new animation a summon plays during the fight is added to its entry within about 5 seconds (and when it is removed / ERedits closes).

  Mesh Viewers > Hide models > "Hide my character only"
    Hides your own character's model and nothing else (enemies, NPCs, summons and the map stay drawn). "Hide Models" next to it still hides
    everything. It uses the table's "Model depth (Character Size)" values of your character (the same three floats the Builder's size uses):
    they are set to a tiny size and re-written about 40 times a second, because the game resets them on some animations and a new character
    appears after a teleport. Unticking (or closing ERedits) puts the old size back.
  NOT TESTED in the live game by the author of this change (no compiler for Windows / no game available): build.bat, then summon a boss from
  npc.json, fight it with Record animations on, open npc.json; and tick Hide my character only (it needs you loaded into the world).


ERedits - ANIMATION LOCK, DROP-DOWN AND SORTING
  Lock        "anim": { ..., "locked": true }  stops ERedits from adding or renaming animations in that anim object (Record animations, Save anim,
              Save seen anims all say it is locked). A lock on the entry also covers its phases and companions unless one of them says
              "locked": false. Manage tab > Lock / unlock saving flips it for the selected character; Saved anims shows [LOCKED].
  Drop-down   Manage tab > Selected character > "Saved animations": open it to list the character's animations sorted by id (names shown;
              animations only seen so far are marked). Picking one fills the Animation ID and Name boxes, then press Play on selected.
  Sorting     "saved" is kept sorted by id every time ERedits writes it; the drop-down, Saved anims and "Seen but not saved" are sorted too.
  NOT TESTED in the live game (the JSON logic was tested on its own; the window code was not compiled here): run build.bat first.
