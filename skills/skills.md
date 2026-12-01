# Elden Ring Cheat Table — Skills Reference

Everything needed to write new scripts against `eldenring_all-in-one_Hexinton-v8_0_4_1.CT` (Team Hexinton table, **game 1.17.1 = FileVersion 2.7.1.0**). Written so a script author (human or AI) can build new features without re-reading the 8.8 MB table.

Companion files (generated straight from the table, exact values):

| File | Contents |
|---|---|
| `skills_ref_character_data.md` | Every player/character memory record with its pointer chain (stats, flags, equipment, gestures, face, effects...) |
| `skills_ref_flags.md` | ~1,700 world/NPC event flags: byte offset + bit (bosses, graces, maps, cookbooks, buildings, endings...) |
| `skills_ref_ids.md` | ID → name lists: weapons, armor, talismans, goods/spells, ashes of war, graces (warp IDs), spawnable chr IDs, NPC param IDs, team/chr types |
| `skills_ref_params.md` | All param tables (Weapon, NpcParam, SpEffect, Bullet, Attack, ...) with every field name/type/offset |
| `skills_ref_symbols.md` | Every symbol the table registers (`WorldChrMan`, `AddSoul`, `Warp`, `itemgib`, `LastLockOnTarget`, ...) and where |
| `skills_ref_records.md` | Index of all 817 Auto Assembler records (ID, name, kind, tree path) = the feature list |

---

## 0. Ground rules

* **Single-player/offline only.** EAC must be disabled (the table refuses to enable if `EasyAntiCheat_EOS.exe` runs). Never use any of this online.
* The master record **`[ Enable ]` (ID 1337092247) must be ACTIVE** before anything else. It: checks EAC/version, AOB-scans all manager pointers and registers them as symbols, defines helpers (`disableMemrec`, param access, item-give), builds the param patcher. Scripts that use `WorldChrMan`, `GameDataMan`, etc. fail otherwise.
* The table is version-locked. It warns if the game version != 1.17.1. Offsets/AOBs change on game patches — re-verify before trusting this document on another version.
* Scripts written outside the table (like `boss_brawl.lua`) run in CE's Lua engine (Table → Show Cheat Table Lua Script) and rely on the table's symbols/records/functions being present.

---

## 1. Core concepts

### 1.1 Pointer-chain notation
`[X]+N` = read the pointer stored at address X, then add N. Chains in the companion files are already folded to this notation (the table stores offsets bottom-to-top).
Lua helper used everywhere:
```lua
local function rp(a) if not a or a==0 then return nil end local v=readPointer(a) if not v or v==0 then return nil end return v end
local W = rp(getAddressSafe("WorldChrMan"))        -- WorldChrMan instance
```
Evaluate a whole chain string with `getAddressSafe("[[[[WorldChrMan]+10EF8]+0]+190]+68")` (returns the final address) — the table itself does this (`PlayAnimation`).

