Summoner data folder
====================
Put your JSON files here (or next to Summoner.exe). The window finds them by itself; the 'npc.json' box on the
Manage tab and the 'Folder' box of the Custom NPC builder can point anywhere else.

npc.json               characters you can summon by name (same format as Boss Brawl / the Lua script)
ai_profiles.json       AI choices (and 'role': 'npc' names) for the custom NPC builder
custom_npc.json        saved custom NPC builds (written by the builder's Save button)
unique_ash_of_war.json [ { "id": <weapon id>, "name": <skill name> }, ... ]
weapons.json shields.json armors.json spells.json incantations.json items.json talismans.json ashes_of_war.json

npc.json examples (see npc.example.json):
  { "Blaidd": [20100000, 20100000, "c2010"] }
  { "Malenia": { "param": 21200000, "chr": "c2120", "hp": 2, "phase2": 21201000 } }
  { "Duo": { "param": 30000000, "chr": "c3000", "with": [ { "name": "Buddy", "param": 30100000, "chr": "c3010" } ] } }

Batch lines (Batch tab, see squad.example.txt):  ally: Blaidd x2     enemy: Malenia *3     indep: c4760:47600000
