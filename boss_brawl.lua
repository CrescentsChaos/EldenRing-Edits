--[[
  Boss Brawl v6 for Elden Ring  (built against eldenring_all-in-one_Hexinton-v8_0_4_1.CT, game 1.17.1)

  HOW TO USE
    1. Play OFFLINE (EAC off). Never do this online.
    2. Open the Hexinton table, attach to eldenring.exe, load into the game world.
    3. Table > Show Cheat Table Lua Script, paste this file, Execute.
    4. The script loads npc.json (see below). Pick fighters in "Quick add" or type them in the list.
    5. Press "Spawn". Fighters are registered as they appear, teamed when the fight starts, and (by default)
       the fight starts on its own when the last one has spawned.

  npc.json  (the fighter database - add as many as you like, then press Reload)
    {
      "Death Knight":   ["50700000", "50700081"],      <- [NpcParamID, NpcThinkParamID]
      "Dancing Lion":   ["52100000", "52100088"]
    }
    * The chr model is NEVER worked out from the NPC id. Every row must give it as the third entry:
          "Death Knight": ["50700000", "50700081", "c5070"]      <- [NpcParamID, NpcThinkParamID, chr]
      Rows without a chr still load and spawn: the ParamID is the NPC id, and the chr is taken from the
      table's enemy dictionary ("Enemy to Spawn" list), or else from the ParamID's model number.
    * npc.json can be a dictionary { "Name": [...] } or a list [ {"name": "Name", "param": ...}, ["Name", param, think, chr] ].
    * Object form also works:  {"param": 50700000, "think": 50700081, "chr": "c5070"}
    * The script looks for npc.json in: the path box, NPC_JSON_PATH below, the last path you used,
      the Cheat Engine folder, the current folder, and Desktop / Documents / Downloads.
      If it isn't found, press "Browse..." once; the path is remembered.

  9-digit NPC ids (humanoid summons such as 523090010) are spawned as c0000 with the table's
  9-digit preset (EnemyType 1, CharaInitId, +0x180 = 5). Optional json fields for them:
      "Some NPC": { "param": 523090010, "init": 23090, "entity": 31000701, "talk": 309003100 }
  chr defaults to c0000, init defaults to digits 2-6 of the id, entity / talk default to 0.

  Fighter list (the big text box), one fighter per line:
      Death Knight               a name from npc.json (case-insensitive, a unique part of a name is enough)
      A: Dancing Lion            "A:" / "B:" picks the side (unprefixed lines go to whichever side is smaller)
      B: Death Knight 2 x3       "x3" spawns three copies
      47600000                   a raw NpcParamID; its chr comes from the npc.json entry with that param (never derived)
      47600000=47600010          same, with its own NpcThinkParamID
      c4760:47600000             not in npc.json? type the chr yourself:  chr : NpcParamID  (also =think)
      # anything after a hash is ignored

  "Fighters attack me too" (checked by default)
          ON  - every fighter is set to team 29 (Indiscriminate): hostile to everything, you included.
          OFF - side A gets team 47 (your ally), side B keeps the boss's own team, and the table's
                "Hide From Enemies" is switched on so side B ignores you. Fighters fight each other only.

  Buttons
    Spawn            spawn everything in the list, register + team each fighter as it appears
    Fight!           (re)start: bring sides together, kick-start aggro. If nobody has taken damage after a
                     few seconds the kick-start is repeated automatically (up to 5 times).
    Stop             restore original teams
    Provoke          pull everyone point-blank for a few seconds
    Heal all         refill HP, FP and stamina of every living fighter
    Separate         move the sides apart by "Separate by (m)", cancels any kick-start
    Heal + Separate  both of the above = start a fresh round
    Add locked-on    add the character you are locked on to
    Clear            forget all fighters

  NEW in v5
    Exact rows           Fighters spawn with exactly the NpcParamID / chr you give; nothing is swapped for a
                         "better" variant. "Show rows" lists HP, SpEffects and souls of the rows in the roster.
    Boss HP multiplier   Scales max HP of every fighter after it spawns (1 = unchanged).
    Phase 2 (json only)  A phase 2 exists only if that fighter has one in npc.json (or on the roster line).
                         No built-in table and no "next" field. The phase 2 chr follows its own ParamID (Godfrey 47200000 -> 47210000
                         spawns c4721); give "chr" in the phase2 entry to override.
                           "Messmer": { "param": 51300000, "think": 51300000, "chr": "c5130", "phase2": 51301000 }
                           "phase2": { "param": 51301000, "think": 51301000, "chr": "c5130" }   (chr optional: it follows the phase 2 ParamID, e.g. 47210000 -> c4721)
                           "phase2": false      never chain this boss
                         A roster line can carry one by hand:  Messmer>51301000   (>0 = none).
    Stat multipliers     In npc.json give any fighter its own multipliers (also inside "phase2", which otherwise
                         inherits the boss's):
                           "Godfrey": { "param": 47200000, "chr": "c4720", "hp": 3, "fp": 2, "stamina": 2, "poise": 5 }
                           "Godfrey": { ..., "mult": { "hp": 3, "poise": 5 } }
                         HP uses the same path as *N below (a roster *N wins over the json value). Poise reads the
                         poise module at K.OFF_SUPERARMOR / K.OFF_POISE / K.OFF_MAXPOISE near the top of this file.
    HP per fighter       Add  *3  to a roster line (Malenia *3, A: Messmer *2.5 x2) for that fighter's own HP
                         multiplier, or highlight a fighter and press "Set HP of selected" (live, keeps the
                         current HP percentage). Fighters with their own multiplier ignore the global one.
    Revive               "Revive fallen" respawns every dead fighter (phase 1 form, full HP) where it fell,
                         "Revive selected" does the one highlighted in the list (or heals it if alive),
                         "Auto-revive" does it by itself after N seconds. Works while the fight is running.

  NEW in v6  -  animations and companion entities (fixes bosses stuck in their spawn animation)
    Why it happens      A phase 2 chr spawned by the table's spawner starts in its spawn / intro state. In the real game
                        a script (EMEVD / the cutscene) pushes it out of that state; a debug spawn has no such script, so
                        it stands there. Some bosses (Messmer c5310 phase 2) also need a SECOND chr next to them (his
                        serpent, c5410) which the game spawns separately.
    "anim"              Animation ids to force on a fighter that looks stuck (written to the table's "Animation Override"
                        = ChrModules +0x58 -> +0x18; the id that is playing is read from ChrModules +0x18 -> +0x40,
                        the table's "Current Animation"). Ids are tried in order, one per stuck detection.
                          "anim": [20010, 20011]                         plain list
                          "anim": { "stuck": [30000], "play": [20010, 20011], "delay": 2 }
                        stuck  = animation ids that mean "stuck". Only when the current animation is one of them is
                                 the next id of "play" forced. Leave it out and the script treats a fighter that has
                                 not changed animation AND not moved for 2.5 s as stuck.
                        play   = ids to force, in order (also accepts "a000_020010"-style strings).
                        delay  = seconds after the fighter appears before the first forced animation (default 2).
                        "anim" works on a boss, on its "phase2" entry and on every companion.
    "with"              Companion entities spawned together with a fighter (an array of normal npc.json entries, each
                        with its own param / think / chr / anim / hp ...). Put it on the boss for phase 1 or inside
                        "phase2" for phase 2. Companions join the same side, spawn next to the boss and are respawned
                        whenever the boss respawns (phase 2, revive) unless they are still alive.
                          "Messmer": { "param": 53100000, "think": 53100000, "chr": "c5310",
                            "phase2": { "param": 53101000, "think": 53101000, "chr": "c5310",
                              "anim": { "stuck": [], "play": [] },
                              "with": [ { "name": "Messmer's Serpent", "param": 54100000, "think": 54100000,
                                          "chr": "c5410", "anim": { "stuck": [], "play": [] } } ] } }
    Collecting ids      The fighter list has an "Anim" column with the live animation id. "Anim log" lists every
                        animation id each fighter went through after it appeared (id@seconds), the first one is
                        normally the spawn animation (= the "stuck" id). "Add locked-on" fighters are logged too.
    Testing ids         Click a fighter, type an id in "Anim ID", press "Play on selected". Whatever frees the boss goes
                        into "play" in npc.json. "Release anim" puts the override back to -1.

  Drives the table's own records (Targeted Enemy, Character Spawner, Spawn Debug Character).
  c2070 (Three Fingers) is skipped; the table says it crashes the game.
]]

------------------------------------------------------------------ config
local K = {}   -- all settings live in one table (Lua allows only 200 local variables per chunk)
K.OFF_SPAWN_STRUCT = 0x1E648
K.PLAYER_PTR_OFFSET = 0x10EF8
K.OFF_TEAM = 0x6C
K.OFF_MODULES = 0x190
K.OFF_HP, K.OFF_MAXHP = 0x138, 0x13C
K.OFF_FP, K.OFF_MAXFP = 0x148, 0x14C
K.OFF_SP, K.OFF_MAXSP = 0x154, 0x158
K.OFF_SUPERARMOR = 0x40                 -- ChrModules slot of the poise ("super armor") module
K.OFF_POISE, K.OFF_MAXPOISE = 0x10, 0x14  -- floats inside that module
K.MAX_TEAM_VALUE = 63
K.chrStr = function(n) return string.format("c%04d", n) end          -- 0 -> c0000, 4720 -> c4720
K.IS_NINE = function(param) return param and param >= 100000000 end   -- 9-digit NPC ids (humanoid summons, c0000)

K.TEAM_ALLY_SIDE = 47
K.TEAM_INDISCRIMINATE = 29

K.NPC_JSON_PATH = ""      -- optional: full path to npc.json, e.g. [[C:\Users\you\Documents\npc.json]]

K.ARENA_DISTANCE = 45  -- spawn this far from you (metres)
K.SIDE_GAP = 6   -- gap between side A and B when a fight starts
K.SEPARATE_DISTANCE = 30  -- default for the Separate button
K.SPAWN_SPREAD = 8   -- spacing between fighters of the same side
K.LURE_GAP = 3   -- point-blank gap used while kick-starting the aggro
K.LURE_TICKS = 50  -- x100 ms each kick-start lasts
K.SETTLE_SECONDS = 3   -- after the last spawn, wait this long before auto-starting the fight
K.REKICK_TICKS = 60  -- x100 ms without any damage before the kick-start is repeated
K.MAX_KICKS = 5   -- how many kick-starts are tried before giving up
K.REC_HIDE_FROM_ENEMIES = 1337256996  -- table record "Hide From Enemies"
K.SPAWN_WAIT_TICKS = 80  -- x100 ms to wait for one spawn to appear
K.MAX_COPIES = 6   -- cap for "x3"-style copies on one line

K.REC_TARGETED_ENEMY = 601372
K.REC_SPAWNER_OUTER = 1987705401
K.REC_SPAWNER_INNER = 1987705402
K.REC_SPAWN_TRIGGER = 1987705439
K.REC_ENEMY_DROPDOWN = 1337320104   -- table's "Enemy to Spawn" list (c2120:Melania ...)

K.BLOCKED = { [2070] = true }       -- chr numbers that crash the game

-- Phase 2 and chr ids are never worked out by the script: a phase 2 exists only if npc.json
-- (or a roster line with  >id ) gives one, and every chr model comes from npc.json / the roster line.
K.DEATH_CONFIRM_TICKS = 5   -- x100 ms a fighter must stay at 0 HP before it counts as dead
K.PULSE_TICKS = 30      -- x100 ms a respawned fighter is placed next to an opponent and made hostile
K.WATCH_TICKS = 600     -- x100 ms a respawned fighter (phase 2 / revive) is watched for standing still
K.IDLE_TICKS = 40       -- x100 ms without moving before it is pulled to an opponent and made hostile again
K.HPFIX_TICKS = 30      -- x100 ms the HP multiplier is re-asserted after a spawn (the game may reset it)
K.OFF_HANDLE = 0x08    -- ChrIns handle: tells a new character from an old one at the same address

-- v6: animations (offsets copied from the table's own "Current Animation" / "Animation Override" records)
K.OFF_ANIM_CUR = { 0x18, 0x40 }   -- [ChrModules + 0x18] + 0x40
K.OFF_ANIM_OVR = { 0x58, 0x18 }   -- [ChrModules + 0x58] + 0x18   (-1 = no override)
K.ANIM_DELAY = 2          -- s after a fighter appears before the first forced animation
K.ANIM_STUCK_TICKS = 25   -- x100 ms the animation must stay unchanged (and the fighter not move) to count as stuck
K.ANIM_WATCH_TICKS = 300  -- x100 ms after it appears a fighter is watched for a stuck spawn animation
K.ANIM_PLAY_TICKS = 40    -- x100 ms a forced animation may run before the override is released
K.ANIM_LOG_TICKS = 900    -- x100 ms an animation log keeps recording after the fighter appeared
K.ANIM_LOG_MAX = 120      -- entries per fighter
K.COMPANION_SPACING = 4   -- metres between a boss and each companion when they spawn

local AN = {}             -- every v6 helper and control lives here (Lua allows only 200 local variables per chunk)

------------------------------------------------------------------ game helpers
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

local function savedPath()
  local ok, v = pcall(function() return getSettings("BossBrawl").Value["npcjson"] end)
  if ok and type(v) == "string" and v ~= "" then return v end
  return nil
end

local function savePath(p)
  pcall(function() getSettings("BossBrawl").Value["npcjson"] = p end)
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

-- roster text -> entries ----------------------------------------------------
-- raw roster token:
--   47600000  or  47600000=47600010     NpcParamID [= NpcThinkParamID]; its chr is looked up in npc.json (never derived)
--   c4760:47600000[=47600010]           chr model typed by hand : NpcParamID [= NpcThinkParamID]
local function idEntry(tok)
  local c, a, b = tok:lower():match("^c(%d+):(%d+)=?(%d*)$")
  if c then
    local chrNum, npc = tonumber(c), tonumber(a)
    return { name = K.chrStr(chrNum), param = npc, think = (b ~= "" and tonumber(b)) or npc, chrNum = chrNum }
  end
  a, b = tok:match("^(%d+)=?(%d*)$")
  if a then
    local npc = tonumber(a)
    for _, e in ipairs(npcDb) do
      if e.param == npc then          -- same row as in npc.json: use that entry's chr, name and phase 2
        local r = {}
        for k, v in pairs(e) do r[k] = v end
        if b ~= "" then r.think = tonumber(b) end
        return r
      end
    end
    if K.IS_NINE(npc) then                -- 9-digit summon not listed in npc.json: spawned as c0000
      return { name = "NPC " .. a, param = npc, think = (b ~= "" and tonumber(b)) or npc, chrNum = 0 }
    end
    return nil, "NPC id " .. a .. " is not in npc.json (add it with its chr, or type  cXXXX:" .. a .. ")"
  end
  return nil
end

local function findByName(text)
  local key = trim(text):lower()
  if key == "" then return nil end
  local e = npcByLower[key]
  if e then return e end
  local hit, n = nil, 0
  for _, c in ipairs(npcDb) do
    if c.name:lower():find(key, 1, true) then hit = c; n = n + 1 end
  end
  if n == 1 then return hit end
  if n > 1 then return nil, "'" .. text .. "' matches several names, be more specific" end
  return nil
end

local function resolveLine(line)
  local e, idErr = idEntry(line)
  if e then return { e } end
  if idErr then return nil, idErr end
  local byName, err = findByName(line)
  if byName then return { byName } end
  if err then return nil, err end
  local out = {}                                   -- several ids on one line
  for tok in line:gmatch("[^%s,;]+") do
    local t, terr = idEntry(tok)
    if not t then return nil, terr or ("unknown fighter '" .. line .. "'") end
    out[#out + 1] = t
  end
  if #out > 0 then return out end
  return nil, "unknown fighter '" .. line .. "'"
end

-- The table's own enemy dictionary ("Enemy to Spawn" list: c2120:Melania ...). A row with no chr in npc.json
-- is spawned with its ParamID as the NPC id, and its chr is taken from this dictionary when it has a matching entry.
local dictChrs
local function dictChr(param)
  if not dictChrs then
    dictChrs = {}
    pcall(function()
      local r = rec(K.REC_ENEMY_DROPDOWN)
      local lines = r and r.DropDownList and r.DropDownList.Text or ""
      for line in lines:gmatch("[^\r\n]+") do
        local d = line:match("^%s*[cC]?(%d+)%s*[:=%-]") or line:match("^%s*[cC]?(%d+)%s*$")
        if d and d ~= "0" then dictChrs[tonumber(d)] = true end
      end
    end)
  end
  local c = param // 10000
  if dictChrs[c] then return c, true end
  return c, false      -- not in the dictionary: still spawn it with the ParamID as the NPC id (see parseRoster)
end

local function parseRoster(text, opts)
  opts = opts or {}
  local list, bad = {}, {}
  for rawLine in (text .. "\n"):gmatch("(.-)\r?\n") do
    local line = trim((rawLine:gsub("#.*$", "")))
    if line ~= "" then
      local side
      local sp, rest = line:match("^([abAB])%s*:%s*(.+)$")
      if sp then side = (sp:lower() == "a") and 0 or 1; line = trim(rest) end

      local count = 1
      local base, n = line:match("^(.-)%s+[xX]%s*(%d+)$")
      if not base then base, n = line:match("^([cC]?%d+=?%d*)[xX](%d+)$") end
      if base then
        line = trim(base)
        count = math.max(1, math.min(tonumber(n) or 1, K.MAX_COPIES))
      end

      local hpMult
      local hb, hm = line:match("^(.-)%s*%*%s*(%d*%.?%d+)$")      -- "Malenia *3" = three times the HP
      if hb and hb ~= "" and tonumber(hm) and tonumber(hm) > 0 then line = trim(hb); hpMult = tonumber(hm) end

      local line2                                       -- "52200000>52201000": explicit phase 2 row
      local pa, pb = line:match("^(.-)%s*>%s*(%d+)$")
      if pa and pa ~= "" then
        line = trim(pa)
        line2 = (tonumber(pb) == 0) and { none = true } or { param = tonumber(pb) }   -- ">0" = no phase 2 for this line
      end

      local ents, err = resolveLine(line)
      if not ents then
        bad[#bad + 1] = err or line
      else
        for _, e0 in ipairs(ents) do
          local e = e0
          if not e.chrNum then                      -- no chr in npc.json: ask the table's dictionary
            e = {}
            for k, v in pairs(e0) do e[k] = v end
            if K.IS_NINE(e0.param) then e.chrNum = 0     -- 9-digit summon: c0000
            else e.chrNum = dictChr(e0.param) end        -- dictionary hit, or the model number of the ParamID
          end
          if K.BLOCKED[e.chrNum] then
            bad[#bad + 1] = e.name .. " (crashes the game, skipped)"
          else
            local p2 = line2 or e.phase2          -- phase 2 only from npc.json or from  id>id  on the line
            for _ = 1, count do
              list[#list + 1] = { id = K.chrStr(e.chrNum), chrNum = e.chrNum, param = e.param, baseParam = e.param,
                                  init = e.init, entity = e.entity, talk = e.talk,
                                  think = e.think, name = e.name, side = side,
                                  phase2 = p2, hpMult = hpMult or (e.mult and e.mult.hp), mult = e.mult,
                                  anim = e.anim, with = e.with }
            end
          end
        end
      end
    end
  end

  -- unprefixed lines go to whichever side has fewer fighters (ties -> A)
  local cnt = { [0] = 0, [1] = 0 }
  for _, j in ipairs(list) do if j.side then cnt[j.side] = cnt[j.side] + 1 end end
  for _, j in ipairs(list) do
    if not j.side then
      j.side = (cnt[0] <= cnt[1]) and 0 or 1
      cnt[j.side] = cnt[j.side] + 1
    end
  end
  return list, bad
end

------------------------------------------------------------------ state
local fighters  = {}      -- { chr=, orig=, side=0/1, id="c5070", name="Death Knight" }
local jobs      = {}
local current   = nil
local spawning  = false
local running   = false  -- a fight was started (gathered + kick-started)
local holdTeams = false  -- teams are being asserted on registered fighters
local tick      = 0
local lureTicks = 0
local engaged   = false  -- someone has taken damage since the fight started
local kicks, lastKick, gaveUp, fightTick = 0, 0, false, 0
local autoStartAt = nil  -- tick at which the auto-start fires (settle delay after the last spawn)
local hideByUs  = false  -- we switched on Hide From Enemies
local claimed   = {}     -- chr address -> handle of every character we ever registered
local lastBatchRevive = false   -- the queue that is running only holds respawns (no auto-start afterwards)

local setStatus, updateList, relayout   -- defined below

------------------------------------------------------------------ UI: form + measuring
local COL_TITLE_BG = 0x2A1F1A    -- BGR
local COL_GOOD, COL_BAD, COL_INFO, COL_DIM = 0x2E7D32, 0x1C1CC0, 0x404040, 0x707070
local PAD, GAP = 14, 8
local BTN_H = 30
local LIST_MIN = 150

local form = createForm(true)
form.Caption = "Boss Brawl - Elden Ring"
form.ClientWidth, form.ClientHeight = 840, 880
form.Position = "poScreenCenter"
try(function() form.BorderStyle = "bsSizeable" end)
try(function() form.DoubleBuffered = true end)
try(function() form.Constraints.MinWidth = 600; form.Constraints.MinHeight = 320 end)
try(function() form.Font.Size = 9 end)
try(function() form.Canvas.Font.Size = form.Font.Size; form.Canvas.Font.Name = form.Font.Name end)

-- text measuring keeps the layout correct at any DPI / font size, so nothing gets cut off
local function tw(s)
  local ok, w = pcall(function() return form.Canvas.getTextWidth(s) end)
  if ok and type(w) == "number" and w > 0 then return w end
  return #s * 8
end

local function textH()
  local ok, h = pcall(function() return form.Canvas.getTextHeight("Ag") end)
  if ok and type(h) == "number" and h > 0 then return h + 2 end
  return 17
end

local function wrapHeight(text, w)
  local lines = 0
  local usable = math.max(60, (w - 6) * 0.92)
  for para in ((text or "") .. "\n"):gmatch("(.-)\n") do
    lines = lines + math.max(1, math.ceil(tw(para) / usable))
  end
  return lines * textH() + 2
end

local function btnW(text, bold) return math.floor(tw(text) * (bold and 1.15 or 1) + 34) end

local function mkLabel(parent, text, wrap)
  local l = createLabel(parent)
  l.Caption = text
  if wrap then
    try(function() l.WordWrap = true end)
    try(function() l.AutoSize = false end)
  end
  return l
end

local function mkButton(parent, text, bold)
  local b = createButton(parent)
  b.Caption = text
  b.Height = BTN_H
  if bold then try(function() b.Font.Style = "[fsBold]" end) end
  return b
end

local function mkPanel(parent)
  local p = createPanel(parent)
  p.Caption = ""
  try(function() p.BevelOuter = "bvNone" end)
  return p
end

-- sections are stacked panels whose controls are flowed into rows and wrapped at the window width
local sections = {}

local function newSection(titleText)
  local s = { items = {} }
  s.panel = mkPanel(form)
  s.header = createLabel(s.panel)
  s.header.Caption = titleText
  try(function() s.header.Font.Style = "[fsBold]" end)
  try(function() s.header.Font.Size = 10 end)
  s.line = mkPanel(s.panel)
  try(function() s.line.Color = 0xB8B8B8 end)
  s.line.Height = 1
  sections[#sections + 1] = s
  return s
end

-- item fields: c=control, l=label shown before it, w=width, h=height, br=start a new row,
--              fill=take the free space of the row, wrap=full-width wrapping label, solo=own row
local function put(s, it)
  s.items[#s.items + 1] = it
  return it.c
end

-- everything above the fighter list lives in a scroll box, so the window can be made as short as you like
local okScroll, scroll = pcall(createScrollBox, form)
if not okScroll or not scroll then scroll = createPanel(form); pcall(function() scroll.BevelOuter = "bvNone" end) end
try(function() scroll.BorderStyle = "bsNone" end)
try(function() scroll.AutoScroll = false end)      -- the range is set by hand in relayout
try(function() scroll.HorzScrollBar.Visible = false end)
try(function() scroll.VertScrollBar.Tracking = true end)

-- title strip
local title = mkPanel(form)
try(function() title.Color = COL_TITLE_BG end)
local tl = createLabel(title)
tl.Caption = "BOSS BRAWL"
try(function() tl.Font.Size = 15 end)
try(function() tl.Font.Style = "[fsBold]" end)
try(function() tl.Font.Color = 0xFFFFFF end)
local ts = mkLabel(title, "Spawn bosses by NPC ID or name and make them fight each other  -  offline play only", true)
try(function() ts.Font.Color = 0xC8C8C8 end)

------------------------------------------------------------------ UI: section 1 - fighters
local S1 = newSection("1.  Fighters")

local pathLbl   = mkLabel(S1.panel, "NPC file:")
local pathBox   = createEdit(S1.panel)
local browseBtn = mkButton(S1.panel, "Browse...")
local reloadBtn = mkButton(S1.panel, "Reload")
put(S1, { l = pathLbl, c = pathBox, fill = true, w = 220 })
put(S1, { c = browseBtn, w = btnW("Browse...") })
put(S1, { c = reloadBtn, w = btnW("Reload") })

local loadLbl = mkLabel(S1.panel, "", true)
put(S1, { c = loadLbl, wrap = true })

local searchLbl = mkLabel(S1.panel, "Search:")
local searchBox = createEdit(S1.panel)
put(S1, { l = searchLbl, c = searchBox, w = 170 })
local quickLbl = mkLabel(S1.panel, "Quick add:")
local quick    = createComboBox(S1.panel)
try(function() quick.Style = "csDropDownList" end)
local addA = mkButton(S1.panel, "Add to side A")
local addB = mkButton(S1.panel, "Add to side B")
put(S1, { l = quickLbl, c = quick, fill = true, w = 260 })
put(S1, { c = addA, w = btnW("Add to side A") })
put(S1, { c = addB, w = btnW("Add to side B") })

local idBox = createMemo(S1.panel)
try(function() idBox.ScrollBars = "ssVertical" end)
idBox.Lines.Text = "A: Death Knight\nB: Dancing Lion"
put(S1, { c = idBox, fill = true, w = 300, h = 86, solo = true })

local hint1 = mkLabel(S1.panel,
  "One fighter per line: a name from the NPC file, or an NPC ID (50700000, 50700000=50700081, c5070). " ..
  "Start a line with A: or B: to pick a side, otherwise sides are balanced automatically. " ..
  "End a line with x3 to spawn copies. Put @ before an NpcParam ID (@47600050) to pin that exact row.", true)
try(function() hint1.Font.Color = COL_DIM end)
put(S1, { c = hint1, wrap = true })


------------------------------------------------------------------ UI: section 2 - setup
local S2 = newSection("2.  Battle setup")

local function numField(label, default, w)
  local l = mkLabel(S2.panel, label)
  local e = createEdit(S2.panel)
  e.Text = tostring(default)
  put(S2, { l = l, c = e, w = w or 58 })
  return e
end
local distBox  = numField("Spawn distance from you (m):", K.ARENA_DISTANCE)
local gapBox   = numField("Start gap between sides (m):", K.SIDE_GAP)
local sepBox   = numField("Separate by (m):", K.SEPARATE_DISTANCE)
local settleBox = numField("Wait before auto-start (s):", K.SETTLE_SECONDS, 40)
local teamABox = numField("Side A team (47 = your ally):", K.TEAM_ALLY_SIDE, 50)
local teamBBox = numField("Side B team (blank = boss's own):", "", 50)
local hpMultBox = numField("Boss HP multiplier (x):", 1, 50)
local reviveDelayBox = numField("Auto-revive after (s):", 5, 40)
local selHpBox = numField("Selected fighter HP multiplier (x):", 2, 50)

local function checkbox(text, checked)
  local c = createCheckBox(S2.panel)
  c.Caption = text
  c.Checked = checked
  put(S2, { c = c, w = tw(text) + 34 })
  return c
end
local attackBox = checkbox("Fighters attack me too  (checked: everyone hostile to everyone, team 29.  Unchecked: A = my ally, B ignores me)", true)
local ignoreBox = checkbox("Fighters ignore me  (switches on the table's Hide From Enemies while a fight runs)", false)
local thinkChk  = checkbox("Use the think IDs from npc.json  (unchecked = think ID equals the NPC ID, like v1)", false)
local autoBox   = checkbox("Auto-start the fight once everyone has spawned", true)
local gatherBox = checkbox("Bring the sides together when the fight starts", false)
local kickBox   = checkbox("Kick-start aggro (point-blank + brief hostile pulse)", true)
local phaseBox  = checkbox("Spawn the phase 2 from npc.json when a boss falls  (only fighters that have a phase2 entry)", true)
local autoReviveBox = checkbox("Auto-revive fallen fighters  (respawns the phase 1 form where it fell)", false)
local instantBox = checkbox("Instant kill  (every fighter is held at 1 HP, so any hit kills it)", false)

------------------------------------------------------------------ UI: section 3 - actions
local S3 = newSection("3.  Actions")
local function actionBtn(text, bold)
  local b = mkButton(S3.panel, text, bold)
  put(S3, { c = b, w = btnW(text, bold) })
  return b
end
local btnSpawn    = actionBtn("Spawn")
local btnFight    = actionBtn("Fight!", true)
local btnStop     = actionBtn("Stop")
local btnProvoke  = actionBtn("Provoke")
local btnHeal     = actionBtn("Heal all")
local btnSeparate = actionBtn("Separate")
local btnReset    = actionBtn("Heal + Separate")
local btnRevive   = actionBtn("Revive fallen")
local btnReviveSel = actionBtn("Revive selected")
local btnVariants = actionBtn("Show rows")
local btnHpSel    = actionBtn("Set HP of selected")
local btnKillAll  = actionBtn("Kill all")
local btnKillSel  = actionBtn("Kill selected")
local btnLocked   = actionBtn("Add locked-on")
local btnClear    = actionBtn("Clear")
do                                               -- v6: animation tools
  local l = mkLabel(S3.panel, "Anim ID:")
  AN.animBox = createEdit(S3.panel)
  put(S3, { l = l, c = AN.animBox, w = 80 })
  AN.btnPlay = actionBtn("Play on selected")
  AN.btnRelease = actionBtn("Release anim")
  AN.btnLog = actionBtn("Anim log")
end

------------------------------------------------------------------ UI: section 4 - fighter table
local S4 = newSection("4.  Fighters in the arena")
S4.isList = true

local lv = createListView(S4.panel)
try(function() lv.ViewStyle = "vsReport" end)
try(function() lv.RowSelect = true end)
try(function() lv.GridLines = true end)
try(function() lv.ReadOnly = true end)
try(function() lv.HideSelection = false end)     -- keep the highlight while a button has the focus
try(function() lv.MultiSelect = false end)
local selIdx = -1                                -- 0-based row the user clicked last
local function getSel()
  local idx
  pcall(function() idx = lv.ItemIndex end)
  if type(idx) == "number" and idx >= 0 then selIdx = idx; return idx end
  pcall(function() local it = lv.Selected; if it then idx = it.Index end end)
  if type(idx) == "number" and idx >= 0 then selIdx = idx; return idx end
  return selIdx          -- the list is rebuilt every second, which can drop the live selection
end
pcall(function()
  lv.OnSelectItem = function(sender, item, selected)
    if selected and item then pcall(function() selIdx = item.Index end) end
  end
end)
pcall(function() lv.OnClick = function() getSel() end end)
local cols = {}
local COL_FRAC = { 0.04, 0.25, 0.05, 0.15, 0.12, 0.05, 0.13, 0.10, 0.11 }
for _, caption in ipairs({ "#", "Fighter", "Side", "HP", "Team (now / orig)", "AI", "State", "Anim", "AI target" }) do
  try(function() local c = lv.Columns.add(); c.Caption = caption; c.Width = 80; cols[#cols + 1] = c end)
end

-- move the title and sections 1-3 into the scroll box (section 4, the list, stays on the form)
pcall(function() title.Parent = scroll end)
for _, sec in ipairs(sections) do
  if not sec.isList then pcall(function() sec.panel.Parent = scroll end) end
end

-- status bar
local bar = mkPanel(form)
try(function() bar.Color = 0xEFEFEF end)
local statusLbl = mkLabel(bar, "", true)
local phaseLbl  = createLabel(bar)
try(function() phaseLbl.Font.Color = COL_DIM end)

------------------------------------------------------------------ UI: layout engine
local inLayout = false

local function layoutSection(s, W)
  local innerW = W - 2 * PAD
  local hdrH = s.header.Height
  s.header.Left, s.header.Top = PAD, 8
  s.line.Left, s.line.Top, s.line.Width, s.line.Height = PAD, 8 + hdrH + 4, innerW, 1
  local y0 = 8 + hdrH + 4 + 1 + 8
  local y = y0

  -- pack items into rows
  local rows, cur = {}, nil
  for _, it in ipairs(s.items) do
    local lw = it.l and (tw(it.l.Caption) + 8) or 0
    local w = it.wrap and innerW or (it.w or 100)
    local total = lw + w
    local newRow = (cur == nil) or it.br or it.wrap or it.solo or cur.closed
    if not newRow and cur.nat + GAP + total > innerW then newRow = true end
    if newRow then cur = { items = {}, nat = 0 }; rows[#rows + 1] = cur end
    cur.nat = cur.nat + (#cur.items > 0 and GAP or 0) + total
    cur.items[#cur.items + 1] = it
    cur.closed = (it.wrap or it.solo) and true or false
    it.lw, it.base = lw, w
  end

  -- place rows
  for _, row in ipairs(rows) do
    local rowH, nFill = 0, 0
    for _, it in ipairs(row.items) do
      local h = it.h or (it.wrap and wrapHeight(it.c.Caption, innerW)) or it.c.Height
      it.hh = h
      if h > rowH then rowH = h end
      if it.fill then nFill = nFill + 1 end
    end
    local extra = math.max(0, innerW - row.nat)
    local x = PAD
    for _, it in ipairs(row.items) do
      local w = it.base
      if it.fill and nFill > 0 then w = w + math.floor(extra / nFill) end
      if it.l then
        it.l.Left = x
        it.l.Top = y + math.floor((rowH - it.l.Height) / 2)
        x = x + it.lw
      end
      it.c.Left = x
      it.c.Top = y + math.floor((rowH - it.hh) / 2)
      it.c.Width = w
      it.c.Height = it.hh
      x = x + w + GAP
    end
    y = y + rowH + GAP
  end
  return y - GAP + PAD, y0
end

function relayout()
  if inLayout then return end
  inLayout = true
  local ok, err = xpcall(function()
    local FW, FH = form.ClientWidth, form.ClientHeight
    local SBW = 20                                   -- room kept for the scroll bar when it shows

    local savedPos = 0
    pcall(function() savedPos = scroll.VertScrollBar.Position; scroll.VertScrollBar.Position = 0 end)

    -- lays out the title and sections 1-3 for a given width; returns their total height
    local function layoutTop(W)
      local tlH = tl.Height
      local subH = wrapHeight(ts.Caption, W - 2 * PAD)
      tl.Left, tl.Top = PAD, 8
      ts.Left, ts.Top, ts.Width, ts.Height = PAD + 2, 8 + tlH + 2, W - 2 * PAD, subH
      title.Left, title.Top, title.Width, title.Height = 0, 0, W, 8 + tlH + 2 + subH + 10
      local y = title.Height
      for _, s in ipairs(sections) do
        if not s.isList then
          local h = layoutSection(s, W)
          s.panel.Left, s.panel.Top, s.panel.Width, s.panel.Height = 0, y, W, h
          y = y + h
        end
      end
      return y
    end

    -- status bar size
    local msgH = wrapHeight(statusLbl.Caption, FW - 2 * PAD)
    local phH = textH()
    local statusH = 6 + msgH + 2 + phH + 8

    local listSec
    for _, s in ipairs(sections) do if s.isList then listSec = s end end
    local _, listHdr = layoutSection(listSec, FW)

    local avail = FH - statusH
    local minList = listHdr + LIST_MIN + PAD
    local content = layoutTop(FW)
    local topH, needScroll = content, false
    if content + minList > avail then                -- not enough height: the top part scrolls
      content = layoutTop(FW - SBW)
      topH, needScroll = math.max(80, avail - minList), true
    end
    scroll.Left, scroll.Top, scroll.Width, scroll.Height = 0, 0, FW, topH
    pcall(function()
      local vb = scroll.VertScrollBar
      vb.Visible = needScroll
      vb.Range = needScroll and content or 0         -- the full height of the title + sections 1-3
      vb.Page = topH
      vb.Position = needScroll and math.max(0, math.min(savedPos, content - topH)) or 0
    end)

    local listH = math.max(60, avail - topH)
    listSec.panel.Left, listSec.panel.Top, listSec.panel.Width, listSec.panel.Height = 0, topH, FW, listH
    lv.Left, lv.Top, lv.Width, lv.Height = PAD, listHdr, FW - 2 * PAD, math.max(20, listH - listHdr - PAD)

    local usable = lv.Width - 28
    for i, c in ipairs(cols) do try(function() c.Width = math.floor(usable * COL_FRAC[i]) end) end

    bar.Left, bar.Top, bar.Width, bar.Height = 0, FH - statusH, FW, statusH
    statusLbl.Left, statusLbl.Top, statusLbl.Width, statusLbl.Height = PAD, 6, FW - 2 * PAD, msgH
    phaseLbl.Left, phaseLbl.Top = PAD, 6 + msgH + 2
  end, function(e) return debug.traceback(tostring(e), 2) end)
  inLayout = false
  if not ok then print("Boss Brawl layout error: " .. tostring(err)) end
end

form.OnResize = function() relayout() end

------------------------------------------------------------------ logic: status + list
setStatus = function(msg, kind)
  if msg then
    statusLbl.Caption = msg
    try(function()
      statusLbl.Font.Color = (kind == "bad" and COL_BAD) or (kind == "good" and COL_GOOD) or COL_INFO
    end)
    relayout()
  end
  local phase = "Idle"
  if spawning then phase = string.format("Spawning...  (%d queued)", #jobs)
  elseif running then phase = "Fight running"
  elseif #fighters > 0 then phase = "Fighters ready" end
  phaseLbl.Caption = string.format("%s   |   %d fighter(s)   |   %s", phase, #fighters,
    attackBox.Checked and "Hostile to everyone (incl. you)" or "Teams (you are safe)")
end

local function aiState(chr)             -- SetEnableAI bit of the character (diagnostic)
  local p = rp(chr + 0x58)
  if not p then return "?" end
  local b = readByteAt(p + 0xE8)
  if not b then return "?" end
  return (b & 0x20) ~= 0 and "on" or "off"
end

local function fighterLabel(f)
  local cj = f.cur or f.job
  local tag = (cj and cj.param) and ("  #" .. tostring(cj.param)) or ""
  if f.name and f.id and f.name ~= f.id then return string.format("%s (%s)%s", f.name, f.id, tag) end
  return (f.name or f.id or "?") .. tag
end

updateList = function()
  local keepSel = getSel()
  try(function() lv.Items.beginUpdate() end)
  lv.Items.clear()
  for i, f in ipairs(fighters) do
    local it = lv.Items.add()
    it.Caption = tostring(i)
    it.SubItems.add(fighterLabel(f))
    it.SubItems.add(f.side == 0 and "A" or "B")
    local h, m = hp(f.chr)
    it.SubItems.add(h and string.format("%d / %d", h, m or 0) or "-")
    it.SubItems.add(string.format("%s / %d", tostring(team(f.chr)), f.orig or 0))
    it.SubItems.add(looksLikeChr(f.chr) and aiState(f.chr) or "-")
    it.SubItems.add(alive(f) and "alive" or (f.pending and "respawning..." or "dead / unloaded"))
    it.SubItems.add(looksLikeChr(f.chr) and tostring(AN.cur(f.chr) or "-") or "-")
    it.SubItems.add((looksLikeChr(f.chr) and alive(f)) and AN.targetText(f) or "-")
  end
  try(function() lv.Items.endUpdate() end)
  if keepSel >= 0 and keepSel < #fighters then      -- put the highlight back after the rebuild
    selIdx = keepSel
    try(function() lv.ItemIndex = keepSel end)
    try(function() lv.Items[keepSel].Selected = true end)
  else
    selIdx = -1
  end
  setStatus()
end

------------------------------------------------------------------ logic: npc.json UI side
local quickList = {}
local function refreshQuick()
  local keep
  local sel = quickList[(quick.ItemIndex or -1) + 1]
  if sel then keep = sel.label end

  quickList = {}
  local filter = trim(searchBox.Text):lower()
  local function add(label, line)
    if filter == "" or label:lower():find(filter, 1, true) then
      quickList[#quickList + 1] = { label = label, line = line }
    end
  end
  for _, e in ipairs(npcDb) do add(string.format("%s  (%d)", e.name, e.param), e.name) end

  quick.Items.clear()
  local idx = 0
  for i, q in ipairs(quickList) do
    quick.Items.add(q.label)
    if keep and q.label == keep then idx = i - 1 end
  end
  if #quickList > 0 then quick.ItemIndex = idx end
end

local function setLoadMsg(msg, kind)
  loadLbl.Caption = msg
  try(function() loadLbl.Font.Color = (kind == "bad" and COL_BAD) or (kind == "good" and COL_GOOD) or COL_INFO end)
  relayout()
end

local function reloadNpc(silent)
  local typed = trim(pathBox.Text)
  local list = (typed ~= "") and { typed } or candidatePaths()
  for _, p in ipairs(list) do
    local f = io.open(p, "rb")
    if f then
      f:close()
      local ok, a, b, nc = loadNpcFile(p)
      if ok then
        if typed ~= p then pathBox.Text = p end
        savePath(p)
        refreshQuick()
        setLoadMsg(string.format("Loaded %d fighter(s) from %s%s", a, p,
          ((b and b > 0) and string.format("   (%d entr%s skipped: bad id or blocked)", b, b == 1 and "y" or "ies") or "") ..
          ((nc and nc > 0) and string.format("   (%d have no chr: taken from the dictionary / ParamID)", nc) or "")), "good")
        return true
      end
      if not silent then setLoadMsg("Could not read " .. p .. ": " .. tostring(a), "bad") end
      return false
    end
  end
  if not silent then
    local where = (typed ~= "") and typed or table.concat(list, "  |  ")
    setLoadMsg("npc.json not found. Press Browse... to pick it. Looked in: " .. where, "bad")
  end
  return false
end

------------------------------------------------------------------ logic: teams, arranging, healing
local function clampTeam(v)
  v = math.floor(v)
  if v < 0 then v = 0 end
  if v > K.MAX_TEAM_VALUE then v = K.MAX_TEAM_VALUE end
  return v
end

local function desiredTeam(f)
  if attackBox.Checked then return K.TEAM_INDISCRIMINATE end                    -- hostile to everyone, you included
  if lureTicks > 0 and kickBox.Checked then return K.TEAM_INDISCRIMINATE end  -- brief "everyone is hostile" pulse
  if (f.pulse or 0) > 0 then return K.TEAM_INDISCRIMINATE end                 -- a freshly respawned fighter picks a fight
  if f.side == 0 then return clampTeam(tonumber(teamABox.Text) or K.TEAM_ALLY_SIDE) end
  local b = tonumber(teamBBox.Text)
  return b and clampTeam(b) or f.orig
end

local function apply()
  for _, f in ipairs(fighters) do
    if alive(f) then
      local want = desiredTeam(f)
      if want and team(f.chr) ~= want then setTeam(f.chr, want) end
    end
  end
end

local function restore()
  for _, f in ipairs(fighters) do
    if looksLikeChr(f.chr) and f.orig then setTeam(f.chr, f.orig) end
  end
end

local function livingCount()
  local n = 0
  for _, f in ipairs(fighters) do if alive(f) then n = n + 1 end end
  return n
end

-- put side A and side B face to face around the average position of the living fighters
local function arrange(gap)
  local cx, cy, cz, n = 0, 0, 0, 0
  for _, f in ipairs(fighters) do
    if alive(f) then
      local x, y, z = getPos(f.chr)
      if x and x == x and y and z then cx, cy, cz, n = cx + x, cy + y, cz + z, n + 1 end
    end
  end
  if n == 0 then return false end
  cx, cy, cz = cx / n, cy / n, cz / n
  local perSide, seen = { [0] = 0, [1] = 0 }, { [0] = 0, [1] = 0 }
  for _, f in ipairs(fighters) do if alive(f) then perSide[f.side] = perSide[f.side] + 1 end end
  for _, f in ipairs(fighters) do
    if alive(f) then
      local idx = seen[f.side]; seen[f.side] = idx + 1
      local x = cx + (f.side == 0 and -gap / 2 or gap / 2)
      local z = cz + (idx - (perSide[f.side] - 1) / 2) * K.SPAWN_SPREAD
      setPos(f.chr, x, cy, z)
    end
  end
  return true
end

local function healAll()
  local healed, down = 0, 0
  for _, f in ipairs(fighters) do
    if alive(f) then
      local d = chrData(f.chr)
      local mh = d and readInteger(d + K.OFF_MAXHP)
      if mh and mh > 0 then
        writeInteger(d + K.OFF_HP, mh)
        f.lastHp = mh
        local mf, ms = readInteger(d + K.OFF_MAXFP), readInteger(d + K.OFF_MAXSP)
        if mf and mf > 0 then writeInteger(d + K.OFF_FP, mf) end
        if ms and ms > 0 then writeInteger(d + K.OFF_SP, ms) end
        healed = healed + 1
      end
    else
      down = down + 1
    end
  end
  return healed, down
end

local function separate()
  local dist = tonumber(sepBox.Text) or K.SEPARATE_DISTANCE
  lureTicks = 0                       -- cancel any point-blank kick-start, or it would pull them back
  return arrange(dist), dist
end

-- "Hide From Enemies" (table record) keeps side B from attacking you when 'attack me' is off
local function syncHide()
  local want = holdTeams and (ignoreBox.Checked or not attackBox.Checked)
  local r = rec(K.REC_HIDE_FROM_ENEMIES)
  if not r then return end
  if want and not r.Active then
    pcall(function() r.Active = true end)
    if r.Active then hideByUs = true end
  elseif not want and hideByUs then
    pcall(function() r.Active = false end)
    hideByUs = false
  end
end

-- true when any fighter lost HP (or died) since the last check
local function checkDamage()
  local dmg = false
  for _, f in ipairs(fighters) do
    if alive(f) then
      local h = hp(f.chr)
      if h then
        if f.lastHp and h < f.lastHp then dmg = true end
        f.lastHp = h
      end
    elseif f.lastHp and f.lastHp > 0 then
      dmg = true; f.lastHp = 0
    end
  end
  return dmg
end

------------------------------------------------------------------ logic: HP scaling, death, phase 2, revive
local function applyHpScale(f, keepRatio)
  local d = chrData(f.chr)
  local mh = d and readInteger(d + K.OFF_MAXHP)
  if not mh or mh <= 0 then return false end
  if not f.baseMaxHp then f.baseMaxHp = mh end                   -- the unscaled max HP of this character
  local m = f.hpMult or tonumber(hpMultBox.Text) or 1             -- own multiplier first, else the global one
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

local function enforceHp(f)             -- the game can recompute max HP right after a spawn; keep ours
  local d = chrData(f.chr)
  if not d then return end
  local mh = readInteger(d + K.OFF_MAXHP)
  if mh and mh > 0 and mh ~= f.hpTarget then
    local cur = readInteger(d + K.OFF_HP) or 0
    writeInteger(d + K.OFF_MAXHP, f.hpTarget)
    if cur >= mh then writeInteger(d + K.OFF_HP, f.hpTarget) end   -- still on a full bar: fill the new one
  end
end

-- FP / stamina / poise multipliers from npc.json (HP keeps its own path: applyHpScale)
local function poiseModule(chr)
  local mods = rp(chr + K.OFF_MODULES)
  return mods and rp(mods + K.OFF_SUPERARMOR) or nil
end

local function statScale(f, reassert)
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

local function placeNearOpponent(f)     -- stand next to the nearest living opponent so the AI notices it
  local fx, fy, fz = getPos(f.chr)
  if not fx or fx ~= fx then return end
  local best, bd
  for _, o in ipairs(fighters) do
    if o ~= f and o.side ~= f.side and alive(o) then
      local x, y, z = getPos(o.chr)
      if x and x == x then
        local d = (x - fx) ^ 2 + (z - fz) ^ 2
        if not bd or d < bd then best, bd = { x, y, z }, d end
      end
    end
  end
  if best then setPos(f.chr, best[1] + K.LURE_GAP, best[2], best[3]) end
end

local function copyJob(j)
  local n = {}
  for k, v in pairs(j) do n[k] = v end
  n.replace, n.ax, n.ay, n.az, n.kind = nil, nil, nil, nil, nil
  return n
end

local function fallbackSpot(f)          -- never saw it alive: use its starting place in the arena
  local x, y, z = playerPos()
  if not x then return nil end
  local gapM = tonumber(gapBox.Text) or K.SIDE_GAP
  local arena = tonumber(distBox.Text) or K.ARENA_DISTANCE
  return x + (f.side == 0 and -gapM / 2 or gapM / 2), y, z + arena
end

-- a spawn job for one companion entry of npc.json ("with")
function AN.companionJob(w, side, ownerName)
  if not w or not w.param then return nil end
  local chrNum = w.chrNum or (K.IS_NINE(w.param) and 0) or (dictChr(w.param))
  if not chrNum or K.BLOCKED[chrNum] then return nil end
  return { id = K.chrStr(chrNum), chrNum = chrNum, param = w.param, baseParam = w.param, think = w.think or w.param,
           init = w.init, entity = w.entity, talk = w.talk, side = side, anim = w.anim, mult = w.mult,
           hpMult = w.mult and w.mult.hp or nil, companion = true,
           name = w.name or (tostring(ownerName or "?") .. " companion") }
end

-- (re)spawn the companions of fighter f next to where it stands; one that is still alive / respawning is left alone
function AN.queueWith(f, job, ax, ay, az)
  print(string.format("[BossBrawl] %s: %d companion(s) in its json entry", tostring(job.name), #(job.with or {})))
  for i, w in ipairs(job.with or {}) do
    local cj = AN.companionJob(w, f.side, job.name)
    if cj then
      local row
      for _, o in ipairs(fighters) do
        if o.owner == f and o.job and o.job.param == cj.param and o.job.chrNum == cj.chrNum then row = o; break end
      end
      if row and (row.pending or alive(row)) then
        print("[BossBrawl]   companion " .. tostring(cj.name) .. " skipped: already alive / respawning")
      else
        print(string.format("[BossBrawl]   companion %s queued (%s, NpcParam %d)", tostring(cj.name), cj.id, cj.param))
        cj.ax, cj.ay, cj.az, cj.ownerF, cj.kind = ax + i * K.COMPANION_SPACING, ay, az, f, "companion"
        if row then cj.replace = row; row.pending = true end
        jobs[#jobs + 1] = cj
      end
    end
  end
end

-- queue a respawn that REPLACES fighter f (same list row, same side)
local function queueRespawn(f, job, kind)
  if f.pending then return false end
  local ax, ay, az
  if f.lastPos then ax, ay, az = f.lastPos[1], f.lastPos[2], f.lastPos[3] else ax, ay, az = fallbackSpot(f) end
  if not ax then return false end
  ensureOn(K.REC_TARGETED_ENEMY); ensureOn(K.REC_SPAWNER_OUTER); ensureOn(K.REC_SPAWNER_INNER)
  local j = copyJob(job)
  j.ax, j.ay, j.az, j.replace, j.kind = ax, ay + 0.3, az, f, kind
  f.pending = true
  jobs[#jobs + 1] = j
  if job.with and kind ~= "companion" then AN.queueWith(f, job, ax, ay + 0.3, az) end
  if not spawning then lastBatchRevive = true end
  spawning = true
  return true
end

local function phaseJobFor(f)
  local cj = f.cur or f.job
  if not cj then return nil end
  local p2 = cj.phase2                               -- only what npc.json / the roster line gave
  if not (p2 and p2.param) then return nil end       -- no phase2 entry (or "phase2": false): no phase 2
  -- the phase 2 model follows the phase 2 row (Godfrey c4720 -> c4721): a chr given in npc.json wins,
  -- otherwise it is worked out from the phase 2 ParamID (table dictionary, else its model number)
  local chrNum = p2.chrNum or (K.IS_NINE(p2.param) and 0) or (dictChr(p2.param))
  if not chrNum or K.BLOCKED[chrNum] then return nil end
  local mult = p2.mult or cj.mult                    -- phase 2 multipliers, else the boss's own
  return { id = K.chrStr(chrNum), chrNum = chrNum, param = p2.param, baseParam = p2.param,
           init = p2.init, entity = p2.entity, talk = p2.talk,
           think = p2.think or p2.param, name = (cj.name or K.chrStr(cj.chrNum or 0)) .. " (phase 2)", side = f.side,
           mult = mult, hpMult = p2.mult and p2.mult.hp or nil, anim = p2.anim, with = p2.with }
end

local function onDeath(f)
  f.deadAt = tick
  if phaseBox.Checked and (f.phase or 1) == 1 then
    local pj = phaseJobFor(f)
    if pj and queueRespawn(f, pj, "phase") then
      setStatus(string.format("%s fell: spawning its next phase (%s)...", fighterLabel(f), pj.id), "good")
      return
    end
  end
  setStatus(fighterLabel(f) .. " has fallen." ..
    (f.job and "  Use Revive fallen / Revive selected to bring it back." or ""), "info")
end

local function reviveFighter(f)
  if alive(f) then return "alive" end
  if f.pending then return "pending" end
  if not f.job then return "nojob" end
  return queueRespawn(f, f.job, "revive") and "queued" or "failed"
end

local function killFighter(f)
  if not alive(f) then return false end
  local d = chrData(f.chr)
  if not d then return false end
  writeInteger(d + K.OFF_HP, 0)
  local b = readByteAt(f.chr + 0x1C5)                 -- the table's "Kill Character" flag (bit 7)
  if b then writeBytes(f.chr + 0x1C5, b | 0x80) end
  return true
end

-- the team a fighter really belongs to; a character that just spawned can read team 0 ("none"),
-- so fall back to the teamType of its NpcParam row
local function origTeam(cur, param)
  local t = team(cur)
  if t and t > 0 and t <= K.MAX_TEAM_VALUE then return t end
  if param and loadParamRows() and npcRows[param] then
    local nt = readByteAt(npcRows[param] + 0x133)
    if nt and nt > 0 and nt <= K.MAX_TEAM_VALUE then return nt end
  end
  return t or 0
end

-- who the AI is aiming at: the table's "Target HandleID" ([[[chr+0x570]+0xC0]+0xC950]+0x320)
function AN.targetText(f)
  local p = rp(f.chr + 0x570)
  p = p and rp(p + 0xC0)
  p = p and rp(p + 0xC950)
  if not p then return "?" end
  local h = readInteger(p + 0x320)
  if not h or h == 0 or h == 0xFFFFFFFF then return "none" end
  for i, o in ipairs(fighters) do
    if o ~= f and looksLikeChr(o.chr) and handleOf(o.chr) == h then return "#" .. i end
  end
  return string.format("%X", h)
end

-- animation state of one fighter: log of animation ids + the stuck-spawn rescue
function AN.register(f, j)
  f.an = { born = tick, since = tick, idx = 0, log = {}, list = j and j.anim or nil }
end

function AN.tick(f)
  local a = f.an
  if not a then return end
  local cur = AN.cur(f.chr)
  if not cur then
    if not a.warned then a.warned = true; print("[BossBrawl] cannot read the animation of " .. fighterLabel(f)) end
    return
  end
  if not a.reported and tick - a.born >= 20 then
    a.reported = true
    print(string.format("[BossBrawl] %s: animation now %d, stuck ids %s, play ids %d, watching %s",
      fighterLabel(f), cur, (a.list and a.list.stuck) and "set" or "none (standing-still rule)",
      a.list and #a.list.list or 0, a.list and "yes" or "NO (no anim entry reached this fighter)"))
  end
  if cur ~= a.last then
    a.last, a.since = cur, tick
    if #a.log < K.ANIM_LOG_MAX and tick - a.born <= K.ANIM_LOG_TICKS then
      a.log[#a.log + 1] = { id = cur, t = tick - a.born, forced = (a.playing == cur) or nil }
    end
  end

  if a.playing then                                   -- a forced animation: release the override once it is over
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
    stuck = spec.stuck[cur] == true                   -- the user told us which ids mean "stuck"
  else
    if tick % 5 == 0 then                              -- no ids given: unchanged animation + standing still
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
      fighterLabel(f), cur, id, a.idx, #spec.list))
  end
end

function AN.report()
  local out = {}
  for i, f in ipairs(fighters) do
    local a = f.an
    out[#out + 1] = string.format("%d. %s%s%s", i, fighterLabel(f), f.companion and "   [companion]" or "",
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
  if #out == 0 then out[1] = "No fighters yet. Spawn or add a locked-on character first." end
  return table.concat(out, "\n")
end

-- called every tick: tracks position, detects deaths, drives HP fix / pulses / auto-revive
local function monitor()
  local delay = math.max(0, tonumber(reviveDelayBox.Text) or 5) * 10
  for _, f in ipairs(fighters) do
    if not f.pending then
      if alive(f) then
        f.seen, f.deadTicks, f.deadAt = true, 0, nil
        local x, y, z = getPos(f.chr)
        if x and x == x and y and z then f.lastPos = { x, y, z } end
        AN.tick(f)
        if instantBox.Checked then
          local d = chrData(f.chr)
          local h = d and readInteger(d + K.OFF_HP)
          if h and h > 1 then writeInteger(d + K.OFF_HP, 1) end
        elseif f.hpTarget and (f.hpFix or 0) > 0 then f.hpFix = f.hpFix - 1; enforceHp(f) end
        if (f.statFix or 0) > 0 then f.statFix = f.statFix - 1; statScale(f, true) end
        if not holdTeams and team(f.chr) == 0 and (f.orig or 0) > 0 then setTeam(f.chr, f.orig) end   -- never stay team-less
        if (f.pulse or 0) > 0 then
          f.pulse = f.pulse - 1
          if f.pulse % 5 == 0 then placeNearOpponent(f) end
        end
        -- a phase 2 / revived fighter that stands still (AI never picked a target) is pulled to an opponent again
        if (f.watch or 0) > 0 and running and holdTeams then
          f.watch = f.watch - 1
          if (f.pulse or 0) <= 0 then
            f.idleT = (f.idleT or 0) + 1
            if f.idleT % 10 == 0 then
              local px, py, pz = getPos(f.chr)
              if px and px == px and pz then
                local r = f.idleRef
                if r and (px - r[1]) ^ 2 + (pz - r[3]) ^ 2 < 1 then
                  if f.idleT >= K.IDLE_TICKS then
                    f.pulse, f.idleT, f.idleRef = K.PULSE_TICKS, 0, nil
                    placeNearOpponent(f)
                    setStatus(fighterLabel(f) .. " was standing still: pulling it to an opponent.")
                  end
                else
                  f.idleRef, f.idleT = { px, py, pz }, 0
                end
              end
            end
          end
        end
      elseif f.seen then
        f.deadTicks = (f.deadTicks or 0) + 1
        if f.deadTicks == K.DEATH_CONFIRM_TICKS then onDeath(f) end
        if f.deadAt and not f.pending and autoReviveBox.Checked and f.job and tick - f.deadAt >= delay then
          if queueRespawn(f, f.job, "revive") then
            setStatus("Auto-reviving " .. fighterLabel(f) .. "...", "good")
          end
        end
      end
    end
  end
end

------------------------------------------------------------------ logic: fight control
local function startFight()
  if spawning then setStatus("Wait for spawning to finish first.", "bad") return end
  if livingCount() < 2 then setStatus("Need at least 2 living fighters. Press Spawn (or Add locked-on) first.", "bad") return end
  holdTeams = true
  running = true
  autoStartAt = nil
  engaged, gaveUp, kicks, lastKick, fightTick = false, false, 1, tick, tick
  checkDamage()                                       -- take the HP baseline
  if kickBox.Checked then
    lureTicks = K.LURE_TICKS
    arrange(K.LURE_GAP)
  else
    lureTicks = 0
    if gatherBox.Checked then arrange(tonumber(gapBox.Text) or K.SIDE_GAP) end
  end
  apply()
  updateList()
  setStatus("Fight started" .. (kickBox.Checked and ": point-blank kick-start for a few seconds." or "."), "good")
end

local function stopFight()
  running = false; lureTicks = 0; holdTeams = false; autoStartAt = nil
  restore()
  syncHide()
  updateList()
  setStatus("Fight stopped. Original teams restored (spawned bosses stay until you leave the area).")
end

local function provoke()
  if not running then setStatus("Start the fight first.", "bad") return end
  lureTicks = K.LURE_TICKS
  arrange(K.LURE_GAP)
  engaged, gaveUp, kicks, lastKick = false, false, 1, tick
  setStatus("Provoked: fighters moved point-blank for a few seconds.", "good")
end

local function startSpawn()
  if spawning then setStatus("Already spawning, wait a moment.", "bad") return end
  if not worldChrMan() then
    setStatus("WorldChrMan not found. Attach to eldenring.exe and load into the game world first.", "bad") return
  end

  local ok = ensureOn(K.REC_TARGETED_ENEMY) and ensureOn(K.REC_SPAWNER_OUTER) and ensureOn(K.REC_SPAWNER_INNER)
  if not ok or not rec(K.REC_SPAWN_TRIGGER) then
    setStatus("Could not find the table's spawner records. This needs the Hexinton v8.0.4 table.", "bad")
    return
  end

  reloadNpc(true)   -- pick up any names you added to npc.json since the last reload
  resetParamCache()

  local list, bad = parseRoster(idBox.Lines.Text, {})
  local badTxt = (#bad > 0) and ("  Problem: " .. table.concat(bad, "; ")) or ""
  if #list < 2 then
    setStatus("Add at least 2 valid fighters." .. badTxt, "bad")
    return
  end
  if not attackBox.Checked then
    local a, b = 0, 0
    for _, j in ipairs(list) do if j.side == 0 then a = a + 1 else b = b + 1 end end
    if a == 0 or b == 0 then
      setStatus("With 'attack me' unchecked you need at least one fighter on each side (use A: and B: prefixes)." .. badTxt, "bad")
      return
    end
  end

  if holdTeams then restore() end
  running = false; holdTeams = false; lureTicks = 0; autoStartAt = nil
  syncHide()
  fighters = {}

  local arena = tonumber(distBox.Text) or K.ARENA_DISTANCE
  local gapM = tonumber(gapBox.Text) or K.SIDE_GAP
  local perSide = { [0] = 0, [1] = 0 }
  for _, j in ipairs(list) do perSide[j.side] = perSide[j.side] + 1 end
  local seen = { [0] = 0, [1] = 0 }
  for _, j in ipairs(list) do
    local idx = seen[j.side]; seen[j.side] = idx + 1
    j.dx = (j.side == 0 and -gapM / 2 or gapM / 2)
    j.dz = arena + (idx - (perSide[j.side] - 1) / 2) * K.SPAWN_SPREAD
  end

  local expanded = {}                                   -- each boss is followed by its companions ("with")
  for _, j in ipairs(list) do
    expanded[#expanded + 1] = j
    for i, w in ipairs(j.with or {}) do
      local cj = AN.companionJob(w, j.side, j.name)
      if cj then
        cj.dx, cj.dz, cj.ownerJob = (j.dx or 0), (j.dz or 0) + i * K.COMPANION_SPACING, j
        expanded[#expanded + 1] = cj
      end
    end
  end
  jobs = expanded
  spawning = true
  updateList()
  setStatus("Spawning " .. #expanded .. " fighter(s)..." .. badTxt)
end

------------------------------------------------------------------ logic: spawn state machine
local function writeJob(j)
  local s = spawnStruct()
  if not s then return false end

  local bytes = {}
  for i = 1, #j.id do bytes[#bytes + 1] = j.id:byte(i); bytes[#bytes + 1] = 0 end
  bytes[#bytes + 1] = 0; bytes[#bytes + 1] = 0
  writeBytes(s + 0x100, bytes)

  local think = j.param
  if thinkChk.Checked and j.think then
    think = j.think
  end
  writeInteger(s + 0xF0, j.param)
  writeInteger(s + 0xF4, think)
  if K.IS_NINE(j.param) then
    -- 9-digit summon (humanoid NPC): same layout as the table's "Patches Preset" for these ids
    writeInteger(s + 0xF8, j.entity or 0)                              -- EventEntityId
    writeInteger(s + 0xFC, j.talk or 0)                                -- TalkId
    writeInteger(s + 0x17C, j.init or ((j.param // 1000) % 100000))    -- CharaInitId (523090010 -> 23090)
    writeBytes(s + 0x178, 1)                                           -- EnemyType
    writeInteger(s + 0x180, 5)
  else
    writeBytes(s + 0x178, 0)
    writeInteger(s + 0x180, 0)
  end

  local x, y, z = playerPos()
  if not x then return false end
  local px, py, pz = x + (j.dx or 0), y, z + (j.dz or 0)
  if j.ax then px, py, pz = j.ax, j.ay, j.az end             -- respawn / phase 2: exactly where it fell
  writeFloat(s + 0xB0, px)
  writeFloat(s + 0xB4, py)
  writeFloat(s + 0xB8, pz)
  return true, px, py, pz
end

-- The table's SpawnedEnemy pointer can briefly hold a stale / unrelated character before the new one
-- exists. So instead of trusting it blindly, accept only a character that is really standing at
-- the position we asked for (and that is not already one of our fighters).
local function nearExpected(chr, ex, ey, ez)
  local x, y, z = getPos(chr)
  if not x or x ~= x or not y or not z then return false end
  local dx, dz = x - ex, z - ez
  return (dx * dx + dz * dz) < (8 * 8) and math.abs(y - ey) < 30
end

-- a character is "taken" if it is one of our fighters (or was one) AND still the same character:
-- the address alone is not enough, the game reuses addresses after a corpse unloads
local function isClaimed(c)
  local hc = handleOf(c)
  for _, f in ipairs(fighters) do
    if f.chr == c and (f.handle == nil or f.handle == hc) then return true end
  end
  local h = claimed[c]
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
    local arr = l1 and rp(l1 + 0x18)      -- the table's debug-character list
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
      return c                          -- (HP > 0 also keeps an old corpse at the same spot from matching)
    end
  end
  return nil
end

local function step()
  if not current then
    local j = table.remove(jobs, 1)
    if not j then
      spawning = false
      updateList()
      if lastBatchRevive then
        lastBatchRevive = false
        setStatus(running and "Respawn complete: the fight goes on." or "Respawn complete. Press Fight! to start the battle.", "good")
      elseif #fighters >= 2 then
        if autoBox.Checked then
          local secs = math.max(0, tonumber(settleBox.Text) or K.SETTLE_SECONDS)
          autoStartAt = tick + math.floor(secs * 10)
          setStatus(string.format("All spawned and registered. Fight starts in %s s (letting them settle)...", tostring(secs)), "good")
        else
          setStatus("All spawned and registered. Press Fight! to start the battle.", "good")
        end
      else
        setStatus("Spawning finished but fewer than 2 fighters registered.", "bad")
      end
      return
    end
    local okw, ex, ey, ez = writeJob(j)
    if not okw then
      jobs = {}; spawning = false
      setStatus("Could not write spawn data for " .. j.id .. " (not in the game world yet?).", "bad")
      return
    end
    current = { job = j, ex = ex, ey = ey, ez = ez, ticks = K.SPAWN_WAIT_TICKS }
    rec(K.REC_SPAWN_TRIGGER).Active = true
    return
  end

  if GetPtr_3 then pcall(GetPtr_3) end
  local cur = findSpawned(current)
  if cur then
    local j = current.job
    local f = j.replace
    if f then                                          -- revive / phase 2: the same list row gets the new character
      f.chr, f.orig, f.pending = cur, origTeam(cur, j.param), false
      f.seen, f.deadTicks, f.deadAt, f.lastHp, f.lastPos = false, 0, nil, nil, nil
      f.baseMaxHp, f.hpTarget = nil, nil                -- a new character: measure its HP again
      if j.hpMult then f.hpMult = j.hpMult end
      f.mult, f.statBase = j.mult, nil
      if j.kind == "phase" then
        f.cur, f.phase, f.id, f.name = j, (f.phase or 1) + 1, j.id, j.name
      else
        f.cur, f.phase = f.job, 1
        if f.job then f.id, f.name = f.job.id, f.job.name end
      end
    else
      f = { chr = cur, orig = origTeam(cur, j.param), side = j.side, id = j.id, name = j.name, job = j, cur = j, phase = 1, hpMult = j.hpMult, mult = j.mult,
            companion = j.companion, owner = j.ownerF or (j.ownerJob and j.ownerJob.row) }
      table.insert(fighters, f)                        -- registered; teams are applied when the fight starts
    end
    f.handle = handleOf(cur)
    j.row = f
    AN.register(f, j)
    claimed[cur] = f.handle or true
    applyHpScale(f)
    statScale(f); f.statFix = K.HPFIX_TICKS
    if holdTeams then local w = desiredTeam(f); if w then setTeam(cur, w) end end   -- team right away, not on the next tick
    if j.replace and running then
      f.pulse = K.PULSE_TICKS                            -- walk up to an opponent so its AI notices it
      f.watch, f.idleT, f.idleRef = K.WATCH_TICKS, 0, nil   -- and keep checking that it really starts moving
      placeNearOpponent(f)
    end
    updateList()
    setStatus(string.format("%s %s on side %s (%d left).", j.replace and (j.kind == "phase" and "Phase 2:" or "Revived") or "Spawned",
      fighterLabel(f), j.side == 0 and "A" or "B", #jobs))
    current = nil
    return
  end

  current.ticks = current.ticks - 1
  if current.ticks <= 0 then
    setStatus("Spawn of " .. current.job.id .. " did not register in time (skipped).", "bad")
    if current.job.replace then current.job.replace.pending = false end   -- it can be revived again
    current = nil
  end
end

------------------------------------------------------------------ wiring
local function quickAdd(side)
  local q = quickList[(quick.ItemIndex or -1) + 1]
  if not q then setStatus("Pick a fighter in Quick add first (is npc.json loaded?).", "bad") return end
  local txt = idBox.Lines.Text:gsub("%s+$", "")
  idBox.Lines.Text = (txt == "" and "" or (txt .. "\n")) .. (side == 0 and "A: " or "B: ") .. q.line
end

addA.OnClick = function() quickAdd(0) end
addB.OnClick = function() quickAdd(1) end
reloadBtn.OnClick = function() reloadNpc(false) end
browseBtn.OnClick = function()
  local dlg = createOpenDialog(form)
  dlg.Title = "Select npc.json"
  dlg.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
  if dlg.execute() then
    pathBox.Text = dlg.FileName
    reloadNpc(false)
  end
  dlg.destroy()
end

attackBox.OnChange = function()
  syncHide()
  setStatus(attackBox.Checked and "Fighters are hostile to everyone, you included."
                              or "Side A is your ally, side B ignores you. They only fight each other.")
end
ignoreBox.OnChange = function()
  syncHide()
  setStatus(ignoreBox.Checked and "Fighters will ignore you while a fight is running."
                              or "Fighters can notice you again.")
end
searchBox.OnChange = function()
  refreshQuick()
  setStatus(string.format("%d match(es) in Quick add.", #quickList))
end

btnSpawn.OnClick = startSpawn
btnFight.OnClick = startFight
btnStop.OnClick  = stopFight
btnProvoke.OnClick = provoke

btnHeal.OnClick = function()
  local healed, down = healAll()
  if healed == 0 then setStatus("Nothing to heal (no living fighters).", "bad") return end
  updateList()
  setStatus(string.format("Healed %d fighter(s): HP, FP and stamina refilled.%s", healed,
    down > 0 and string.format("  %d dead fighter(s) cannot be healed.", down) or ""), "good")
end

btnSeparate.OnClick = function()
  local ok, dist = separate()
  if not ok then setStatus("No living fighters to separate.", "bad") return end
  updateList()
  setStatus(string.format("Sides moved %s m apart.", tostring(dist)), "good")
end

btnReset.OnClick = function()
  local healed = healAll()
  local ok, dist = separate()
  if healed == 0 and not ok then setStatus("No living fighters.", "bad") return end
  updateList()
  setStatus(string.format("New round: healed %d, sides %s m apart.", healed, tostring(dist)), "good")
end

btnRevive.OnClick = function()
  if #fighters == 0 then setStatus("No fighters yet.", "bad") return end
  local queued, nojob, busy = 0, 0, 0
  for _, f in ipairs(fighters) do
    local r = reviveFighter(f)
    if r == "queued" then queued = queued + 1
    elseif r == "nojob" then nojob = nojob + 1
    elseif r == "pending" then busy = busy + 1 end
  end
  if queued == 0 then
    if busy > 0 then setStatus("Respawns are already in progress.")
    elseif nojob > 0 then setStatus("Nothing to revive here (locked-on fighters cannot be respawned).", "bad")
    else setStatus("Nobody has fallen.", "bad") end
    return
  end
  updateList()
  setStatus(string.format("Reviving %d fallen fighter(s) where they fell...%s", queued,
    nojob > 0 and string.format("  (%d locked-on fighter(s) cannot be respawned)", nojob) or ""), "good")
end

btnReviveSel.OnClick = function()
  local f = fighters[getSel() + 1]
  if not f then setStatus("Click a fighter in the list first.", "bad") return end
  local r = reviveFighter(f)
  if r == "alive" then
    local d = chrData(f.chr)
    local mh = d and readInteger(d + K.OFF_MAXHP)
    if mh and mh > 0 then writeInteger(d + K.OFF_HP, mh); f.lastHp = mh end
    setStatus(fighterLabel(f) .. " is alive: healed instead.", "good")
  elseif r == "queued" then
    updateList(); setStatus("Reviving " .. fighterLabel(f) .. "...", "good")
  elseif r == "pending" then setStatus("That fighter is already respawning.")
  elseif r == "nojob" then setStatus("A locked-on fighter cannot be respawned.", "bad")
  else setStatus("Could not respawn it (is the player loaded?).", "bad") end
end

btnHpSel.OnClick = function()
  local f = fighters[getSel() + 1]
  if not f then setStatus("Click a fighter in the list first.", "bad") return end
  local m = tonumber(selHpBox.Text)
  if not m or m <= 0 then setStatus("Type a multiplier above 0 in 'Selected fighter HP multiplier'.", "bad") return end
  if not alive(f) then setStatus("That fighter is not alive. Revive it first.", "bad") return end
  f.hpMult = m
  if applyHpScale(f, true) then
    updateList()
    setStatus(string.format("%s: max HP is now x%s its normal value (kept through revives).", fighterLabel(f), tostring(m)), "good")
  else
    setStatus("Could not read that fighter's HP.", "bad")
  end
end

btnKillAll.OnClick = function()
  local n = 0
  for _, f in ipairs(fighters) do if killFighter(f) then n = n + 1 end end
  setStatus(n > 0 and string.format("Killed %d fighter(s).", n) or "Nobody alive to kill.", n > 0 and "good" or "bad")
end

btnKillSel.OnClick = function()
  local f = fighters[getSel() + 1]
  if not f then setStatus("Click a fighter in the list first.", "bad") return end
  if killFighter(f) then setStatus("Killed " .. fighterLabel(f) .. ".", "good")
  else setStatus("That fighter is not alive.", "bad") end
end

btnVariants.OnClick = function()
  local list = parseRoster(idBox.Lines.Text, {})
  if #list == 0 then
    local q = quickList[(quick.ItemIndex or -1) + 1]
    if q then list = parseRoster(q.line, {}) end
  end
  if #list == 0 then setStatus("Put a fighter in the list (or pick one in Quick add) first.", "bad") return end
  if not loadParamRows() then setStatus("The NpcParam table could not be read. Is the table's [ Enable ] record active?", "bad") return end
  local out, seen = {}, {}
  local function show(label, id)
    if not id or seen[id] then return end
    seen[id] = true
    local v = rowInfo(id)
    if v then
      out[#out + 1] = string.format("  %-14d  %-9d  %-10d  %-9d  %s", v.id, v.hp, v.fx, v.soul, label)
    else
      out[#out + 1] = string.format("  %-14d  (no NpcParam row)             %s", id, label)
    end
  end
  out[#out + 1] = "  NpcParamID      HP         SpEffects   Souls      Fighter"
  for _, j in ipairs(list) do
    show(tostring(j.name), j.param)
    if j.phase2 and j.phase2.param then show(tostring(j.name) .. " (phase 2)", j.phase2.param) end
    for _, w in ipairs(j.with or {}) do show(tostring(w.name) .. " (companion)", w.param) end
    if j.phase2 then for _, w in ipairs(j.phase2.with or {}) do show(tostring(w.name) .. " (phase 2 companion)", w.param) end end
  end
  out[#out + 1] = ""
  out[#out + 1] = string.format("  NpcThinkParamID   exists?    Fighter     (think used = %s)",
    thinkChk.Checked and "the think id from npc.json" or "the NPC id itself, because 'Use the think IDs' is unchecked")
  local seenT = {}
  local function showT(label, id)
    if not id or seenT[id] then return end
    seenT[id] = true
    out[#out + 1] = string.format("  %-16d  %-9s  %s", id, thinkRows and (thinkRows[id] and "yes" or "MISSING") or "?", label)
  end
  local function eff(e) return thinkChk.Checked and (e.think or e.param) or e.param end
  for _, j in ipairs(list) do
    showT(tostring(j.name), eff(j))
    if j.phase2 and j.phase2.param then showT(tostring(j.name) .. " (phase 2)", eff(j.phase2)) end
    for _, w in ipairs(j.with or {}) do showT(tostring(w.name) .. " (companion)", eff(w)) end
    if j.phase2 then for _, w in ipairs(j.phase2.with or {}) do showT(tostring(w.name) .. " (phase 2 companion)", eff(w)) end end
  end
  local text = table.concat(out, "\n")
  if not pcall(function() showText("Boss Brawl - NpcParam rows", text) end) then print(text) end
  setStatus("Row list shown (HP, SpEffect count, souls of each NpcParam row in use).")
end

btnLocked.OnClick = function()
  ensureOn(K.REC_TARGETED_ENEMY)
  local chr = lockedChr()
  if not chr then setStatus("Nothing locked on yet. Lock on to a boss in game, then press this again.", "bad") return end
  if chr == playerChr() then setStatus("That is the player.", "bad") return end
  if not looksLikeChr(chr) then setStatus("Locked pointer does not look like a character.", "bad") return end
  for _, f in ipairs(fighters) do
    if f.chr == chr then setStatus("Already in the arena.", "bad") return end
  end
  local a, b = 0, 0
  for _, f in ipairs(fighters) do if f.side == 0 then a = a + 1 else b = b + 1 end end
  local f = { chr = chr, orig = team(chr), side = (a <= b) and 0 or 1, id = "locked", name = "Locked-on",
              handle = handleOf(chr), phase = 1 }
  claimed[chr] = f.handle or true
  AN.register(f, {})
  table.insert(fighters, f)
  holdTeams = true
  local want = desiredTeam(f)
  if want then setTeam(chr, want) end
  updateList()
  setStatus("Added the locked-on character to side " .. (f.side == 0 and "A" or "B") .. ".", "good")
end

btnClear.OnClick = function()
  if holdTeams then restore() end
  running = false; holdTeams = false; lureTicks = 0; autoStartAt = nil
  jobs = {}; current = nil; spawning = false; lastBatchRevive = false
  fighters = {}
  selIdx = -1
  syncHide()
  updateList()
  setStatus("Cleared.")
end

AN.btnPlay.OnClick = function()
  local f = fighters[getSel() + 1]
  if not f then setStatus("Click a fighter in the list first.", "bad") return end
  local id = AN.animId(trim(AN.animBox.Text))
  if not id then setStatus("Type an animation id in 'Anim ID' first (for example 20010).", "bad") return end
  if not alive(f) then setStatus("That fighter is not alive.", "bad") return end
  if not f.an then AN.register(f, {}) end
  if AN.play(f.chr, id) then
    f.an.playing, f.an.playAt, f.an.started = id, tick, false      -- the override is released when it is over
    setStatus(string.format("Playing animation %d on %s. If this frees the boss, put %d in its \"play\" list.", id, fighterLabel(f), id), "good")
  else
    setStatus("Could not reach that character's animation module.", "bad")
  end
end

AN.btnRelease.OnClick = function()
  local n = 0
  local sel = fighters[getSel() + 1]
  for _, f in ipairs(sel and { sel } or fighters) do
    if looksLikeChr(f.chr) then
      AN.release(f.chr)
      if f.an then f.an.playing, f.an.started = nil, false end
      n = n + 1
    end
  end
  setStatus(string.format("Animation override released on %d fighter(s).", n), n > 0 and "good" or "bad")
end

AN.btnLog.OnClick = function()
  local text = AN.report()
  if not pcall(function() showText("Boss Brawl - animations seen", text) end) then print(text) end
  setStatus("Animation log shown.")
end

local timer = createTimer(nil, false)
timer.Interval = 100
timer.OnTimer = function()
  tick = tick + 1
  if spawning then step() end
  if #fighters > 0 then monitor() end
  if autoStartAt and not spawning and tick >= autoStartAt then startFight() end
  if holdTeams then
    if running and lureTicks > 0 then
      lureTicks = lureTicks - 1
      if lureTicks % 5 == 0 then arrange(K.LURE_GAP) end   -- keep them point-blank during the kick-start
    end
    apply()
    if tick % 10 == 0 then syncHide() end

    -- watchdog: if nobody is taking damage, repeat the kick-start a few times, then say so
    if running and not engaged and tick % 5 == 0 then
      if checkDamage() then
        engaged = true
        setStatus("Fighters are engaged.", "good")
      elseif kickBox.Checked and kicks < K.MAX_KICKS and tick - lastKick >= K.REKICK_TICKS then
        kicks = kicks + 1; lastKick = tick
        lureTicks = K.LURE_TICKS
        arrange(K.LURE_GAP)
        setStatus(string.format("No damage yet, kick-starting again (%d/%d)...", kicks, K.MAX_KICKS))
      elseif not gaveUp and tick - fightTick >= K.REKICK_TICKS * K.MAX_KICKS then
        gaveUp = true
        setStatus("Still no fighting. Check the AI column (should say on), try unchecking 'Use the think IDs from npc.json', and make sure nothing is stuck in a spawn animation.", "bad")
      end
    end
  end
  if (spawning or holdTeams) and tick % 10 == 0 then updateList() end
end
timer.Enabled = true

form.OnClose = function()
  timer.Enabled = false
  if holdTeams then restore() end
  holdTeams = false
  syncHide()
  timer.destroy()
  return caFree
end

------------------------------------------------------------------ start
reloadNpc(false)
if #npcDb == 0 and trim(loadLbl.Caption) == "" then setLoadMsg("No NPC file loaded.", "bad") end
refreshQuick()
updateList()
setStatus("Pick fighters, press Spawn. They are teamed as they appear and the fight starts on its own. Be in the game world first.")
relayout()