### 1.2 Symbols (AOB-scanned static pointers)
The master script registers each as the **address of a static pointer slot**; `readQword("Name")` gives the manager object.
| Symbol | AOB pattern | offset | additional |
|---|---|---|---|
| `WorldChrMan` | `48 8B 05 ?? ?? ?? ?? 48 85 C0 74 0F 48 39 88` | 3 | 7 |
| `GameDataMan` | `48 8B 05 ?? ?? ?? ?? 48 85 C0 74 05 48 8B 40 58 C3 C3` | 3 | 7 |
| `NetManImp` | `48 8B 05 ???????? 80 78 ?? 00 ???? 48 8D 9F ???????? 48 8B 03` | 3 | 7 |
| `CSRegulationManagerImp` | `48 8B 0D ? ? ? ? 48 85 C9 74 0B 4C 8B C0 48 8B D7` | 3 | 7 |
| `PARAM` | `48 8B 0D ?? ?? ?? ?? 48 85 C9 0F 84 ?? ?? ?? ?? 45 33 C0 BA 8E 00 00 00` | 3 | 7 |
| `EventFlagMan` | `48 8B 3D ???????? 48 85 FF ???? 32 C0 E9` | 3 | 7 |
| `FieldArea` | `48 8B 0D ?? ?? ?? ?? 48 ?? ?? ?? 44 0F B6 61 ?? E8 ?? ?? ?? ?? 48 63 87 ?? ?? ?? ?? 48 ?? ?? ?? 48 85 C0` | 3 | 7 |
| `MapItemMan` | `48 8B 0D ???????? C7 44 24 50 FF FF FF FF C7 45 A0 FF FF FF FF 48 85 C9 75 2E` | 3 | 7 |
| `CSFlipper` | `48 8B 0D ???????? 80 BB D7 00 00 00 00 0F 84 CE 00 00 00 48 85 C9 75 2E` | 3 | 7 |
| `GameMan` | `48 8B 05 ???????? 80 B8 ???????? 0D 0F94 C0 C3` | 3 | 7 |
| `CSLuaEventManager` | `48 8B 05 ?? ?? ?? ?? 48 85 C0 74 ?? 41 BE 01 00 00 00 44 89 75` | 3 | 7 |
| `hudngaddr` | `8B 7B 64 48 85 C9` | -4 | 0 |
| `DamageCtrl` | `48 8B 05 ???????? 49 8B D9 49 8B F8 48 8B F2 48 85 C0 75 2E` | 3 | 7 |
| `MapLight` | `48 8B FA 0F 28 05 ?? ?? ?? ?? 48 8B D9 66 0F 7F 45 C7` | 6 | 10 |
| `CHR_DBG_FLAGS` | `80 3D ?? ?? ?? ?? 00 0F 85 ?? ?? ?? ?? 32 C0 48` | 2 | 7 |
| `CHR_DBG` | `48 8B 05 ?? ?? ?? ?? 41 83 FF 02 ?? ?? 48 85 C0` | 3 | 7 |
| `EmkSystem` | `48 8B 05 ???????? 4C 8B 74 24 ?? 48 8B 7C 24 ?? 48 8B 74 24 ?? 48` | 3 | 7 |
| `MsbPointMan` | `48 8B 0D ???????? 41 B0 01 BA 23000000 E8 ???????? 84 C0` | 3 | 7 |
| `WorldMapMan` | `48 8B 0D ???????? E8 ???????? 0FB6 5D 90 84 C0 41 0F44 DD` | 3 | 7 |
| `WorldHitMan` | `48 8B 05 ?? ?? ?? ?? 48 8D 4C 24 ?? 4889 4c 24 ?? 0F 10 44 24 70` | 3 | 7 |
| `WorldNaviMeshManager` | `48 8B 0D ?? ?? ?? ?? 0F B6 84 24 ?? ?? ?? ?? 4C 8D 8C 24 ?? ?? ?? ?? F3 0F 10 05` | 3 | 7 |
| `WorldGeomMan` | `4C 39 3D ?? ?? ?? ?? 0F 84 ?? ?? ?? ?? 4C 89 60 ?? 41 83 CC FF 4C 89 70 ?? 0F 29 ?? ?? 44 0F 29 ?? ?? F3` | 3 | 7 |
| `WorldTalkMan` | `48 8B 05 ???????? F3 0F 10 88 ???????? 0F 57 C0 48 8B 47` | 3 | 7 |
| `WorldWaypointMan` | `48 8B 35 ???????? 49 8B 06 48 8B FE 48 8B D8` | 3 | 7 |
| `WorldObjActMan` | `48 8B 0D ???????? E8 ???????? 48 8B 5F ?? 48 89 5F ?? 48 8B 6C 24 ??` | 3 | 7 |
| `WorldSfxMan` | `48 8B 05 ???????? 48 8D 4D 98 48 89 4C 24 60` | 3 | 7 |
| `WorldSoundMan` | `48 8B 05 ???????? 48 8D 4D 30 48 89 4C 24 38 0F 10` | 3 | 7 |
| `WorldAiMan` | `48 8B 0D ???????? 4C 8D 44 24 38 B2 07 E8 ???????? C7` | 3 | 7 |
| `WorldAreaWeather` | `48 8B 15 ???????? 32 C0 48 85 D2 ???? 8B 82` | 3 | 7 |
| `WorldAreaTime` | `48 8B 05 ???????? 48 85 C0 ???? C6 40 ?? 01 48 8B 05` | 3 | 7 |
| `ChrSpawnCmpAddr` | `80 3D xx xx xx xx 00 0F 28 F0 74 xx 0F 57 C9` | 2 | 7 |
| `Bullet_Man` | `48 8B 0D xx xx xx xx E8 xx xx xx xx 48 8D 44 24 xx 48  89  44  24 xx 48 89 7C 24 xx C7 44 24 xx x xx xx xx 48` | 3 | 7 |
| `CsDlc` | `48 83 3D ?? ?? ?? ?? 00 75 27 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 4C 8B C8 4C 8D 05 ?? ?? ?? ?? BA B4 00 00 00 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? C6 40 42 01 BA 01 00 00 00 41 B8 F4 01 00 00 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? EB 02` | 3 | 8 |

Other fixed symbols: `LocalPlayerOffset = 0x10EF8`, `CHRSP = 0x1E640` (defines in the master script).
Executable-relative code is addressed as `eldenring.exe+RVA` (e.g. menu functions, see §6.5).

### 1.3 The two ways to talk to the game
1. **Write data**: change values/flags/params directly (`writeInteger`, `writeBytes`, ...). Instant, no code injection.
2. **Call a game function**: build a tiny stub with Auto Assembler (`alloc` + AOB-found function), then run it with `createthread(Stub)` or `executeCode`/`executeCodeEx`. Used for: give item, add runes, warp, apply effect, open menus, play animation, spawn character, spawn projectile.

