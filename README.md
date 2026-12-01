# Summoner for Elden Ring

A Cheat Engine Lua tool that summons any character next to you and lets you decide whose side it is on. It also includes a builder for custom humanoid NPCs with your own gear, spells, stats, Ash of War and name.

Built against the **Hexinton all-in-one table v8.0.4** (`eldenring_all-in-one_Hexinton-v8_0_4`, game version 1.17.1). It reuses the spawn pipeline of `boss_brawl.lua`.

> **Offline use only.** Play with EAC disabled and never use this online. This project is not affiliated with or endorsed by FromSoftware, Bandai Namco, Cheat Engine or the Hexinton table authors.

## Features

- **Three sides, switchable live**
  - **Ally**: fights for you (spirit-summon team 47), follows you, can be made invincible.
  - **Enemy**: hostile to you. Friendly NPCs are turned into plain enemies (team 6).
  - **Independent**: its own faction (team 29). It attacks allies, enemies and other independents, and you too unless "Independents ignore me" is ticked (experimental).
- **Convert anything you are locked on to** into an ally, enemy or independent.
- **Character catalog** merged from `npc.json` (optional), the table's own "Enemy to Spawn" list and a built-in list. The **Row** box lists the live NpcParam rows of a character with their HP, so you can summon an exact variant.
- **Batch summons**, one per line, with copy counts and HP multipliers. Squads can be saved and loaded as text files.
- **Manage tab**: heal, revive, bring to you, kill, toggle invincible, set max HP multiplier, set a team id, play or release an animation, remove entries from the list, kill and clear all.
- **Allies**: optional teleport to you when they stray too far, optional auto-revive after a delay.
- **Phase 2 chaining** for bosses defined in `npc.json`, plus companions (`with`) and animation unstick lists (`anim`).
- **Custom NPC builder**: weapons, shields, armor, talismans, spells, incantations, items, level, stats, HP multiplier, team, Ash of War per weapon, and a custom name above the head. Builds are saved to `custom_npc.json`.
- **Live status** in the title bar (game attached / in the world) and a summon counter.

`c2070` (Three Fingers) is blocked because the table notes that it crashes the game.

## Requirements

- Elden Ring (offline, EAC off)
- Cheat Engine
- The Hexinton all-in-one table **v8.0.4**

Other table versions are not supported, because the script reads the table's own memory records, hooks and param cache.

## Quick start

1. Launch the game offline (EAC off) and load into the game world.
2. Open the Hexinton table in Cheat Engine, attach to `eldenring.exe` and tick **[ Enable ]**.
3. Go to **Table > Show Cheat Table Lua Script**, paste the contents of `summoner.lua` and press **Execute**.
4. The title bar shows **Game: in the world - ready** (green) when everything is hooked.
5. On the **Summon** tab, search for a character and press **SUMMON ALLY**, **SUMMON ENEMY** or **SUMMON INDEPENDENT**.

Running the script again closes the previous window first. Closing the window restores every game row the tool borrowed.

## Using the tool

### Summon tab

| Section | What it does |
| --- | --- |
| Character | Search the catalog, pick a character and an optional row (variant). **Custom** accepts a name, `c4760`, `47600000`, `47600000=47600010` or `c4760:47600000=47600010` and overrides the two boxes above. |
| Options | Count (max 10), distance from you, HP multiplier, optional team id, invincibility, and the **ally teleport** toggle with its distance. |
| Summon as | The three summon buttons, plus buttons that convert the character you are locked on to. |
| Custom NPC | Summon a saved build as ally, enemy or independent, open the **Builder**, or delete a saved build. |

### Batch tab

One summon per line:

```
# example squad
ally: Blaidd x2
enemy: Malenia *3
indep: c4760:47600000
```

- `ally:`, `enemy:`, `indep:` choose the side.
- `x2` sets the number of copies, `*3` sets an HP multiplier, `#` starts a comment.

### Manage and options tab

- **Selected character**: change side, heal, revive, bring to you, kill, toggle invincible, set HP multiplier or team id, play and release animations, view the animation log.
- **Everyone and list**: the same actions for all summons, **Provoke** (puts opposing summons point-blank for a few seconds), **Release all** (restores original teams), **Remove selected**, **Clear fallen**, **Kill and clear all**.
- **Behaviour, teams and files**: auto-revive, phase 2 chaining, "Independents ignore me", the ally/enemy/independent team ids, and the path to `npc.json`.

## Custom NPC builder

Open it from the Summon tab with **Builder...**.

1. Enter a **Name** and pick an **AI (NPC row)**. Typing a number into **NPC id (override)** wins over the list.
2. Pick a slot on the left, search on the right and double-click an entry (or press **Set slot**). Weapons take an **Upgrade +** value (somber weapons max out at +10).
3. For a weapon or shield slot, choose **Ashes of War** in the category list to set its Ash of War. This includes unique weapon skills.
4. Press **Save** to keep the build in `custom_npc.json`, or summon it straight away with **ALLY**, **ENEMY** or **INDEPENDENT**.

