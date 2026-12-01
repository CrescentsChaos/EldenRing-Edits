# Elden Ring CT: symbols registered by the table

Use these names in Lua (`getAddressSafe("Name")`, `readQword("Name")`, `executeCode("Name")`) and in AA scripts. A symbol only exists while its script/record is ENABLED (the master `[ Enable ]` record registers the AOB-scanned manager pointers).

| Symbol | Registered in (record id: name) |
|---|---|
| `AddSoul` | 1337192510: Add Runes |
| `AddSoulData` | 1337192510: Add Runes |
| `AggressionMod` | 1337304934: Aggression Mod (restart to disable) |
| `AlecSelects` | 1987705402: [Character Spawner] |
| `AnimString` | 1987706527: Play Behavior Name |
| `Animtest` | 1987706540: PlayAnimTest |
| `aobGetFollowCam` | 1337199191: NoClip/Freecam |
| `aobWriteVec` | 1337199191: NoClip/Freecam |
| `ApplyEffect` | 1337214603: ApplyEffect |
| `ApplyEffectAOBFecth` | 1337214603: ApplyEffect |
| `armor` | 1337193223: Selected Armor |
| `armor_hover` | 1337193223: Selected Armor |
| `armorread` | 1337193223: Selected Armor |
| `AttackLog` | 601335: Attack Logger |
| `autoParry` | 1337258089: AutoParry |
| `bAutoCam` | 1337199163: [ Teleport, Coords, NoClip/FreeCam ] |
| `bmjrq` | 201: Complete Varre Questline |
| `bNoClip` | 1337199191: NoClip/Freecam |
| `bStop` | 1337309532: Activate NoClip |
| `buffsj` | 1337257013: Unlimited Wondrous Physick |
| `BulletHandle` | 1337252674: Bullet Spawn |
| `BulletManAob` | 1337252674: Bullet Spawn |
| `BulletManOutput` | 1337252674: Bullet Spawn |
| `BulletSpawnCall` | 1337252674: Bullet Spawn |
| `bytesqm1` | 398: Ride Anywhere |
| `camaddr` | 1337199163: [ Teleport, Coords, NoClip/FreeCam ] |
| `camadr` | 1337199163: [ Teleport, Coords, NoClip/FreeCam ] |
| `CameraBase` | 601372: Targeted Enemy |
| `CameraStateCheck` | 22021401: No Fall Camera |
| `CamFollowAlt` | 22021410: Peek Support |
| `CamRotation` | 1337199163: [ Teleport, Coords, NoClip/FreeCam ] |
| `cbStop` | 1337199193: Activate Freecam |
| `CharaInitParamID` | 1337192859: CharaInitSwap |
| `CharaInitSwap` | 1337192859: CharaInitSwap |
| `CharInitFunc` | 1337192859: CharaInitSwap |
| `CHRSP` | 1337092247: [ Enable ] |
| `codegetWeapon` | 26311: Selected Weapon |
| `codejump` | 1337192918: Infinite Player / Horse Jumps |
| `Cookbook_Ids` | 1337114344: Unlock Graces/Map/Cookbooks/Pouch etc (w |
| `Coordinates_AoB` | 1337309155: Coordinates |
| `Coordinates_BackupBytes` | 1337309155: Coordinates |
| `crack_pot_three` | 1337257035: Cracked Pots/Ritual Pots Hack (experimen |
| `cracked_pot_two` | 1337257035: Cracked Pots/Ritual Pots Hack (experimen |
| `cracked_pot_two_read` | 1337257035: Cracked Pots/Ritual Pots Hack (experimen |
| `cracked_pots` | 1337257035: Cracked Pots/Ritual Pots Hack (experimen |
| `cracked_potsread` | 1337257035: Cracked Pots/Ritual Pots Hack (experimen |
| `craftitem` | 1337257034: Free Crafting and Weapon Upgrading |
| `CreateBulletLog` | 601069: Bullet Logger |
| `CreateChr_` | 1987705439: Spawn Debug Character |
| `CSWindow` | 1987707064: CSWindow Singleton Resolver |
| `CSWindowFinder` | 1987707064: CSWindow Singleton Resolver |
| `daylight` | 1337192908: Set Time/Daylight |
| `DbgChrCount` | 1987705401: Character Spawner |
| `DebugCreateSfx` | 1337199695: Create Vfx |
| `DebugCreateSfxDummy` | 1337199695: Create Vfx |
| `DebugDespawnSfx` | 1337199697: Despawn all vfx |
| `DebugDespawnSfxDummy` | 1337199697: Despawn all vfx |
| `dHitbox` | 1337195924: GroupMask/Hitbox by Pavuk |
| `dhitboxhook` | 1337195930: ret |
| `drop_rate` | 1337092200: Drop Rate/Discovery Multiplier (Can Chan |
| `eCoordinate_Load` | 1337309155: Coordinates |
| `eCoordinate_Load2` | 1337309155: Coordinates |
| `eCoordinates_Pointer` | 1337309155: Coordinates |
| `Effect_ID` | 1337214603: ApplyEffect |
| `EffectLog` | 8888: Effect Logger |
| `eldenring.exe` | 1337092247: [ Enable ] |
| `entry.name` | 1337092247: [ Enable ] |
| `EventFlag_C1` | 1337291933: Activate All Summoning Pools; 1337114344: Unlock Graces/Map/Cookbooks/Pouch etc (w; 1337130032: Reset all Bosses |
| `EventFlagID` | 1337114344: Unlock Graces/Map/Cookbooks/Pouch etc (w; 1337130032: Reset all Bosses |
| `EventFlagID_Puddle` | 1337291933: Activate All Summoning Pools |
| `EventFlagMan` | 9565: Flags Logger |
| `EventFlagUnlocker` | 1337114344: Unlock Graces/Map/Cookbooks/Pouch etc (w |
| `FaceLog` | 1337095320: Face Logger |
| `Finder` | 1337092247: [ Enable ]; 1337272085: Show All Graces; 1337199684: VFX DEBUG by Pavuk; 1337195924: GroupMask/Hitbox by Pavuk ... |
| `FOV_AoB` | 1987707202: FOV Changer (Check this First) |
| `FOV_Value` | 1987707202: FOV Changer (Check this First) |
| `FrameLock_AoB` | 1987707204: Unlock Refresh Rate (Check this First) |
| `FrameLock_FPS` | 1987707204: Unlock Refresh Rate (Check this First) |
| `free_craft_mat` | 1337257034: Free Crafting and Weapon Upgrading |
| `free_craft_matread` | 1337257034: Free Crafting and Weapon Upgrading |
| `freeze_time_day` | 1337192908: Set Time/Daylight |
| `fSpeed` | 1337199191: NoClip/Freecam |
| `gained_mat` | 1337257036: Materials Gained Multiplier (Must have a |
| `gained_matread` | 1337257036: Materials Gained Multiplier (Must have a |
| `GestureAdd__` | 1337102522: Add_Gesture |
| `GestureAddCall` | 1337102522: Add_Gesture |
| `GestureParamID` | 1337102522: Add_Gesture |
| `getSelectedItem` | 1337209946: Selected Item |
| `getWeapon` | 26311: Selected Weapon |
| `GroupMask` | 1337195924: GroupMask/Hitbox by Pavuk; 1337278739: Hit Collision Display ("Green Screen") |
| `HealthCheckSym` | 1337318020: AOB/Pointer Health Check (run after ever |
| `HertzLock_AoB` | 1987707204: Unlock Refresh Rate (Check this First) |
| `highlighteditem` | 5: HighlightedItemFunc |
| `horse_jump` | 1337192918: Infinite Player / Horse Jumps |
| `horse_jumpread` | 1337192918: Infinite Player / Horse Jumps |
| `idkwhatitisAOB` | 1337278739: Hit Collision Display ("Green Screen") |
| `inf_horse_two` | 1337192918: Infinite Player / Horse Jumps |
| `inf_horse_tworead` | 1337192918: Infinite Player / Horse Jumps |
| `InfJump` | 1337192918: Infinite Player / Horse Jumps |
| `InventoryAccessor` | 83062: Inventory Editor |
| `InventoryAddr` | 83062: Inventory Editor |
| `invisone` | 1337256996: Hide From Enemies |
| `invisoneread` | 1337256996: Hide From Enemies |
| `Item_AddCall_` | 1337102248: AddInventoryEquip |
| `itembuffer` | 1337092247: [ Enable ] |
| `ItemCategory` | 1337102248: AddInventoryEquip |
| `itemgib` | 1337092247: [ Enable ] |
| `itemgibfunc` | 16: itemgib func |
| `itemgibrcx` | 15: itemgibrcx |
| `itemquantiity` | 3: ItemQuantity |
| `ItemSpawn_` | 1337102248: AddInventoryEquip |
| `ItemSpawnData` | 1337102248: AddInventoryEquip |
| `ItemSpawnData2` | 1337102248: AddInventoryEquip |
| `LastLockOnTarget` | 601372: Targeted Enemy |
| `LastLockOnTarget_1` | 5539: NPC Manager (Double-click to select NPCs |
| `LocalPlayerOffset` | 1337092247: [ Enable ] |
| `loserunes` | 1337092232: No Runes Loss on Death |
| `loserunesread` | 1337092232: No Runes Loss on Death |
| `lsxsjz` | 190: Show All Buildings on Map |
| `Map_Ids` | 1337114344: Unlock Graces/Map/Cookbooks/Pouch etc (w |
| `MapInCombat1` | 1987705391: Map In Combat; 1337309783: Map In Combat |
| `MapInCombat2` | 1987705391: Map In Combat; 1337309783: Map In Combat |
| `massive_poise` | 1337256999: Super Poise |
| `massive_poiseread` | 1337256999: Super Poise |
| `Mechanic_Ids` | 1337114344: Unlock Graces/Map/Cookbooks/Pouch etc (w |
| `multiplied` | 1337257036: Materials Gained Multiplier (Must have a |
| `NewMenuSystemWarp2` | 1337272085: Show All Graces; 1337304926: Show all Graces |
| `no_smith_cost` | 1337257034: Free Crafting and Weapon Upgrading |
| `no_smith_costread` | 1337257034: Free Crafting and Weapon Upgrading |
| `NpcCoordinates_AoB` | 1337309250: NPC Coords |
| `NpcCoordinates_BackupBytes` | 1337309250: NPC Coords |
| `NpcCoordinates_Pointer` | 1337309250: NPC Coords |
| `ParamPatch` | 1337304937: [Alt Param Patcher] |
| `pCam` | 1337199191: NoClip/Freecam |
| `pCoordAdr` | 1337199163: [ Teleport, Coords, NoClip/FreeCam ] |
| `pCoordinate_Load` | 1337309155: Coordinates |
| `pCoordinate_Save` | 1337309155: Coordinates |
| `pCoordinateRead_X` | 1337309155: Coordinates |
| `pCoordinateRead_Y` | 1337309155: Coordinates |
| `pCoordinateRead_Z` | 1337309155: Coordinates |
| `pCoordinates_Pointer` | 1337309155: Coordinates |
| `pCoordinateSave_X` | 1337309155: Coordinates |
| `pCoordinateSave_Y` | 1337309155: Coordinates |
| `pCoordinateSave_Z` | 1337309155: Coordinates |
| `pCoordTemp` | 1337199163: [ Teleport, Coords, NoClip/FreeCam ] |
| `PlayAnimCall_` | 1987706527: Play Behavior Name |
| `PlayAnimTest` | 1987706527: Play Behavior Name |
| `PlayerCoordinates_AoB` | 1337309251: Player Coordinates CMP |
| `PlayerCoordinates_BackupBytes` | 1337309251: Player Coordinates CMP |
| `PlayerCoordinates_Pointer` | 1337309251: Player Coordinates CMP |
| `PlayerID` | 1337256955: DisplayBossHPBar by Pavuk |
| `ProjectileCreate` | 1337252674: Bullet Spawn |
| `qm1` | 398: Ride Anywhere |
| `qm2` | 400: 骑马2 |
| `RecruitAllyRangeMem` | 601372: Targeted Enemy |
| `RecruitAllySlotMem` | 601372: Targeted Enemy |
| `ReflectAttack` | 1337251122: NoHitbox+ReflectAttack |
| `REMOVECLOTH` | 1337199144: Hide Cloth |
| `requirements` | 1337257018: Ignore Weapon Stat Requirements |
| `ResetAllBosses` | 1337130032: Reset all Bosses |
| `resistandmore` | 1337309222: Resistance Multipliers |
| `resistandmoreread` | 1337309222: Resistance Multipliers |
| `resistmore` | 1337309222: Resistance Multipliers |
| `rn_mult` | 1337309228: Rune Multiplier; 1337257030: Rune Gather Multiplier; 1337196012: Rune Multiplier |
| `rune_multiplier` | 1337309228: Rune Multiplier; 1337257030: Rune Gather Multiplier; 1337196012: Rune Multiplier |
| `runecost` | 1337257033: Merchants Sells Everything For 1 Rune |
| `runecostread` | 1337257033: Merchants Sells Everything For 1 Rune |
| `selectedItem` | 1337209946: Selected Item |
| `set_morning` | 1337192908: Set Time/Daylight |
| `set_res_current` | 1337309222: Resistance Multipliers |
| `SetSignPuddleFlags` | 1337291933: Activate All Summoning Pools |
| `smith_rune_cost` | 1337257034: Free Crafting and Weapon Upgrading |
| `SpawnedEnemy` | 1987705401: Character Spawner |
| `SpecialEffect_Add_1` | 1987707035: Special Effect [add] |
| `SpecialEffect_Erase_1` | 1987707038: Special Effect [erase] |
| `SpeEffect_add_1` | 1987707035: Special Effect [add] |
| `SpeEffect_Erase_1` | 1987707038: Special Effect [erase] |
| `SpEffectID_1` | 1987707035: Special Effect [add] |
| `SpEffectID_E_1` | 1987707038: Special Effect [erase] |
| `spell_req` | 1337257019: No Spell Requirements + All spells take |
| `startfreecam` | 1337199163: [ Teleport, Coords, NoClip/FreeCam ] |
| `StringDumper` | 601336: String Dumper |
| `StringDumpFileName` | 601336: String Dumper |
| `StringTableIndex` | 601336: String Dumper |
| `Symbol` | 1337304937: [Alt Param Patcher] |
| `syzh1` | 1337314483: 扩大召唤范围 |
| `T_AnimationID` | 1987706540: PlayAnimTest |
| `tanfan` | 1337257009: Easy Parry (Makes it easier to Parry) |
| `tanfanpanding` | 1337257009: Easy Parry (Makes it easier to Parry) |
| `tanfanpandingread` | 1337257009: Easy Parry (Makes it easier to Parry) |
| `targetsetting` | 1337212887: Display Target's Status |
| `tests` | 1337092191: coordtest |
| `TPData` | 1337304711: AOB Teleport |
| `Treasuredroprate` | 1337092200: Drop Rate/Discovery Multiplier (Can Chan |
| `tupo99` | 1337309152: Uncap Stats; 1337309206: Uncap Stats |
| `VFXDbg` | 1337199684: VFX DEBUG by Pavuk |
| `VfxDebugConstructor` | 1337199699: VfxDebugConstructor |
| `vfxfunc` | 1337199684: VFX DEBUG by Pavuk |
| `Warp` | 1337304715: [ Fast Travel and Warp ] |
| `WarpLocation` | 1337304715: [ Fast Travel and Warp ] |
| `weapPtr` | 26311: Selected Weapon |
| `weighttwo` | 1337095357: No Weight |
| `weighttworead` | 1337095357: No Weight |
| `Whetblade_Ids` | 1337114344: Unlock Graces/Map/Cookbooks/Pouch etc (w |
| `zyzh2` | 1337314482: Summon Spirit Ashes Anywhere |