### 1.4 One-shot trigger idiom (very common in the table)
Record is ticked → script runs (`createthread(...)` or a Lua call) → a timer unticks the record again:
```lua
function disableSelf(sender) sender.destroy(); memoryrecord_unfreeze(getAddressList().getMemoryRecordByDescription("Invoke Warp")) end
local t=createTimer(nil); t.OnTimer=disableSelf; t.Interval=1000; t.Enabled=true
```
Master helper: `disableMemrec(memrec_or_id_or_description, delayMs_or_function_or_address)`.
To trigger from your own Lua: set the input symbol, then `getAddressList().getMemoryRecordByID(ID).Active=true` (or `createthread(sym)` via `autoAssemble`).

### 1.5 Hook idiom (code injection that stays on)
```
aobscanmodule(Name,eldenring.exe,<AOB>)   // find
alloc(newmem,$1000,Name)                  // cave near the target
newmem: ...original instr + your code... jmp return
Name: jmp newmem / nop            // patch
registersymbol(Name)              // + registersymbol your variables (data stored in the cave)
[DISABLE] restore original bytes, dealloc, unregistersymbol
```
Examples: `Targeted Enemy` (stores lock-on target), FreeCam (`camadr`), `Selected Item`, almost every "Unlimited ..." script.

---

## 2. Game object model (verified in the table)

### 2.1 Player & world
| What | Chain |
|---|---|
| WorldChrMan | `[WorldChrMan]` |
| Player ChrIns (via holder) | `[[[WorldChrMan]+10EF8]+0]` (holder pointer at +10EF8, then the ChrIns at +0 of it; used by all `LocalPlayerOffset` records and by AddSoul) |
| Player ChrIns (alt) | `[[WorldChrMan]+1E508]` — the table's own comment: *"WorldChrMan -> PlayerIns -> ChrModules"* (PlayAnimation), used by ApplyEffect and Kill Character as a **direct ChrIns pointer**. Some table records add an extra `+0` hop after it; if a read looks wrong try both. |
| Player's PlayerGameData | `[[[[WorldChrMan]+10EF8]+0]+580]` (AddSoul passes this) |
| GameDataMan | `[GameDataMan]`; player stats at `[[GameDataMan]+8]+off` (Level +68, Vigor +3C, Mind +40, End +44, Str +48, Dex +4C, Int +50, Fai +54, Arc +58, Humanity +64, name string +9C) |
| Bloodstain | `[[GameDataMan]+48]`: X +0, Y +4, Z +8, runes +34, map +38 |
| Play time / deaths / NG+ | `[GameDataMan]+A0` / `+94` / `+120` |
| Last grace / target grace | `[GameMan]+B30` / `+B3C` |
| Region / map id | `[FieldArea]+E4` / `+2C` |
| Event flags | `[[EventFlagMan]+28]` (+byte offset, bit) — §5 |
| Inventory/Params | `CSRegulationManagerImp`, `PARAM` — §7 |

### 2.2 ChrIns layout (works for player, enemies, bosses, NPCs)
From the table's "Targeted Enemy" (`[LastLockOnTarget]` = ChrIns of the current lock-on) and NPC Manager records:

| Offset | Meaning | Type |
|---|---|---|
| +0x08 | handle / local id | int32 |
| +0x28 → +0x124 | NpcId; +0x28 → +0xA8 model id string; +0x150 | |
| +0x58 | ChrCtrl-like block: flags at `[+58]+E8` bit5 = **SetEnableAI**, `[+58]+F0` bit3 = disable map collision; `[[+58]+C8]+24` = "dead" byte | ptr |
| +0x60 | param id | int32 |
| +0x68 | ChrType (0 host,1 white phantom,2 dark spirit,3 ghost; NPCs use other values) | int32 |
| **+0x6C** | **TeamType / "Alliance"** — decides who is hostile to whom (§2.3) | byte |
| +0x74 | global id | int16 |
| +0x190 | **ChrModules** → | ptr |
| +0x190 → +0x00 | data module: **HP +138, MaxHP +13C, BaseMaxHP +140/144, FP +148, MaxFP +14C, SP +154, MaxSP +158**, flags byte +19B (bit0 NoDead, bit1 NoDamage, bit2 NoFP, bit3 NoStamina) | |
| +0x190 → +0x08 | action module (roll/block/parry bits at +40/+44) | |
| +0x190 → +0x18 | animation module (current animation id +0x40) | |
| +0x190 → +0x20 | resistance module: Poison +10/max +2C, Rot +14/+30, Bleed +18/+34, Blight +1C/+38, Frost +20/+3C, Sleep +24/+40, Madness +28/+44 | |
| +0x190 → +0x28 | behavior module: anim speed +17C8; hkbCharacter = `[[+190]+28]+10` then `+30` (see PlayAnimation); idle animation lives at `[[+190]+58]+18` | |
| +0x190 → +0x40 | super-armor: poise +10, max +14, break +20, recover +1C | |
| +0x190 → +0x48 | toughness | |
| +0x190 → **+0x68** | **physics module: position floats at +0x70 (X), +0x74 (vertical in game), +0x78; azimuth sin/cos at +0x54/+0x5C**; "init pos" +0x140; also gravity-disable byte at +0x1D3. A second copy of the position lives at `[[[+68]+A8]+18]+0x80` (chunk coords at +0xD0) — write BOTH when teleporting a character. | |
| +0x178 | SpecialEffect module (used by ApplyEffect) | |
| +0x1C4/+0x1C5/+0x1C8/+0x1C9/+0x1CA | flag bytes (Kill Character = bit7 of +1C5; ToggleDraw; NoUpdate...) | |
| +0x520/+0x521/+0x522 | NoHit/NoAttack/NoMove/DrawHit bits; NoUpdate; NoGoodsConsume | |
| +0x570 | equipment: `[+570]` +39C..3B0 weapons, +3CC..3D8 armor, +3E0..3EC accessories | |
| +0x580 | PlayerGameData (players) | |
| +0x590 | NpcThinkParamID | int32 |
| +0x6B0.. | (player) global coords X/Y/Z +6B0/+6B4/+6B8, radian +6BC, MapID +6C0; last good coords +6C4.. | |

