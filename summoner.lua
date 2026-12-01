--[[
  SUMMONER v1.3 for Elden Ring
  Built against eldenring_all-in-one_Hexinton-v8_0_4 (game 1.17.1). Reuses the spawn pipeline of boss_brawl.lua.

  Summon any character next to you and decide whose side it is on:
      ALLY          fights for you (spirit-summon team 47), follows you, can be made invincible
      ENEMY         hostile to you (keeps its own enemy/boss team; friendly NPCs are turned hostile)
      INDEPENDENT   its own faction (team 29): attacks allies, enemies and other independents.
                    It also attacks you unless "Independents ignore me" is ticked (experimental).
  Modes can be switched live on any summoned character, and on anything you are locked on to.

  HOW TO USE
    1. Play OFFLINE (EAC off). Never use this online.
    2. Open the Hexinton table, attach to eldenring.exe, tick [ Enable ], load into the game world.
    3. Table > Show Cheat Table Lua Script, paste this file, Execute.
    4. Tab "Summon": search a character, press SUMMON ALLY / ENEMY / INDEPENDENT.
       Tab "Batch": one summon per line, e.g.      ally: Blaidd x2     enemy: Malenia *3     indep: c4760:47600000
       Tab "Manage": convert, heal, revive, bring, kill, options and team numbers.

  Characters come from three places, merged: npc.json (same file as Boss Brawl, optional), the table's
  "Enemy to Spawn" list, and a built-in list. The "Row" box lists the live NpcParam rows of the chosen
  character (xxxx0000, xxxx0050 ...) with their HP, so you can summon an exact variant.
  Anything can also be typed into "Custom":  Name | c4760 | 47600000 | 47600000=47600010 | c4760:47600000=47600010

  npc.json is optional. It supports everything Boss Brawl v6 understands (think / chr / hp / fp / stamina /
  poise multipliers, "phase2", "with" companions, "anim" unstick lists, 9-digit humanoid summons).
  c2070 (Three Fingers) is skipped; the table says it crashes the game.

  v1.3   Unique weapon skills come from unique_ash_of_war.json ({ "id": <weapon id>, "name": <skill name> }); the
         built-in alias table is gone (without the file the game's weapon rows are scanned as before).
         The ally teleport ("Teleport allies to me when ...") is a checkbox on the Summon tab.
         The NPC id=name list moved out of this file into ai_profiles.json: entries with "role": "npc" are only
         names for the AI list / name text, every other entry is a normal AI profile.
         Interface redone: title bar with live game state, tab strip, grouped sections, hover hints, resizable layout.
  v1.2   Manage tab: Remove selected / Clear fallen / Kill and clear all.  Summon tab: Delete a saved custom NPC.
         Custom NPC: AI rows are now normal NPC rows (Spirit Summon rows glow like a Mimic Tear and use follower AI
         that does nothing without an owner). The builder lists every live NPC row and has an "NPC id" override.

  CUSTOM NPC (v1.1)   Summon tab > "Builder...": a humanoid with your own weapons, shields, armor, talismans,
  spells, incantations, items, stats and name. Builds are saved in custom_npc.json; the pick lists are
  weapons.json, shields.json, armors.json, spells.json, incantations.json, items.json, talismans.json and the
  AI choices ai_profiles.json, unique_ash_of_war.json (all in one folder, set in the builder). The gear is written into a spare
  CharaInitParam row right before each spawn and restored when this window closes.
]]

------------------------------------------------------------------ config
local K = {}
K.VERSION = "1.3"
K.OFF_SPAWN_STRUCT = 0x1E648
K.PLAYER_PTR_OFFSET = 0x10EF8
K.OFF_TEAM = 0x6C
K.OFF_MODULES = 0x190
K.OFF_HP, K.OFF_MAXHP = 0x138, 0x13C
K.OFF_FP, K.OFF_MAXFP = 0x148, 0x14C
K.OFF_SP, K.OFF_MAXSP = 0x154, 0x158
K.OFF_FLAGS = 0x19B                       -- [ChrModules+0] + 0x19B : bit0 NoDead, bit1 NoDamage
K.OFF_SUPERARMOR = 0x40
K.OFF_POISE, K.OFF_MAXPOISE = 0x10, 0x14
K.OFF_HANDLE = 0x08
K.MAX_TEAM_VALUE = 63
K.chrStr = function(n) return string.format("c%04d", n) end
K.IS_NINE = function(param) return param and param >= 100000000 end

K.TEAM_ALLY = 47            -- spirit-summon team (the table's "Recruit as Ally")
K.TEAM_INDEP = 29           -- Indiscriminate: hostile to everyone
K.TEAM_ENEMY = 6            -- plain enemy, used when a character's own team is friendly
K.FRIENDLY = { [1] = true, [2] = true, [8] = true, [12] = true, [14] = true, [15] = true, [19] = true,
               [20] = true, [26] = true, [28] = true, [29] = true, [47] = true }

K.DEFAULT_DIST = 8          -- metres from you
K.MAX_COPIES = 10
K.FOLLOW_DIST = 30          -- allies farther than this are brought to you
K.FOLLOW_RING = 4           -- they are put this far around you
K.LURE_TICKS = 40           -- x100 ms the Provoke button keeps summons point-blank
K.LURE_GAP = 3
K.SPAWN_WAIT_TICKS = 80     -- x100 ms to wait for one spawn to appear
K.COMPANION_SPACING = 4
K.DEATH_CONFIRM_TICKS = 5
K.HPFIX_TICKS = 30
K.NPC_JSON_PATH = ""

K.REC_TARGETED_ENEMY = 601372
K.REC_SPAWNER_OUTER = 1987705401
K.REC_SPAWNER_INNER = 1987705402
K.REC_SPAWN_TRIGGER = 1987705439
K.REC_ENEMY_DROPDOWN = 1337320104

K.BLOCKED = { [2070] = true }

-- animations (offsets copied from the table's "Current Animation" / "Animation Override" records)
K.OFF_ANIM_CUR = { 0x18, 0x40 }
K.OFF_ANIM_OVR = { 0x58, 0x18 }
K.ANIM_DELAY = 2
K.ANIM_STUCK_TICKS = 25
K.ANIM_WATCH_TICKS = 300
K.ANIM_PLAY_TICKS = 40
K.ANIM_LOG_TICKS = 900
K.ANIM_LOG_MAX = 120

local AN = {}     -- animation helpers (Lua allows only 200 local variables per chunk)
local S = {       -- all runtime state
  summons = {}, jobs = {}, current = nil, spawning = false, claimed = {},
  tick = 0, ring = 0, lureUntil = 0, catalog = {}, shown = {}, variants = {}, trigWait = 0,
}
local UI = {}     -- all controls
local CN = { cat = {}, builds = {}, names = {}, backups = {}, profiles = {}, slotOf = {} }   -- custom NPC builder

-- a previous copy of this window is closed first
if rawget(_G, "SUMMONER_UI") then pcall(function() SUMMONER_UI.close() end) end

-- built-in character list (from the table's "Enemy to Spawn" dictionary)
local BUILTIN = {
  { 2010, "Blaidd" },
  { 2030, "Rennala" },
  { 2031, "Renala" },
  { 2040, "Juvenile Scholar" },
  { 2041, "Larva of Rot" },
  { 2050, "Ranni the Witch" },
  { 2060, "The Two Fingers" },
  { 2100, "Black Knife Assassin" },
  { 2110, "Maliketh" },
  { 2120, "Melania, Blade of Miquella" },
  { 2130, "Morgott" },
  { 2140, "Omen" },
  { 2150, "Lightning Ball" },
  { 2180, "Melina" },
  { 2190, "Radagon" },
  { 2200, "Elden Beast" },
  { 2270, "Giant Crab" },
  { 2271, "Crab" },
  { 2500, "Crucible Knight" },
  { 3000, "Exiled Soldier" },
  { 3010, "Banished Knight" },
  { 3020, "Large Exile Soldier" },
  { 3050, "Commander Niall" },
  { 3060, "Clothed Skeleton" },
  { 3070, "Celebrant" },
  { 3080, "Imp Head (Long-Tongued)" },
  { 3100, "Elmer Of The Briar" },
  { 3150, "Nights`s Cavalry Knight" },
  { 3160, "Funeral Steed" },
  { 3170, "Albinauric Archer" },
  { 3180, "Albinauric Archer's Wolf" },
  { 3181, "Red Wolf of Radagon" },
  { 3200, "Santa Merchant" },
  { 3210, "Merchant Horse" },
  { 3250, "Dragon Tree Sentinel" },
  { 3251, "Tree Sentinel" },
  { 3252, "Royal Knight" },
  { 3300, "Nox Swordstress / Monk / Nightmaiden" },
  { 3310, "XXX" },
  { 3320, "Shielded Tear Blop" },
  { 3330, "Ball" },
  { 3350, "Lesser Crystalian" },
  { 3360, "Ancestral Follower" },
  { 3370, "Glowing Horns Ancestral Follower" },
  { 3400, "Executioners Knight" },
  { 3450, "Misbegotten" },
  { 3451, "Scaly Misbegotten" },
  { 3460, "Leonine Misbegotten" },
  { 3470, "Albinauric" },
  { 3500, "Crossbow Skeleton" },
  { 3510, "Skeleton" },
  { 3550, "Sanguine Noble" },
  { 3560, "Godskin Duo (Skinny)" },
  { 3570, "Godskin Duo (Fat)" },
  { 3600, "Lesser Alabaster Lord" },
  { 3610, "Oracle Envoy" },
  { 3620, "Large Oracle Envoy" },
  { 3630, "Giant Oracle Envoy" },
  { 3640, "XXX" },
  { 3650, "Erdtree Guardian (Flower)" },
  { 3660, "Commoner (Spear & Sword)" },
  { 3661, "Putrid Corpse" },
  { 3664, "Cemetery Shade" },
  { 3665, "Gostoc" },
  { 3670, "Praying Headman" },
  { 3700, "Enemy with cloak" },
  { 3702, "Glintstone Sorcerer" },
  { 3703, "Page" },
  { 3704, "Battlemage" },
  { 3710, "Primeval Sorcerer Azur" },
  { 3730, "Glintstone Sorcerer Ball" },
  { 3750, "Clayman" },
  { 3800, "Melania Knight Wounded" },
  { 3810, "Kindred of Rot" },
  { 3850, "Marionette Soldier" },
  { 3860, "Avionette Soldier" },
  { 3900, "Fire Monk" },
  { 3910, "Fire Preplate" },
  { 3950, "Man-Serpent" },
  { 3970, "Azula Beastman" },
  { 4000, "Revenant Follower (with horse)" },
  { 4020, "Human Spider" },
  { 4040, "Magma Slug" },
  { 4050, "Kauden Sellsword" },
  { 4060, "Kauden Sellsword Horse" },
  { 4070, "Wolf" },
  { 4071, "White Wolf" },
  { 4080, "Rat" },
  { 4090, "Big Rat" },
  { 4100, "Demi-Human" },
  { 4101, "Large Demi-Human" },
  { 4110, "Demi-Human (Boc / Shaman)" },
  { 4120, "Lesser Demi-Human Chief" },
  { 4130, "Demi Human Chief" },
  { 4140, "Crystal Slug" },
  { 4150, "Basilisk" },
  { 4160, "Haired Dog" },
  { 4161, "Stray" },
  { 4170, "Rot Slime" },
  { 4180, "Jelly Fish" },
  { 4190, "Large Crimson Tear Scarab" },
  { 4191, "Crimson Tear Scarab" },
  { 4192, "Giant Crimson Tear Scarab" },
  { 4200, "Bat" },
  { 4201, "Operatic Bat" },
  { 4210, "Warhawk" },
  { 4220, "Giant Land Octopus" },
  { 4230, "Land Octopus" },
  { 4240, "Fingercreeper" },
  { 4250, "Small Fingercreeper" },
  { 4260, "Erdtree Burial Watchdog" },
  { 4270, "Lion Guardian" },
  { 4280, "Giant Insect" },
  { 4290, "Lesser Bloodhound Knight" },
  { 4300, "Wandering Noble" },
  { 4310, "XXX" },
  { 4311, "Godrick Soldier (T-Pose)" },
  { 4320, "XXX" },
  { 4321, "Small Enemy (T-Pose)" },
  { 4340, "Pumpkin Head" },
  { 4341, "Pumpkin Head (T-Pose)" },
  { 4350, "XXX" },
  { 4351, "Godrick Knight (T-Pose)" },
  { 4353, "Leyndell Knight (T-Pose)" },
  { 4354, "Silver Leyndell Knight (T-Pose)" },
  { 4355, "Headless Leyndell Knight (T-Pose)" },
  { 4356, "Hailigtree Knight (T-Pose)" },
  { 4358, "XXX" },
  { 4361, "Leyndell Knight Horse (T-Pose)" },
  { 4370, "Foot Soldier" },
  { 4371, "Common Enemy (T-Pose)" },
  { 4380, "Sythe Enemy" },
  { 4381, "Tall Thorn Fire Sorcerer (T-Pose)" },
  { 4382, "Tall Miner (T-Pose)" },
  { 4383, "Tall Miner Sorcerer (T-Pose)" },
  { 4384, "Taller Miner Sorcerer (T-Pose)" },
  { 4385, "Dancing Shroom" },
  { 4410, "Giant Land Squirt" },
  { 4420, "Lobster" },
  { 4430, "Stone Ball Snake" },
  { 4440, "Land Squirt" },
  { 4441, "Huge Land Squirt (T-Pose)" },
  { 4450, "Bell Turtle" },
  { 4460, "Flame Chariot" },
  { 4470, "Lesser Abductor Virgin" },
  { 4480, "Big Plant" },
  { 4481, "Small Plant" },
  { 4490, "Big Pot" },
  { 4491, "Living Jar" },
  { 4492, "Great Jar" },
  { 4500, "White Dragon" },
  { 4501, "Rot Dragon" },
  { 4502, "Glintstone Dragon (Adula / Smarag)" },
  { 4503, "Borealis the Freezing Fog" },
  { 4510, "Dragon Boss (Trailer)" },
  { 4520, "2 Headed Golden Rot Dragon" },
  { 4550, "Monstrous Dog" },
  { 4560, "Giant Crow" },
  { 4570, "Small Wormface" },
  { 4580, "Giant Wormface" },
  { 4600, "Hooded Troll" },
  { 4601, "Troll Knight" },
  { 4602, "Snowfield Troll" },
  { 4603, "Stonedigger Troll" },
  { 4610, "XXX" },
  { 4620, "Astel, Stars of Darkness" },
  { 4630, "Runebear" },
  { 4640, "Ulcerated Tree Spirit" },
  { 4650, "Dragonkin Soldier" },
  { 4660, "Guardian Golem" },
  { 4670, "Ancestor Spirit" },
  { 4680, "Full-Grown Fallingstar Beast" },
  { 4690, "Grafted Scion" },
  { 4710, "God-Devouring Serpent" },
  { 4720, "Godfrey - First Elden Lord" },
  { 4721, "Hoarah Loux" },
  { 4730, "Starscourage Radahn (General)" },
  { 4750, "Godrick the Grafted" },
  { 4751, "Godrick (Head & Torso)" },
  { 4760, "Fire Giant" },
  { 4770, "Black Blade Kindred" },
  { 4800, "Mohg - The Omen" },
  { 4810, "Erdtree Avatar" },
  { 4820, "Omenkiller" },
  { 4910, "Magma Wyrm" },
  { 4950, "Tibia Mariner" },
  { 4951, "XXX" },
  { 4960, "Giant Skeleton Torso" },
  { 4980, "Death Rite Bird" },
  { 5060, "Lamprey (DLC)" },
  { 5061, "Lamprey (Large) (DLC)" },
  { 5380, "Miranda Blossom" },
  { 5421, "Red Bear (DLC)" },
  { 5513, "Cemetry Shade" },
  { 5720, "Demi-Human Chief" },
  { 5810, "Demi-Human Swordmaster Onze" },
  { 5860, "Ghostflame Dragon" },
  { 5980, "Omenkiller" },
  { 6000, "XXX" },
  { 6001, "Eagle" },
  { 6010, "Deer" },
  { 6020, "Goat" },
  { 6030, "XXX" },
  { 6031, "Bear" },
  { 6040, "Owl" },
  { 6050, "Boar" },
  { 6060, "Goat" },
  { 6070, "Murre" },
  { 6071, "XXX" },
  { 6072, "Carrier Pigeon" },
  { 6080, "Dragonfly" },
  { 6081, "Yellow Dragonfly" },
  { 6090, "Turtle" },
  { 6100, "Springhare" },
  { 6220, "Wolf" },
  { 7000, "Fallen Hawks Soldier" },
  { 7100, "Ancient Hero of Zamor" },
  { 8000, "Torrent" },
  { 8100, "Ballista" },
  { 8101, "Trebuchet" },
  { 9000, "XXX" },
  { 9100, "XXX" },
  { 9200, "XXX" },
  { 9055, "XXX" },
  { 9800, "XXX" },
  { 9801, "XXX" },
}
local function rp(a)
  if not a or a == 0 then return nil end
  local v = readPointer(a)
  if not v or v == 0 then return nil end
  return v
end

local function worldChrMan()
  local sym = getAddressSafe("WorldChrMan")
  if not sym then return nil end
  return rp(sym)
end

local function playerChr()
  local w = worldChrMan()
  if not w then return nil end
  local holder = rp(w + K.PLAYER_PTR_OFFSET)
  if not holder then return nil end
  return rp(holder)
end

local function lockedChr()
  local sym = getAddressSafe("LastLockOnTarget")
  if not sym then return nil end
  return rp(sym)
end

local function spawnStruct()
  local w = worldChrMan()
  if not w then return nil end
  return rp(w + K.OFF_SPAWN_STRUCT)
end

local function readByteAt(a)
  local t = readBytes(a, 1, true)
  return t and t[1] or nil
end

local function team(chr) return readByteAt(chr + K.OFF_TEAM) end
local function setTeam(chr, v) writeBytes(chr + K.OFF_TEAM, v) end

local function chrData(chr)                -- the data module that holds HP / FP / stamina
  local mods = rp(chr + K.OFF_MODULES)
  if not mods then return nil end
  return rp(mods)
end

local function hp(chr)
  local data = chrData(chr)
  if not data then return nil end
  return readInteger(data + K.OFF_HP), readInteger(data + K.OFF_MAXHP)
end

local function looksLikeChr(chr)
  if not chr then return false end
  local t = team(chr)
  if not t or t > K.MAX_TEAM_VALUE then return false end
  return hp(chr) ~= nil
end

local function handleOf(chr) return readInteger(chr + K.OFF_HANDLE) end

local function alive(f)
  if not looksLikeChr(f.chr) then return false end
  if f.handle and handleOf(f.chr) ~= f.handle then return false end   -- address reused by another character
  local h = hp(f.chr)
  return h ~= nil and h > 0
end

local function rec(id) return getAddressList().getMemoryRecordByID(id) end

local function ensureOn(id)
  local r = rec(id)
  if not r then return false end
  if not r.Active then r.Active = true end
  return true
end

-- The table's own 150 ms timer calls GetPtr_3() and throws "arithmetic on a nil value (ChrPtrOffset)" whenever the
-- character list is gone (an NPC dies / despawns, a loading screen). It is wrapped so those errors stay silent.
local function installSafeGetPtr()
  local cur = rawget(_G, "GetPtr_3")
  if type(cur) ~= "function" or cur == S.safeGp3 then return end
  S.safeGp3 = function() pcall(cur) end
  S.origGp3 = cur
  _G.GetPtr_3 = S.safeGp3
end

local function playerPos()
  local p = playerChr()
  if not p then return nil end
  local mods = rp(p + K.OFF_MODULES)
  if not mods then return nil end
  local phys = rp(mods + 0x68)
  if not phys then return nil end
  return readFloat(phys + 0x70), readFloat(phys + 0x74), readFloat(phys + 0x78)
end

local function chrPosAddrs(chr)
  local mods = rp(chr + K.OFF_MODULES)
  if not mods then return nil end
  local phys = rp(mods + 0x68)
  if not phys then return nil end
  local pos2
  local p3 = rp(phys + 0xA8)
  if p3 then
    local p4 = rp(p3 + 0x18)
    if p4 then pos2 = p4 + 0x80 end
  end
  return phys + 0x70, pos2
end

local function getPos(chr)
  local a = chrPosAddrs(chr)
  if not a then return nil end
  return readFloat(a), readFloat(a + 4), readFloat(a + 8)
end

local function setPos(chr, x, y, z)
  local a, b = chrPosAddrs(chr)
  if not a then return end
  writeFloat(a, x); writeFloat(a + 4, y); writeFloat(a + 8, z)
  if b then writeFloat(b, x); writeFloat(b + 4, y); writeFloat(b + 8, z) end
end

------------------------------------------------------------------ animations
local function animChain(chr, off)
  local mods = rp(chr + K.OFF_MODULES)
  local m = mods and rp(mods + off[1])
  return m and (m + off[2]) or nil
end

function AN.cur(chr)                       -- id of the animation that is playing now (nil if unreadable)
  local a = animChain(chr, K.OFF_ANIM_CUR)
  return a and readInteger(a, true) or nil
end

function AN.play(chr, id)                  -- force an animation through the table's "Animation Override"
  local a = animChain(chr, K.OFF_ANIM_OVR)
  if not a then return false end
  writeInteger(a, id)
  return true
end

function AN.release(chr)
  local a = animChain(chr, K.OFF_ANIM_OVR)
  if a then writeInteger(a, -1) end
end

-- animation ids: 20010, "20010", "a000_020010"
function AN.animId(v)
  if type(v) == "number" then return math.floor(v) end
  if type(v) == "string" then
    local d = v:match("(%d+)%s*$")
    return d and tonumber(d) or nil
  end
end

-- npc.json "anim":  [ids]   or   { "stuck": [ids], "play": [ids], "delay": seconds }
-- returns { list = {ids to play}, stuck = {id = true} or nil, delay = seconds } or nil
function AN.readAnim(t)
  if type(t) ~= "table" then return nil end
  local raw
  for _, k in ipairs({ "anim", "anims", "animation", "animations" }) do
    if t[k] ~= nil then raw = t[k]; break end
  end
  if raw == nil then return nil end
  local function ids(x)
    local out = {}
    if type(x) ~= "table" then
      local one = AN.animId(x)
      if one then out[1] = one end
    else
      for _, v in ipairs(x) do local n = AN.animId(v); if n then out[#out + 1] = n end end
    end
    return out
  end
  local list, stuckRaw, delay
  if type(raw) == "table" and raw[1] == nil then            -- object form
    list = ids(raw.play or raw.list or raw.ids or raw.anim)
    stuckRaw, delay = raw.stuck or raw.stuckAnims, tonumber(raw.delay)
  else
    list = ids(raw)
    stuckRaw, delay = t.stuck or t.stuckAnims, tonumber(t.animDelay)
  end
  local stuck
  if stuckRaw ~= nil then
    local sl = ids(stuckRaw)
    if #sl > 0 then stuck = {}; for _, n in ipairs(sl) do stuck[n] = true end end
  end
  if #list == 0 and not stuck then return nil end
  return { list = list, stuck = stuck, delay = (delay and delay >= 0) and delay or K.ANIM_DELAY }
end

-- cosmetic settings must never be able to break the tool
local function try(f) pcall(f) end

local function trim(s) return (s:gsub("^%s+", ""):gsub("%s+$", "")) end
------------------------------------------------------------------ live NpcParam variants
-- NpcParam rows are numbered chr*10000 + variant. The base row (xxxx0000) is the debug/placeholder
-- one; the rows the game really uses (xxxx0050, xxxx0070 ...) carry the real HP and phase SpEffects.
local npcRows, thinkRows

local function resetParamCache() npcRows, thinkRows = nil, nil end

local function loadParamRows()
  if npcRows then return true end
  pcall(function()
    local pc  = rawget(_G, "ParamCacheV4")
    local gpt = rawget(_G, "GetParamTable")
    local lpt = rawget(_G, "LoadParamTable")
    local function rowsOf(index)
      local r = pc and pc[index]
      if r and next(r) ~= nil then return r end
      if gpt and lpt then
        local base = gpt(index)
        local t = base and lpt(base)
        if t and next(t) ~= nil then return t end
      end
      return nil
    end
    npcRows   = rowsOf(6)    -- NpcParam
    thinkRows = rowsOf(9)    -- NpcThinkParam
  end)
  if not npcRows then return false end
  return true
end

-- HP / SpEffect count / souls of one NpcParam row (nil if the row does not exist)
local function rowInfo(id)
  if not loadParamRows() then return nil end
  local a = npcRows[id]
  if not a then return nil end
  local fx = 0
  for i = 0, 7 do
    local v = readInteger(a + 0x4C + 4 * i)
    if v and v > 0 then fx = fx + 1 end
  end
  return { id = id, hp = readInteger(a + 0x24) or 0, fx = fx, soul = readInteger(a + 0x2C) or 0 }
end

-- a think row that really exists, so a variant never ends up with no AI
local function resolveThink(param, base)
  if not thinkRows then return param end
  if thinkRows[param] then return param end
  if base and thinkRows[base] then return base end
  return param
end
------------------------------------------------------------------ npc.json
-- minimal JSON reader (objects, arrays, strings, numbers, true/false/null)
local function parseJson(s)
  local pos = 1
  if s:sub(1, 3) == "\239\187\191" then pos = 4 end   -- UTF-8 BOM

  local function ws() pos = s:find("[^ \t\r\n]", pos) or (#s + 1) end
  local function fail(msg) error(msg .. " (at character " .. pos .. ")", 0) end

  local ESC = { n = "\n", t = "\t", r = "\r", b = "\b", f = "\f", ["/"] = "/", ["\\"] = "\\", ['"'] = '"' }
  local function str()
    local out = {}
    pos = pos + 1
    while true do
      local c = s:sub(pos, pos)
      if c == "" then fail("unterminated string") end
      if c == '"' then pos = pos + 1; break end
      if c == "\\" then
        local n = s:sub(pos + 1, pos + 1)
        if n == "u" then
          local cp = tonumber(s:sub(pos + 2, pos + 5), 16) or 63
          out[#out + 1] = (cp < 128 and string.char(cp)) or (utf8 and utf8.char(cp)) or "?"
          pos = pos + 6
        else
          out[#out + 1] = ESC[n] or n
          pos = pos + 2
        end
      else
        out[#out + 1] = c
        pos = pos + 1
      end
    end
    return table.concat(out)
  end

  local value
  function value()
    ws()
    local c = s:sub(pos, pos)
    if c == "{" then
      pos = pos + 1
      local t = {}
      ws()
      if s:sub(pos, pos) == "}" then pos = pos + 1; return t end
      while true do
        ws()
        if s:sub(pos, pos) ~= '"' then fail("expected a quoted name") end
        local k = str()
        ws()
        if s:sub(pos, pos) ~= ":" then fail("expected ':'") end
        pos = pos + 1
        t[k] = value()
        ws()
        local d = s:sub(pos, pos)
        pos = pos + 1
        if d == "}" then break end
        if d ~= "," then pos = pos - 1; fail("expected ',' or '}'") end
        ws()
        if s:sub(pos, pos) == "}" then pos = pos + 1; break end   -- tolerate a trailing comma
      end
      return t
    elseif c == "[" then
      pos = pos + 1
      local t = {}
      ws()
      if s:sub(pos, pos) == "]" then pos = pos + 1; return t end
      while true do
        t[#t + 1] = value()
        ws()
        local d = s:sub(pos, pos)
        pos = pos + 1
        if d == "]" then break end
        if d ~= "," then pos = pos - 1; fail("expected ',' or ']'") end
        ws()
        if s:sub(pos, pos) == "]" then pos = pos + 1; break end   -- tolerate a trailing comma
      end
      return t
    elseif c == '"' then
      return str()
    elseif s:find("^true", pos) then pos = pos + 4; return true
    elseif s:find("^false", pos) then pos = pos + 5; return false
    elseif s:find("^null", pos) then pos = pos + 4; return nil
    else
      local num = s:match("^-?%d+%.?%d*[eE]?[+-]?%d*", pos)
      if not num or num == "" then fail("unexpected character '" .. c .. "'") end
      pos = pos + #num
      return tonumber(num)
    end
  end

  local v = value()
  return v
end

-- sorted list of { name=, param=, think=, chrNum=, phase2= } / lower-case name -> entry
local npcDb, npcByLower = {}, {}

local function readFile(path)
  local f = io.open(path, "rb")
  if not f then return nil end
  local d = f:read("a")
  f:close()
  return d
end

-- stat multipliers from npc.json:  "hp": 3, "fp": 2, "stamina": 2, "poise": 5
-- (as keys of the entry, or grouped:  "mult": { "hp": 3, "poise": 5 }; "health" and "sp" are accepted too)
local function readMult(t)
  if type(t) ~= "table" then return nil end
  local src = (type(t.mult) == "table" and t.mult) or (type(t.multipliers) == "table" and t.multipliers) or t
  local function num(...)
    for _, k in ipairs({ ... }) do
      local n = tonumber(src[k]); if not n and src ~= t then n = tonumber(t[k]) end
      if n and n > 0 then return n end
    end
  end
  local m = { hp = num("hp", "health", "hpMult", "hp_mult"), fp = num("fp", "fpMult", "fp_mult"),
              sp = num("stamina", "sp", "staminaMult", "stamina_mult"), poise = num("poise", "poiseMult", "poise_mult") }
  if m.hp or m.fp or m.sp or m.poise then return m end
  return nil
end

local function toChr(c)
  if c == nil then return nil end
  local n = tonumber((tostring(c):gsub("^[cC]", "")))
  return n and math.floor(n) or nil
end

-- 9-digit (humanoid) summon fields, all optional:  "init": CharaInitId, "entity": EventEntityId, "talk": TalkId
local function readNine(t)
  if type(t) ~= "table" then return nil, nil, nil end
  local function n(...)
    for _, k in ipairs({ ... }) do local v = tonumber(t[k]); if v then return math.floor(v) end end
  end
  return n("init", "charaInit", "chara", "initId"), n("entity", "event", "eventEntityId"), n("talk", "talkId")
end

-- the chr model is only ever taken from npc.json; nothing is derived from the NPC id
local function entryFromValue(name, v)
  local param, think, chr, ph2, mult
  if type(v) == "table" then
    mult = readMult(v)
    if v.phase2 == false then ph2 = { none = true } end        -- "phase2": false = never chain this boss
    local raw = v.phase2 or v[4]                    -- phase 2: 52201000 | [52201000, think, chr] | {param=, think=, chr=}
    if type(raw) == "table" then
      local pp = tonumber(raw.param or raw[1])
      if pp then
        ph2 = { param = math.floor(pp), think = tonumber(raw.think or raw[2]), chrNum = toChr(raw.chr or raw[3]),
                mult = readMult(raw), anim = AN.readAnim(raw), with = AN.readWith(name, raw) }
        ph2.init, ph2.entity, ph2.talk = readNine(raw)
      end
    elseif raw ~= nil and tonumber(raw) then
      if tonumber(raw) == 0 then ph2 = { none = true } else ph2 = { param = math.floor(tonumber(raw)) } end
    end
    if v[1] ~= nil then
      param, think, chr = v[1], v[2], v[3]
    else
      param, think, chr = v.param or v.npc or v.id, v.think or v.ai, v.chr
    end
  else
    param = v
  end
  param = tonumber(param)
  if not param then return nil end
  param = math.floor(param)
  think = tonumber(think); think = think and math.floor(think) or param
  local chrNum = toChr(chr)                    -- may be nil: the entry still loads, it just needs a chr before it can spawn
  local ent = { name = name, param = param, think = think, chrNum = chrNum, phase2 = ph2, mult = mult,
                anim = (type(v) == "table") and AN.readAnim(v) or nil,
                with = (type(v) == "table") and AN.readWith(name, v) or nil }
  if type(v) == "table" then ent.init, ent.entity, ent.talk = readNine(v) end
  return ent
end

-- companions:  "with": [ { "name": .., "param": .., "think": .., "chr": "c5410", "anim": .. }, ... ]  (or a single object)
function AN.readWith(owner, raw)
  if type(raw) ~= "table" then return nil end
  local src = raw.with or raw.companions or raw.companion or raw.extra
  if type(src) ~= "table" then return nil end
  if src[1] == nil and (src.param or src.npc or src.id) then src = { src } end     -- a single object
  local out = {}
  for i, item in ipairs(src) do
    if type(item) == "table" then
      local e = entryFromValue(tostring(item.name or (tostring(owner) .. " companion " .. i)), item)
      if e and not K.BLOCKED[e.chrNum] then
        e.with, e.phase2 = nil, nil                  -- companions do not chain further
        out[#out + 1] = e
      end
    end
  end
  return (#out > 0) and out or nil
end

-- returns ok, countOrError, skipped
local function loadNpcFile(path)
  local data = readFile(path)
  if not data then return false, "could not open the file" end
  local ok, obj = pcall(parseJson, data)
  if not ok then return false, "JSON error: " .. tostring(obj) end
  if type(obj) ~= "table" then return false, "the top level must be an object { \"Name\": [id, think] }" end
  local db, by, skipped, noChr = {}, {}, 0, 0
  local function addEntry(name, v)
    local e = (type(name) == "string") and entryFromValue(name, v) or nil
    if e and not K.BLOCKED[e.chrNum] then
      db[#db + 1] = e
      by[name:lower()] = e
      if not e.chrNum then noChr = noChr + 1 end
    else
      skipped = skipped + 1
    end
  end
  if obj[1] ~= nil then                        -- a LIST: [ {"name":..,"param":..}, ["Name", param, think, chr], ... ]
    for _, item in ipairs(obj) do
      if type(item) == "table" and (item.name or item.Name) then
        addEntry(tostring(item.name or item.Name), item)
      elseif type(item) == "table" and type(item[1]) == "string" and not tonumber(item[1]) then
        local rest = {}
        for i = 2, #item do rest[#rest + 1] = item[i] end
        addEntry(item[1], rest)
      else
        skipped = skipped + 1
      end
    end
  else                                         -- a DICTIONARY: { "Name": [param, think, chr], ... }
    for name, v in pairs(obj) do addEntry(name, v) end
  end
  table.sort(db, function(a, b) return a.name:lower() < b.name:lower() end)
  npcDb, npcByLower = db, by
  return true, #db, skipped, noChr
end

------------------------------------------------------------------ small helpers
local function setStatus(msg, kind) if UI.setStatus then UI.setStatus(msg, kind) end end
local function updateList() if UI.updateList then UI.updateList() end end
local function numOf(box, default)
  local n = tonumber(box and box.Text or "")
  if n == nil then return default end
  return n
end
local function clampTeam(v)
  v = math.floor(v)
  if v < 0 then v = 0 end
  if v > K.MAX_TEAM_VALUE then v = K.MAX_TEAM_VALUE end
  return v
end
local MODE_NAME = { ally = "Ally", enemy = "Enemy", indep = "Independent" }

------------------------------------------------------------------ AI target / flags / HP
local function aiTargetAddr(chr)               -- the table's "Target HandleID": [[[chr+0x570]+0xC0]+0xC950]+0x320
  local p = rp(chr + 0x570)
  p = p and rp(p + 0xC0)
  p = p and rp(p + 0xC950)
  return p and (p + 0x320) or nil
end

local function clearTarget(chr)
  local a = aiTargetAddr(chr)
  if a then writeInteger(a, -1) end
end

local function targetsPlayer(chr, myHandle)
  local a = aiTargetAddr(chr)
  if not a or not myHandle then return false end
  return readInteger(a) == myHandle
end

local function setGod(chr, on)                 -- NoDead + NoDamage on the data module
  local d = chrData(chr)
  if not d then return false end
  local b = readByteAt(d + K.OFF_FLAGS)
  if not b then return false end
  if on then b = b | 0x03 else b = b & 0xFC end
  writeBytes(d + K.OFF_FLAGS, b & 0xFF)
  return true
end

local function healOne(f)
  local d = chrData(f.chr)
  if not d then return false end
  for _, p in ipairs({ { K.OFF_MAXHP, K.OFF_HP }, { K.OFF_MAXFP, K.OFF_FP }, { K.OFF_MAXSP, K.OFF_SP } }) do
    local mx = readInteger(d + p[1])
    if mx and mx > 0 then writeInteger(d + p[2], mx) end
  end
  return true
end

local function applyHpScale(f, keepRatio)
  local d = chrData(f.chr)
  local mh = d and readInteger(d + K.OFF_MAXHP)
  if not mh or mh <= 0 then return false end
  if not f.baseMaxHp then f.baseMaxHp = mh end
  local m = f.hpMult or 1
  if m <= 0 then m = 1 end
  if math.abs(m - 1) < 0.001 and not f.hpTarget then return true end
  local nh = math.floor(f.baseMaxHp * m + 0.5)
  if nh > 2000000000 then nh = 2000000000 end
  if nh < 1 then nh = 1 end
  local cur = readInteger(d + K.OFF_HP)
  local newHp = nh
  if keepRatio and cur and cur > 0 then newHp = math.max(1, math.floor(nh * math.min(1, cur / mh) + 0.5)) end
  f.hpTarget, f.hpFix = nh, K.HPFIX_TICKS
  writeInteger(d + K.OFF_MAXHP, nh); writeInteger(d + K.OFF_HP, newHp)
  for _, o in ipairs({ 0x140, 0x144 }) do
    local b = readInteger(d + o)
    if b and b > 0 then writeInteger(d + o, nh) end
  end
  return true
end

local function enforceHp(f)                    -- the game can recompute max HP right after a spawn
  local d = chrData(f.chr)
  if not d then return end
  local mh = readInteger(d + K.OFF_MAXHP)
  if mh and mh > 0 and mh ~= f.hpTarget then
    local cur = readInteger(d + K.OFF_HP) or 0
    writeInteger(d + K.OFF_MAXHP, f.hpTarget)
    if cur >= mh then writeInteger(d + K.OFF_HP, f.hpTarget) end
  end
end

local function poiseModule(chr)
  local mods = rp(chr + K.OFF_MODULES)
  return mods and rp(mods + K.OFF_SUPERARMOR) or nil
end

local function statScale(f, reassert)          -- FP / stamina / poise multipliers from npc.json
  local m = f.mult
  if not m or not (m.fp or m.sp or m.poise) then return end
  local d = chrData(f.chr)
  if not d then return end
  f.statBase = f.statBase or {}
  local b = f.statBase
  local function intStat(key, offMax, offCur, mult)
    if not mult then return end
    local mx = readInteger(d + offMax)
    if not mx or mx <= 0 then return end
    if not b[key] then b[key] = mx end
    local nv = math.max(1, math.min(2000000000, math.floor(b[key] * mult + 0.5)))
    if mx ~= nv then
      writeInteger(d + offMax, nv)
      if not reassert then writeInteger(d + offCur, nv) end
      local cur = readInteger(d + offCur)
      if reassert and cur and cur >= mx then writeInteger(d + offCur, nv) end
    end
  end
  intStat("fp", K.OFF_MAXFP, K.OFF_FP, m.fp)
  intStat("sp", K.OFF_MAXSP, K.OFF_SP, m.sp)
  if m.poise then
    local pm = poiseModule(f.chr)
    local mx = pm and readFloat(pm + K.OFF_MAXPOISE)
    if mx and mx == mx and mx > 0 then
      if not b.poise then b.poise = mx end
      local nv = b.poise * m.poise
      if math.abs(mx - nv) > 0.01 then
        writeFloat(pm + K.OFF_MAXPOISE, nv)
        writeFloat(pm + K.OFF_POISE, nv)
      end
    end
  end
end

local function killOne(f)
  if not alive(f) then return false end
  local d = chrData(f.chr)
  if not d then return false end
  setGod(f.chr, false)
  writeInteger(d + K.OFF_HP, 0)
  local b = readByteAt(f.chr + 0x1C5)                 -- the table's "Kill Character" flag (bit 7)
  if b then writeBytes(f.chr + 0x1C5, b | 0x80) end
  return true
end

-- the team a character really belongs to; a character that just spawned can read team 0
local function origTeam(cur, param)
  local t = team(cur)
  if t and t > 0 and t <= K.MAX_TEAM_VALUE then return t end
  if param and loadParamRows() and npcRows[param] then
    local nt = readByteAt(npcRows[param] + 0x133)
    if nt and nt > 0 and nt <= K.MAX_TEAM_VALUE then return nt end
  end
  return t or 0
end

------------------------------------------------------------------ teams
local function modeTeam(f)
  if f.team then return clampTeam(f.team) end          -- a team id typed for this character wins over its side
  if f.mode == "ally" then return clampTeam(numOf(UI.allyTeam, K.TEAM_ALLY)) end
  if f.mode == "indep" then return clampTeam(numOf(UI.indepTeam, K.TEAM_INDEP)) end
  local typed = tonumber(UI.enemyTeam and UI.enemyTeam.Text or "")
  if typed then return clampTeam(typed) end
  local o = f.orig or 0
  if o == 0 or K.FRIENDLY[o] then return K.TEAM_ENEMY end   -- friendly NPCs are turned into plain enemies
  return o
end

local function applyTeams()
  for _, f in ipairs(S.summons) do
    if alive(f) then
      local want = modeTeam(f)
      if want and team(f.chr) ~= want then setTeam(f.chr, want) end
    end
  end
end

local function setMode(f, mode)
  f.mode, f.team = mode, nil
  if looksLikeChr(f.chr) then
    setTeam(f.chr, modeTeam(f))
    clearTarget(f.chr)                                 -- make the AI choose again
  end
end

local function releaseAll()                            -- give every character its own team back and forget them
  for _, f in ipairs(S.summons) do
    if looksLikeChr(f.chr) and f.orig then setTeam(f.chr, f.orig) end
  end
  local n = #S.summons
  S.summons = {}
  return n
end

-- take ONE character off the list: its own team is restored, the character itself stays in the world
local function removeFighter(f)
  if looksLikeChr(f.chr) and f.orig and (f.handle == nil or handleOf(f.chr) == f.handle) then
    setTeam(f.chr, f.orig)
    AN.release(f.chr)
  end
  for i = #S.jobs, 1, -1 do
    local j = S.jobs[i]
    if j.replace == f or j.ownerF == f then table.remove(S.jobs, i) end
  end
  if S.current and S.current.job and S.current.job.replace == f then S.current = nil end
  for _, o in ipairs(S.summons) do if o.owner == f then o.owner = nil end end
  for i, o in ipairs(S.summons) do
    if o == f then table.remove(S.summons, i); break end
  end
end

local function clearFallen()                           -- dead / unloaded entries (not the ones being respawned)
  local list = {}
  for _, f in ipairs(S.summons) do
    if not f.pending and not alive(f) then list[#list + 1] = f end
  end
  for _, f in ipairs(list) do removeFighter(f) end
  return #list
end

local function killAndClearAll()
  local n = 0
  for _, f in ipairs(S.summons) do if killOne(f) then n = n + 1 end end
  S.summons, S.jobs, S.current, S.spawning = {}, {}, nil, false
  return n
end

------------------------------------------------------------------ catalog (who can be summoned)
local function tableDropdown()
  local out = {}
  pcall(function()
    local r = rec(K.REC_ENEMY_DROPDOWN)
    local lines = r and r.DropDownList and r.DropDownList.Text or ""
    for line in lines:gmatch("[^\r\n]+") do
      local d, nm = line:match("^%s*[cC]?(%d+)%s*[:=]%s*(.-)%s*$")
      if d and tonumber(d) ~= 0 then
        out[#out + 1] = { tonumber(d), (nm ~= "" and nm or K.chrStr(tonumber(d))) }
      end
    end
  end)
  return out
end

local function buildCatalog()
  local list, seen = {}, {}
  local function add(t)
    local key = tostring(t.param) .. "/" .. tostring(t.chrNum or -1)
    if seen[key] then return end
    seen[key] = true
    list[#list + 1] = t
  end
  for _, e in ipairs(npcDb) do
    if not e.chrNum then e.chrNum = K.IS_NINE(e.param) and 0 or (e.param // 10000) end
    if not K.BLOCKED[e.chrNum] then e.src = "json"; add(e) end
  end
  local function addChr(n, name)
    if n == 0 or K.BLOCKED[n] then return end
    add({ name = name, param = n * 10000, think = n * 10000, chrNum = n, src = "table" })
  end
  for _, d in ipairs(tableDropdown()) do addChr(d[1], d[2]) end
  for _, d in ipairs(BUILTIN) do addChr(d[1], d[2]) end
  table.sort(list, function(a, b) return a.name:lower() < b.name:lower() end)
  S.catalog = list
end

local function findInCatalog(text)
  local key = trim(text):lower()
  if key == "" then return nil end
  local hit, n = nil, 0
  for _, t in ipairs(S.catalog) do
    local nm = t.name:lower()
    if nm == key then return t end
    if nm:find(key, 1, true) then hit = t; n = n + 1 end
  end
  if n == 1 then return hit end
  if n > 1 then return nil, "'" .. text .. "' matches several characters, be more specific" end
  return nil
end

-- text -> template { name, param, think, chrNum, ... }
local function resolveText(text)
  text = trim(text)
  if text == "" then return nil, "nothing typed" end
  local lower = text:lower()
  local c, a, b = lower:match("^c(%d+):(%d+)=?(%d*)$")
  if c then
    local chrNum, npc = tonumber(c), tonumber(a)
    if K.BLOCKED[chrNum] then return nil, "c" .. c .. " crashes the game" end
    return { name = K.chrStr(chrNum), param = npc, think = (b ~= "" and tonumber(b)) or npc, chrNum = chrNum }
  end
  c = lower:match("^c(%d+)$")
  if c then
    local chrNum = tonumber(c)
    if K.BLOCKED[chrNum] then return nil, "c" .. c .. " crashes the game" end
    for _, t in ipairs(S.catalog) do if t.chrNum == chrNum then return t end end
    return { name = K.chrStr(chrNum), param = chrNum * 10000, think = chrNum * 10000, chrNum = chrNum }
  end
  a, b = lower:match("^(%d+)=?(%d*)$")
  if a then
    local npc = tonumber(a)
    for _, e in ipairs(npcDb) do
      if e.param == npc then
        local r = {}
        for k, v in pairs(e) do r[k] = v end
        if b ~= "" then r.think = tonumber(b) end
        return r
      end
    end
    local chrNum = K.IS_NINE(npc) and 0 or (npc // 10000)
    if K.BLOCKED[chrNum] then return nil, "that character crashes the game" end
    local nm = "NPC " .. a
    for _, t in ipairs(S.catalog) do if t.chrNum == chrNum and t.src == "table" then nm = t.name .. " #" .. a; break end end
    return { name = nm, param = npc, think = (b ~= "" and tonumber(b)) or npc, chrNum = chrNum }
  end
  local t, err = findInCatalog(text)
  if t then return t end
  return nil, err or ("unknown character '" .. text .. "'")
end

------------------------------------------------------------------ jobs
local function copyJob(j)
  local n = {}
  for k, v in pairs(j) do n[k] = v end
  n.replace, n.ax, n.ay, n.az, n.kind = nil, nil, nil, nil, nil
  return n
end

local function jobFrom(t, mode, o)
  local chrNum = t.chrNum or (K.IS_NINE(t.param) and 0 or (t.param // 10000))
  local think = resolveThink(t.think or t.param, chrNum * 10000)
  local mult = t.mult
  local hpm = o.hpMult
  if (not hpm or math.abs(hpm - 1) < 0.001) and mult and mult.hp then hpm = mult.hp end
  return { id = K.chrStr(chrNum), chrNum = chrNum, param = t.param, think = think, custom = t.custom,
           init = t.init, entity = t.entity, talk = t.talk, name = t.name or K.chrStr(chrNum),
           mode = mode, hpMult = hpm, mult = mult, god = o.god, anim = t.anim, phase2 = t.phase2, team = o.team,
           with = t.with, dist = o.dist, ang = o.ang or 0 }
end

local function companionJob(w, mode, ownerName, o, ang)
  if not w or not w.param then return nil end
  local chrNum = w.chrNum or (K.IS_NINE(w.param) and 0 or (w.param // 10000))
  if K.BLOCKED[chrNum] then return nil end
  local j = jobFrom({ name = w.name or (tostring(ownerName) .. " companion"), param = w.param, think = w.think,
                      chrNum = chrNum, init = w.init, entity = w.entity, talk = w.talk, mult = w.mult, anim = w.anim },
                    mode, { dist = o.dist, ang = ang, god = o.god, hpMult = w.mult and w.mult.hp or nil, team = o.team })
  j.companion = true
  return j
end

local function ensureSpawner()
  pcall(installSafeGetPtr)
  if not worldChrMan() then
    setStatus("WorldChrMan not found. Attach to eldenring.exe, tick [ Enable ] and load into the game world first.", "bad")
    return false
  end
  local ok = ensureOn(K.REC_TARGETED_ENEMY) and ensureOn(K.REC_SPAWNER_OUTER) and ensureOn(K.REC_SPAWNER_INNER)
  if not ok or not rec(K.REC_SPAWN_TRIGGER) then
    setStatus("Could not find the table's spawner records. This needs the Hexinton v8.0.4 table.", "bad")
    return false
  end
  return true
end

-- queue `count` copies of template t in the given mode, on a ring around the player
local function queueSummon(t, mode, count, o)
  count = math.max(1, math.min(K.MAX_COPIES, math.floor(count or 1)))
  loadParamRows()
  S.ring = S.ring + 1
  local base = S.ring * 0.9
  for i = 1, count do
    local ang = base + (i - 1) * 2 * math.pi / count
    local oo = { dist = o.dist, ang = ang, god = o.god, hpMult = o.hpMult, team = o.team }
    local bossJob = jobFrom(t, mode, oo)
    S.jobs[#S.jobs + 1] = bossJob
    for ci, w in ipairs(t.with or {}) do
      local cj = companionJob(w, mode, t.name, oo, ang + 0.3 * ci)
      if cj then cj.ownerJob = bossJob; S.jobs[#S.jobs + 1] = cj end
    end
  end
  S.spawning = true
end

------------------------------------------------------------------ spawn state machine (from Boss Brawl)
local function writeJob(j)
  local s = spawnStruct()
  if not s then return false end
  if j.custom then
    local slot, err, npcSlot = CN.apply(j.custom)
    if not slot then CN.lastErr = err; return false end
    j.init = slot
    if npcSlot then j.param = npcSlot end          -- this build's own NpcParam row (own name text)
  end
  local bytes = {}
  for i = 1, #j.id do bytes[#bytes + 1] = j.id:byte(i); bytes[#bytes + 1] = 0 end
  bytes[#bytes + 1] = 0; bytes[#bytes + 1] = 0
  writeBytes(s + 0x100, bytes)
  writeInteger(s + 0xF0, j.param)
  writeInteger(s + 0xF4, j.think or j.param)
  if K.IS_NINE(j.param) then
    writeInteger(s + 0xF8, j.entity or 0)
    writeInteger(s + 0xFC, j.talk or 0)
    writeInteger(s + 0x17C, j.init or ((j.param // 1000) % 100000))
    writeBytes(s + 0x178, 1)
    writeInteger(s + 0x180, 5)
  else
    writeBytes(s + 0x178, 0)
    writeInteger(s + 0x180, 0)
  end
  local x, y, z = playerPos()
  if not x then return false end
  local px, py, pz = x + (j.dist or K.DEFAULT_DIST) * math.cos(j.ang or 0), y + 0.3, z + (j.dist or K.DEFAULT_DIST) * math.sin(j.ang or 0)
  if j.ax then px, py, pz = j.ax, j.ay, j.az end
  writeFloat(s + 0xB0, px)
  writeFloat(s + 0xB4, py)
  writeFloat(s + 0xB8, pz)
  return true, px, py, pz
end

local function nearExpected(chr, ex, ey, ez)
  local x, y, z = getPos(chr)
  if not x or x ~= x or not y or not z then return false end
  local dx, dz = x - ex, z - ez
  return (dx * dx + dz * dz) < (8 * 8) and math.abs(y - ey) < 30
end

local function isClaimed(c)
  local hc = handleOf(c)
  for _, f in ipairs(S.summons) do
    if f.chr == c and (f.handle == nil or f.handle == hc) then return true end
  end
  local h = S.claimed[c]
  if h == nil then return false end
  if h == true then return true end
  return h == hc
end

local function findSpawned(cur)
  local me = playerChr() or 0
  local cands = {}
  local okS, se = pcall(readQword, "SpawnedEnemy")
  if okS and se and se ~= 0 then cands[#cands + 1] = se end
  local w = worldChrMan()
  if w then
    local l1 = rp(w + 0x1E268)
    local arr = l1 and rp(l1 + 0x18)
    if arr then
      for i = 0, 63 do
        local p = readPointer(arr + i * 0x10)
        if p and p ~= 0 then cands[#cands + 1] = p end
      end
    end
  end
  for _, c in ipairs(cands) do
    if c ~= me and not isClaimed(c) and looksLikeChr(c) and (hp(c) or 0) > 0
       and nearExpected(c, cur.ex, cur.ey, cur.ez) then
      return c
    end
  end
  return nil
end

local function summonLabel(f)
  local cj = f.cur or f.job
  local tag = (cj and cj.param) and ("  #" .. tostring(cj.param)) or ""
  if f.name and f.id and f.name ~= f.id then return string.format("%s (%s)%s", f.name, f.id, tag) end
  return (f.name or f.id or "?") .. tag
end

-- animation state of one summon: log of animation ids + the stuck-spawn rescue
function AN.register(f, j)
  f.an = { born = S.tick, since = S.tick, idx = 0, log = {}, list = j and j.anim or nil }
end

function AN.tick(f)
  local a = f.an
  if not a then return end
  local cur = AN.cur(f.chr)
  if not cur then return end
  local tick = S.tick
  if cur ~= a.last then
    a.last, a.since = cur, tick
    if #a.log < K.ANIM_LOG_MAX and tick - a.born <= K.ANIM_LOG_TICKS then
      a.log[#a.log + 1] = { id = cur, t = tick - a.born, forced = (a.playing == cur) or nil }
    end
  end
  if a.playing then
    if cur == a.playing then a.started = true end
    if (a.started and cur ~= a.playing) or tick - a.playAt >= K.ANIM_PLAY_TICKS then
      AN.release(f.chr)
      a.playing, a.started, a.since = nil, false, tick
    end
    return
  end
  local spec = a.list
  if not spec or a.idx >= #spec.list then return end
  local age = tick - a.born
  if age > K.ANIM_WATCH_TICKS or age < spec.delay * 10 then return end
  local stuck
  if spec.stuck then
    stuck = spec.stuck[cur] == true
  else
    if tick % 5 == 0 then
      local x, y, z = getPos(f.chr)
      if x and x == x and z then
        local r = a.ref
        if r and (x - r[1]) ^ 2 + (z - r[3]) ^ 2 > 0.0625 then a.since = tick end
        a.ref = { x, y, z }
      end
    end
    stuck = tick - a.since >= K.ANIM_STUCK_TICKS
  end
  if not stuck then return end
  local id = spec.list[a.idx + 1]
  if id and AN.play(f.chr, id) then
    a.idx = a.idx + 1
    a.playing, a.playAt, a.started = id, tick, false
    setStatus(string.format("%s looked stuck (animation %d): playing animation %d  (%d/%d).",
      summonLabel(f), cur, id, a.idx, #spec.list))
  end
end

function AN.report()
  local out = {}
  for i, f in ipairs(S.summons) do
    local a = f.an
    out[#out + 1] = string.format("%d. %s%s%s", i, summonLabel(f), f.companion and "   [companion]" or "",
      alive(f) and "" or "   (not alive)")
    if a and #a.log > 0 then
      local seq = {}
      for _, e in ipairs(a.log) do
        seq[#seq + 1] = string.format("%d@%.1fs%s", e.id, e.t / 10, e.forced and "*" or "")
      end
      out[#out + 1] = "     animations seen (id@seconds after it appeared, * = forced by this script):"
      out[#out + 1] = "     " .. table.concat(seq, "  ")
      out[#out + 1] = string.format("     the first one, %d, is normally the spawn animation  ->  \"stuck\": [%d]", a.log[1].id, a.log[1].id)
    else
      out[#out + 1] = "     (nothing recorded yet)"
    end
    out[#out + 1] = ""
  end
  if #out == 0 then out[1] = "No summons yet." end
  return table.concat(out, "\n")
end

local function registerSummon(cur, j)
  local f = j.replace
  if f then                                           -- revive / phase 2: same list row, new character
    f.chr, f.orig, f.pending = cur, origTeam(cur, j.param), false
    f.seen, f.deadTicks, f.deadAt, f.lastHp = false, 0, nil, nil
    f.baseMaxHp, f.hpTarget, f.statBase = nil, nil, nil
    f.hpMult, f.mult, f.god, f.team = j.hpMult, j.mult, j.god, j.team
    if j.kind == "phase" then
      f.cur, f.phase, f.id, f.name = j, (f.phase or 1) + 1, j.id, j.name
    else
      f.cur, f.phase = f.job, 1
      if f.job then f.id, f.name = f.job.id, f.job.name end
    end
  else
    f = { chr = cur, orig = origTeam(cur, j.param), mode = j.mode, id = j.id, name = j.name, job = j, cur = j,
          phase = 1, hpMult = j.hpMult, mult = j.mult, god = j.god, companion = j.companion, team = j.team,
          owner = j.ownerF or (j.ownerJob and j.ownerJob.row) }
    table.insert(S.summons, f)
  end
  f.handle = handleOf(cur)
  j.row = f
  AN.register(f, j)
  S.claimed[cur] = f.handle or true
  setTeam(cur, modeTeam(f))                           -- the side is set the moment it appears
  applyHpScale(f)
  statScale(f); f.statFix = K.HPFIX_TICKS
  if f.god then setGod(cur, true) end
  return f
end

local function step()
  if not S.current then
    local j = S.jobs[1]
    if not j then
      S.spawning = false
      updateList()
      return
    end
    local tr = rec(K.REC_SPAWN_TRIGGER)
    if tr and tr.Active then                          -- the previous one-shot has not unticked yet
      S.trigWait = S.trigWait + 1
      if S.trigWait >= 20 then tr.Active = false; S.trigWait = 0 end
      return
    end
    S.trigWait = 0
    table.remove(S.jobs, 1)
    local okw, ex, ey, ez = writeJob(j)
    if not okw then
      S.jobs = {}; S.spawning = false
      setStatus(CN.lastErr or ("Could not write spawn data for " .. j.id .. " (not in the game world yet?)."), "bad")
      CN.lastErr = nil
      return
    end
    S.current = { job = j, ex = ex, ey = ey, ez = ez, ticks = K.SPAWN_WAIT_TICKS }
    rec(K.REC_SPAWN_TRIGGER).Active = true
    return
  end

  if GetPtr_3 then pcall(GetPtr_3) end
  local cur = findSpawned(S.current)
  if cur then
    local j = S.current.job
    local f = registerSummon(cur, j)
    S.current = nil
    updateList()
    setStatus(string.format("%s: %s summoned (%d left in the queue).%s", MODE_NAME[j.mode] or j.mode, summonLabel(f), #S.jobs,
      CN.pendingName and ("  " .. CN.pendingName) or ""), "good")
    CN.pendingName = nil
    return
  end
  S.current.ticks = S.current.ticks - 1
  if S.current.ticks <= 0 then
    local j = S.current.job
    setStatus("Spawn of " .. j.id .. " did not register in time (skipped).", "bad")
    if j.replace then j.replace.pending = false end
    S.current = nil
  end
end

------------------------------------------------------------------ revive / phase 2 / dismiss
local function fallbackSpot()
  local x, y, z = playerPos()
  if not x then return nil end
  return x + K.DEFAULT_DIST, y, z
end

local function queueRespawn(f, job, kind)
  if f.pending then return false end
  local ax, ay, az
  if f.lastPos then ax, ay, az = f.lastPos[1], f.lastPos[2], f.lastPos[3] else ax, ay, az = fallbackSpot() end
  if not ax then return false end
  if not ensureSpawner() then return false end
  loadParamRows()
  local j = copyJob(job)
  j.mode = f.mode                                     -- keeps the side it had when it fell
  j.ax, j.ay, j.az, j.replace, j.kind = ax, ay + 0.3, az, f, kind
  f.pending = true
  S.jobs[#S.jobs + 1] = j
  if job.with and kind ~= "companion" then
    for ci, w in ipairs(job.with) do
      local cj = companionJob(w, f.mode, job.name, { dist = K.DEFAULT_DIST, god = f.god }, 0)
      if cj then
        local row
        for _, o in ipairs(S.summons) do
          if o.owner == f and o.job and o.job.param == cj.param then row = o; break end
        end
        if not (row and (row.pending or alive(row))) then
          cj.ax, cj.ay, cj.az, cj.kind = ax + ci * K.COMPANION_SPACING, ay + 0.3, az, "companion"
          cj.ownerF = f
          if row then cj.replace = row; row.pending = true end
          S.jobs[#S.jobs + 1] = cj
        end
      end
    end
  end
  S.spawning = true
  return true
end

local function phaseJobFor(f)
  local cj = f.cur or f.job
  local p2 = cj and cj.phase2
  if not (p2 and p2.param) then return nil end
  local chrNum = p2.chrNum or (K.IS_NINE(p2.param) and 0 or (p2.param // 10000))
  if K.BLOCKED[chrNum] then return nil end
  local mult = p2.mult or cj.mult
  return { id = K.chrStr(chrNum), chrNum = chrNum, param = p2.param,
           think = resolveThink(p2.think or p2.param, chrNum * 10000),
           init = p2.init, entity = p2.entity, talk = p2.talk,
           name = (cj.name or K.chrStr(cj.chrNum or 0)) .. " (phase 2)", mode = f.mode, god = f.god,
           mult = mult, hpMult = (p2.mult and p2.mult.hp) or f.hpMult, anim = p2.anim, with = p2.with }
end

local function reviveOne(f)
  if alive(f) then return "alive" end
  if f.pending then return "pending" end
  if not f.job then return "nojob" end
  return queueRespawn(f, f.job, "revive") and "queued" or "failed"
end

local function onDeath(f)
  f.deadAt = S.tick
  if UI.phase and UI.phase.Checked and (f.phase or 1) == 1 then
    local pj = phaseJobFor(f)
    if pj and queueRespawn(f, pj, "phase") then
      setStatus(string.format("%s fell: spawning its next phase (%s)...", summonLabel(f), pj.id), "good")
      return
    end
  end
  setStatus(summonLabel(f) .. " has fallen." .. (f.job and "  Use Revive to bring it back." or ""), "info")
end

------------------------------------------------------------------ positioning
local function playerRingPos(index, count)
  local px, py, pz = playerPos()
  if not px then return nil end
  local ang = (index / math.max(1, count)) * 2 * math.pi
  return px + K.FOLLOW_RING * math.cos(ang), py + 0.3, pz + K.FOLLOW_RING * math.sin(ang)
end

local function bringToPlayer(list)
  local n = 0
  for i, f in ipairs(list) do
    if alive(f) then
      local x, y, z = playerRingPos(i, #list)
      if x then setPos(f.chr, x, y, z); n = n + 1 end
    end
  end
  return n
end

local function nearestOpponent(f)
  local fx, fy, fz = getPos(f.chr)
  if not fx or fx ~= fx then return nil end
  local best, bd
  for _, o in ipairs(S.summons) do
    if o ~= f and o.mode ~= f.mode and alive(o) then
      local x, y, z = getPos(o.chr)
      if x and x == x then
        local d = (x - fx) ^ 2 + (z - fz) ^ 2
        if not bd or d < bd then best, bd = { x, y, z }, d end
      end
    end
  end
  return best
end

local function lureStep()                            -- stand next to the nearest opposing summon so the AI notices it
  for _, f in ipairs(S.summons) do
    if alive(f) then
      local o = nearestOpponent(f)
      if o then setPos(f.chr, o[1] + K.LURE_GAP, o[2], o[3]) end
    end
  end
end

local function distToPlayer(f)
  local px, _, pz = playerPos()
  local x, _, z = getPos(f.chr)
  if not px or not x or x ~= x then return nil end
  return math.sqrt((x - px) ^ 2 + (z - pz) ^ 2)
end

------------------------------------------------------------------ monitor (every 100 ms)
local function monitor()
  local tick = S.tick
  local myHandle
  local me = playerChr()
  if me then myHandle = handleOf(me) end
  local doFollow = UI.follow and UI.follow.Checked and tick % 15 == 0
  local followDist = numOf(UI.followDist, K.FOLLOW_DIST)
  local revDelay = math.max(0, numOf(UI.autoRevSec, 5)) * 10
  local allies = {}
  for _, f in ipairs(S.summons) do if f.mode == "ally" and alive(f) then allies[#allies + 1] = f end end
  local allyIdx = 0

  for _, f in ipairs(S.summons) do
    if not f.pending then
      if alive(f) then
        f.seen, f.deadTicks, f.deadAt = true, 0, nil
        local x, y, z = getPos(f.chr)
        if x and x == x and y and z then f.lastPos = { x, y, z } end
        AN.tick(f)
        if f.hpTarget and (f.hpFix or 0) > 0 then f.hpFix = f.hpFix - 1; enforceHp(f) end
        if (f.statFix or 0) > 0 then f.statFix = f.statFix - 1; statScale(f, true) end
        if f.god and tick % 5 == 0 then setGod(f.chr, true) end
        if f.mode == "indep" and UI.ignore and UI.ignore.Checked and targetsPlayer(f.chr, myHandle) then
          clearTarget(f.chr)
        end
        if f.mode == "ally" then
          allyIdx = allyIdx + 1
          if doFollow and S.tick >= S.lureUntil then
            local d = distToPlayer(f)
            if d and d > followDist then
              local rx, ry, rz = playerRingPos(allyIdx, #allies)
              if rx then setPos(f.chr, rx, ry, rz) end
            end
          end
        end
      elseif f.seen then
        f.deadTicks = (f.deadTicks or 0) + 1
        if f.deadTicks == K.DEATH_CONFIRM_TICKS then onDeath(f) end
        if f.deadAt and not f.pending and f.mode == "ally" and UI.autoRev and UI.autoRev.Checked
           and f.job and tick - f.deadAt >= revDelay then
          if queueRespawn(f, f.job, "revive") then setStatus("Auto-reviving " .. summonLabel(f) .. "...", "good") end
        end
      end
    end
  end
end


------------------------------------------------------------------ custom NPC: data layer
-- A custom NPC is an ordinary 9-digit humanoid summon (see "init" in npc.json) whose CharaInitParam row
-- -- the game table that holds a humanoid's weapons, shields, armor, talismans, spells and items -- is
-- rewritten right before every spawn. Nothing is added to the game: a spare row is borrowed and put
-- back when this window closes (or with "Restore game rows").
CN.FILES = { weapons = "weapons.json", shields = "shields.json", armors = "armors.json", spells = "spells.json",
             incantations = "incantations.json", items = "items.json", talismans = "talismans.json", ashes = "ashes_of_war.json",
             profiles = "ai_profiles.json", builds = "custom_npc.json", uniques = "unique_ash_of_war.json" }
CN.CATS = { "weapons", "shields", "armors", "spells", "incantations", "items", "talismans", "ashes", "uniques" }
CN.SLOTS = { 9000, 10000, 11000, 12000 }     -- spare CharaInitParam rows (the table's own debug rows)
CN.PARAM_INDEX = 23                          -- CharaInitParam
-- AI rows are NORMAL NPC rows (5xxxxxxxx). The old defaults were [Spirit Summon] rows (1xxxxxxxx): those carry the
-- spirit glow (the Mimic Tear look) and a follower AI that idles without a summoner.
CN.DEFAULT_AI = "Patches"
CN.BUILTIN_PROFILES = {
  { name = "Patches", param = 523090010, role = "melee" },
  { name = "Recusant Bernahl", param = 523260070, role = "melee" },
  { name = "Witch-Hunter Jerren", param = 523120024, role = "melee" },
  { name = "Nepheli Loux, Warrior", param = 523340020, role = "melee" },
  { name = "Sorcerer Rogier", param = 523250050, role = "caster" },
}
CN.isSpirit = function(p) return p ~= nil and p >= 100000000 and p < 200000000 end
-- NPC id -> name list now lives in ai_profiles.json (entries with "role": "npc")

-- slot table (offsets = CharaInitParam fields, see skills_ref_params.md [23])
CN.SL = {}
do
  local function add(g, k, label, kind, off, extra)
    local d = { g = g, k = k, label = label, kind = kind, off = off }
    if extra then for a, b in pairs(extra) do d[a] = b end end
    CN.SL[#CN.SL + 1] = d
  end
  add("weapons", "right1", "Right hand 1", "hand", 0x10)
  add("weapons", "right2", "Right hand 2", "hand", 0x14)
  add("weapons", "right3", "Right hand 3", "hand", 0x108)
  add("weapons", "left1", "Left hand 1", "hand", 0x18)
  add("weapons", "left2", "Left hand 2", "hand", 0x1C)
  add("weapons", "left3", "Left hand 3", "hand", 0x10C)
  add("armor", "head", "Head", "armor", 0x20, { part = "head" })
  add("armor", "chest", "Chest", "armor", 0x24, { part = "chest" })
  add("armor", "hands", "Hands", "armor", 0x28, { part = "hands" })
  add("armor", "legs", "Legs", "armor", 0x2C, { part = "legs" })
  for i = 1, 4 do add("talismans", i, "Talisman " .. i, "talisman", 0x40 + 4 * (i - 1)) end
  for i = 1, 7 do add("spells", i, "Spell slot " .. i, "spell", 0x60 + 4 * (i - 1)) end
  for i = 1, 10 do add("items", i, "Item " .. i, "item", 0x7C + 4 * (i - 1), { cnt = 0xCC + (i - 1) }) end
end
CN.STATS = { { "vigor", "Vig", 0xC2 }, { "mind", "Mnd", 0xC3 }, { "endurance", "End", 0xC4 }, { "strength", "Str", 0xC5 },
             { "dexterity", "Dex", 0xC6 }, { "intelligence", "Int", 0xC7 }, { "faith", "Fai", 0xC8 }, { "arcane", "Arc", 0xC9 } }
CN.OFF_LEVEL = 0xC0                           -- soulLv, 2 bytes

------------------------------------------------------------------ builds <-> json
function CN.newBuild(name)
  return { name = name or "My NPC", ai = CN.DEFAULT_AI, hp = 1, stats = {}, s = {}, c = {}, a = {} }
end

function CN.copyBuild(b)
  local n = { name = b.name, ai = b.ai, npc = b.npc, think = b.think, level = b.level, hp = b.hp, team = b.team, stats = {}, s = {}, c = {}, a = {} }
  for k, v in pairs(b.a or {}) do n.a[k] = v end
  for k, v in pairs(b.stats) do n.stats[k] = v end
  for k, v in pairs(b.s) do n.s[k] = v end
  for k, v in pairs(b.c) do n.c[k] = v end
  return n
end

local function cnInt(v)
  local n = tonumber(v)
  return n and math.floor(n) or nil
end

-- json object -> build.   "weapons": { right1.. left3 }, "armor": { head, chest, hands, legs },
-- "talismans": [4], "spells": [7] (-1 = empty), "items": [ { "id": .., "count": .. } x10 ]
function CN.fromJson(name, v)
  if type(v) ~= "table" then return nil end
  local b = CN.newBuild(name)
  b.ai = (type(v.ai) == "string" and v.ai ~= "") and v.ai or nil
  b.npc, b.think = cnInt(v.npc or v.param), cnInt(v.think)
  if not b.ai and not b.npc then b.ai = CN.DEFAULT_AI end
  b.level = cnInt(v.level)
  b.team = cnInt(v.team)
  b.hp = tonumber(v.hp) or 1
  if b.hp <= 0 then b.hp = 1 end
  if type(v.stats) == "table" then
    for _, st in ipairs(CN.STATS) do b.stats[st[1]] = cnInt(v.stats[st[1]]) end
  end
  for i, d in ipairs(CN.SL) do
    local grp = v[d.g]
    local val = (type(grp) == "table") and grp[d.k] or nil
    if d.kind == "item" then
      if type(val) == "table" then
        local id = cnInt(val.id)
        if id and id >= 0 then b.s[i] = id; b.c[i] = cnInt(val.count) or 1 end
      else
        local id = cnInt(val)
        if id and id >= 0 then b.s[i] = id; b.c[i] = 1 end
      end
    else
      local id = cnInt(val)
      if id and id >= 0 then b.s[i] = id end
      if d.kind == "hand" and type(v.ashes) == "table" then
        local ash = cnInt(v.ashes[d.k])
        if ash and ash > 0 then b.a[i] = ash end
      end
    end
  end
  return b
end

function CN.toJson(b)
  local o = { ai = b.ai, npc = b.npc, think = b.think, level = b.level, hp = b.hp, team = b.team }
  local st, any = {}, false
  for _, s in ipairs(CN.STATS) do
    if b.stats[s[1]] then st[s[1]] = b.stats[s[1]]; any = true end
  end
  if any then o.stats = st end
  local g = { weapons = {}, armor = {}, talismans = {}, spells = {}, items = {} }
  local ashes = {}
  local maxT, maxS = 0, 0
  for i, d in ipairs(CN.SL) do
    local id = b.s[i]
    if id then
      if d.kind == "hand" or d.kind == "armor" then
        g[d.g][d.k] = id
        if d.kind == "hand" and b.a and b.a[i] then ashes[d.k] = b.a[i] end
      elseif d.kind == "talisman" then g.talismans[d.k] = id; maxT = math.max(maxT, d.k)
      elseif d.kind == "spell" then g.spells[d.k] = id; maxS = math.max(maxS, d.k)
      else g.items[#g.items + 1] = { id = id, count = b.c[i] or 1 } end
    end
  end
  for i = 1, maxT do if g.talismans[i] == nil then g.talismans[i] = -1 end end
  for i = 1, maxS do if g.spells[i] == nil then g.spells[i] = -1 end end
  for _, k in ipairs({ "weapons", "armor", "talismans", "spells", "items" }) do
    if next(g[k]) ~= nil then o[k] = g[k] end
  end
  if next(ashes) ~= nil then o.ashes = ashes end
  return o
end

local function jstr(s)
  return '"' .. s:gsub('[%c"\\]', function(c)
    if c == '"' then return '\\"' elseif c == "\\" then return "\\\\"
    elseif c == "\n" then return "\\n" elseif c == "\r" then return "\\r" elseif c == "\t" then return "\\t" end
    return string.format("\\u%04x", c:byte())
  end) .. '"'
end

CN.ORDERIDX = {}
for i, k in ipairs({ "ai", "npc", "think", "level", "hp", "team", "stats", "weapons", "armor", "talismans", "spells", "items", "ashes",
                     "id", "count" }) do CN.ORDERIDX[k] = i end

function CN.enc(v, ind)
  local t = type(v)
  if t == "number" then
    if v == math.floor(v) then return string.format("%d", v) end
    return string.format("%.6g", v)
  elseif t == "boolean" then return tostring(v)
  elseif t == "string" then return jstr(v)
  elseif t ~= "table" then return "null" end
  local isArr = v[1] ~= nil
  local keys = {}
  if isArr then
    for i = 1, #v do keys[i] = i end
  else
    for k in pairs(v) do keys[#keys + 1] = k end
    table.sort(keys, function(a, b)
      local ia, ib = CN.ORDERIDX[a] or 1000, CN.ORDERIDX[b] or 1000
      if ia ~= ib then return ia < ib end
      return tostring(a) < tostring(b)
    end)
  end
  if #keys == 0 then return isArr and "[]" or "{}" end
  local flat = true
  for _, k in ipairs(keys) do
    local x = type(v[k])
    if x == "table" then flat = false; break end
  end
  local parts = {}
  for _, k in ipairs(keys) do
    local val = CN.enc(v[k], ind .. "  ")
    parts[#parts + 1] = isArr and val or (jstr(tostring(k)) .. ": " .. val)
  end
  local o, c = isArr and "[" or "{", isArr and "]" or "}"
  if flat then return o .. table.concat(parts, ", ") .. c end
  return o .. "\n" .. ind .. "  " .. table.concat(parts, ",\n" .. ind .. "  ") .. "\n" .. ind .. c
end

------------------------------------------------------------------ files
function CN.candidates(typed)
  local list, seen = {}, {}
  local function add(d)
    if d == nil then return end
    if d ~= "" and not d:find("[\\/]$") then d = d .. ((d:find("/", 1, true) and not d:find("\\", 1, true)) and "/" or "\\") end
    if not seen[d] then seen[d] = true; list[#list + 1] = d end
  end
  if typed and typed ~= "" then add(typed) end
  local ok, v = pcall(function() return getSettings("Summoner").Value["cndir"] end)
  if ok and type(v) == "string" and v ~= "" then add(v) end
  local np = (UI.path and UI.path.Text) and trim(UI.path.Text) or ""
  local nd = np:match("^(.*[\\/])")
  if nd then add(nd); add(nd .. "custom_npc\\") end
  local ce
  pcall(function() ce = getCheatEngineDir() end)
  if ce then add(ce); add(ce .. "custom_npc\\") end
  local home = os.getenv("USERPROFILE")
  if home then
    for _, x in ipairs({ "Desktop", "Documents", "Downloads" }) do
      add(home .. "\\" .. x .. "\\"); add(home .. "\\" .. x .. "\\custom_npc\\")
    end
  end
  add("")
  return list
end

-- the folder that holds weapons.json, custom_npc.json ...
function CN.findFolder(typed)
  typed = trim(typed or "")
  local list = CN.candidates(typed)
  for _, d in ipairs(list) do
    for _, key in ipairs({ "weapons", "builds", "spells" }) do
      local f = io.open(d .. CN.FILES[key], "rb")
      if f then f:close(); CN.folder = d; return d end
    end
  end
  if typed ~= "" then
    CN.folder = list[1]
  else
    local ce
    pcall(function() ce = getCheatEngineDir() end)
    CN.folder = ce or ""
  end
  return CN.folder
end

function CN.loadCat(kind)
  CN.cat[kind] = nil
  local data = readFile((CN.folder or "") .. CN.FILES[kind])
  if not data then return nil, "not found" end
  local ok, obj = pcall(parseJson, data)
  if not ok or type(obj) ~= "table" then return nil, "JSON error: " .. tostring(obj) end
  local list, by = {}, {}
  local function add(id, name, slot)
    id = cnInt(id)
    if not id then return end
    local e = { id = id, name = tostring(name or id), slot = slot }
    e.lname = e.name:lower()
    list[#list + 1] = e
    by[id] = e.name
  end
  if obj[1] ~= nil then
    for _, e in ipairs(obj) do
      if type(e) == "table" then add(e.id or e[1], e.name or e[2], e.slot) end
    end
  else
    for k, v in pairs(obj) do if type(v) == "string" then add(k, v) end end
  end
  table.sort(list, function(a, b)
    if a.lname ~= b.lname then return a.lname < b.lname end
    return a.id < b.id
  end)
  CN.cat[kind] = { list = list, by = by }
  if kind == "weapons" or kind == "shields" or kind == "uniques" then CN.uniq = nil end   -- unique-skill list depends on these
  return #list
end

function CN.loadProfiles()
  local list, rn, ro = {}, {}, {}
  local data = readFile((CN.folder or "") .. CN.FILES.profiles)
  if data then
    local ok, obj = pcall(parseJson, data)
    if ok and type(obj) == "table" then
      for _, e in ipairs(obj) do
        local param = type(e) == "table" and e.name and cnInt(e.param)
        if param then
          if e.role == "npc" then                          -- a plain id -> name entry (no AI profile)
            if not rn[param] then rn[param] = tostring(e.name); ro[#ro + 1] = param end
          else
            list[#list + 1] = { name = tostring(e.name), param = param, think = cnInt(e.think), role = e.role }
          end
        end
      end
    end
  end
  if #list == 0 then for _, p in ipairs(CN.BUILTIN_PROFILES) do list[#list + 1] = p end end
  CN.profiles, CN.rowNm, CN.rowOrder = list, rn, ro
end

function CN.profile(b)
  if not b.ai then return nil end
  for _, p in ipairs(CN.profiles) do if p.name == b.ai then return p end end
  local lo = b.ai:lower()
  for _, p in ipairs(CN.profiles) do if p.name:lower():find(lo, 1, true) then return p end end
  return nil
end

-- custom_npc.json: { "Name": { ... }, ... }   (a list of { "name": .. } objects is accepted too)
function CN.loadBuilds()
  CN.builds, CN.names = {}, {}
  local data = readFile((CN.folder or "") .. CN.FILES.builds)
  if not data then return false, CN.FILES.builds .. " not found (it is created by Save)" end
  local ok, obj = pcall(parseJson, data)
  if not ok or type(obj) ~= "table" then return false, "JSON error in " .. CN.FILES.builds .. ": " .. tostring(obj) end
  local function add(name, v)
    local b = (type(name) == "string" and name ~= "") and CN.fromJson(name, v) or nil
    if b then CN.builds[name] = b end
  end
  if obj[1] ~= nil then
    for _, e in ipairs(obj) do if type(e) == "table" and e.name then add(tostring(e.name), e) end end
  else
    for name, v in pairs(obj) do add(name, v) end
  end
  for n in pairs(CN.builds) do CN.names[#CN.names + 1] = n end
  table.sort(CN.names, function(a, b) return a:lower() < b:lower() end)
  return true, #CN.names
end

function CN.saveBuilds()
  local obj = {}
  for _, n in ipairs(CN.names) do obj[n] = CN.toJson(CN.builds[n]) end
  local path = (CN.folder or "") .. CN.FILES.builds
  local f, err = io.open(path, "wb")
  if not f then return false, tostring(err) end
  f:write(CN.enc(obj, ""), "\n")
  f:close()
  return true, path
end

function CN.loadAll(typed)
  CN.findFolder(typed)
  pcall(function() getSettings("Summoner").Value["cndir"] = CN.folder end)
  local parts = {}
  for _, k in ipairs(CN.CATS) do
    local n = CN.loadCat(k)
    parts[#parts + 1] = k .. " " .. (n and tostring(n) or "missing")
  end
  CN.loadProfiles()
  local ok, n = CN.loadBuilds()
  parts[#parts + 1] = "builds " .. (ok and tostring(n) or "none")
  return table.concat(parts, "  |  ")
end

function CN.addBuild(b)
  CN.builds[b.name] = b
  CN.names = {}
  for n in pairs(CN.builds) do CN.names[#CN.names + 1] = n end
  table.sort(CN.names, function(x, y) return x:lower() < y:lower() end)
end

function CN.removeBuild(name)
  CN.builds[name] = nil
  CN.slotOf[name] = nil
  CN.npcSlotOf[name] = nil
  CN.names = {}
  for n in pairs(CN.builds) do CN.names[#CN.names + 1] = n end
  table.sort(CN.names, function(x, y) return x:lower() < y:lower() end)
end

------------------------------------------------------------------ writing the build into the game
local function cnRows()
  local rows, base
  pcall(function()
    local pc, gpt, lpt = rawget(_G, "ParamCacheV4"), rawget(_G, "GetParamTable"), rawget(_G, "LoadParamTable")
    local r = pc and pc[CN.PARAM_INDEX]
    if r and next(r) ~= nil then rows = r end
    if gpt then base = gpt(CN.PARAM_INDEX) end
    if not rows and base and lpt then
      local t = lpt(base)
      if t and next(t) ~= nil then rows = t end
    end
  end)
  return rows, base
end

-- size of one CharaInitParam row (never guessed: a wrong size would overwrite the next row)
local function cnRowSize(rows, base)
  if CN.size then return CN.size end
  local gs = rawget(_G, "GetParamStructSize")
  if gs and base then
    local ok, v = pcall(gs, base)
    if ok and type(v) == "number" and v >= 0x13A and v <= 0x400 then CN.size = v; return v end
  end
  local addrs = {}
  for _, a in pairs(rows) do addrs[#addrs + 1] = a end
  table.sort(addrs)
  local best
  for i = 2, #addrs do
    local d = addrs[i] - addrs[i - 1]
    if d > 0 and (not best or d < best) then best = d end
  end
  if best and best >= 0x13A and best <= 0x400 then CN.size = best; return best end
  return nil
end

function CN.slotFor(b, rows)
  local s = CN.slotOf[b.name]
  if s and rows[s] then return s end
  local used = {}
  for _, v in pairs(CN.slotOf) do used[v] = true end
  for _, id in ipairs(CN.SLOTS) do
    if rows[id] and not used[id] then CN.slotOf[b.name] = id; return id end
  end
  for _, id in ipairs(CN.SLOTS) do
    if rows[id] then CN.slotOf[b.name] = id; return id end
  end
  return nil
end

-- which NpcParam row / think row the build really uses. A stored Spirit Summon profile is swapped for the first
-- normal profile (an explicit "npc" id is always honoured).
function CN.resolveAi(b)
  local p = CN.profile(b)
  local param = b.npc or (p and p.param)
  local think = b.think or (p and p.think)
  local note
  if param and CN.isSpirit(param) and not b.npc then
    for _, q in ipairs(CN.profiles) do
      if not CN.isSpirit(q.param) then
        note = string.format("AI '%s' is a Spirit Summon row (ghost look, follower AI), so '%s' was used instead", tostring(b.ai or param), q.name)
        p, param, think = q, q.param, q.think
        break
      end
    end
  end
  return param, think or param, p, note
end

function CN.template(b)
  local param, think, p, note = CN.resolveAi(b)
  if not param then
    return nil, "Build '" .. b.name .. "' has no AI profile: pick one in the builder or give \"npc\"."
  end
  if not K.IS_NINE(param) then
    return nil, "The AI must be a 9-digit humanoid NPC id (like 523090010), got " .. tostring(param) .. "."
  end
  if loadParamRows() and npcRows and not npcRows[param] then
    return nil, string.format("NpcParam row %d does not exist in this game version. Pick another AI row.", param)
  end
  return { name = b.name, param = param, think = think, chrNum = 0, custom = b }, nil, note
end

-- the pick list of the AI combo: profiles first, then every live normal NPC row that has a known name
function CN.npcNames()
  if not CN.rowNm then CN.loadProfiles() end
  return CN.rowNm
end

function CN.buildAiList()
  local list, seen = {}, {}
  for _, p in ipairs(CN.profiles) do
    seen[p.param] = true
    list[#list + 1] = { kind = "profile", name = p.name, param = p.param, think = p.think,
      label = string.format("%s%s  (%d)%s", p.name, p.role and ("  [" .. p.role .. "]") or "", p.param,
                            CN.isSpirit(p.param) and "  [SPIRIT: ghost look]" or "") }
  end
  local nm = CN.npcNames()
  if loadParamRows() and npcRows then
    local ids = {}
    for _, id in ipairs(CN.rowOrder or {}) do
      if not seen[id] and npcRows[id] then ids[#ids + 1] = id; seen[id] = true end
    end
    table.sort(ids, function(a, b)
      local x, y = nm[a]:lower(), nm[b]:lower()
      if x ~= y then return x < y end
      return a < b
    end)
    for _, id in ipairs(ids) do
      local info = rowInfo(id)
      local tm = readByteAt(npcRows[id] + 0x133)
      list[#list + 1] = { kind = "row", param = id, name = nm[id],
        label = string.format("%s   %d   HP %d   team %s", nm[id], id, info and info.hp or 0, tostring(tm or "?")) }
    end
  end
  return list
end

-- returns the CharaInit row id to spawn with, or nil, error
function CN.apply(b)
  local rows, base = cnRows()
  if not rows then return nil, "CharaInitParam was not found. Tick [ Enable ] in the table and load into the game world." end
  local size = cnRowSize(rows, base)
  if not size then return nil, "Could not work out the CharaInitParam row size, so nothing was written." end
  local slot = CN.slotFor(b, rows)
  if not slot then return nil, "None of the spare CharaInit rows exist in this game version (" .. table.concat(CN.SLOTS, ", ") .. ")." end
  local a = rows[slot]
  if not CN.backups[slot] then
    local bytes = readBytes(a, size, true)
    if not bytes then return nil, "Could not read the CharaInit row." end
    CN.backups[slot] = { addr = a, bytes = bytes }
  end
  -- start from the AI profile's own row (keeps its face, think id, arrows, voice ...), then overwrite the build
  local pp = CN.resolveAi(b)
  local tid = (pp and K.IS_NINE(pp)) and ((pp // 1000) % 100000) or nil
  local ta = tid and rows[tid]
  if ta and ta ~= a then
    local bytes = readBytes(ta, size, true)
    if bytes then writeBytes(a, bytes) end
  end
  for i, d in ipairs(CN.SL) do
    local id = b.s[i]
    writeInteger(a + d.off, (id and id >= 0) and id or -1)
    if d.cnt then
      local n = id and math.max(1, math.min(99, b.c[i] or 1)) or 0
      writeBytes(a + d.cnt, n)
    end
  end
  local ns = CN.applyNpcSlot(b, pp)
  if ns then
    CN.pendingName = CN.patchText(ns.text, CN.cleanName(b))
  else
    CN.pendingName = CN.setNameText(b, pp)
  end
  do
    local am = CN.applyAshes(b)
    if am then CN.pendingName = (CN.pendingName and (CN.pendingName .. "  ") or "") .. am end
  end
  if b.level then writeSmallInteger(a + CN.OFF_LEVEL, math.max(1, math.min(713, b.level))) end
  for _, st in ipairs(CN.STATS) do
    local v = b.stats[st[1]]
    if v then writeBytes(a + st[3], math.max(1, math.min(99, v))) end
  end
  return slot, nil, ns and ns.id
end

-- The name above a head / on the boss bar is a text from the game's NpcName table, picked by the NpcParam row's
-- nameId. Every custom NPC gets its OWN NpcParam row (a spare, non-combat NPC row such as "Twin Maiden Husks" that
-- is overwritten with a copy of the AI row) and the text of that spare row's name is overwritten in memory with the
-- build's name. Everything is put back when this window closes / Restore game rows.
CN.nameBackups, CN.nameKeys, CN.nameMsgs = {}, {}, {}
CN.NPC_SLOTS = {                                   -- longest name text first
  { id = 506010040, text = "Cathedral of Dragon Communion" },
  { id = 506010010, text = "Church of Dragon Communion" },
  { id = 503300020, text = "Basin of Atonement" },
  { id = 500020079, text = "Twin Maiden Husks" },
  { id = 503260038, text = "Sword of Bernahl" },
  { id = 500010000, text = "Smithing Table" },
}
CN.npcBackups, CN.npcSlotOf, CN.sizes = {}, {}, {}

local function u16hex(str)
  local t = {}
  for i = 1, #str do t[#t + 1] = string.format("%02X 00", str:byte(i)) end
  return table.concat(t, " ")
end

function CN.restoreNames()
  local n = 0
  for _, set in pairs(CN.nameBackups) do
    for addr, bytes in pairs(set) do writeBytes(addr, bytes); n = n + 1 end
  end
  CN.nameBackups, CN.nameKeys, CN.nameMsgs = {}, {}, {}
  return n
end

function CN.cleanName(b)
  return ((b.name or ""):gsub("[^\32-\126]", "?"))
end

-- overwrite the game text `orig` with `want` (cut to the length of `orig`)
function CN.patchText(orig, want)
  if not orig or want == "" or want == orig then return nil end
  if CN.nameKeys[orig] == want and CN.nameBackups[orig] and next(CN.nameBackups[orig]) then return CN.nameMsgs[orig] end
  for addr, bytes in pairs(CN.nameBackups[orig] or {}) do writeBytes(addr, bytes) end
  CN.nameBackups[orig] = {}
  local cands = { orig }
  local head = orig:match("^([^,]+),")
  if head then cands[#cands + 1] = head end
  for _, c in ipairs(cands) do
    local ok, res = pcall(AOBScan, "00 00 " .. u16hex(c) .. " 00 00")
    if ok and res then
      local hits, len = 0, #c
      local shown = want:sub(1, len)
      for i = 0, res.Count - 1 do
        local a = tonumber(res[i], 16)
        if a then
          a = a + 2
          local old = readBytes(a, len * 2 + 2, true)
          if old then
            CN.nameBackups[orig][a] = old
            local nb = {}
            for k = 1, len do
              nb[#nb + 1] = shown:byte(k) or 0; nb[#nb + 1] = 0
            end
            nb[#nb + 1] = 0; nb[#nb + 1] = 0
            writeBytes(a, nb)
            hits = hits + 1
          end
        end
      end
      pcall(function() res.destroy() end)
      if hits > 0 then
        CN.nameKeys[orig] = want
        CN.nameMsgs[orig] = string.format("name '%s' set (%d place(s))%s", shown, hits,
          (#want > len) and string.format(", cut to %d characters", len) or "")
        return CN.nameMsgs[orig]
      end
    end
  end
  return "could not find the game text '" .. orig .. "' to rename"
end

-- fallback when no spare NPC row is free: rename the AI row's own text (shared by every NPC on that AI row)
function CN.setNameText(b, param)
  return CN.patchText(CN.npcNames()[param], CN.cleanName(b))
end

function CN.rowSize(index, rows, base)
  if CN.sizes[index] then return CN.sizes[index] end
  local gs = rawget(_G, "GetParamStructSize")
  if gs and base then
    local ok, v = pcall(gs, base)
    if ok and type(v) == "number" and v >= 0x100 and v <= 0x800 then CN.sizes[index] = v; return v end
  end
  local addrs = {}
  for _, a in pairs(rows) do addrs[#addrs + 1] = a end
  table.sort(addrs)
  local best
  for i = 2, #addrs do
    local d = addrs[i] - addrs[i - 1]
    if d > 0 and (not best or d < best) then best = d end
  end
  if best and best >= 0x100 and best <= 0x800 then CN.sizes[index] = best; return best end
  return nil
end

-- copy the AI's NpcParam row into this build's own spare row (the spare row keeps its own nameId)
function CN.applyNpcSlot(b, aiParam)
  local rows = CN.rowsOf(6)
  if not rows or not rows[aiParam] then return nil end
  local base
  pcall(function() local gpt = rawget(_G, "GetParamTable"); if gpt then base = gpt(6) end end)
  local size = CN.rowSize(6, rows, base)
  if not size then return nil end
  local slot = CN.npcSlotOf[b.name]
  if not slot then
    local used = {}
    for _, v in pairs(CN.npcSlotOf) do used[v.id] = true end
    for _, sl in ipairs(CN.NPC_SLOTS) do
      if rows[sl.id] and not used[sl.id] then slot = sl; CN.npcSlotOf[b.name] = sl; break end
    end
  end
  if not slot then return nil end
  local a = rows[slot.id]
  if not CN.npcBackups[slot.id] then
    local bytes = readBytes(a, size, true)
    if not bytes then return nil end
    CN.npcBackups[slot.id] = { addr = a, bytes = bytes }
  end
  local src = readBytes(rows[aiParam], size, true)
  if not src then return nil end
  local nameId = readInteger(a + 0xC)
  writeBytes(a, src)
  writeInteger(a + 0xC, nameId)
  return slot
end

-- Ash of War: the weapon row of the equipped weapon is patched (a CharaInit row only holds a weapon id).
-- Which two fields hold the ash is detected at run time from the game's own weapon rows, never assumed.
CN.ashBackups = {}
function CN.rowsOf(index, fresh)
  local out
  pcall(function()
    local pc, gpt, lpt = rawget(_G, "ParamCacheV4"), rawget(_G, "GetParamTable"), rawget(_G, "LoadParamTable")
    local r = (not fresh) and pc and pc[index]
    if r and next(r) ~= nil then out = r return end
    if gpt and lpt then
      local base = gpt(index)
      local t = base and lpt(base)
      if t and next(t) ~= nil then out = t end
    end
  end)
  return out
end

-- ints 0x180..0x1BF of a weapon row (16 values, unsigned)
function CN.wepInts(a)
  local t = readBytes(a + 0x180, 0x40, true)
  if not t then return nil end
  local out = {}
  for i = 0, 15 do
    out[i] = t[4 * i + 1] | (t[4 * i + 2] << 8) | (t[4 * i + 3] << 16) | (t[4 * i + 4] << 24)
  end
  return out
end

-- Weapon row (EquipParamWeapon) +0x198 is swordArtsParamId: the SwordArtsParam id of the weapon's default art, the
-- same number as +0x18 of an EquipParamGem row (ash 80000 -> 800, ash 11000 Wild Strikes -> 110). The row has NO field
-- for an ash (gem) id: a mounted ash lives in the inventory item, so a CharaInit weapon takes its art from this row.
-- (The old code wrote the ash id into +0x198 and the art id into +0x190, a requirements/flags field. That is why
-- nothing happened.) The field is still checked against the game's own rows below.
CN.ART_OFF = 0x198

function CN.ashLayout()
  if CN.ashLay ~= nil then return CN.ashLay or nil end
  local weps, gems = CN.rowsOf(0), CN.rowsOf(154)
  if not weps or not gems then return nil end                    -- try again later
  local artSet = {}
  for _, g in pairs(gems) do
    local art = readInteger(g + 0x18)
    if art and art > 0 then artSet[art & 0xFFFFFFFF] = true end
  end
  local cnt, n = {}, 0
  for i = 0, 15 do cnt[i] = 0 end
  for id, a in pairs(weps) do
    if id >= 1000000 and id % 100 == 0 then
      local v = CN.wepInts(a)
      if v then
        n = n + 1
        for i = 0, 15 do
          if v[i] > 0 and artSet[v[i]] then cnt[i] = cnt[i] + 1 end
        end
      end
    end
  end
  local def = (CN.ART_OFF - 0x180) // 4
  local use, detected = def, true
  if cnt[def] < 20 then                                          -- the usual field does not look right: take the best one
    local bi, bn = nil, 0
    for i = 0, 15 do if cnt[i] > bn then bi, bn = i, cnt[i] end end
    if bi and bn >= 20 then use = bi else detected = false end
  end
  CN.ashLay = { arts = 0x180 + 4 * use, detected = detected, hits = cnt[use], rows = n }
  return CN.ashLay
end

-- Unique weapon skills (Waterfowl Dance, Corpse Piler ...) are not Ash of War items: they have no EquipParamGem row,
-- they are only the art id in the weapon row's +0x198. They are read live from the game: every standard weapon row
-- whose art id belongs to no Ash of War is one. Their picker id is CN.UNIQ + art id (always far above any gem id).
CN.UNIQ = 1000000000
-- unique_ash_of_war.json: [ { "id": <weapon id>, "name": <skill name> }, ... ]. The id is the weapon whose default art
-- is the skill; the art id itself is read from that weapon's row in the game. Weapons that do not exist in this game
-- version are skipped. Without the file every standard weapon row whose art belongs to no Ash of War is listed instead.

function CN.buildUniques()
  if CN.uniq then return CN.uniq end
  local weps, gems = CN.rowsOf(0), CN.rowsOf(154)
  local lay = CN.ashLayout()
  if not (weps and gems and lay) then return nil end
  local live
  local function wepRow(id)
    if weps[id] then return weps[id] end
    live = live or CN.rowsOf(0, true) or {}
    return live[id]
  end
  local function wepName(id)
    for _, k in ipairs({ "weapons", "shields" }) do
      local c = CN.cat[k]
      local n = c and c.by[id]
      if n then return n end
    end
    return "weapon " .. id
  end
  local list, by, byArt, missing = {}, {}, {}, 0
  local function add(srcId, skill)
    local row = wepRow(srcId)
    if not row then missing = missing + 1 return end
    local art = (readInteger(row + lay.arts) or 0) & 0xFFFFFFFF
    if art <= 0 then missing = missing + 1 return end
    local label = (skill and skill ~= "") and skill or nil
    local prev = byArt[art]
    if prev then                                          -- same art listed twice: keep one row, merge the names
      if label and not prev.skills[label] then
        prev.skills[label] = true
        prev.name = prev.name .. " / " .. label
        prev.lname = prev.name:lower()
      end
      return
    end
    local wn = wepName(srcId)
    local e = { id = CN.UNIQ + art, name = (label or "Unique skill") .. " (" .. wn .. ")",
                wt = readSmallInteger(row + 0x1A6), src = srcId, skills = {} }
    if label then e.skills[label] = true end
    e.lname = e.name:lower()
    byArt[art] = e
    list[#list + 1] = e
    by[e.id] = e
  end
  local jc = CN.cat.uniques
  if jc and #jc.list > 0 then
    for _, j in ipairs(jc.list) do add(j.id, j.name) end
  else
    local artSet = {}
    for _, g in pairs(gems) do
      local a = readInteger(g + 0x18)
      if a and a > 0 then artSet[a & 0xFFFFFFFF] = true end
    end
    local ids = {}
    for id in pairs(weps) do
      if id >= 1000000 and id % 1000 == 0 then ids[#ids + 1] = id end
    end
    table.sort(ids)
    for _, id in ipairs(ids) do
      local art = (readInteger(weps[id] + lay.arts) or 0) & 0xFFFFFFFF
      if art > 0 and not artSet[art] then add(id, nil) end
    end
  end
  table.sort(list, function(x, y) return x.lname < y.lname end)
  CN.uniq = { list = list, by = by, missing = missing }
  return CN.uniq
end

function CN.ashName(a)
  if a >= CN.UNIQ then
    local u = CN.buildUniques()
    local e = u and u.by[a]
    return e and e.name or ("unique art " .. (a - CN.UNIQ))
  end
  return (CN.cat.ashes and CN.cat.ashes.by[a]) or tostring(a)
end

-- writes the ash's art id into the weapon row and every other level of the same weapon (base .. base + 25).
-- Weapon ids are base + affinity*100 + upgrade level, so base = id - id % 100.
function CN.setAsh(weaponId, gemId)
  local lay = CN.ashLayout()
  if not lay then return false, "could not work out where a weapon row keeps its art (nothing written)" end
  local weps, gems = CN.rowsOf(0), CN.rowsOf(154)
  if not weps then return false, "weapon param table not found" end
  local art, donorWt
  if gemId >= CN.UNIQ then                                        -- unique weapon skill: the art id itself
    art = gemId - CN.UNIQ
    local u = CN.buildUniques()
    local e = u and u.by[gemId]
    donorWt = e and e.wt
  else
    local g = gems and gems[gemId]
    if not g then return false, "Ash of War " .. gemId .. " not found in this game version" end
    art = readInteger(g + 0x18)
  end
  local base = weaponId - weaponId % 100
  local function has(t)
    for id = base, base + 25 do if t[id] then return true end end
    return false
  end
  if not has(weps) then                                           -- cached table may be stale / incomplete: reload it live
    local live = CN.rowsOf(0, true)
    if live and has(live) then weps = live end
  end
  local n, firstRow = 0, nil
  for id = base, base + 25 do
    local w = weps[id]
    if w then
      firstRow = firstRow or w
      local key = w + lay.arts
      if CN.ashBackups[key] == nil then CN.ashBackups[key] = readInteger(key) end
      writeInteger(key, art)
      n = n + 1
    end
  end
  if n == 0 then return false, string.format("no weapon rows %d..%d exist (weapon %d)", base, base + 25, weaponId) end
  local warn
  if donorWt and firstRow and readSmallInteger(firstRow + 0x1A6) ~= donorWt then
    warn = "unique skill from another weapon class - it only works if this weapon has moves for it"
  end
  return true, n, warn
end

function CN.applyAshes(b)
  local ok, bad, warned = 0, nil, nil
  for i, d in ipairs(CN.SL) do
    local gem, wid = b.a and b.a[i], b.s[i]
    if d.kind == "hand" and gem and wid then
      local r, err, warn = CN.setAsh(wid, gem)
      if r then ok = ok + 1; warned = warned or warn else bad = err end
    end
  end
  if bad then return "Ash of War: " .. bad end
  if ok > 0 then
    local lay = CN.ashLay
    return string.format("Ash of War set on %d weapon(s) (art field +%X%s)", ok, lay and lay.arts or 0,
      (lay and not lay.detected) and ", not verified" or "") .. (warned and ("; note: " .. warned) or "")
  end
end

-- text for the "Ash debug" button: what the weapon rows really contain
function CN.ashReport(b)
  local out = {}
  local weps, gems = CN.rowsOf(0), CN.rowsOf(154)
  out[#out + 1] = "weapon rows: " .. (weps and "found" or "NOT found") .. "   gem rows: " .. (gems and "found" or "NOT found")
  CN.ashLay, CN.uniq = nil, nil
  local lay = CN.ashLayout()
  out[#out + 1] = lay and string.format("art field +%X (%s: %d of %d base weapon rows match a gem's art)", lay.arts,
                       lay.detected and "verified" or "NOT verified", lay.hits, lay.rows)
                       or "NOTHING detected (weapon or gem rows missing)"
  do
    local u = CN.buildUniques()
    out[#out + 1] = u and string.format("unique skills: %d listed, %d entries skipped (weapon missing in this game version)  [%s]",
                                        #u.list, u.missing or 0, (CN.cat.uniques and "unique_ash_of_war.json") or "game scan")
                      or "unique skills: not built yet"
  end
  local live = CN.rowsOf(0, true)
  local function levels(t, base)
    local s = {}
    if t then for id = base, base + 25 do if t[id] then s[#s + 1] = id - base end end end
    return #s == 0 and "none" or (#s .. " levels, +" .. s[1] .. "..+" .. s[#s])
  end
  local ids = { 1000000, 2000000, 9000000 }
  for i, d in ipairs(CN.SL) do
    if d.kind == "hand" and b.s[i] then ids[#ids + 1] = b.s[i] end
  end
  out[#out + 1] = ""
  for _, id in ipairs(ids) do
    local base = id - id % 100
    local a
    for l = 0, 25 do a = a or (weps and weps[base + l]) or (live and live[base + l]) end
    out[#out + 1] = string.format("weapon %d (base %d): cached rows %s, live rows %s", id, base, levels(weps, base), levels(live, base))
    if a and lay then
      out[#out + 1] = string.format("   art@+%X = %d, wepType = %d, gemMountType = %d, wepmotionCategory = %d", lay.arts,
        readInteger(a + lay.arts) & 0xFFFFFFFF, readSmallInteger(a + 0x1A6) or -1, readBytes(a + 0x241, 1, false) or -1,
        readBytes(a + 0xE7, 1, false) or -1)
    end
  end
  out[#out + 1] = ""
  for i, d in ipairs(CN.SL) do
    local gid = d.kind == "hand" and b.a[i]
    if gid then
      local g = gems and gems[gid]
      if gid >= CN.UNIQ then
        out[#out + 1] = string.format("ash %d: unique weapon skill %s, art id %d", gid, CN.ashName(gid), gid - CN.UNIQ)
      elseif g then
        local m = readBytes(g + 0x38, 6, true) or {}
        out[#out + 1] = string.format("ash %d: row found, art (+18) = %d, canMountWep bytes +38..+3D = %s", gid,
          readInteger(g + 0x18) & 0xFFFFFFFF, #m > 0 and string.format("%02X %02X %02X %02X %02X %02X", table.unpack(m)) or "?")
      else
        out[#out + 1] = string.format("ash %d: ROW NOT FOUND", gid)
      end
    end
  end
  return table.concat(out, "\n")
end

function CN.restoreAll()
  pcall(function()
    for _, bk in pairs(CN.npcBackups) do writeBytes(bk.addr, bk.bytes) end
    CN.npcBackups = {}
  end)
  pcall(function()
    for addr, v in pairs(CN.ashBackups) do writeInteger(addr, v) end
    CN.ashBackups = {}
  end)
  pcall(CN.restoreNames)
  local n = 0
  for slot, bk in pairs(CN.backups) do
    if bk.addr and bk.bytes then writeBytes(bk.addr, bk.bytes); n = n + 1 end
  end
  CN.backups = {}
  return n
end

-- non-blocking hints shown before summoning
function CN.warnings(b)
  local out = {}
  local hasSpell = false
  for i, d in ipairs(CN.SL) do if d.kind == "spell" and b.s[i] then hasSpell = true end end
  if hasSpell then
    local cat = false
    for i, d in ipairs(CN.SL) do
      if d.kind == "hand" and b.s[i] then
        local nm = CN.nameOf(d, b.s[i])
        if nm:find("[Ss]taff") or nm:find("[Ss]eal") or nm:find("[Ss]cepter") then cat = true end
      end
    end
    if not cat then out[#out + 1] = "spells need a staff or seal in a hand" end
  end
  return out
end

function CN.catsOf(d, forPicker)
  if d.kind == "hand" then
    if forPicker then return { { "Weapons", "weapons" }, { "Shields", "shields" }, { "Ashes of War", "ashes" } } end
    return { { "Weapons", "weapons" }, { "Shields", "shields" } }
  end
  if d.kind == "armor" then return { { "Armor", "armors" } } end
  if d.kind == "talisman" then return { { "Talismans", "talismans" } } end
  if d.kind == "spell" then return { { "Sorceries", "spells" }, { "Incantations", "incantations" } } end
  return { { "Items", "items" } }
end

function CN.nameOf(d, id)
  for _, c in ipairs(CN.catsOf(d)) do
    local cat = CN.cat[c[2]]
    if cat then
      local n = cat.by[id]
      if n then return n end
      if d.kind == "hand" then
        local base = id - id % 100
        n = cat.by[base]
        if n then return n .. ((id % 100 > 0) and (" +" .. (id % 100)) or "") end
      end
    end
  end
  return "(ID not in the json lists)"
end

------------------------------------------------------------------ summon
function CN.summon(b0, mode)
  if not ensureSpawner() then return end
  local b = CN.copyBuild(b0)                       -- later edits never touch a character that is already queued
  if not b.name or b.name == "" then setStatus("Give the build a name first.", "bad") return end
  local t, err, note = CN.template(b)
  if not t then setStatus(err, "bad") return end
  local hm = b.hp or 1
  if hm <= 0 then hm = 1 end
  local o = { dist = math.max(2, numOf(UI.dist, K.DEFAULT_DIST)), hpMult = hm, god = UI.god and UI.god.Checked or false,
              team = b.team or (UI.team and tonumber(UI.team.Text)) }
  local count = math.floor(numOf(UI.count, 1))
  queueSummon(t, mode, count, o)
  local w = CN.warnings(b)
  if note then w[#w + 1] = note end
  setStatus(string.format("Summoning %d x %s as %s...%s", math.max(1, math.min(K.MAX_COPIES, count)), b.name, MODE_NAME[mode],
            (#w > 0) and ("  Note: " .. table.concat(w, "; ") .. ".") or ""), (#w > 0) and "info" or nil)
end

function CN.summonSaved(mode)
  local name = (CN.shownNames or CN.names)[(UI.cnCombo.ItemIndex or -1) + 1]
  local b = name and CN.builds[name]
  if not b then setStatus("No saved custom NPC selected. Open the builder, make one and press Save.", "bad") return end
  CN.summon(b, mode)
end

function CN.refreshMain()
  if not UI.cnCombo then return end
  local keep = (CN.shownNames or {})[(UI.cnCombo.ItemIndex or -1) + 1]
  local filter = UI.cnSearch and trim(UI.cnSearch.Text):lower() or ""
  CN.shownNames = {}
  UI.cnCombo.Items.clear()
  local idx = 0
  for _, n in ipairs(CN.names) do
    if filter == "" or n:lower():find(filter, 1, true) then
      CN.shownNames[#CN.shownNames + 1] = n
      UI.cnCombo.Items.add(n)
      if n == keep then idx = #CN.shownNames - 1 end
    end
  end
  if #CN.shownNames > 0 then UI.cnCombo.ItemIndex = idx end
end

------------------------------------------------------------------ UI: window
local COL_TITLE_BG = 0x2A1F1A    -- BGR
local COL_GOOD, COL_BAD, COL_INFO, COL_DIM = 0x2E7D32, 0x1C1CC0, 0x404040, 0x707070
local TAB_H = 352
UI.C = {                          -- extra colours (BGR); kept in one table because Lua allows 200 locals per chunk
  page = 0xF0F0F0, tabOff = 0xDCDCDC, accent = 0x3296C8, light = 0xE6E6E6, sub = 0xC8C8C8, hdr = 0xE6E6E6,
  ally = 0x5AA046, enemy = 0x4646C8, indep = 0x28A0E1,
  dotGood = 0x78C850, dotWarn = 0x28B4F0, dotBad = 0x3C3CDC,
}
UI.grp = {}                       -- group boxes that stretch with the window

local form = createForm(true)
form.Caption = "Summoner " .. K.VERSION .. " - Elden Ring"
form.ClientWidth, form.ClientHeight = 1040, 780
form.Position = "poScreenCenter"
try(function() form.BorderStyle = "bsSizeable" end)
try(function() form.DoubleBuffered = true end)
try(function() form.Constraints.MinWidth = 900; form.Constraints.MinHeight = 620 end)
try(function() form.Font.Name = "Segoe UI" end)
try(function() form.Font.Size = 9 end)
try(function() form.Canvas.Font.Size = form.Font.Size; form.Canvas.Font.Name = form.Font.Name end)

local function tw(s)
  local ok, w = pcall(function() return form.Canvas.getTextWidth(s) end)
  if ok and type(w) == "number" and w > 0 then return w end
  return #s * 8
end

local function mkPanel(parent)
  local p = createPanel(parent)
  p.Caption = ""
  try(function() p.BevelOuter = "bvNone" end)
  return p
end

-- title bar: name, version, live game state, summon counter
local title = mkPanel(form)
try(function() title.Color = COL_TITLE_BG end)
local tl = createLabel(title)
tl.Caption = "SUMMONER"
tl.Left, tl.Top = 16, 4
try(function() tl.Font.Size = 16 end)
try(function() tl.Font.Style = "[fsBold]" end)
try(function() tl.Font.Color = 0xFFFFFF end)
local ts = createLabel(title)
ts.Caption = "Version " .. K.VERSION .. "   -   summon characters as ally, enemy or independent   -   offline play only"
ts.Left, ts.Top = 18, 34
try(function() ts.Font.Color = UI.C.sub end)
UI.dot = mkPanel(title)
UI.dot.Width, UI.dot.Height = 12, 12
try(function() UI.dot.Color = UI.C.dotBad end)
UI.chip = createLabel(title)
UI.chip.Caption = ""
try(function() UI.chip.Font.Style = "[fsBold]" end)
try(function() UI.chip.Font.Color = UI.C.light end)
UI.qLbl = createLabel(title)
UI.qLbl.Caption = ""
try(function() UI.qLbl.Font.Color = UI.C.sub end)

-- tab strip: the active tab takes the colour of the page below it and shows a gold bar on top
local tabBar = mkPanel(form)
try(function() tabBar.Color = UI.C.tabOff end)
local tabs, tabBtns = {}, {}
UI.tabStrip = {}
for i = 1, 3 do
  tabs[i] = mkPanel(form)
  try(function() tabs[i].Color = UI.C.page end)
end
local function showTab(n)
  for i = 1, 3 do
    tabs[i].Visible = (i == n)
    try(function() tabBtns[i].Color = (i == n) and UI.C.page or UI.C.tabOff end)
    try(function() tabBtns[i].Font.Style = (i == n) and "[fsBold]" or "[]" end)
    try(function() UI.tabStrip[i].Visible = (i == n) end)
  end
end
for i, cap in ipairs({ "Summon", "Batch", "Manage and options" }) do
  local b = mkPanel(tabBar)
  b.Caption = cap
  b.Left, b.Top, b.Width, b.Height = 10 + (i - 1) * 176, 4, 170, 32
  try(function() b.Font.Color = 0x303030 end)
  try(function() b.Cursor = crHandPoint end)
  b.OnClick = function() showTab(i) end
  local s = mkPanel(b)
  s.Left, s.Top, s.Width, s.Height = 0, 0, 170, 3
  try(function() s.Color = UI.C.accent end)
  s.OnClick = function() showTab(i) end
  tabBtns[i], UI.tabStrip[i] = b, s
end

-- row helpers: controls are placed left to right at fixed positions
local function newRow(parent, y) return { p = parent, x = 14, y = y } end
local function put(r, c, w, h, dy)
  c.Left, c.Top, c.Width = r.x, r.y + (dy or 0), w
  if h then c.Height = h end
  r.x = r.x + w + 8
  return c
end
local function label(r, text, dim)
  local l = createLabel(r.p)
  l.Caption = text
  if dim then try(function() l.Font.Color = COL_DIM end) end
  put(r, l, tw(text), nil, 5)
  r.x = r.x - 3
  return l
end
local function edit(r, text, w)
  local e = createEdit(r.p)
  e.Text = tostring(text)
  return put(r, e, w)
end
local function button(r, text, w, bold, h)
  local b = createButton(r.p)
  b.Caption = text
  b.Height = h or 28
  if bold then try(function() b.Font.Style = "[fsBold]" end) end
  return put(r, b, w or (tw(text) + 28))
end
local function check(r, text, checked)
  local c = createCheckBox(r.p)
  c.Caption = text
  c.Checked = checked
  return put(r, c, tw(text) + 30, nil, 3)
end
local function combo(r, w)
  local c = createComboBox(r.p)
  try(function() c.Style = "csDropDownList" end)
  return put(r, c, w)
end

-- a titled group box (falls back to a plain panel); reg = true lets it stretch with the main window
function UI.group(parent, caption, x, y, w, h, reg)
  local g
  pcall(function() g = createGroupBox(parent) end)
  if not g then g = mkPanel(parent) end
  g.Caption = caption
  g.Left, g.Top, g.Width, g.Height = x, y, w, h
  if reg then UI.grp[#UI.grp + 1] = g end
  return g
end

function UI.tip(c, text)                       -- hover hint
  try(function() c.Hint = text; c.ShowHint = true end)
  return c
end

------------------------------------------------------------------ UI: tab 1 - summon
do
  local p = tabs[1]
  local g = UI.group(p, "Character", 10, 4, 1020, 108, true)
  local r = newRow(g, 4); r.x = 12
  label(r, "Search:")
  UI.search = UI.tip(edit(r, "", 170), "Type part of a name to filter the character list.")
  label(r, "Character:")
  UI.combo = combo(r, 640)
  r = newRow(g, 36); r.x = 12
  label(r, "Row:")
  UI.variant = UI.tip(combo(r, 360), "Live NpcParam rows of the chosen character (with their HP), to summon an exact variant.")
  label(r, "Custom:")
  UI.custom = UI.tip(edit(r, "", 380), "Optional. When filled it overrides the character and row above.")
  r = newRow(g, 68); r.x = 12
  label(r, "Custom accepts a name, c4760, 47600000, 47600000=47600010 or c4760:47600000=47600010.", true)

  g = UI.group(p, "Options", 10, 116, 1020, 86, true)
  r = newRow(g, 4); r.x = 12
  label(r, "Count:")
  UI.count = UI.tip(edit(r, 1, 44), "How many copies to summon (up to " .. K.MAX_COPIES .. ").")
  label(r, "Distance from me (m):")
  UI.dist = UI.tip(edit(r, K.DEFAULT_DIST, 50), "How far from you the summons appear.")
  label(r, "HP multiplier (x):")
  UI.hp = UI.tip(edit(r, 1, 56), "Multiplies the maximum HP of the summon.")
  label(r, "Team ID:")
  UI.team = UI.tip(edit(r, "", 44), "Optional. Forces this team id; blank = the team of the chosen side.")
  UI.god = UI.tip(check(r, "Invincible (no damage, cannot die)", false), "The summon takes no damage and cannot die.")
  r = newRow(g, 38); r.x = 12
  UI.follow = UI.tip(check(r, "Teleport allies to me when they are farther than", true),
    "Allies that wander farther than this distance are put next to you. Untick to let them stay where they are.")
  UI.followDist = edit(r, K.FOLLOW_DIST, 40)
  label(r, "m   (untick: allies stay wherever they are)", true)

  g = UI.group(p, "Summon as", 10, 206, 1020, 72, true)
  r = newRow(g, 4); r.x = 12
  local function accent(col)
    local a = mkPanel(g)
    try(function() a.Color = col end)
    put(r, a, 6, 36)
    r.x = r.x - 4
  end
  accent(UI.C.ally);  UI.btnAlly  = UI.tip(button(r, "SUMMON  ALLY", 150, true, 36), "Fights for you (spirit-summon team), follows you.")
  accent(UI.C.enemy); UI.btnEnemy = UI.tip(button(r, "SUMMON  ENEMY", 150, true, 36), "Hostile to you; keeps its own enemy team.")
  accent(UI.C.indep); UI.btnIndep = UI.tip(button(r, "SUMMON  INDEPENDENT", 200, true, 36), "Its own faction: attacks allies, enemies and other independents.")
  r.x = r.x + 20
  r.y = r.y + 4
  label(r, "Locked-on target:")
  UI.lockAlly  = UI.tip(button(r, "Ally"), "Make the character you are locked on to an ally.")
  UI.lockEnemy = UI.tip(button(r, "Enemy"), "Make the character you are locked on to an enemy.")
  UI.lockIndep = UI.tip(button(r, "Independent"), "Make the character you are locked on to independent.")

  g = UI.group(p, "Custom NPC", 10, 282, 1020, 58, true)
  r = newRow(g, 4); r.x = 12
  label(r, "Saved build:")
  UI.cnSearch = UI.tip(edit(r, "", 110), "Type to filter the saved builds.")
  UI.cnCombo = combo(r, 260)
  UI.cnAlly  = button(r, "Ally")
  UI.cnEnemy = button(r, "Enemy")
  UI.cnIndep = button(r, "Independent")
  UI.cnBuilder = UI.tip(button(r, "Builder...", nil, true), "Open the custom NPC builder (weapons, armor, spells, stats, name).")
  UI.cnDelete = UI.tip(button(r, "Delete saved"), "Delete the selected saved build from custom_npc.json.")
end

------------------------------------------------------------------ UI: tab 2 - batch
do
  local p = tabs[2]
  local g = UI.group(p, "Batch squad", 10, 4, 1020, 330, true)
  local r = newRow(g, 4); r.x = 12
  label(r, "One summon per line:   ally: Blaidd x2     enemy: Malenia *3     indep: c4760:47600000     (x2 = copies, *3 = HP multiplier, # = comment)", true)
  UI.batch = createMemo(g)
  UI.batch.Left, UI.batch.Top, UI.batch.Width, UI.batch.Height = 12, 30, 990, 230
  try(function() UI.batch.ScrollBars = "ssVertical" end)
  UI.batch.Lines.Text = "# example squad\nally: Blaidd\nenemy: Maliketh\nindep: Morgott"
  r = newRow(g, 268); r.x = 12
  UI.btnBatch = UI.tip(button(r, "Summon batch", 160, true), "Summon every line of the box above.")
  UI.btnSave = button(r, "Save squad...")
  UI.btnLoad = button(r, "Load squad...")
  UI.btnBatchClear = button(r, "Clear box")
end

------------------------------------------------------------------ UI: tab 3 - manage & options
do
  local p = tabs[3]
  local g = UI.group(p, "Selected character", 10, 4, 1020, 90, true)
  local r = newRow(g, 4); r.x = 12
  label(r, "Set side:")
  UI.selAlly  = button(r, "-> Ally")
  UI.selEnemy = button(r, "-> Enemy")
  UI.selIndep = button(r, "-> Independent")
  r.x = r.x + 16
  UI.selHeal  = button(r, "Heal")
  UI.selRevive = UI.tip(button(r, "Revive"), "Respawn the selected character where it fell.")
  UI.selBring = button(r, "Bring to me")
  UI.selKill  = button(r, "Kill")
  UI.selGod   = button(r, "Toggle invincible")
  r = newRow(g, 36); r.x = 12
  label(r, "HP x")
  UI.selHp = edit(r, 2, 50)
  UI.btnHpSel = UI.tip(button(r, "Set HP"), "Set the maximum HP of the selected character to this multiple of its base HP.")
  r.x = r.x + 12
  label(r, "Team ID:")
  UI.selTeam = UI.tip(edit(r, "", 44), "Blank = back to the team of its side.")
  UI.btnTeam = button(r, "Set team")
  r.x = r.x + 12
  label(r, "Anim ID:")
  UI.animId = edit(r, "", 70)
  UI.btnPlay = button(r, "Play on selected")
  UI.btnRelease = button(r, "Release anim")
  UI.btnLog = UI.tip(button(r, "Anim log"), "Shows every animation id the summons played (to find the ids of a stuck spawn).")

  g = UI.group(p, "Everyone and list", 10, 98, 1020, 90, true)
  r = newRow(g, 4); r.x = 12
  label(r, "Everyone:")
  UI.allHeal = button(r, "Heal all")
  UI.allRevive = button(r, "Revive all")
  UI.allBring = button(r, "Bring all to me")
  UI.allProvoke = UI.tip(button(r, "Provoke"), "Puts opposing summons point-blank next to each other for a few seconds.")
  UI.allKill = button(r, "Kill all")
  UI.allRelease = UI.tip(button(r, "Release all (restore teams)"), "Gives every character its own team back and empties the list.")
  r = newRow(g, 36); r.x = 12
  label(r, "List:")
  UI.rmSel  = UI.tip(button(r, "Remove selected"), "Takes the character off the list; it stays in the world with its own team.")
  UI.rmDead = button(r, "Clear fallen")
  UI.rmKill = UI.tip(button(r, "Kill and clear all"), "Kills everyone, empties the list and cancels pending summons.")

  g = UI.group(p, "Behaviour, teams and files", 10, 192, 1020, 156, true)
  r = newRow(g, 4); r.x = 12
  UI.autoRev = check(r, "Auto-revive fallen allies after", false)
  UI.autoRevSec = edit(r, 5, 36)
  label(r, "s")
  r.x = r.x + 24
  UI.phase = check(r, "Chain phase 2 from npc.json when a boss falls", true)
  r = newRow(g, 36); r.x = 12
  UI.ignore = check(r, "Independents ignore me (experimental: clears their target when it is me)", false)
  r = newRow(g, 68); r.x = 12
  label(r, "Ally team")
  UI.allyTeam = edit(r, K.TEAM_ALLY, 44)
  r.x = r.x + 12
  label(r, "Enemy team (blank = its own, friendly NPCs become 6)")
  UI.enemyTeam = edit(r, "", 44)
  r.x = r.x + 12
  label(r, "Independent team")
  UI.indepTeam = edit(r, K.TEAM_INDEP, 44)
  r = newRow(g, 102); r.x = 12
  label(r, "npc.json (optional):")
  UI.path = edit(r, "", 440)
  UI.btnBrowse = button(r, "Browse...")
  UI.btnReload = button(r, "Reload")
  UI.loadLbl = createLabel(g)
  UI.loadLbl.Caption = ""
  UI.loadLbl.Left, UI.loadLbl.Top = r.x, r.y + 5
end

------------------------------------------------------------------ UI: list + status bar
UI.lv = createListView(form)
try(function() UI.lv.ViewStyle = "vsReport" end)
try(function() UI.lv.RowSelect = true end)
try(function() UI.lv.GridLines = true end)
try(function() UI.lv.ReadOnly = true end)
try(function() UI.lv.HideSelection = false end)
try(function() UI.lv.MultiSelect = false end)
local selIdx = -1
local function getSel()
  local idx
  pcall(function() idx = UI.lv.ItemIndex end)
  if type(idx) == "number" and idx >= 0 then selIdx = idx; return idx end
  pcall(function() local it = UI.lv.Selected; if it then idx = it.Index end end)
  if type(idx) == "number" and idx >= 0 then selIdx = idx; return idx end
  return selIdx
end
pcall(function()
  UI.lv.OnSelectItem = function(sender, item, selected)
    if selected and item then pcall(function() selIdx = item.Index end) end
  end
end)
pcall(function() UI.lv.OnClick = function() getSel() end end)
local cols = {}
local COL_FRAC = { 0.04, 0.30, 0.10, 0.15, 0.11, 0.07, 0.13, 0.07 }
for _, caption in ipairs({ "#", "Character", "Mode", "HP", "Team (now / orig)", "Dist", "State", "Anim" }) do
  try(function() local c = UI.lv.Columns.add(); c.Caption = caption; c.Width = 80; cols[#cols + 1] = c end)
end

-- header above the list
UI.listHdr = mkPanel(form)
try(function() UI.listHdr.Color = UI.C.hdr end)
UI.listHdrLbl = createLabel(UI.listHdr)
UI.listHdrLbl.Caption = "Summoned characters"
UI.listHdrLbl.Left, UI.listHdrLbl.Top = 12, 4
try(function() UI.listHdrLbl.Font.Style = "[fsBold]" end)
UI.listHdrHint = createLabel(UI.listHdr)
UI.listHdrHint.Caption = "Click a row to select it, then use the Manage tab."
UI.listHdrHint.Left, UI.listHdrHint.Top = 190, 5
try(function() UI.listHdrHint.Font.Color = COL_DIM end)

local bar = mkPanel(form)
try(function() bar.Color = 0xEFEFEF end)
local statusLbl = createLabel(bar)
statusLbl.Left, statusLbl.Top = 10, 7

local function relayout()
  local W, H = form.ClientWidth, form.ClientHeight
  title.Left, title.Top, title.Width, title.Height = 0, 0, W, 54
  UI.dot.Left, UI.dot.Top = W - 262, 11
  UI.chip.Left, UI.chip.Top = W - 244, 8
  UI.qLbl.Left, UI.qLbl.Top = W - 244, 29
  tabBar.Left, tabBar.Top, tabBar.Width, tabBar.Height = 0, 54, W, 36
  for i = 1, 3 do tabs[i].Left, tabs[i].Top, tabs[i].Width, tabs[i].Height = 0, 90, W, TAB_H end
  for _, g in ipairs(UI.grp) do g.Width = W - 20 end
  if UI.batch then UI.batch.Width = math.max(200, W - 20 - 30) end
  local top = 90 + TAB_H + 4
  UI.listHdr.Left, UI.listHdr.Top, UI.listHdr.Width, UI.listHdr.Height = 0, top, W, 24
  UI.lv.Left, UI.lv.Top, UI.lv.Width = 10, top + 26, W - 20
  UI.lv.Height = math.max(60, H - (top + 26) - 36)
  bar.Left, bar.Top, bar.Width, bar.Height = 0, H - 30, W, 30
  local usable = W - 20 - 24
  for i, c in ipairs(cols) do try(function() c.Width = math.floor(usable * COL_FRAC[i]) end) end
end
form.OnResize = relayout

-- live game state + counters in the title bar
UI.refreshChip = function()
  local txt, col
  if not getAddressSafe("WorldChrMan") then
    txt, col = "Game: attach and tick [ Enable ]", UI.C.dotBad
  elseif not worldChrMan() or not playerChr() then
    txt, col = "Game: not in the world yet", UI.C.dotWarn
  else
    txt, col = "Game: in the world - ready", UI.C.dotGood
  end
  UI.chip.Caption = txt
  try(function() UI.dot.Color = col end)
  local up = 0
  for _, f in ipairs(S.summons) do if alive(f) then up = up + 1 end end
  UI.qLbl.Caption = string.format("Summons %d (%d alive)   |   Queue %d", #S.summons, up, #S.jobs + (S.current and 1 or 0))
end

UI.setStatus = function(msg, kind)
  if msg == nil then return end
  statusLbl.Caption = msg
  try(function() statusLbl.Font.Color = (kind == "bad" and COL_BAD) or (kind == "good" and COL_GOOD) or COL_INFO end)
end

local function hpText(f)
  local h, m = hp(f.chr)
  return h and string.format("%d / %d", h, m or 0) or "-"
end

UI.updateList = function()
  local keepSel = getSel()
  try(function() UI.lv.Items.beginUpdate() end)
  UI.lv.Items.clear()
  for i, f in ipairs(S.summons) do
    local it = UI.lv.Items.add()
    it.Caption = tostring(i)
    it.SubItems.add(summonLabel(f))
    it.SubItems.add(MODE_NAME[f.mode] or tostring(f.mode))
    local isChr = looksLikeChr(f.chr)
    it.SubItems.add(isChr and hpText(f) or "-")
    it.SubItems.add(isChr and string.format("%s / %d", tostring(team(f.chr)), f.orig or 0) or "-")
    local d = isChr and distToPlayer(f)
    it.SubItems.add(d and string.format("%.1f", d) or "-")
    it.SubItems.add(alive(f) and ("alive" .. (f.god and "  (invincible)" or "")) or (f.pending and "respawning..." or "dead / unloaded"))
    it.SubItems.add(isChr and tostring(AN.cur(f.chr) or "-") or "-")
  end
  try(function() UI.lv.Items.endUpdate() end)
  if keepSel >= 0 and keepSel < #S.summons then
    selIdx = keepSel
    try(function() UI.lv.ItemIndex = keepSel end)
    try(function() UI.lv.Items[keepSel].Selected = true end)
  else
    selIdx = -1
  end
end

------------------------------------------------------------------ catalog UI
local function refreshVariants()
  S.variants = {}
  UI.variant.Items.clear()
  local t = S.shown[(UI.combo.ItemIndex or -1) + 1]
  if not t then return end
  UI.variant.Items.add(string.format("Default  (%d)", t.param))
  S.variants[1] = { param = t.param }
  if not K.IS_NINE(t.param) and t.chrNum and t.chrNum > 0 and loadParamRows() then
    local lo, hi = t.chrNum * 10000, t.chrNum * 10000 + 9999
    local ids = {}
    for id in pairs(npcRows) do
      if type(id) == "number" and id >= lo and id <= hi and id ~= t.param then ids[#ids + 1] = id end
    end
    table.sort(ids)
    for _, id in ipairs(ids) do
      local v = rowInfo(id)
      UI.variant.Items.add(string.format("%d    HP %d    effects %d", id, v and v.hp or 0, v and v.fx or 0))
      S.variants[#S.variants + 1] = { param = id }
    end
  end
  UI.variant.ItemIndex = 0
end

local function refreshCombo()
  local keep = S.shown[(UI.combo.ItemIndex or -1) + 1]
  S.shown = {}
  local filter = trim(UI.search.Text):lower()
  for _, t in ipairs(S.catalog) do
    local label = string.format("%s  (c%04d / %d)%s", t.name, t.chrNum or 0, t.param, t.src == "json" and "  [json]" or "")
    if filter == "" or label:lower():find(filter, 1, true) then
      t.label = label
      S.shown[#S.shown + 1] = t
    end
  end
  UI.combo.Items.clear()
  local idx = 0
  for i, t in ipairs(S.shown) do
    UI.combo.Items.add(t.label)
    if keep and t == keep then idx = i - 1 end
  end
  if #S.shown > 0 then UI.combo.ItemIndex = idx end
  refreshVariants()
end

local function templateFromUI()
  local txt = trim(UI.custom.Text)
  if txt ~= "" then return resolveText(txt) end
  local t = S.shown[(UI.combo.ItemIndex or -1) + 1]
  if not t then return nil, "Pick a character first (or type one into Custom)." end
  local v = S.variants[(UI.variant.ItemIndex or 0) + 1]
  if v and v.param ~= t.param then
    local c = {}
    for k, x in pairs(t) do c[k] = x end
    c.param, c.think, c.phase2 = v.param, v.param, nil
    c.name = t.name .. " #" .. v.param
    return c
  end
  return t
end

------------------------------------------------------------------ npc.json file
local function savedPath()
  for _, key in ipairs({ "Summoner", "BossBrawl" }) do
    local ok, v = pcall(function() return getSettings(key).Value["npcjson"] end)
    if ok and type(v) == "string" and v ~= "" then return v end
  end
  return nil
end

local function savePath(p)
  pcall(function() getSettings("Summoner").Value["npcjson"] = p end)
end

local function candidatePaths()
  local list = {}
  local function add(p) if p and p ~= "" then list[#list + 1] = p end end
  add(K.NPC_JSON_PATH)
  add(savedPath())
  pcall(function() add(getCheatEngineDir() .. "npc.json") end)
  add("npc.json")
  local home = os.getenv("USERPROFILE")
  if home then
    for _, d in ipairs({ "Desktop", "Documents", "Downloads" }) do add(home .. "\\" .. d .. "\\npc.json") end
  end
  return list
end

local function setLoadMsg(msg, kind)
  UI.loadLbl.Caption = msg
  try(function() UI.loadLbl.Font.Color = (kind == "bad" and COL_BAD) or (kind == "good" and COL_GOOD) or COL_DIM end)
end

local function reloadNpc(silent)
  local typed = trim(UI.path.Text)
  local list = (typed ~= "") and { typed } or candidatePaths()
  for _, p in ipairs(list) do
    local f = io.open(p, "rb")
    if f then
      f:close()
      local ok, a, b = loadNpcFile(p)
      if ok then
        if typed ~= p then UI.path.Text = p end
        savePath(p)
        buildCatalog()
        refreshCombo()
        setLoadMsg(string.format("%d from npc.json%s", a, (b and b > 0) and ("  (" .. b .. " skipped)") or ""), "good")
        return true
      end
      if not silent then setLoadMsg("Could not read file: " .. tostring(a), "bad") end
      return false
    end
  end
  if not silent then setLoadMsg("npc.json not found (it is optional).", "bad") end
  return false
end

------------------------------------------------------------------ actions
local function selected()
  local f = S.summons[getSel() + 1]
  if not f then setStatus("Click a character in the list first.", "bad") end
  return f
end

local function doSummon(mode)
  if not ensureSpawner() then return end
  local t, err = templateFromUI()
  if not t then setStatus(err or "Pick a character first.", "bad") return end
  local hm = numOf(UI.hp, 1)
  if hm <= 0 then hm = 1 end
  local o = { dist = math.max(2, numOf(UI.dist, K.DEFAULT_DIST)), hpMult = hm, god = UI.god.Checked, team = tonumber(UI.team.Text) }
  local count = math.floor(numOf(UI.count, 1))
  queueSummon(t, mode, count, o)
  setStatus(string.format("Summoning %d x %s as %s%s...", math.max(1, math.min(K.MAX_COPIES, count)), t.name, MODE_NAME[mode],
    o.team and (" on team " .. clampTeam(o.team)) or ""))
end

local function lockedAs(mode)
  ensureOn(K.REC_TARGETED_ENEMY)
  local c = lockedChr()
  if not c or not looksLikeChr(c) then
    setStatus("Lock on to a character first (the table's Targeted Enemy hook is on now).", "bad") return
  end
  if c == playerChr() then setStatus("That is you.", "bad") return end
  local h = handleOf(c)
  for _, f in ipairs(S.summons) do
    if f.chr == c and f.handle == h then
      setMode(f, mode)
      updateList()
      setStatus(summonLabel(f) .. " is now " .. MODE_NAME[mode] .. ".", "good")
      return
    end
  end
  local npcId
  pcall(function() local p = rp(c + 0x28); npcId = p and readInteger(p + 0x124) end)
  local nm = npcId and ("NPC " .. tostring(npcId)) or string.format("chr %X", c)
  for _, t in ipairs(S.catalog) do if npcId and t.param == npcId then nm = t.name; break end end
  local f = { chr = c, handle = h, orig = origTeam(c, npcId), mode = mode, id = "locked-on", name = nm,
              seen = true, phase = 1, hpMult = 1 }
  AN.register(f, nil)
  S.claimed[c] = h or true
  table.insert(S.summons, f)
  setMode(f, mode)
  updateList()
  setStatus(string.format("%s added as %s (locked-on characters cannot be revived).", nm, MODE_NAME[mode]), "good")
end

local MODE_KEYS = { a = "ally", ally = "ally", friend = "ally", e = "enemy", enemy = "enemy", hostile = "enemy",
                    i = "indep", ind = "indep", indep = "indep", independent = "indep", neutral = "indep" }

local function parseBatch(text)
  local list, bad = {}, {}
  for raw in (text .. "\n"):gmatch("(.-)\r?\n") do
    local line = trim((raw:gsub("#.*$", "")))
    if line ~= "" then
      local key, rest = line:match("^(%a+)%s*:%s*(.+)$")
      local mode = key and MODE_KEYS[key:lower()]
      if not mode then
        bad[#bad + 1] = "'" .. line .. "' (start the line with ally: / enemy: / indep:)"
      else
        local count, hpm = 1, nil
        local changed = true
        while changed do
          changed = false
          local r1, n = rest:match("^(.-)%s+[xX](%d+)$")
          if r1 then rest, count, changed = trim(r1), tonumber(n), true end
          local r2, m = rest:match("^(.-)%s*%*%s*([%d%.]+)$")
          if r2 then rest, hpm, changed = trim(r2), tonumber(m), true end
        end
        local t, err = resolveText(rest)
        if t then list[#list + 1] = { t = t, mode = mode, count = count, hp = hpm }
        else bad[#bad + 1] = err or ("unknown '" .. rest .. "'") end
      end
    end
  end
  return list, bad
end

UI.btnAlly.OnClick = function() doSummon("ally") end
UI.btnEnemy.OnClick = function() doSummon("enemy") end
UI.btnIndep.OnClick = function() doSummon("indep") end
UI.lockAlly.OnClick = function() lockedAs("ally") end
UI.lockEnemy.OnClick = function() lockedAs("enemy") end
UI.lockIndep.OnClick = function() lockedAs("indep") end
UI.search.OnChange = function() refreshCombo() end
UI.combo.OnChange = function() refreshVariants() end

UI.btnBatch.OnClick = function()
  if not ensureSpawner() then return end
  local list, bad = parseBatch(UI.batch.Lines.Text)
  local badTxt = (#bad > 0) and ("  Problem: " .. table.concat(bad, "; ")) or ""
  if #list == 0 then setStatus("Nothing to summon." .. badTxt, "bad") return end
  local dist = math.max(2, numOf(UI.dist, K.DEFAULT_DIST))
  local total = 0
  for _, e in ipairs(list) do
    queueSummon(e.t, e.mode, e.count, { dist = dist, hpMult = e.hp or 1, god = UI.god.Checked })
    total = total + e.count
  end
  setStatus(string.format("Summoning %d character(s) from the batch...%s", total, badTxt), (#bad > 0) and "bad" or nil)
end

UI.btnSave.OnClick = function()
  local dlg = createSaveDialog(form)
  dlg.Title = "Save squad"
  dlg.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
  dlg.DefaultExt = "txt"
  if dlg.execute() then
    local f = io.open(dlg.FileName, "wb")
    if f then f:write(UI.batch.Lines.Text); f:close(); setStatus("Squad saved to " .. dlg.FileName, "good")
    else setStatus("Could not write " .. dlg.FileName, "bad") end
  end
  dlg.destroy()
end

UI.btnLoad.OnClick = function()
  local dlg = createOpenDialog(form)
  dlg.Title = "Load squad"
  dlg.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
  if dlg.execute() then
    local d = readFile(dlg.FileName)
    if d then UI.batch.Lines.Text = d; setStatus("Squad loaded.", "good")
    else setStatus("Could not read " .. dlg.FileName, "bad") end
  end
  dlg.destroy()
end

UI.btnBatchClear.OnClick = function() UI.batch.Lines.Text = "" end

local function selMode(mode)
  local f = selected()
  if not f then return end
  setMode(f, mode)
  updateList()
  setStatus(summonLabel(f) .. " is now " .. MODE_NAME[mode] .. ".", "good")
end
UI.selAlly.OnClick = function() selMode("ally") end
UI.selEnemy.OnClick = function() selMode("enemy") end
UI.selIndep.OnClick = function() selMode("indep") end

UI.selHeal.OnClick = function()
  local f = selected()
  if not f then return end
  if alive(f) and healOne(f) then setStatus(summonLabel(f) .. " healed.", "good") else setStatus("Not alive.", "bad") end
  updateList()
end

UI.selRevive.OnClick = function()
  local f = selected()
  if not f then return end
  local r = reviveOne(f)
  if r == "alive" then healOne(f); setStatus(summonLabel(f) .. " is alive: healed instead.", "good")
  elseif r == "queued" then setStatus("Reviving " .. summonLabel(f) .. " where it fell...", "good")
  elseif r == "pending" then setStatus("That one is already respawning.")
  elseif r == "nojob" then setStatus("A locked-on character cannot be respawned.", "bad")
  else setStatus("Could not respawn it (is the player loaded?).", "bad") end
  updateList()
end

UI.selBring.OnClick = function()
  local f = selected()
  if not f then return end
  if bringToPlayer({ f }) > 0 then setStatus(summonLabel(f) .. " is next to you.", "good") else setStatus("Not alive.", "bad") end
end

UI.selKill.OnClick = function()
  local f = selected()
  if not f then return end
  if killOne(f) then setStatus("Killed " .. summonLabel(f) .. ".", "good") else setStatus("Not alive.", "bad") end
end

UI.selGod.OnClick = function()
  local f = selected()
  if not f then return end
  f.god = not f.god
  if alive(f) then setGod(f.chr, f.god) end
  updateList()
  setStatus(summonLabel(f) .. (f.god and " is invincible." or " is vulnerable again."), "good")
end

UI.btnHpSel.OnClick = function()
  local f = selected()
  if not f then return end
  local m = tonumber(UI.selHp.Text)
  if not m or m <= 0 then setStatus("Type a multiplier above 0.", "bad") return end
  if not alive(f) then setStatus("Not alive. Revive it first.", "bad") return end
  f.hpMult = m
  if applyHpScale(f, true) then setStatus(string.format("%s: max HP is now x%s.", summonLabel(f), tostring(m)), "good")
  else setStatus("Could not read its HP.", "bad") end
  updateList()
end

UI.btnPlay.OnClick = function()
  local f = selected()
  if not f then return end
  local id = AN.animId(UI.animId.Text)
  if not id then setStatus("Type an animation id first.", "bad") return end
  if not alive(f) then setStatus("Not alive.", "bad") return end
  if AN.play(f.chr, id) then
    f.an = f.an or { born = S.tick, since = S.tick, idx = 0, log = {} }
    f.an.playing, f.an.playAt, f.an.started = id, S.tick, false
    setStatus(string.format("Playing animation %d on %s.", id, summonLabel(f)), "good")
  else
    setStatus("Could not reach that character's animation module.", "bad")
  end
end

UI.btnRelease.OnClick = function()
  local n = 0
  local sel = S.summons[getSel() + 1]
  for _, f in ipairs(sel and { sel } or S.summons) do
    if looksLikeChr(f.chr) then
      AN.release(f.chr)
      if f.an then f.an.playing, f.an.started = nil, false end
      n = n + 1
    end
  end
  setStatus(string.format("Animation override released on %d character(s).", n), n > 0 and "good" or "bad")
end

UI.btnLog.OnClick = function()
  local text = AN.report()
  if not pcall(function() showText("Summoner - animations seen", text) end) then print(text) end
end

UI.allHeal.OnClick = function()
  local n = 0
  for _, f in ipairs(S.summons) do if alive(f) and healOne(f) then n = n + 1 end end
  updateList()
  setStatus(n > 0 and string.format("Healed %d.", n) or "Nobody alive to heal.", n > 0 and "good" or "bad")
end

UI.allRevive.OnClick = function()
  local q, busy, nojob = 0, 0, 0
  for _, f in ipairs(S.summons) do
    local r = reviveOne(f)
    if r == "queued" then q = q + 1 elseif r == "pending" then busy = busy + 1 elseif r == "nojob" then nojob = nojob + 1 end
  end
  updateList()
  if q > 0 then setStatus(string.format("Reviving %d fallen character(s)...", q), "good")
  elseif busy > 0 then setStatus("Respawns are already in progress.")
  elseif nojob > 0 then setStatus("Locked-on characters cannot be respawned.", "bad")
  else setStatus("Nobody has fallen.", "bad") end
end

UI.allBring.OnClick = function()
  local n = bringToPlayer(S.summons)
  setStatus(n > 0 and string.format("%d character(s) moved next to you.", n) or "Nobody alive.", n > 0 and "good" or "bad")
end

UI.allProvoke.OnClick = function()
  if #S.summons < 2 then setStatus("Provoke needs at least two summons on different sides.", "bad") return end
  S.lureUntil = S.tick + K.LURE_TICKS
  setStatus("Provoked: summons stand point-blank next to the nearest opposing side for a few seconds.", "good")
end

UI.allKill.OnClick = function()
  local n = 0
  for _, f in ipairs(S.summons) do if killOne(f) then n = n + 1 end end
  setStatus(n > 0 and string.format("Killed %d.", n) or "Nobody alive.", n > 0 and "good" or "bad")
end

UI.allRelease.OnClick = function()
  local n = releaseAll()
  S.jobs, S.current, S.spawning = {}, nil, false
  updateList()
  setStatus(string.format("Released %d character(s): original teams restored, list cleared.", n), "good")
end

UI.btnTeam.OnClick = function()
  local f = selected()
  if not f then return end
  local v = tonumber(UI.selTeam.Text)
  if v then f.team = clampTeam(v) else f.team = nil end
  if looksLikeChr(f.chr) then
    setTeam(f.chr, modeTeam(f))
    clearTarget(f.chr)
  end
  updateList()
  setStatus(v and string.format("%s is now on team %d.", summonLabel(f), clampTeam(v))
            or (summonLabel(f) .. " is back on the team of its side."), "good")
end

UI.rmSel.OnClick = function()
  local f = selected()
  if not f then return end
  local name = summonLabel(f)
  removeFighter(f)
  selIdx = -1
  updateList()
  setStatus(name .. " removed from the list.", "good")
end

UI.rmDead.OnClick = function()
  local n = clearFallen()
  selIdx = -1
  updateList()
  setStatus(n > 0 and string.format("Cleared %d fallen character(s) from the list.", n) or "Nobody has fallen.", n > 0 and "good" or "bad")
end

UI.rmKill.OnClick = function()
  local n = killAndClearAll()
  selIdx = -1
  updateList()
  setStatus(string.format("Killed %d and cleared the list (pending summons cancelled).", n), "good")
end

UI.btnBrowse.OnClick = function()
  local dlg = createOpenDialog(form)
  dlg.Title = "Select npc.json"
  dlg.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
  if dlg.execute() then UI.path.Text = dlg.FileName; reloadNpc(false) end
  dlg.destroy()
end
UI.btnReload.OnClick = function() reloadNpc(false) end

------------------------------------------------------------------ custom NPC: builder window
local function lvIndex(lv)
  local idx
  pcall(function() idx = lv.ItemIndex end)
  if type(idx) == "number" and idx >= 0 then return idx end
  pcall(function() local it = lv.Selected; if it then idx = it.Index end end)
  if type(idx) == "number" and idx >= 0 then return idx end
  return -1
end

function CN.openBuilder()
  if CN.form then
    local ok = pcall(function() CN.form.show() end)
    if ok then return end
    CN.form = nil
  end
  local ui = { sel = 0 }
  CN.ui = ui
  CN.edit = CN.edit or CN.newBuild("My NPC")
  local f = createForm(false)
  CN.form = f
  f.Caption = "Custom NPC builder - Summoner " .. K.VERSION
  f.ClientWidth, f.ClientHeight = 980, 760
  f.Position = "poScreenCenter"
  try(function() f.BorderStyle = "bsSingle" end)
  try(function() f.Font.Name = "Segoe UI" end)
  try(function() f.Font.Size = 9 end)

  local function status(msg, kind)
    ui.status.Caption = msg
    try(function() ui.status.Font.Color = (kind == "bad" and COL_BAD) or (kind == "good" and COL_GOOD) or COL_INFO end)
  end

  -- header
  local hdr = mkPanel(f)
  try(function() hdr.Color = COL_TITLE_BG end)
  hdr.Left, hdr.Top, hdr.Width, hdr.Height = 0, 0, 980, 38
  local hl = createLabel(hdr)
  hl.Caption = "CUSTOM NPC BUILDER"
  hl.Left, hl.Top = 14, 8
  try(function() hl.Font.Size = 12 end)
  try(function() hl.Font.Style = "[fsBold]" end)
  try(function() hl.Font.Color = 0xFFFFFF end)
  local hs = createLabel(hdr)
  hs.Caption = "weapons, armor, spells, items, stats and a name for a humanoid summon"
  hs.Left, hs.Top = 250, 12
  try(function() hs.Font.Color = UI.C.sub end)

  -- identity: name + saved builds
  local g = UI.group(f, "Identity", 10, 46, 960, 62)
  local r = newRow(g, 4); r.x = 12
  label(r, "Name:")
  ui.name = edit(r, "", 200)
  label(r, "Saved builds:")
  ui.saved = combo(r, 230)
  ui.btnLoad = UI.tip(button(r, "Load"), "Load the selected saved build into the editor.")
  ui.btnSave = UI.tip(button(r, "Save"), "Save this build to custom_npc.json.")
  ui.btnDel = button(r, "Delete")
  ui.btnNew = button(r, "New")

  -- AI, level, hp, stats
  g = UI.group(f, "AI and stats", 10, 112, 960, 86)
  r = newRow(g, 4); r.x = 12
  label(r, "AI (NPC row):")
  ui.aiSearch = UI.tip(edit(r, "", 80), "Type words to filter the AI list.")
  ui.ai = combo(r, 300)
  pcall(function() ui.ai.DropDownCount = 24 end)
  label(r, "Level:")
  ui.level = edit(r, "", 46)
  label(r, "HP x")
  ui.hp = edit(r, 1, 50)
  label(r, "NPC id (override):")
  ui.npcId = UI.tip(edit(r, "", 90), "An exact NpcParam id. It wins over the AI picked in the list.")
  r = newRow(g, 36); r.x = 12
  label(r, "Stats:")
  ui.stat = {}
  for _, st in ipairs(CN.STATS) do
    label(r, st[2])
    ui.stat[st[1]] = edit(r, "", 40)
  end
  label(r, "Team ID:")
  ui.team = edit(r, "", 44)

  local hint = createLabel(f)
  hint.Caption = "Pick a slot on the left, search on the right, then double-click an entry (or press Set slot).   Blank level / stats = keep the AI row's own."
  hint.Left, hint.Top = 14, 202
  try(function() hint.Font.Color = COL_DIM end)

  -- slots list (left)
  g = UI.group(f, "Equipment slots", 10, 222, 480, 372)
  ui.slots = createListView(g)
  try(function() ui.slots.ViewStyle = "vsReport" end)
  try(function() ui.slots.RowSelect = true end)
  try(function() ui.slots.GridLines = true end)
  try(function() ui.slots.ReadOnly = true end)
  try(function() ui.slots.HideSelection = false end)
  try(function() ui.slots.MultiSelect = false end)
  ui.slots.Left, ui.slots.Top, ui.slots.Width, ui.slots.Height = 8, 2, 462, 344
  for _, c in ipairs({ { "Slot", 90 }, { "Item", 200 }, { "ID", 62 }, { "Ash of War", 110 } }) do
    try(function() local col = ui.slots.Columns.add(); col.Caption = c[1]; col.Width = c[2] end)
  end

  -- picker (right)
  g = UI.group(f, "Pick an item", 500, 222, 470, 372)
  r = newRow(g, 4); r.x = 10
  label(r, "Search:")
  ui.search = edit(r, "", 170)
  ui.cat = combo(r, 160)
  ui.list = createListBox(g)
  ui.list.Left, ui.list.Top, ui.list.Width, ui.list.Height = 10, 38, 446, 178
  r = newRow(g, 222); r.x = 10
  label(r, "Upgrade +")
  ui.up = edit(r, 0, 38)
  label(r, "Count")
  ui.count = edit(r, 1, 38)
  ui.btnSet = button(r, "Set slot", 90, true)
  ui.btnClear = button(r, "Clear slot")
  r = newRow(g, 256); r.x = 10
  label(r, "Custom ID:")
  ui.cid = UI.tip(edit(r, "", 110), "A game id, used exactly as typed.")
  ui.btnCid = button(r, "Set ID")
  ui.btnClearAll = button(r, "Clear all slots")
  r = newRow(g, 290); r.x = 10
  ui.btnClearAsh = button(r, "Clear Ash of War")
  ui.btnAshDbg = UI.tip(button(r, "Ash debug"), "Shows what the game's weapon rows really contain.")
  local h1 = createLabel(g)
  h1.Caption = "Weapons: base id + upgrade (somber max +10). Custom ID = as typed."
  h1.Left, h1.Top = 10, 322
  try(function() h1.Font.Color = COL_DIM end)
  local h2 = createLabel(g)
  h2.Caption = "Ash of War: select a weapon/shield slot, then the 'Ashes of War' list."
  h2.Left, h2.Top = 10, 337
  try(function() h2.Font.Color = COL_DIM end)

  -- files
  g = UI.group(f, "Game files", 10, 598, 960, 72)
  r = newRow(g, 4); r.x = 12
  label(r, "Folder:")
  ui.folder = edit(r, CN.folder or "", 560)
  ui.btnReload = button(r, "Reload files")
  ui.btnRestore = UI.tip(button(r, "Restore game rows"), "Puts every game row this tool borrowed back to its original value.")
  ui.files = createLabel(g)
  ui.files.Left, ui.files.Top = 12, 36
  ui.files.Caption = ""
  try(function() ui.files.Font.Color = COL_DIM end)

  -- summon
  g = UI.group(f, "Summon this build", 10, 674, 960, 58)
  r = newRow(g, 4); r.x = 12
  ui.sAlly = button(r, "ALLY", 150, true, 32)
  ui.sEnemy = button(r, "ENEMY", 150, true, 32)
  ui.sIndep = button(r, "INDEPENDENT", 170, true, 32)
  r.y = r.y + 2
  label(r, "uses Count / Distance / Invincible from the main window", true)

  ui.status = createLabel(f)
  ui.status.Left, ui.status.Top = 14, 738
  ui.status.Caption = ""

  --------------------------------------------------------------- behaviour
  function ui.writeForm()
    local b = CN.edit
    ui.name.Text = b.name or ""
    ui.level.Text = b.level and tostring(b.level) or ""
    ui.hp.Text = tostring(b.hp or 1)
    ui.team.Text = b.team and tostring(b.team) or ""
    for _, st in ipairs(CN.STATS) do ui.stat[st[1]].Text = b.stats[st[1]] and tostring(b.stats[st[1]]) or "" end
    ui.npcId.Text = b.npc and tostring(b.npc) or ""
    ui.fillAi()
  end

  -- the AI combo shows ui.aiAll filtered by the search words; the selection follows the build / override box
  function ui.fillAi()
    local words = {}
    for w in trim(ui.aiSearch.Text):lower():gmatch("%S+") do words[#words + 1] = w end
    ui.aiList = {}
    ui.ai.Items.clear()
    local over = cnInt(trim(ui.npcId.Text))
    local p = CN.profile(CN.edit)
    local sel = -1
    for _, e in ipairs(ui.aiAll or {}) do
      local lab, ok = e.label:lower(), true
      for _, w in ipairs(words) do
        if not lab:find(w, 1, true) then ok = false; break end
      end
      if ok then
        ui.aiList[#ui.aiList + 1] = e
        ui.ai.Items.add(e.label)
        local idx = #ui.aiList - 1
        if sel < 0 then
          if over then
            if e.param == over then sel = idx end
          elseif e.kind == "profile" and p and e.name == p.name then
            sel = idx
          end
        end
      end
    end
    pcall(function() ui.ai.ItemIndex = sel end)
  end

  function ui.readForm()
    local b = CN.edit
    b.name = trim(ui.name.Text)
    local over = cnInt(trim(ui.npcId.Text))
    if over and over > 0 then                         -- a typed / picked NPC id wins over the profile
      if b.npc ~= over then b.think = nil end
      b.npc, b.ai = over, nil
    else                                              -- no id: the profile picked in the list (kept in b.ai)
      if b.npc then b.think = nil end
      b.npc = nil
      if not b.ai then b.ai = CN.DEFAULT_AI end
    end
    b.level = cnInt(trim(ui.level.Text))
    b.team = cnInt(trim(ui.team.Text))
    if b.team then b.team = clampTeam(b.team) end
    b.hp = tonumber(ui.hp.Text) or 1
    if b.hp <= 0 then b.hp = 1 end
    for _, st in ipairs(CN.STATS) do b.stats[st[1]] = cnInt(trim(ui.stat[st[1]].Text)) end
    return b
  end

  function ui.refreshSaved()
    local keep = ui.saved.Text
    ui.saved.Items.clear()
    local idx = 0
    for i, n in ipairs(CN.names) do
      ui.saved.Items.add(n)
      if n == CN.edit.name then idx = i - 1 end
    end
    if #CN.names > 0 then ui.saved.ItemIndex = idx end
  end

  function ui.refreshSlots()
    local keep = ui.sel
    try(function() ui.slots.Items.beginUpdate() end)
    ui.slots.Items.clear()
    for i, d in ipairs(CN.SL) do
      local it = ui.slots.Items.add()
      it.Caption = d.label
      local id = CN.edit.s[i]
      if id then
        local nm = CN.nameOf(d, id)
        if d.kind == "item" then nm = nm .. "   x" .. tostring(CN.edit.c[i] or 1) end
        it.SubItems.add(nm)
        it.SubItems.add(tostring(id))
        local ash = (d.kind == "hand") and CN.edit.a[i] or nil
        it.SubItems.add(ash and CN.ashName(ash) or "")
      else
        it.SubItems.add("-")
        it.SubItems.add("")
        local ash = (d.kind == "hand") and CN.edit.a[i] or nil
        it.SubItems.add(ash and CN.ashName(ash) or "")
      end
    end
    try(function() ui.slots.Items.endUpdate() end)
    ui.sel = keep
    try(function() ui.slots.ItemIndex = keep end)
    try(function() ui.slots.Items[keep].Selected = true end)
  end

  function ui.refreshResults()
    local d = CN.SL[ui.sel + 1]
    ui.list.Items.clear()
    CN.res = {}
    if not d then return end
    local cats = CN.catsOf(d, true)
    local ci = (ui.cat.ItemIndex or 0) + 1
    local kind = cats[ci] and cats[ci][2]
    if not kind then return end
    local cat = CN.cat[kind]
    local srcList = cat and cat.list
    if kind == "ashes" then                                  -- unique weapon skills are appended from the live game
      local u = CN.buildUniques()
      if u then
        srcList = {}
        for _, e in ipairs(cat and cat.list or {}) do srcList[#srcList + 1] = e end
        for _, e in ipairs(u.list) do srcList[#srcList + 1] = e end
        cat = cat or { list = srcList, by = {} }
      end
    end
    if not cat then
      ui.list.Items.add("(" .. CN.FILES[kind] .. " not found - set the folder below, or use Custom ID)")
      return
    end
    local words = {}
    for w in trim(ui.search.Text):lower():gmatch("%S+") do words[#words + 1] = w end
    local n = 0
    for _, e in ipairs(srcList) do
      if not d.part or e.slot == d.part then
        local ok = true
        for _, w in ipairs(words) do
          if not e.lname:find(w, 1, true) and tostring(e.id) ~= w then ok = false; break end
        end
        if ok then
          n = n + 1
          ui.list.Items.add(string.format("%s   [%d]", e.name, e.id))
          CN.res[n] = e
          if n >= 400 then break end
        end
      end
    end
  end

  function ui.refreshCats()
    local d = CN.SL[ui.sel + 1]
    ui.cat.Items.clear()
    if not d then return end
    for _, c in ipairs(CN.catsOf(d, true)) do ui.cat.Items.add(c[1]) end
    ui.cat.ItemIndex = (d.kind == "hand" and d.k:find("^left")) and 1 or 0
    ui.refreshResults()
  end

  local function curSlot()
    local i = ui.sel + 1
    return CN.SL[i], i
  end

  local function setSlot(id, count)
    local d, i = curSlot()
    if not d then status("Pick a slot on the left first.", "bad") return end
    CN.edit.s[i] = id
    if d.kind == "item" then CN.edit.c[i] = math.max(1, math.min(99, count or 1)) end
    ui.refreshSlots()
    status(string.format("%s: %s", d.label, CN.nameOf(d, id)), "good")
  end

  -- events
  local function onSlotPick()
    local ix = lvIndex(ui.slots)
    if ix >= 0 and ix ~= ui.sel then
      ui.sel = ix
      ui.refreshCats()
    end
  end
  pcall(function()
    ui.slots.OnSelectItem = function(sender, item, selected)
      if selected and item then
        local ix = item.Index
        if ix ~= ui.sel then ui.sel = ix; ui.refreshCats() end
      end
    end
  end)
  pcall(function() ui.slots.OnClick = onSlotPick end)
  pcall(function() ui.search.OnChange = function() ui.refreshResults() end end)
  pcall(function() ui.cat.OnChange = function() ui.refreshResults() end end)
  pcall(function()
    ui.ai.OnChange = function()                       -- picking a row copies its id into the override box
      local ix = ui.ai.ItemIndex
      local e = ui.aiList and ui.aiList[(type(ix) == "number" and ix or -1) + 1]
      if not e then return end
      if e.kind == "profile" then
        CN.edit.ai, CN.edit.npc, CN.edit.think = e.name, nil, nil
        ui.npcId.Text = ""
      else
        ui.npcId.Text = tostring(e.param)
      end
    end
  end)
  pcall(function() ui.aiSearch.OnChange = function() ui.fillAi() end end)

  local function pickResult()
    local e = CN.res and CN.res[(ui.list.ItemIndex or -1) + 1]
    if not e then status("Pick an entry from the list first.", "bad") return end
    local d, si = curSlot()
    local id = e.id
    local cats = d and CN.catsOf(d, true)
    local cc = cats and cats[(ui.cat.ItemIndex or 0) + 1]
    if cc and cc[2] == "ashes" then
      CN.edit.a[si] = id
      ui.refreshSlots()
      status(string.format("%s: Ash of War %s", d.label, e.name), "good")
      return
    end
    if d and d.kind == "hand" and id % 100 == 0 then
      id = id + math.max(0, math.min(25, math.floor(numOf(ui.up, 0))))
    end
    setSlot(id, math.floor(numOf(ui.count, 1)))
  end
  ui.btnSet.OnClick = pickResult
  pcall(function() ui.list.OnDblClick = pickResult end)

  ui.btnClear.OnClick = function()
    local d, i = curSlot()
    if not d then return end
    CN.edit.s[i], CN.edit.c[i], CN.edit.a[i] = nil, nil, nil
    ui.refreshSlots()
    status(d.label .. " cleared.", "good")
  end
  ui.btnAshDbg.OnClick = function()
    local text = CN.ashReport(ui.readForm())
    if not pcall(function() showText("Summoner - Ash of War check", text) end) then print(text) end
  end
  ui.btnClearAsh.OnClick = function()
    local d, i = curSlot()
    if not d then return end
    CN.edit.a[i] = nil
    ui.refreshSlots()
    status(d.label .. ": Ash of War cleared.", "good")
  end
  ui.btnClearAll.OnClick = function()
    CN.edit.s, CN.edit.c, CN.edit.a = {}, {}, {}
    ui.refreshSlots()
    status("All slots cleared.", "good")
  end
  ui.btnCid.OnClick = function()
    local id = cnInt(trim(ui.cid.Text))
    if not id or id < 0 then status("Type a numeric game ID.", "bad") return end
    setSlot(id, math.floor(numOf(ui.count, 1)))
  end

  ui.btnNew.OnClick = function()
    CN.edit = CN.newBuild("My NPC")
    ui.writeForm(); ui.refreshSlots(); status("New empty build.", "good")
  end
  ui.btnLoad.OnClick = function()
    local name = CN.names[(ui.saved.ItemIndex or -1) + 1]
    local b = name and CN.builds[name]
    if not b then status("No saved build selected.", "bad") return end
    CN.edit = CN.copyBuild(b)
    ui.writeForm(); ui.refreshSlots(); status("Loaded '" .. name .. "'.", "good")
  end
  ui.btnSave.OnClick = function()
    local b = ui.readForm()
    if b.name == "" then status("Give the build a name first.", "bad") return end
    if not CN.template(b) then status("Pick an AI profile first.", "bad") return end
    CN.addBuild(CN.copyBuild(b))
    local ok, res = CN.saveBuilds()
    ui.refreshSaved(); CN.refreshMain()
    if ok then status("Saved '" .. b.name .. "' to " .. res, "good")
    else status("Could not write " .. CN.FILES.builds .. ": " .. tostring(res), "bad") end
  end
  ui.btnDel.OnClick = function()
    local name = CN.names[(ui.saved.ItemIndex or -1) + 1]
    if not name then status("No saved build selected.", "bad") return end
    CN.removeBuild(name)
    local ok, res = CN.saveBuilds()
    ui.refreshSaved(); CN.refreshMain()
    status(ok and ("Deleted '" .. name .. "'.") or ("Deleted in memory, but the file could not be written: " .. tostring(res)), ok and "good" or "bad")
  end

  function ui.reload()
    local msg = CN.loadAll(ui.folder.Text)
    ui.folder.Text = CN.folder or ""
    ui.files.Caption = msg
    ui.aiAll = CN.buildAiList()
    ui.writeForm(); ui.refreshSaved(); ui.refreshSlots(); ui.refreshCats(); CN.refreshMain()
  end
  ui.btnReload.OnClick = function() ui.reload(); status("Files reloaded from " .. (CN.folder ~= "" and CN.folder or "the current folder") .. ".", "good") end
  ui.btnRestore.OnClick = function()
    local n = CN.restoreAll()
    status(n > 0 and string.format("Restored %d borrowed game row(s) to their original values.", n) or "Nothing to restore.", "good")
  end

  local function go(mode)
    local b = ui.readForm()
    CN.summon(b, mode)
    if UI.lv and UI.updateList then updateList() end
  end
  ui.sAlly.OnClick = function() go("ally") end
  ui.sEnemy.OnClick = function() go("enemy") end
  ui.sIndep.OnClick = function() go("indep") end

  f.OnClose = function()
    CN.form, CN.ui = nil, nil
    return caFree
  end

  ui.reload()
  ui.sel = 0
  ui.refreshCats()
  status("Build a character, press Save to keep it in custom_npc.json, or summon it straight away.")
  pcall(function() f.show() end)
  pcall(function() f.Visible = true end)
end

UI.cnAlly.OnClick  = function() CN.summonSaved("ally") end
UI.cnEnemy.OnClick = function() CN.summonSaved("enemy") end
UI.cnIndep.OnClick = function() CN.summonSaved("indep") end
UI.cnBuilder.OnClick = function() CN.openBuilder() end
UI.cnSearch.OnChange = function() CN.refreshMain() end
UI.cnDelete.OnClick = function()
  local name = (CN.shownNames or CN.names)[(UI.cnCombo.ItemIndex or -1) + 1]
  if not name then setStatus("No saved custom NPC selected.", "bad") return end
  CN.removeBuild(name)
  local ok, res = CN.saveBuilds()
  CN.refreshMain()
  if CN.ui and CN.ui.refreshSaved then pcall(CN.ui.refreshSaved) end
  setStatus(ok and ("Deleted saved custom NPC '" .. name .. "'.") or ("Removed in memory, but " .. CN.FILES.builds .. " could not be written: " .. tostring(res)), ok and "good" or "bad")
end

------------------------------------------------------------------ timer + start
local timer = createTimer(nil, false)
timer.Interval = 100
timer.OnTimer = function()
  S.tick = S.tick + 1
  if S.tick % 5 == 0 then pcall(installSafeGetPtr); pcall(UI.refreshChip) end
  local ok, err = pcall(function()
    if S.spawning then step() end
    if #S.summons > 0 then monitor(); applyTeams() end
    if S.tick < S.lureUntil and S.tick % 5 == 0 then lureStep() end
  end)
  if not ok and not S.errShown then
    S.errShown = true
    setStatus("Internal error: " .. tostring(err), "bad")
    print("[Summoner] " .. tostring(err))
  end
  if (S.spawning or #S.summons > 0) and S.tick % 10 == 0 then pcall(UI.updateList) end
end
timer.Enabled = true

form.OnClose = function()
  timer.Enabled = false
  pcall(function() timer.destroy() end)
  pcall(function() if CN.form then CN.form.close() end end)
  pcall(CN.restoreAll)
  pcall(function()
    if S.origGp3 and rawget(_G, "GetPtr_3") == S.safeGp3 then _G.GetPtr_3 = S.origGp3 end
  end)
  SUMMONER_UI = nil
  return caFree
end
SUMMONER_UI = { close = function() pcall(function() form.close() end) end }

pcall(installSafeGetPtr)
buildCatalog()
reloadNpc(true)
pcall(function() CN.loadAll(); CN.refreshMain() end)
if #S.catalog > 0 and #S.shown == 0 then refreshCombo() end
showTab(1)
relayout()
updateList()
pcall(UI.refreshChip)
setStatus("Pick a character and press SUMMON ALLY / ENEMY / INDEPENDENT. Be in the game world with the table's [ Enable ] ticked.")