How it works: the gear is written into a spare `CharaInitParam` row right before each spawn, the AI row is copied into a spare NPC row so that each build can have its own name, and an Ash of War is applied by patching the equipped weapon's skill. Everything is put back when the window closes or when you press **Restore game rows**.

Notes:

- Use a **normal NPC row** (for example a 52xxxxxxx row) as the AI. Spirit Summon rows (1xxxxxxxx) keep their ghost look and follower AI, which does nothing without a summoner. They are marked `[SPIRIT: ghost look]` in the AI list.
- Spells need a staff or seal in a hand.
- The name above the head is cut to the length of the game text it replaces.
- Blank level and stats keep the AI row's own values.

## Data files

Put these in one folder. The builder's **Folder** box points at it (the path is remembered).

| File | Required | Purpose |
| --- | --- | --- |
| `npc.json` | no | Extra characters, multipliers, phase 2, companions, animation lists. Same format as Boss Brawl v6. |
| `weapons.json`, `shields.json`, `armors.json`, `spells.json`, `incantations.json`, `items.json`, `talismans.json` | for the builder | Pick lists. |
| `ashes_of_war.json` | no | Normal Ashes of War. |
| `unique_ash_of_war.json` | no | Unique weapon skills (see below). |
| `ai_profiles.json` | no | AI profiles and the NPC id to name list (see below). |
| `custom_npc.json` | created by **Save** | Your saved custom NPCs. |

Pick lists are either a list of `{ "id": 123, "name": "Name" }` objects or a `{ "123": "Name" }` dictionary. Armor entries also carry a `"slot"` of `head`, `chest`, `hands` or `legs`.

### `ai_profiles.json`

```json
[
  {"name": "Banished Knight Oleg", "param": 130101000, "role": "melee"},
  {"name": "Sorcerer Rogier",      "param": 523250050, "role": "caster"},
  {"name": "Patches",              "param": 523090000, "role": "npc"}
]
```

- Entries with a `role` other than `npc` are **AI profiles** and appear first in the builder's AI list. An optional `think` field overrides the think row.
- Entries with `"role": "npc"` are only **names** for NPC ids. They fill the rest of the AI list (with HP and team) and supply the name text. The tool never treats them as profiles.
- Without the file, a few built-in profiles are used.

### `unique_ash_of_war.json`

```json
[
  {"id": 9020000, "name": "WaterFowl Dance"},
  {"id": 9060000, "name": "Corpse Piler"}
]
```

`id` is the **weapon** whose default skill it is. The skill itself is read from that weapon's row in the game, so entries for weapons missing from your game version are skipped. Entries that resolve to the same skill are merged. Without the file, the game's weapon rows are scanned instead.

### `custom_npc.json`

```json
{
  "My NPC": {
    "ai": "Patches",
    "level": 80,
    "hp": 2,
    "stats": { "vigor": 40, "strength": 30 },
    "weapons": { "right1": 2000000 },
    "armor": { "head": 100000 },
    "talismans": [ -1, 1010 ],
    "spells": [ 4000 ],
    "items": [ { "id": 1000, "count": 5 } ],
    "ashes": { "right1": 100 }
  }
}
```

All fields are optional except the AI (`ai` by name, or `npc` by id). The ids above are examples only. The file is normally written by the builder, so you rarely need to edit it by hand.

## Troubleshooting

| Problem | What to try |
| --- | --- |
| "WorldChrMan not found" or a red indicator | Attach to `eldenring.exe`, tick **[ Enable ]** in the table and load into the game world. |
| "Could not find the table's spawner records" | You need the Hexinton **v8.0.4** table. |
| A spawn "did not register in time" | Stay in the world, avoid loading screens, and try a smaller count. |
| A custom NPC looks like a glowing spirit or just stands there | Its AI is a Spirit Summon row. Pick a normal NPC row. |
| Builder pick lists are empty | Set the **Folder** box to where your json files are and press **Reload files**. |
| An Ash of War does nothing | Use **Ash debug** to see what the weapon rows contain. A unique skill from another weapon class only works if the weapon has moves for it. |
| An NPC's name is wrong or shared | The name replaces an in-memory game text. Press **Restore game rows** to undo it. |

## Known limitations

- Locked-on characters can be converted but cannot be revived.
- "Independents ignore me" is experimental.
- The window layout uses fixed positions and the Segoe UI font, so unusual DPI scaling can shift a few labels.

## Disclaimer

This is a single-player modding aid for personal use. Using it online can get your account banned. Use it at your own risk.