Coordinate naming caveat: the table labels `+0x74` "Z" and `+0x78` "Y". Treat +0x74 as **height (up)** and X/+0x78 as the horizontal plane when you move things.

### 2.3 TeamType / ChrType (ChrIns+0x6C / +0x68)
`0 None, 1 Live, 2 White Ghost, 3 Black Ghost, 4 Grey Ghost, 5 Wandering Ghost, 6 Enemy, 7 Boss, 8 Ally, 9 Hostile Ally, 10 Decoy, 11 Decoy-like, 12 Battle Ally, 13 Invader, 14 Neutral, 15 Charmed, 16-18 Invader, 19 Host, 20 Co-op, 21 Hostile, 22 Wandering Phantom, 23 Enemy 1, 24 Enemy 2, 25 Strong Enemy, 26 Friendly NPC, 27 Hostile NPC, 28 Co-op NPC, 29 Indiscriminate, 30 Object, 31 Co-op Mad Phantom, 32 Invader Mad Phantom, 33 Arch Enemy Team`.
**47 is not in the dropdown but is what the table writes for "Recruit as Ally" (spirit-summon team)** — those allies fight enemies and follow you. Values above 33 are valid. 29 = hostile to everything incl. same team.
ChrType dropdown: `0 Host, 1 White Phantom, 2 Dark Spirit, 3 Ghost`.

### 2.4 Lock-on target (`Targeted Enemy`, ID 601372)
Enable it (hook). It stores the ChrIns of the character you last locked onto in **`LastLockOnTarget`**: `readQword("LastLockOnTarget")` = ChrIns (single deref — compare `[LastLockOnTarget]+8` handle). All "Target" records are `[LastLockOnTarget]+...` chains (see character-data appendix, section 601373..). Also `Extra Lock on Range` = `[CameraBase]+2924` (float). Related table scripts: *Recruit Target as Ally* (1337320100), *Teleport Npc to Self / Self to Npc* (1337200460/61).

---

## 3. Character spawner (debug spawn) — IDs 1987705401/02/39

Enable **`Character Spawner` (1987705401)** and its child **`[Character Spawner]` (1987705402)**, then use **`Spawn Debug Character` (1987705439)** (self-unticking). Spawn parameters live in a block at `S = [[WorldChrMan]+0x1E648]`:

| S+ | Field | Notes |
|---|---|---|
| +0x44 | **trigger byte** | `Spawn Debug Character` does `mov byte ptr [S+44],1`; it also stores `DbgChrCount` into `SpawnedEnemy+10` and increments it |
| +0x100 | chr id, **UTF-16 string** `c4760` (bytes `63 00 34 00 37 00 36 00 30 00` + `00 00`) | model/animation set |
| +0xF0 | NpcParamID (int32) | stats/team/etc. e.g. `47600000` |
| +0xF4 | NpcThinkParamID (int32) | AI. Table uses the same value as +F0 |
| +0xF8 | EventEntityID | 0 normally |
| +0xFC | TalkID | |
| +0x178 | EnemyType (byte, 0) | |
| +0x179 / +0x17C | player-type only: unknown / CharacterInitParamID | |
| +0x180 | SpawnManipulatorType (int32, 0) | |
| +0xB0/+0xB4/+0xB8 | spawn position X, Y(up), Z — **same local coordinate space as the player's physics position** | |

**NPC ID ↔ chr ID convention:** `NpcParamID = chrNumber * 10000 (+ variant)`; chr string = `"c" .. chrNumber`. e.g. Fire Giant: chr `c4760`, NPC `47600000`. The table keeps all spawnable chr names in the dropdown of record 1337320104 / 1987705422 (`c2120:Melania`...) — read it at runtime: `getAddressList().getMemoryRecordByID(1337320104).DropDownList.Text`. **`c2070` (Three Fingers) crashes the game** (table note).

### Finding the spawned character (lesson learned)
The table exposes `SpawnedEnemy` (qword) and refreshes it with the global Lua function **`GetPtr_3()`**; the debug-character list is `[[WorldChrMan]+1E268]+0x18` (array of qwords, 0x10 stride; `DbgChrCount` = next slot). **`SpawnedEnemy` can briefly hold a stale/unrelated character before the new one exists.** Robust method (used in `boss_brawl.lua`): after triggering, scan candidates (`SpawnedEnemy` + the 64 list slots) and accept only a ChrIns that (a) has a sane team byte (<=63) and readable HP, (b) is not the player or an already-claimed fighter, (c) **stands within ~8 m (horizontal) of the position you wrote to S+0xB0..B8**. Wait (poll every 100 ms, up to ~8 s) and spawn **one at a time** (they share one parameter block).
Recipe:
```lua
for _,r in ipairs{601372,1987705401,1987705402} do local m=getAddressList().getMemoryRecordByID(r); if not m.Active then m.Active=true end end
local W=rp(getAddressSafe("WorldChrMan")); local S=rp(W+0x1E648)
-- write chr string, params, position into S ...
getAddressList().getMemoryRecordByID(1987705439).Active=true   -- spawn
```

---

## 4. Making characters fight / ally / manipulate

* **Team swap**: write ChrIns+0x6C. `47` = ally of the player (spirit team) — hostile to enemy teams; `29` = indiscriminate. Re-assert every ~100 ms; some game logic rewrites it. Keep an original-team copy to restore.
* **Recruit as ally** (table logic, ID 1337320100): sets team 47 + NoDead/NoDamage flags (`[[ChrIns+190]+0]+19B` bits 0/1), then a 1500 ms timer teleports far-away allies next to the player by writing the position at physics +0x70 **and** the chunk copy (`[[[+68]+A8]+18]+0x80`). Functions: `RecruitAlly_AddCurrentTarget(silent)`, `RecruitAlly_ResolvePos(basePtr)`; follow distance memory `RecruitAllyRangeMem`, slots `RecruitAllySlotMem`.
* **AI wake-up for non-player fights (lesson learned)**: team hostility alone does not make idle characters notice each other — they must be **close (~3–6 m)** and detect each other; a short burst of team 29 plus point-blank placement (re-write positions every ~0.5 s for ~3 s) triggers aggro, after which normal team values can be restored. Spawn fights *away from the player* (40+ m) so they pick each other, not you.
* Other per-character switches: `SetEnableAI` (`[+58]+E8` bit5), NoDead/NoDamage (`+190→0 +19B`), `Kill Character` (`+1C5` bit7 or write byte `0x88`), `NoUpdate` (`+521` bit0), HP (`+190→0 +138`).

---

## 5. Event flags & world state

* Flag memory: `[[EventFlagMan]+28]` — a byte array (size ~0x1BF9A8). A flag = **(byte offset, bit 0-7)**. The table stores precomputed offsets; see `skills_ref_flags.md` (bosses by region, NPC revive, graces, maps, cookbooks, whetblades, ashes of war, buildings, Twin Maiden Husk, endings, arenas).
* Read/set helper:
```lua
local function flagAddr(off) return rp(rp(getAddressSafe("EventFlagMan"))+0x28) + off end  -- EventFlagMan symbol = pointer slot
local function getFlag(off,bit) return (readBytes(flagAddr(off),1) >> bit) & 1 end
local function setFlag(off,bit,v) local a=flagAddr(off); local b=readBytes(a,1); b = v==1 and (b | (1<<bit)) or (b & ~(1<<bit)); writeBytes(a,b) end
```
(`EventFlagMan` is the static pointer slot, same convention as the other managers; the Flags Logger reads `[[EventFlagMan]+28]`.)
* **Revive bosses**: the table's per-area scripts write `dd #0` at the boss flag offsets (revive) and set bits back to kill. Bulk helpers: `unlockEntries(id)`, `lockEntries(id)`, `restoreEntries(id)` set/clear all **binary** children under a record (used by "Unlock/Restore ... Graces/Maps", "Kill/Revive All").
* **Discover new flags**: enable **Flags Logger** (ID 9565). It snapshots the whole flag array every 256 ms and logs changed `(offset, bit, new/old)` rows; double-click a row to add a memory record. Perform the in-game action, read the flags that flipped.
* Quick toggles in `[ Scripts ]`: Activate summoning pools (1337291933), unlock graces/maps/cookbooks (1337114344), complete Varre quest (201), merchants sell everything for 1 rune (1337257033), etc. — all indexed in `skills_ref_records.md`.

---

## 6. Calling game functions (action recipes)

All of these are **registered stubs**: set the input symbol, then `createthread(Stub)` (or tick the table's trigger record).

### 6.1 Give item (two mechanisms)
**ItemGib (form + Lua)** — master script. Buffer `itembuffer` (4096 B): item struct at **`itembuffer+0x20`**: `+0x24 itemID(with type prefix)`, `+0x28 quantity`, `+0x30 ash-of-war id (-1 = none)`; then `executeCode("itemgib",0)`.
Item ID = `baseID | (typeNibble<<28)` where **type nibble: weapon 0x0, armor 0x1, talisman 0x2, goods 0x4, ash of war 0x8** (`ConvertTypeIndexTable={0,1,2,4,8}`); for weapons add the upgrade level to the base id (`+0..+25`). Ash-of-war ids: global table `ConvertAshofWarTable`. Lists: `ItemCache`, `CacheInit(type)`, dropdown records `22032400..22032404`; base IDs in `skills_ref_ids.md`.
```lua
writeInteger("itembuffer+24", 0x40000000 | 0x64)   -- goods 100 (Tarnished's Furled Finger)
writeInteger("itembuffer+28", 1)
writeInteger("itembuffer+30", -1)
executeCode("itemgib",0)
```
**AddInventoryEquip** (ID 1337102248): symbols `ItemSpawnData` (`dd 1; dd itemId; dd count`), `ItemSpawnData2` (durability `FFFFFFFF`), `ItemCategory` (0 weapon,1 armor,2 talisman,4 goods,8 AoW) → `createthread(ItemSpawn_)`; calls `Item_AddCall_` with `MapItemMan`. Needs the player's inventory accessor found by the `InventoryAccessor`/`AddItemFunc` AOBs in the master script.

### 6.2 Add runes
Record 1337192510: set `AddSoulData` (dd amount) → `createthread(AddSoul)`; `AddSoul` calls `AddSoul_Call(PlayerGameData=[[[WorldChrMan]+10EF8]+0]+580, amount)`. Multiplier scripts: *Rune Multiplier* 1337309228, *Rune Gather Multiplier* 1337257030.

### 6.3 Warp to grace
Record 1337304715 defines `Warp`/`WarpLocation`; **`Choose Grace` (1337304716)** is the 4-byte `WarpLocation` (dropdown = warp event IDs, e.g. `1042362951` The First Step); `Invoke Warp` (1337304717) runs `createthread(Warp)`. `Warp` calls the Lua-event warp function via `CSLuaEventManager` with `r8d = WarpLocation - 1000`. Full grace list in `skills_ref_ids.md`. Helpers: *Enable FastTravel In Dungeons* 1337304925, *Show all Graces* 1337304926, *Map in Combat* 1337309783.

### 6.4 Teleport by coordinates
* **Direct**: write player physics position (§2.2) — floats at `[[[[[WorldChrMan]+10EF8]+0]+190]+68]+70/+74/+78` (X / up / Y). Also set `+0x1D3` (gravity) while moving to avoid falling; chunk copy at `...+68]+A8]+18]+0xD0..D8`.
* **AOB Teleport** (1337304711): `TPData` = `dd X, Z, Y, BonfireID`; `InvokeTP` (1337304713) converts *global* (NetManImp chain `[[[[[[NetManImp]+80]+E0]+80]+20]+98]+28/1C/2C`) to local and writes it. `Copypaste current coords` (1337304714) fills `TPData`.
* **NoClip/Freecam** (1337199191): `fSpeed`, `startfreecam`, `camadr`; camera coords at `[camadr]`.

### 6.5 Open menus / shops (version-specific RVAs)
Lua functions defined by *Open Menus* (1337271236): `BonfireMenu(n)` (0 Memorize, 1 Sort chest, 2 Level up, 3 Ashes of War, 4 Flask allocation, 5 Physick mix, 6 Great Runes), `NpcMenu(n)` (0 Rebirth, 1/2 Cosmetics, 3 Spirit tuning, 4 Blacksmith, 5 Smithing table, 6 Sell), `ShopMenu(startId,endId,shopType)` + `ShopMenu_alter/_champion/_dragon/_duplicate/_gem/_puppet/_remembrance/_shards`. They call `eldenring.exe+RVA` through `executeCodeEx(0,100,addr,...)`. Shop options records: all-inventory, unlimited stock, free, no materials (1337272738..41).

### 6.6 Special effects (buffs/debuffs)
Record 1337214603: set `Effect_ID` (dd, SpEffect param id) → `createthread(ApplyEffect)` (`Apply_Effect` 1337214605). Applies to the player (`[[WorldChrMan]+1E508]`; SpecialEffect module `+0x178`, strength 1.0). Effect names/ids: SpEffect param (`skills_ref_params.md` [15]); "Effect Logger" (8888) lists live effects.

### 6.7 Animations / behavior
`PlayAnimation(str)` (1337261261): triggers an HKB event on the player via `hkbCharacter = [[[[[WorldChrMan]+1E508]+190]+28]+10]+30` (examples: `W_Attack...`, `W_DeathStart`, `W_ItemInvalid`; list record 1337261262). `Play Behavior Name` (1987706527), `PlayAnimTest` (1987706540). Animation id fields: `+190→18 +40` (current), `+190→58 +18` (override).

### 6.8 Projectiles
*Bullet Spawn* (1337252674): `BulletID` at `BulletManAob+0x14`, position `BulletManAob+0x80/84/88`; `createProjectile` (1337252716) = `createthread(ProjectileCreate)`; `Print Current PosX/Y/Z` (1987705395) fills the position. Bullet ids: Bullet param [10].

### 6.9 Flasks, bonfire level
Lua: `setBonfireLv`, `activateBonfire`, `getTotalBonfireLevel`, `replaceFlasks(newLv)`, `replaceTool`, `getEstusAllocation(flaskType)`, `updateEstusAllocation(qty,flaskType)`, `saveRequest()` (records 1337271259, 1337271279).

### 6.10 Misc
* One-hit-kill (1337257017), NoHitbox+Reflect (1337251122), NoDead (1337309231), Unlimited consumables 1337304918 / arrows 1337304919 / FP 1337304920 / stamina 1337304921 / Wondrous Physick 1337257013, No weight (1337095357), Hide from enemies (1337256996), Gamespeed (1337308969), Pause (1337257998), Time of day (1337192908), FOV & FPS unlock (1987707200 group), Change class/stats presets (1337314496 group), Uncap stats (1337309206), Drop/discovery multiplier (1337092200).
* Save backup: `Make a Backup of your Save` (1337309784).
* Character swap (overwrites save!): `CharaInitSwap` (1337192859).

---

## 7. Params (live game data tables)

Params are the game's data tables (items, NPCs, effects...). The table can **edit any row live**, which changes game behavior without code injection.

### 7.1 Access (defined by the master script)
```lua
ParamBase = readQword(GetParamBasePtr())           -- AOB-found `PARAM` manager
local tableBase, name = GetParamTable(index)       -- 0 Weapon,1 Armor,2 Talisman,3 Goods,6 NpcParam,8 Attack,10 Bullet,13 BehaviorPC,14 Magic,15 SpEffect,128 Buddy,134 BuddyStone,154 Gem ...
-- GetParamTable: hdr=readQword(ParamBase+Index*72+0x88); table=readQword(readQword(hdr+0x80)+0x80); name=readString(readQword(hdr+24),128,true)
local rows = LoadParamTable(tableBase)             -- { [rowId] = rowAddress }  (count = readSmallInteger(tableBase+10); entry i at +64+24*i: id@+0, dataOffset@+8)
local addr = ParamIdToAddress(tableBase, rowId)    -- or ParamCacheV4[index][rowId]
local size = GetParamStructSize(tableBase)         -- row struct size
```
Global caches: `WeaponTableCache`, `NpcTableCache`, ..., generic `ParamBaseV4[i]`, `ParamNameV4[i]`, `ParamCacheV4[i]` for i = 0..184. Selected row of table i: `readInteger(ParamID+4*i)`. `GetValidIDs(index)` dumps all row ids to a text file. `SaveParam(index)` generates a ticking script that applies/reverts the edited row.
Field offsets for every param: `skills_ref_params.md` (e.g. NpcParam teamType = +0x133 byte, HP +0x24, getSoul +0x2C). Add `+offset` to the row address and read/write with the field's type.

### 7.2 Patching idiom
```lua
local npc = ParamCacheV4[6][47600000]                  -- NpcParam row for Fire Giant
local backup = readBytes(npc, GetParamStructSize(NpcTableBase), true)
writeInteger(npc+0x24, 99999)                          -- HP
-- restore: writeBytes(npc, backup)
```
### 7.3 Alt Param Patcher (OO Lua API, record 1337304937 + per-param classes)
* `paramUtils = ParamUtils:new()`; `patchInfo = PatchInfo:new(address,value,valueType,binaryOffset)` with `PatchInfo.TYPE = {BINARY=0,BYTE=1,TWO_BYTE=2,FOUR_BYTE=3,EIGHT_BYTE=4,FLOAT=5}`.
* `ParamUtils:getIdAddressInParam(paramName,id)`, `getAllAddressFromParam(name)`, `patchValue(patchInfo)`, `patchValueWithBackup(patchInfo,uuid)`, `restore(uuid)`, `restoreAllBackups()`, `paramIterator`, `patchMultipleOffsets`, `read/write{Byte,2Byte,4Byte,8Byte,Float}`.
* Typed row wrappers (in records 1337193363..1337304943 etc.): `NpcParam:new(uuid,id,address)` then field setters like `npc:teamType(7)`, `npc:Hp(...)`; also `SpEffectParam`, `EquipParamWeapon/Goods/Protector/Accessory`, `Bullet`, `Magic`, `AtkParam_Npc/_Pc`, `CharaInitParam`, `ItemLotParam`, `ShopLineupParam`, `BonfireWarpParam`, `LockCamParam`, ... Each class also has `patchAll*` helpers on `BaseParamClass`.
* Many prepackaged edits live under `[ Param Patcher ]` and in the Item-give area ("Save changes/Edit More Properties with ParamPatcher"). `Make Everything Discardable` = 1987705399.

---

## 8. Player data quick map (full list in `skills_ref_character_data.md`)

* **Stats**: `[[GameDataMan]+8]+3C..58` (Vigor…Arcane), level +68, runes held via AddSoul; DLC blessings `+FC` (Scadutree) / `+FD` (Spirit ash).
* **HP/FP/SP**: `[[[[[WorldChrMan]+10EF8]+0]+190]+0]+138/148/154` (max +13C/14C/158).
* **Equipment**: ChrAsm records (weapons/armor/talismans/arrows by slot), EquipMagicData (14 memory slots at `[[[GameDataMan]+08]+518]+10, +18, +20 ...`), Gestures (`[[[GameDataMan]+08]+8D8]+8, +C, +10 ...` one int per gesture), Face data (245 fields).
* **Resistances** (player): *Status Effect Resist* group; max-resist multiplier symbol `resistmore`.
* **Flags** (player): NoDead/NoDamage/NoFP/NoStamina on `+190→0 +19B`; Dragon Eyes/Blood Eyes/Frenzied body = event bytes `[[EventFlagMan]+28]+49B/49A`.

---

## 9. Windows/UI helpers the table already provides
`showText(caption,text)`, `SaveWindowState/LoadWindowState(form,key,...)` (persist window rects in `%TEMP%\EldenRingCETable_WindowState.ini`), `CopyListView(lv)`, `darkMode()`, Ctrl+F "Scroll to" memory-record search, forms: ItemGib, WorldChrForm, FlagsForm, Bullet/Effect/Attack log forms, InventoryForm (`UpdateInventory`, `TableFromMemRec`).
For own windows, wrap cosmetics in `pcall` (property names differ across CE versions) and never block the UI thread (use timers).

---

## 10. Patterns & pitfalls (collected while building tools)

1. **Always validate pointers**: `rp()` every hop; check team byte ≤ 63 and HP readable before trusting a ChrIns; characters despawn.
2. **Never trust a "last spawned" pointer** — verify by position (see §3).
3. **Timers, not sleeps**: spawn/poll with `createTimer`; the game needs frames to create characters.
4. **Write order for teleport**: position at physics +0x70 *and* chunk copy +0x80; for the player also disable gravity (`+0x1D3`) briefly.
5. **Local vs global coordinates**: spawn/teleport use the chunk-local space of the player's physics module; global (NetManImp) coords differ per map tile.
6. **Version drift**: after a game patch AOB scans fail first — the master script prints "Failed to scan the following AOBs". `AOB/Pointer Health Check` (1337318020) re-tests all.
7. **Record IDs are stable handles** — prefer `getMemoryRecordByID` over descriptions (duplicates exist).
8. **Don't enable what you don't need**: hooks (Targeted Enemy, spawner) add overhead; untick when done.
9. **Back up the save** (record 1337309784) before experiments that change flags/params (e.g. ritual pots, CharaInitSwap).
10. **Item IDs**: don't forget the type nibble; weapon upgrade = base+level.
11. Many records are **self-unticking one-shots**; to call them repeatedly, re-tick after the unfreeze timer fires (~100–1000 ms).

---

## 11. Worked example — Boss Brawl (`boss_brawl.lua`)
Built only from the pieces above: ensures records 601372/1987705401/02 are on → writes `S+0x100/F0/F4/B0..B8` per boss (NPC id like `47600000`, chr `c4760`) → triggers 1987705439 → identifies the new ChrIns by **position match** → sets team (47 vs original, or 29) every 100 ms → "kick-start": point-blank placement + brief team 29 → restore teams on stop. UI: ID box, quick-add dropdown from record 1337320104, separate Spawn / Fight! / Stop / Provoke buttons, fighter table, status bar.

---

## 12. How to extend (checklist)
1. Find the feature in `skills_ref_records.md` (ID + path) or the data in `skills_ref_character_data.md` / `skills_ref_flags.md` / `skills_ref_params.md`.
2. Read the record's script in CE (right-click → Show script) to see the exact function/AOB; reuse its symbols (`skills_ref_symbols.md`).
3. Data change → write memory; function call → set input symbol + `createthread`; behavior change → param edit or hook.
4. Test on a disposable save, offline, with the table's version.
5. Package as a Lua file (see `boss_brawl.lua`) that first checks `getAddressSafe("WorldChrMan")` and the needed records.
